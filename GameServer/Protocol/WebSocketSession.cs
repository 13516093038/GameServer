using System.Net.WebSockets;

namespace GameServer.Protocol;

/// <summary>
/// 单次 WebSocket 连接的会话上下文，供消息处理器发送回复。
/// </summary>
public class WebSocketSession(int userId, WebSocket socket, IMessageCodec codec)
{
    public int UserId { get; } = userId;
    public WebSocket Socket { get; } = socket;
    public IMessageCodec Codec { get; } = codec;

    /// <summary>向当前连接发送一条消息</summary>
    public Task SendAsync<T>(MessageId messageId, T payload, int seq = 0, CancellationToken ct = default)
    {
        var bytes = Codec.Encode(messageId, payload, seq);
        return Socket.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
    }
}
