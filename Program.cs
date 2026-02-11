using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserManagement.data;
using UserManagement.exception;
using UserManagement.service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .ToList();

        var details = string.Join(",", errors);
        var body = new CustomErrorDetails(DateTime.Now, "Validation failed", details);

        return new BadRequestObjectResult(body);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
);

builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<IUserService, UserService>();

var jwtSection = builder.Configuration.GetSection("Jwt");
var key = jwtSection["Key"]!;
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async ctx =>
            {
                try
                {
                    var username = ctx.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                    if (string.IsNullOrWhiteSpace(username))
                    {
                        ctx.Fail("Unauthorized");
                        return;
                    }

                    var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

                    var user = await db.users
                        .Include(u => u.role)
                        .FirstOrDefaultAsync(u => u.username == username);

                    if (user == null)
                    {
                        ctx.Fail("User not found");
                        return;
                    }

                    if (!user.active)
                    {
                        ctx.Fail("User is not active");
                        return;
                    }

                    var roleName = user.role?.name;
                    if (!string.IsNullOrWhiteSpace(roleName))
                    {
                        var identity = (ClaimsIdentity)ctx.Principal!.Identity!;
                        identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                    }
                }
                catch
                {
                    ctx.Fail("Unauthorized");
                }
            },

            OnChallenge = async ctx =>
            {
                ctx.HandleResponse();

                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                ctx.Response.ContentType = "application/json";

                var body = new CustomErrorDetails(
                    DateTime.Now,
                    "Unauthorized",
                    $"uri={ctx.Request.Path}"
                );

                var json = System.Text.Json.JsonSerializer.Serialize(body,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    });

                await ctx.Response.WriteAsync(json);
            },

            OnForbidden = async ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                ctx.Response.ContentType = "application/json";

                var body = new CustomErrorDetails(
                    DateTime.Now,
                    "Forbidden",
                    $"uri={ctx.Request.Path}"
                );

                var json = System.Text.Json.JsonSerializer.Serialize(body,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
                    });

                await ctx.Response.WriteAsync(json);
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await SeedData.SeedAsync(app.Services);

app.Run();