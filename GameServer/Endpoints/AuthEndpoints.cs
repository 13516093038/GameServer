using GameServer.Models;
using GameServer.Services;

namespace GameServer.Endpoints;

/// <summary>
/// 认证相关的 HTTP 接口（路由端点）。
///
/// Endpoints 层 = 「接待员」：
///   - 接收客户端的 HTTP 请求
///   - 解析 JSON 请求体
///   - 调用 Services 层的业务逻辑
///   - 把结果包装成 HTTP 响应（200 成功 / 400 错误 / 401 未授权）
///
/// 这一层尽量薄，不写复杂业务，业务都在 AuthService 里。
/// </summary>
public static class AuthEndpoints
{
    /// <summary>扩展方法：在 Program.cs 里一行 app.MapAuthEndpoints() 挂载所有认证路由</summary>
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // POST /api/auth/register
        // 客户端发 JSON: { "username": "xxx", "password": "xxx" }
        // ASP.NET Core 自动把 JSON 反序列化为 RegisterRequest，把 AuthService 从 DI 注入进来
        app.MapPost("/api/auth/register", async (RegisterRequest req, AuthService auth) =>
        {
            var (ok, error, user) = await auth.RegisterAsync(req.Username, req.Password);
            if (!ok) return Results.BadRequest(new { error });       // HTTP 400
            return Results.Ok(new { user!.Id, user.Username });      // HTTP 200
        });

        // POST /api/auth/login
        // 校验通过后签发 JWT token 返回给客户端
        app.MapPost("/api/auth/login", async (LoginRequest req, AuthService auth, TokenService tokens) =>
        {
            var user = await auth.LoginAsync(req.Username, req.Password);
            if (user == null) return Results.Unauthorized();         // HTTP 401
            var token = tokens.CreateToken(user);
            return Results.Ok(new LoginResponse(token, user.Id, user.Username));
        });
    }
}
