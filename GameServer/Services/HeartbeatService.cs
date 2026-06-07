using System.Net.WebSockets;
using GameServer.Services;
using Microsoft.Extensions.Options;

namespace GameServer.Services;

/// <summary>
/// 后台心跳扫描：定期关闭长时间无消息的僵尸连接。
/// </summary>
public class HeartbeatService(
    SessionManager sessions,
    IOptions<WebSocketSettings> options,
    ILogger<HeartbeatService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var wsOptions = options.Value;
        var scanInterval = TimeSpan.FromSeconds(wsOptions.HeartbeatScanIntervalSeconds);
        var timeout = TimeSpan.FromSeconds(wsOptions.HeartbeatTimeoutSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(scanInterval, stoppingToken);

            foreach (var (userId, entry) in sessions.GetTimedOut(timeout))
            {
                logger.LogWarning("用户 {UserId} 心跳超时，关闭连接", userId);

                try
                {
                    if (entry.Ws.State == WebSocketState.Open)
                    {
                        await entry.Ws.CloseAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "heartbeat timeout",
                            CancellationToken.None);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogDebug(ex, "关闭用户 {UserId} 连接时出错", userId);
                }

                sessions.Remove(userId);
            }
        }
    }
}
