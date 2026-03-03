using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "app";
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "password";
var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "appdb";
var key = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "super_secret_key_123";
var connString = $"Host={dbHost};Username={dbUser};Password={dbPassword};Database={dbName}";

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost(
    "/api/login",
    async (UserLogin login) =>
    {
        await using var conn = new NpgsqlConnection(connString);
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand("SELECT password_hash FROM users WHERE email = $1", conn);
        cmd.Parameters.AddWithValue(login.Email);

        var result = await cmd.ExecuteScalarAsync();
        if (result == null)
            return Results.Unauthorized();

        var passwordHash = (string)result;
        if (!BCrypt.Net.BCrypt.Verify(login.Password, passwordHash))
            return Results.Unauthorized();

        var token = CreateToken(login.Email, key);
        return Results.Ok(new { token });
    }
);

app.MapPost(
    "/api/register",
    async (UserRegister req) =>
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(req.Password);
        await using var conn = new NpgsqlConnection(connString);
        await conn.OpenAsync();

        var cmd = new NpgsqlCommand(
            "INSERT INTO users (name,surname,email,password_hash) VALUES ($1,$2,$3,$4)",
            conn
        );
        cmd.Parameters.AddWithValue(req.Name);
        cmd.Parameters.AddWithValue(req.Surname);
        cmd.Parameters.AddWithValue(req.Email);
        cmd.Parameters.AddWithValue(hash);

        await cmd.ExecuteNonQueryAsync();
        var token = CreateToken(req.Email, key);
        return Results.Ok(new { token });
    }
);

app.MapGet(
        "/api/user",
        async (ClaimsPrincipal user) =>
        {
            var email = user.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(email))
                return Results.Unauthorized();

            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            var cmd = new NpgsqlCommand(
                "SELECT name, surname, email FROM users WHERE email = $1",
                conn
            );
            cmd.Parameters.AddWithValue(email);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (!reader.Read())
                return Results.NotFound();

            return Results.Ok(
                new
                {
                    name = reader.GetString(0),
                    surname = reader.GetString(1),
                    email = reader.GetString(2),
                }
            );
        }
    )
    .RequireAuthorization();

app.MapMethods(
        "/api/user",
        new[] { "PATCH" },
        async (ClaimsPrincipal user, UserPatch update) =>
        {
            var email = user.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(email))
                return Results.Unauthorized();
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();

            var cmd = new NpgsqlCommand(
                "UPDATE users SET name = $1, surname = $2 WHERE email = $3",
                conn
            );
            cmd.Parameters.AddWithValue(update.Name);
            cmd.Parameters.AddWithValue(update.Surname);
            cmd.Parameters.AddWithValue(email);

            await cmd.ExecuteNonQueryAsync();
            return Results.Ok(
                new
                {
                    name = update.Name,
                    surname = update.Surname,
                    email = email
                }
            );
        }
    )
    .RequireAuthorization();

app.Run();

string CreateToken(string email, string key)
{
    var claims = new[] { new Claim(ClaimTypes.Name, email) };
    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

    var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: creds
    );

    return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
}

record UserLogin(string Email, string Password);
record UserRegister(string Name, string Surname, string Email, string Password);
record UserPatch(string Name, string Surname);
