using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using GamePlanBackend.Infrastructure.Data;
using GamePlanBackend.Infrastructure.Auth.JWT;
using GamePlanBackend.Infrastructure.CorsConfiguration;
using GamePlanBackend.Domain.Interference.IAuthService;
using GamePlanBackend.Infrastructure.Services.AuthService;
using GamePlanBackend.Domain.Interference.IUserService;
using GamePlanBackend.Infrastructure.Services.UserService;
using GamePlanBackend.Domain.Interference.IEmailService;
using GamePlanBackend.Infrastructure.EmailSettings;
using GamePlanBackend.Domain.Interference.IForgetPassword;
using GamePlanBackend.Infrastructure.Services.ForgetPasswordService;
using Stripe;
using ArcadeGameBackend.Domain.Interfaces.IStripePaymentService;
using GamePlanBackend.Infrastructure.Services.StripePaymentService;
using GamePlanBackend.Domain.Interference.IQuizService;
using GamePlanBackend.Infrastructure.Services.QuizService;
//using GamePlanBackend.Infrastructure.Services.QuizResultService;
using GamePlanBackend.Domain.Interference.IQuizResultService;
using GamePlanBackend.Domain.Interference.IChecklistService;
using GamePlanBackend.Infrastructure.Services.ChecklistService;
using GamePlanBackend.Domain.Interference.IUserChecklistProgressService;
using GamePlanBackend.Infrastructure.Services.UserChecklistProgressService;
using GamePlanBackend.Domain.Interference.IPaymentService;
using GamePlanBackend.Infrastructure.Services.PaymentService;
using GamePlanBackend.Domain.Interference.ISpinRewardService;
using GamePlanBackend.Infrastructure.Services.SpinRewardService;
using GamePlanBackend.Infrastructure.Services.RefillTimerService;
using GamePlanBackend.Infrastructure.Services.LootboxService;
using GamePlanBackend.Domain.Interference.ILootboxService;
using GamePlanBackend.Application.Services;
using GamePlanBackend.Domain.Interference.IShopItemService;
using GamePlanBackend.Domain.Interference.ILeaderboardService;
using GamePlanBackend.Services.Implementations;
using GamePlanBackend.Domain.Interference.IQuizCooldownService;
using GamePlanBackend.Infrastructure.Services.QuizCooldownService;

var builder = WebApplication.CreateBuilder(args);

// ===================== DB CONTEXT (RETRY + POOL) =====================
builder.Services.AddDbContextPool<GamePlanBackendDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseSqlServer(
        cs,
        sql =>
        {
            // Azure SQL resiliency
            sql.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null
            );
            sql.CommandTimeout(30);
            // Optional: if you want multiple active result sets
            // sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
            // sql.MigrationsHistoryTable("__EFMigrationsHistory", "dbo");
        });

#if DEBUG
    options.EnableDetailedErrors()
           .EnableSensitiveDataLogging()
           .LogTo(Console.WriteLine, LogLevel.Information);
#endif
});

builder.Services.Configure<HostOptions>(o =>
{
    o.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});
// =====================================================================

builder.Services.AddControllers();
builder.Services.AddCorsPolicies(); // ✅ call once

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IForgetPassword, ForgetPasswordService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IStripePaymentService, StripePaymentService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IQuizResultService, QuizResultService>();
builder.Services.AddScoped<IChecklistService, ChecklistService>();
builder.Services.AddScoped<IUserChecklistProgressService, UserChecklistProgressService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IPaidItemsService, PaidItemsService>();
builder.Services.AddScoped<ISpinRewardService, SpinRewardService>();
builder.Services.AddScoped<ILootboxService, LootboxService>();
builder.Services.AddScoped<IShopItemService, ShopItemService>();
builder.Services.AddScoped<ILeaderboardService, LeaderboardService>();
builder.Services.AddScoped<IQuizCooldownService, QuizCooldownService>();

builder.Services.AddHostedService<RefillTimerService>();
builder.Services.AddHttpContextAccessor();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GamePlanApi", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = " \"Paste ONLY your JWT Token (no 'Bearer ' prefix).\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "bearer",
                Name = "Bearer",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            },
            new string[] {}
        }
    });
});

// JWT
var jwtSettingsSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JWTSettings>(jwtSettingsSection);

var secretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 16)
{
    throw new ArgumentException("Secret key is invalid. Please ensure it is at least 16 characters long.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

// Stripe
var stripeSettings = builder.Configuration.GetSection("Stripe");
var stripeSecretKey = stripeSettings["SecretKey"];
if (string.IsNullOrEmpty(stripeSecretKey))
{
    throw new ArgumentException("Stripe Secret Key is missing from configuration.");
}
StripeConfiguration.ApiKey = stripeSecretKey;

builder.Services.AddAuthorization();

// ========================== APP PIPELINE ==========================
var app = builder.Build();

app.UseCors("AllowSpecificOrigin");
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html", permanent: false);
    return Task.CompletedTask;
});

app.Run();
