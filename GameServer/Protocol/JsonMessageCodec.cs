using System.Text;
using System.Text.Json;

namespace GameServer.Protocol;

/// <summary>基于 System.Text.Json 的消息编解码器</summary>
public class JsonMessageCodec : IMessageCodec
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public byte[] Encode<T>(MessageId messageId, T payload, int seq = 0)
    {
        var envelope = new
        {
            id = (int)messageId,
            seq,
            payload,
        };
        return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope, Options));
    }

    public WsEnvelope DecodeEnvelope(ReadOnlySpan<byte> data)
    {
        var envelope = JsonSerializer.Deserialize<WsEnvelope>(data, Options)
            ?? throw new InvalidOperationException("消息格式无效");
        return envelope;
    }

    public T DecodePayload<T>(JsonElement? payload)
    {
        if (payload is null)
            throw new InvalidOperationException("消息缺少 payload 字段");

        return payload.Value.Deserialize<T>(Options)
            ?? throw new InvalidOperationException("payload 反序列化失败");
    }
}
