# HybridAuth.JwtManager

A lightweight JWT token manager for .NET. Generate, validate, decode JWT tokens with configurable claims, expiry, issuer, and multiple audiences.

## Install

```bash
dotnet add package HybridAuth.JwtManager
```

## Quick Start

### With appsettings.json (recommended)

```json
{
  "JwtSettings": {
    "SecretKey": "your-secret-key-at-least-32-characters",
    "Issuer": "https://yourapi.com",
    "Audience": "https://yourapp.com",
    "ValidAudiences": [
      "https://yourapp.com",
      "https://admin.yourapp.com",
      "mobile-app"
    ],
    "AccessTokenExpiryMinutes": 15
  }
}
```

```csharp
// Program.cs
builder.Services.AddHybridJwtManager(builder.Configuration);

// Or with custom section name
builder.Services.AddHybridJwtManager(builder.Configuration, "MyJwtConfig");
```

### With inline config

```csharp
builder.Services.AddHybridJwtManager(options =>
{
    options.SecretKey = "your-secret-key-at-least-32-characters";
    options.Issuer = "https://yourapi.com";
    options.Audience = "https://yourapp.com";
    options.AccessTokenExpiryMinutes = 15;
});
```

### Generate Token

```csharp
public class AuthService
{
    private readonly IJwtTokenManager _jwt;

    public AuthService(IJwtTokenManager jwt)
    {
        _jwt = jwt;
    }

    public string Login(User user)
    {
        var token = _jwt.GenerateToken(new Dictionary<string, string>
        {
            { "sub", user.Id.ToString() },
            { "email", user.Email },
            { "name", user.FullName },
            { "role", "Admin" }
        });

        return token; // eyJhbGciOiJIUzI1NiIs...
    }
}
```

### Generate with custom expiry

```csharp
var shortToken = _jwt.GenerateToken(claims, expiryMinutes: 5);
var longToken = _jwt.GenerateToken(claims, expiryMinutes: 60);
```

### Validate Token

```csharp
var principal = _jwt.ValidateToken(token);

if (principal != null)
{
    var userId = principal.FindFirst("sub")?.Value;
    var email = principal.FindFirst("email")?.Value;
}
else
{
    // Token is invalid or expired
}
```

### Decode Token (without validation)

```csharp
var claims = _jwt.DecodeToken(token);
// { "sub": "123", "email": "user@example.com", "exp": "1775217625" }
```

### Without DI

```csharp
var jwt = new JwtTokenManager(new JwtOptions
{
    SecretKey = "your-secret-key-at-least-32-characters",
    Issuer = "https://yourapi.com",
    Audience = "https://yourapp.com",
    AccessTokenExpiryMinutes = 15
});

var token = jwt.GenerateToken(new Dictionary<string, string>
{
    { "sub", "123" },
    { "email", "user@example.com" }
});

var principal = jwt.ValidateToken(token);
```

## API

| Method | Description |
|--------|-------------|
| `GenerateToken(claims)` | Generate JWT with default expiry |
| `GenerateToken(claims, expiryMinutes)` | Generate JWT with custom expiry |
| `ValidateToken(token)` | Validate and return ClaimsPrincipal (null if invalid) |
| `DecodeToken(token)` | Decode without validation (for reading claims) |

## Auto-added Claims

These are added automatically to every token:

| Claim | Description |
|-------|-------------|
| `jti` | Unique token ID |
| `iat` | Issued at timestamp |

## License

MIT
