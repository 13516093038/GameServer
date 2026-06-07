using System.Net.WebSockets;
using GameServer.Protocol;
using GameServer.Protocol.Handlers;
using Microsoft.Extensions.Options;

namespace GameServer.Services;

/// <summary>
/// 单个 WebSocket 连接的生命周期管理：收消息、解码、分发、心跳保活。
/// </summary>
public class WebSocketConnectionHandler(
    SessionManager sessions,
    MessageDispatcher dispatcher,
    IMessageCodec codec,
    IOptions<WebSocketSettings> options,
    ILogger<WebSocketConnectionHandler> logger)
{
    readonly WebSocketSettings _options = options.Value;

    /// <summary>注册所有 WebSocket 消息处理器（应用启动时调用一次）</summary>
    public void RegisterHandlers() =>
        dispatcher.Register(MessageId.Ping, HeartbeatHandler.HandlePingAsync);

    /// <summary>处理一条已建立的 WebSocket 连接，直到断开</summary>
    public async Task HandleAsync(int userId, WebSocket ws, CancellationToken requestAborted)
    {
        sessions.Add(userId, ws);
        var session = new WebSocketSession(userId, ws, codec);
        var buffer = new byte[4096];

        try
        {
            while (ws.State == WebSocketState.Open)
            {
                using var receiveCts = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
                receiveCts.CancelAfter(TimeSpan.FromSeconds(_options.ReceiveTimeoutSeconds));

                var data = await ReceiveFullMessageAsync(ws, buffer, receiveCts.Token);
                if (data is null) break;

                sessions.Touch(userId);

                WsEnvelope envelope;
                try
                {
                    envelope = session.Codec.DecodeEnvelope(data);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "用户 {UserId} 发送了无法解析的消息", userId);
                    continue;
                }

                await dispatcher.DispatchAsync(session, envelope);
            }
        }
        catch (OperationCanceledException) when (!requestAborted.IsCancellationRequested)
        {
            logger.LogInformation("用户 {UserId} 接收超时，断开连接", userId);
        }
        catch (WebSocketException ex)
        {
            logger.LogDebug(ex, "用户 {UserId} WebSocket 异常断开", userId);
        }
        finally
        {
            sessions.Remove(userId);
        }
    }

    /// <summary>读取完整 WebSocket 文本帧（支持多帧拼包）</summary>
    static async Task<byte[]?> ReceiveFullMessageAsync(
        WebSocket ws, byte[] buffer, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        WebSocketReceiveResult result;

        do
        {
            result = await ws.ReceiveAsync(buffer, ct);

            if (result.MessageType == WebSocketMessageType.Close)
                return null;

            if (result.MessageType != WebSocketMessageType.Text)
                throw new InvalidOperationException($"不支持的消息类型: {result.MessageType}");

            ms.Write(buffer, 0, result.Count);
        }
        while (!result.EndOfMessage);

        return ms.ToArray();
    }
}
