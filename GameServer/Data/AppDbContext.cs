using GameServer.Models;
using Microsoft.EntityFrameworkCore;

namespace GameServer.Data;

/// <summary>
/// 数据库上下文 — EF Core 操作数据库的「入口」。
///
/// 你可以把它理解成：
///   - 面向对象的数据库连接
///   - db.Users 就相当于 SQL 里的 Users 表
///   - db.Users.Add(user) 相当于 INSERT
///   - db.SaveChangesAsync() 相当于真正执行 SQL
///
/// 底层用的是 SQLite，数据存在项目目录下的 gamedb.db 文件里。
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// 用户表。DbSet 表示一张可查询、可增删改的表。
    /// </summary>
    public DbSet<User> Users => Set<User>();
}
