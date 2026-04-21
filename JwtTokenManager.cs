using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HybridAuth.JwtManager;

public class JwtTokenManager : IJwtTokenManager
{
  private readonly JwtOptions _options;

  public JwtTokenManager(IOptions<JwtOptions> options)
  {
    _options = options.Value;
  }

  public JwtTokenManager(JwtOptions options)
  {
    _options = options;
  }

  public string GenerateToken(Dictionary<string, string> claims)
  {
    return GenerateToken(claims.ToList(), _options.AccessTokenExpiryMinutes);
  }

  public string GenerateToken(Dictionary<string, string> claims, int expiryMinutes)
  {
    return GenerateToken(claims.ToList(), expiryMinutes);
  }

  public string GenerateToken(List<KeyValuePair<string, string>> claims)
  {
    return GenerateToken(claims, _options.AccessTokenExpiryMinutes);
  }

  public string GenerateToken(List<KeyValuePair<string, string>> claims, int expiryMinutes)
  {
    var claimsList = claims.Select(c => new Claim(c.Key, c.Value)).ToList();
    claimsList.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
    claimsList.Add(new Claim(JwtRegisteredClaimNames.Iat,
        new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64));

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _options.Issuer,
        audience: _options.Audience,
        claims: claimsList,
        expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
        signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }

  public ClaimsPrincipal? ValidateToken(string token)
  {
    return Validate(token, validateLifetime: true);
  }

  public ClaimsPrincipal? ValidateExpiredToken(string token)
  {
    return Validate(token, validateLifetime: false);
  }

  public Dictionary<string, List<string>> DecodeToken(string token)
  {
    var handler = new JwtSecurityTokenHandler();
    var jwtToken = handler.ReadJwtToken(token);

    var result = new Dictionary<string, List<string>>();
    foreach (var claim in jwtToken.Claims)
    {
      if (!result.ContainsKey(claim.Type))
        result[claim.Type] = new List<string>();

      result[claim.Type].Add(claim.Value);
    }
    return result;
  }

  private ClaimsPrincipal? Validate(string token, bool validateLifetime)
  {
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.UTF8.GetBytes(_options.SecretKey);

    var validationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = validateLifetime,
      ValidateIssuerSigningKey = true,
      ValidIssuer = _options.Issuer,
      ValidAudiences = _options.ValidAudiences.Count > 0 ? _options.ValidAudiences : new List<string> { _options.Audience },
      IssuerSigningKey = new SymmetricSecurityKey(key),
      ClockSkew = TimeSpan.Zero
    };

    try
    {
      var principal = tokenHandler.ValidateToken(token, validationParameters, out var securityToken);

      if (securityToken is not JwtSecurityToken jwtToken ||
          !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        return null;

      return principal;
    }
    catch
    {
      return null;
    }
  }
}
