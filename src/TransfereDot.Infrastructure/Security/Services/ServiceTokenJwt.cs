using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TransfereDot.Infrastructure.Options.Models;
using TransfereDot.Infrastructure.Security.Interfaces;
using TransfereDot.Infrastructure.Security.Models;

namespace TransfereDot.Infrastructure.Security.Services;

public sealed class ServiceTokenJwt(IOptions<JwtOptions> options) : IServiceTokenJwt
{
    private readonly JwtOptions _options = options.Value;

    public Token GerarTokenJwt(string email)
    {
        var chaveSeguranca = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.chave));
        var credenciais = new SigningCredentials(chaveSeguranca, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                DateTime.UtcNow.ToString(),
                ClaimValueTypes.DateTime
            ),
        };

        var expiracao = DateTime.UtcNow.AddHours(_options.expiracaoHoras);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiracao,
            Issuer = _options.emissor,
            Audience = _options.auditor,
            SigningCredentials = credenciais,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return new Token(tokenString, expiracao);
    }
}
