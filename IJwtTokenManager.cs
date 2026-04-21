using System.Collections.Generic;
using System.Security.Claims;

namespace HybridAuth.JwtManager;

public interface IJwtTokenManager
{
  string GenerateToken(Dictionary<string, string> claims);
  string GenerateToken(Dictionary<string, string> claims, int expiryMinutes);
  string GenerateToken(List<KeyValuePair<string, string>> claims);
  string GenerateToken(List<KeyValuePair<string, string>> claims, int expiryMinutes);
  ClaimsPrincipal? ValidateToken(string token);
  ClaimsPrincipal? ValidateExpiredToken(string token);
  Dictionary<string, List<string>> DecodeToken(string token);
}
