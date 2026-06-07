using System.Text.Json;

namespace GameServer.Protocol;

/// <summary>
/// 消息编解码抽象。当前用 JSON 实现，后续可替换为 Protobuf 而不改业务层。
/// </summary>
public interface IMessageCodec
{
    byte[] Encode<T>(MessageId messageId, T payload, int seq = 0);

    WsEnvelope DecodeEnvelope(ReadOnlySpan<byte> data);

    T DecodePayload<T>(JsonElement? payload);
}
