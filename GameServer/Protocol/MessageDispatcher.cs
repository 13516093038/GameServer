namespace GameServer.Protocol;

/// <summary>
/// 按 MessageId 将收到的消息路由到对应处理器。
/// </summary>
public class MessageDispatcher
{
    readonly Dictionary<MessageId, Func<WebSocketSession, WsEnvelope, Task>> _handlers = new();

    /// <summary>注册某类消息的处理器</summary>
    public void Register(MessageId messageId, Func<WebSocketSession, WsEnvelope, Task> handler) =>
        _handlers[messageId] = handler;

    /// <summary>分发消息；未注册的类型会被忽略并写日志</summary>
    public async Task DispatchAsync(WebSocketSession session, WsEnvelope envelope)
    {
        if (!Enum.IsDefined(typeof(MessageId), envelope.Id))
        {
            Console.WriteLine($"[WS] User {session.UserId}: 未知消息 id={envelope.Id}");
            return;
        }

        var messageId = (MessageId)envelope.Id;
        if (!_handlers.TryGetValue(messageId, out var handler))
        {
            Console.WriteLine($"[WS] User {session.UserId}: 未处理的消息 {messageId}");
            return;
        }

        await handler(session, envelope);
    }
}
