namespace GameServer.Protocol;

/// <summary>
/// WebSocket 消息类型 ID。
/// 客户端与服务端通过 id 字段识别消息种类，后续新增玩法消息在此扩展。
/// </summary>
public enum MessageId
{
    Ping = 1,
    Pong = 2,
}
