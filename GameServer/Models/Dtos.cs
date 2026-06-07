namespace GameServer.Models;

// =============================================================================
// DTO（Data Transfer Object）— 数据传输对象
//
// 专门用来在「客户端 ↔ 服务端」之间传 JSON 数据的结构。
// 和 User 实体的区别：
//   - User 是数据库里的完整记录（含 PasswordHash 等敏感字段）
//   - DTO 只暴露客户端需要发送或接收的字段，避免把内部数据漏出去
// =============================================================================

/// <summary>注册请求：客户端 POST 的 JSON 体会反序列化成这个对象</summary>
/// <param name="Username">用户名</param>
/// <param name="Password">明文密码（只在传输时用，服务端会立刻哈希后存库）</param>
public record RegisterRequest(string Username, string Password);

/// <summary>登录请求</summary>
public record LoginRequest(string Username, string Password);

/// <summary>登录成功后的响应：把 token 和用户信息返回给客户端</summary>
/// <param name="Token">JWT 令牌，后续 WebSocket 连接和鉴权都要用它</param>
/// <param name="UserId">用户 ID</param>
/// <param name="Username">用户名</param>
public record LoginResponse(string Token, int UserId, string Username);
