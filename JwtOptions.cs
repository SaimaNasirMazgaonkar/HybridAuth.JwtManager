using System.Collections.Generic;

namespace HybridAuth.JwtManager;

public class JwtOptions
{
  public string SecretKey { get; set; } = string.Empty;
  public string Issuer { get; set; } = string.Empty;
  public string Audience { get; set; } = string.Empty;
  public List<string> ValidAudiences { get; set; } = new List<string>();
  public int AccessTokenExpiryMinutes { get; set; } = 15;
}
