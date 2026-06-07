using System.Collections.Concurrent;
using System.Net.WebSockets;

namespace GameServer.Services;

/// <summary>单个在线玩家的 WebSocket 会话信息</summary>
public record SessionEntry(WebSocket Ws, DateTime LastActiveUtc);

/// <summary>
/// WebSocket 在线会话管理器。
///
/// 维护一张「用户 ID → 会话信息」的字典。
/// 用途：
///   - 知道当前哪些玩家在线
///   - 记录最后活跃时间，供心跳超时检测
///   - 以后可以给某个玩家发消息、做广播、踢人等
/// </summary>
public class SessionManager
{
    readonly ConcurrentDictionary<int, SessionEntry> _sessions = new();

    /// <summary>玩家 WebSocket 连接成功时登记</summary>
    public void Add(int userId, WebSocket ws) =>
        _sessions[userId] = new SessionEntry(ws, DateTime.UtcNow);

    /// <summary>玩家断开连接时移除</summary>
    public void Remove(int userId) => _sessions.TryRemove(userId, out _);

    /// <summary>收到任意消息时刷新活跃时间</summary>
    public void Touch(int userId)
    {
        _sessions.AddOrUpdate(
            userId,
            _ => throw new InvalidOperationException($"用户 {userId} 不在线"),
            (_, entry) => entry with { LastActiveUtc = DateTime.UtcNow });
    }

    /// <summary>找出超过指定时长未活跃的会话</summary>
    public IEnumerable<KeyValuePair<int, SessionEntry>> GetTimedOut(TimeSpan timeout) =>
        _sessions.Where(kv => DateTime.UtcNow - kv.Value.LastActiveUtc > timeout);
}
