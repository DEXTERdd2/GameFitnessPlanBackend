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
using GamePlanBackend.Infrastructure.Services.QuizResultService;
using GamePlanBackend.Domain.Interference.IQuizResultService;
using GamePlanBackend.Domain.Interference.IChecklistService;
using GamePlanBackend.Infrastructure.Services.ChecklistService;
using GamePlanBackend.Domain.Interference.IUserChecklistProgressService;
using GamePlanBackend.Infrastructure.Services.UserChecklistProgressService;
using GamePlanBackend.Domain.Interference.IPaymentService;
using GamePlanBackend.Infrastructure.Services.PaymentService;
using GamePlanBackend.Domain.Interference.ISpinRewardService;
using GamePlanBackend.Infrastructure.Services.SpinRewardService;
//using GamePlanBackend.Services.Implementations;
//using GamePlanBackend.Domain.Interference.ILeaderboardService;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.  
builder.Services.AddDbContext<GamePlanBackendDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(10, 11, 11)) 
    )
    .EnableDetailedErrors()
    .EnableSensitiveDataLogging()
);

builder.Services.AddControllers();
builder.Services.AddCorsPolicies();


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
//builder.Services.AddScoped<ILeaderboardService, LeaderboardService>();




builder.Services.AddHttpContextAccessor();
// ? Swagger setup (if needed)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GamePlanApi", Version = "v1" });

    //  Define JWT Bearer scheme
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "Enter 'Bearer' [space] and then your valid token.\n\nExample: Bearer eyJhbGciOiJIUzI1NiIs...",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    //  Require JWT token in all endpoints (unless [AllowAnonymous])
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

var jwtSettingsSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JWTSettings>(jwtSettingsSection);

var secretKey = builder.Configuration["Jwt:SecretKey"];
if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 16)
{
    throw new ArgumentException("Secret key is invalid. Please ensure it is at least 16 characters long.");
}

// ? JWT Authentication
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


//stripe
var stripeSettings = builder.Configuration.GetSection("Stripe");
var stripeSecretKey = stripeSettings["SecretKey"];

if (string.IsNullOrEmpty(stripeSecretKey))
{
    throw new ArgumentException("Stripe Secret Key is missing from configuration.");
}
StripeConfiguration.ApiKey = stripeSecretKey;


builder.Services.AddAuthorization();
builder.Services.AddCorsPolicies();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi  

//app.UseCors("defaultPolicy");


var app = builder.Build();
app.UseCors("AllowSpecificOrigin");

app.UseSwagger();
app.UseSwaggerUI();
// Configure the HTTP request pipeline.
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
