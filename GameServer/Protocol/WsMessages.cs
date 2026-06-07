namespace GameServer.Protocol;

/// <summary>心跳请求：客户端定时发送</summary>
public record PingPayload(long ClientTime);

/// <summary>心跳响应：服务端原样回传 clientTime 并附带 serverTime</summary>
public record PongPayload(long ClientTime, long ServerTime);
