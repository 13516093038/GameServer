using System.Text.Json;

namespace GameServer.Protocol;

/// <summary>
/// WebSocket 通用消息信封。
/// 格式：{ "id": 1, "seq": 0, "payload": { ... } }
/// </summary>
public record WsEnvelope(int Id, int Seq, JsonElement? Payload);
