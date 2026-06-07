using GameServer.Data;
using GameServer.Models;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Services;

/// <summary>
/// 认证服务 — 处理注册和登录的核心业务逻辑。
///
/// 这一层不直接处理 HTTP 请求（那是 Endpoints 的事），
/// 只负责：校验输入 → 读写数据库 → 返回结果。
/// 这样 HTTP 层和业务层分离，以后换协议（gRPC 等）也不用改这里。
/// </summary>
public class AuthService(AppDbContext db)
{
    /// <summary>
    /// 注册新用户。
    /// 返回三元组：(是否成功, 错误信息, 创建的用户对象)
    /// </summary>
    public async Task<(bool ok, string? error, User? user)> RegisterAsync(string username, string password)
    {
        // 基础校验：用户名不能为空，密码至少 6 位
        if (string.IsNullOrWhiteSpace(username) || password.Length < 6)
            return (false, "用户名或密码不合法", null);

        // 查重：用户名已存在则拒绝注册
        if (await db.Users.AnyAsync(u => u.Username == username))
            return (false, "用户名已存在", null);

        var user = new User
        {
            Username = username.Trim(),
            // BCrypt 单向哈希：无法从哈希反推密码，但可以用 Verify 校验
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);          // 标记为待插入
        await db.SaveChangesAsync(); // 真正写入 gamedb.db
        return (true, null, user);
    }

    /// <summary>
    /// 登录校验。成功返回 User，失败返回 null。
    /// 无论「用户不存在」还是「密码错误」都返回 null，避免泄露信息。
    /// </summary>
    public async Task<User?> LoginAsync(string username, string password)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null) return null;

        // BCrypt.Verify：用明文密码和存库的哈希比对
        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }
}
