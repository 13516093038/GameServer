namespace GameServer.Protocol.Handlers;

/// <summary>心跳消息处理器：收到 Ping 后回复 Pong</summary>
public static class HeartbeatHandler
{
    public static async Task HandlePingAsync(WebSocketSession session, WsEnvelope envelope)
    {
        var ping = session.Codec.DecodePayload<PingPayload>(envelope.Payload);
        var serverTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await session.SendAsync(MessageId.Pong, new PongPayload(ping.ClientTime, serverTime), envelope.Seq);
    }
}
