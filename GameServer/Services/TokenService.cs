using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameServer.Models;
using Microsoft.IdentityModel.Tokens;

namespace GameServer.Services;

/// <summary>
/// JWT（JSON Web Token）令牌服务。
///
/// JWT 是什么？
///   登录成功后发给客户端的一串「身份证明」，类似游乐园手环。
///   客户端之后每次请求（尤其是 WebSocket 连接）带上 token，
///   服务端验证签名和有效期，就知道「你是谁」，不用再查数据库。
///
/// 结构：Header.Payload.Signature（三段 Base64 用点号连接）
///   Payload 里我们放了 userId 和 username。
/// </summary>
public class TokenService(IConfiguration config)
{
    /// <summary>登录成功后，根据用户信息签发 JWT</summary>
    public string CreateToken(User user)
    {
        // 从 appsettings.json 读取密钥，用来签名 token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expireHours = int.Parse(config["Jwt:ExpireHours"] ?? "24");

        var token = new JwtSecurityToken(
            // Claims = 令牌里携带的「声明」，比如用户 ID
            claims:
            [
                new Claim("userId", user.Id.ToString()),
                new Claim("username", user.Username)
            ],
            expires: DateTime.UtcNow.AddHours(expireHours),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// 校验 token 是否合法且未过期。
    /// 合法则返回 userId，否则返回 null。
    /// WebSocket 连接时会调用此方法做鉴权。
    /// </summary>
    public int? ValidateToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        var handler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);

        try
        {
            handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,  // 必须用正确密钥签名
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,           // 本地开发暂不校验签发者
                ValidateAudience = false,         // 本地开发暂不校验受众
                ClockSkew = TimeSpan.Zero         // 不允许时钟误差
            }, out var validated);

            var jwt = (JwtSecurityToken)validated;
            var userId = jwt.Claims.First(c => c.Type == "userId").Value;
            return int.Parse(userId);
        }
        catch
        {
            // token 过期、被篡改、格式错误等都会进这里
            return null;
        }
    }
}
