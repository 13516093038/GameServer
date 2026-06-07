namespace GameServer.Models;

/// <summary>
/// 用户实体 — 对应数据库里 Users 表的一行数据。
/// EF Core 会根据这个类的属性自动建表（EnsureCreated 时）。
/// </summary>
public class User
{
    /// <summary>主键，自增 ID，每个用户唯一</summary>
    public int Id { get; set; }

    /// <summary>登录用户名，业务上应保证唯一</summary>
    public string Username { get; set; } = "";

    /// <summary>
    /// 密码的 BCrypt 哈希值，绝不是明文密码。
    /// 即使数据库泄露，攻击者也无法直接看到原始密码。
    /// </summary>
    public string PasswordHash { get; set; } = "";

    /// <summary>账号创建时间（UTC）</summary>
    public DateTime CreatedAt { get; set; }
}
