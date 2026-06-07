using System.Net.WebSockets;
using GameServer.Services;
using WebSocketOptions = Microsoft.AspNetCore.Builder.WebSocketOptions;

namespace GameServer.Endpoints;

/// <summary>
/// WebSocket 长连接端点。
///
/// 连接地址：ws://localhost:5073/ws?token=登录返回的JWT
/// 必须先登录拿到 token，否则返回 401 拒绝连接。
///
/// 消息格式（JSON 信封）：
///   { "id": 1, "seq": 0, "payload": { "clientTime": 1717654321000 } }
/// </summary>
public static class WebSocketEndpoints
{
    public static void MapWebSocketEndpoints(this WebApplication app)
    {
        app.UseWebSockets(new WebSocketOptions
        {
            KeepAliveInterval = TimeSpan.FromSeconds(30),
        });

        app.Map("/ws", async (
            HttpContext ctx,
            TokenService tokens,
            WebSocketConnectionHandler handler) =>
        {
            if (!ctx.WebSockets.IsWebSocketRequest)
            {
                ctx.Response.StatusCode = 400;
                return;
            }

            var token = ctx.Request.Query["token"].ToString();
            var userId = tokens.ValidateToken(token);
            if (userId == null)
            {
                ctx.Response.StatusCode = 401;
                return;
            }

            using var ws = await ctx.WebSockets.AcceptWebSocketAsync();
            await handler.HandleAsync(userId.Value, ws, ctx.RequestAborted);
        });
    }
}
