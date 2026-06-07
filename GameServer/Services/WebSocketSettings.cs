namespace GameServer.Services;

/// <summary>WebSocket 相关配置，从 appsettings.json 读取</summary>
public class WebSocketSettings
{
    public const string SectionName = "WebSocket";

    /// <summary>单次 ReceiveAsync 超时秒数，超时视为连接失活</summary>
    public int ReceiveTimeoutSeconds { get; set; } = 45;

    /// <summary>后台扫描心跳超时的间隔秒数</summary>
    public int HeartbeatScanIntervalSeconds { get; set; } = 10;

    /// <summary>超过此秒数未收到任何消息则断开连接</summary>
    public int HeartbeatTimeoutSeconds { get; set; } = 45;
}
