using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.AuthDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IAuthService;
using GamePlanBackend.Domain.Interference.IEmailService;
using GamePlanBackend.Infrastructure.Auth.JWT;
using GamePlanBackend.Infrastructure.Data;
using GamePlanBackend.Infrastructure.EmailSettings;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using BCrypt.Net;


namespace GamePlanBackend.Infrastructure.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly GamePlanBackendDbContext _context;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;


        public AuthService(GamePlanBackendDbContext context, IConfiguration config, IEmailService emailService)
        {
            _context = context;
            _config = config;
            _emailService = emailService;

        }

        public ResponseModel Register(RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                    return ResponseData.NotSuccessResponse("Email and Password are required.");

                var email = request.Email.Trim().ToLowerInvariant();

                if (_context.Tb_Users.Any(u => u.Email == email))
                    return ResponseData.NotSuccessResponse("User already exists with this email.");

                if (!string.IsNullOrWhiteSpace(request.Username) &&
                    _context.Tb_Users.Any(u => u.Username == request.Username))
                    return ResponseData.NotSuccessResponse("Name already exists.");

              
                var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

               
                var token = Guid.NewGuid().ToString("N");
                var expiry = DateTime.UtcNow.AddHours(48);

                var user = new Tb_User
                {
                    Email = email,
                    Username = request.Username,
                    PasswordHash = hash,
                    LastLifeClaimed = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    IsEmailVerified = false,
                    EmailVerificationToken = token,
                    EmailVerificationExpiry = expiry
                };

                _context.Tb_Users.Add(user);
                _context.SaveChanges();

             
                var apiBase = _config["App:ApiBase"] ?? "https://gameplanfitness.runasp.net";
                var verifyUrl = $"{apiBase}/api/auth/verify-email?userId={user.Id}&token={token}";

                var body = $@"
            <div style='font-family:Arial,sans-serif'>
              <h2>Verify your email</h2>
              <p>Hi {(user.Username ?? "there")}, click below to confirm your email.</p>
              <p><a href='{verifyUrl}' style='background:#4f46e5;color:#fff;padding:10px 16px;border-radius:6px;text-decoration:none'>Confirm Email</a></p>
              <p>This link expires in 24 hours.</p>
            </div>";

               
                var emailRes = _emailService.SendEmailAsync(user.Email, "Verify your email", body);
                if (emailRes == null || emailRes.IsError)
                    return ResponseData.ErrorResponse("Email send failed", emailRes?.ResponseMessage ?? "Unknown error occurred.");
                return ResponseData.GetSuccessResponse(null, "Verification email sent. Please check your inbox.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Registration failed", ex.Message);
            }
        }


        public ResponseModel VerifyEmail(int userId, string token)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == userId);

                if (user == null)
                    return ResponseData.NotSuccessResponse("Invalid user.");

                // If the email is already verified, skip the process
                if (user.IsEmailVerified)
                    return ResponseData.GetSuccessResponse(null, "Email is already verified.");

                // Check if token is valid and if it has expired
                if (string.IsNullOrWhiteSpace(token) ||
                    user.EmailVerificationToken != token ||
                    user.EmailVerificationExpiry == null ||
                    user.EmailVerificationExpiry < DateTime.UtcNow)
                {
                    return ResponseData.NotSuccessResponse("Invalid or expired token.");
                }

                // Verify email and update fields
                user.IsEmailVerified = true;
                user.EmailVerificationToken = null; // Clear token after successful verification
                user.EmailVerificationExpiry = null; // Clear expiry date
                user.IsFirstTime = false; // Set IsFirstTime to false after email verification
                user.UpdatedAt = DateTime.UtcNow; // Update the UpdatedAt field

                // Save changes to the database
                _context.SaveChanges();

                return ResponseData.GetSuccessResponse(null, "Email verified successfully.");
            }
            catch (Exception ex)
            {
                // In case of an error, return an appropriate message
                return ResponseData.ErrorResponse("Verification failed", ex.Message);
            }
        }

        public ResponseModel Login(LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.email) || string.IsNullOrWhiteSpace(request.password))
                    return ResponseData.NotSuccessResponse("Email/Username and Password required.");

                var loginId = request.email.Trim();
                Tb_User? user = null;

             
                if (loginId.Contains("@"))
                {
                    var emailLower = loginId.ToLowerInvariant();
                    user = _context.Tb_Users.FirstOrDefault(u => u.Email == emailLower);
                }
                else
                {
                    user = _context.Tb_Users.FirstOrDefault(u => u.Username == loginId);
                }

                if (user == null)
                    return ResponseData.NotSuccessResponse("Invalid email/username or password.");

               
                var passwordOk = BCrypt.Net.BCrypt.Verify(request.password, user.PasswordHash);
                if (!passwordOk)
                    return ResponseData.NotSuccessResponse("Invalid email/username or password.");

             
                if (!user.IsEmailVerified)
                    return ResponseData.NotSuccessResponse("Please verify your email to continue.");

              
                bool isFirstTime = user.IsFirstTime;

                if (isFirstTime)
                {
                    user.IsFirstTime = false;
                    _context.Tb_Users.Update(user);
                    _context.SaveChanges();
                }

                var jwtSettings = _config.GetSection("Jwt").Get<JWTSettings>();
                if (jwtSettings == null)
                    return ResponseData.ErrorResponse("Login failed", "JWT settings are not configured properly.");

                if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || jwtSettings.SecretKey.Length < 16)
                    return ResponseData.ErrorResponse("Login failed", "JWT secret key is invalid.");

                string token = JwtTokenHelper.GenerateToken(
                    user.Username ?? "",
                    user.Email ?? "",
                    user.Id,
                    jwtSettings
                );

                var loginResponse = new LoginResponse
                {
                    Id = user.Id.ToString(),
                    Name = user.Username ?? "",
                    Email = user.Email ?? "",
                    IsFirstTime = isFirstTime,
                    CreatedAt = user.CreatedAt,
                    Token = token,
                  
                };

                return ResponseData.GetSuccessResponse(loginResponse, "Login successful.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Login failed", ex.Message);
            }
        }



        public ResponseModel OAuthLogin(OAuthLoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Provider) || string.IsNullOrWhiteSpace(request.IdToken))
                    return ResponseData.NotSuccessResponse("Provider and IdToken are required.");

                if (request.Provider.ToLower() == "google")
                {
                    var payload = GoogleJsonWebSignature.ValidateAsync(request.IdToken,
                        new GoogleJsonWebSignature.ValidationSettings
                        {
                            Audience = new[] { _config["Google:ClientId"] }
                        }).Result;

                    if (payload == null || string.IsNullOrEmpty(payload.Email))
                        return ResponseData.NotSuccessResponse("Invalid Google token.");

                    var user = _context.Tb_Users.FirstOrDefault(u => u.Email == payload.Email);

                    if (user == null)
                    {
                        user = new Tb_User
                        {
                            Email = payload.Email,
                            Username = payload.Name ?? payload.Email.Split('@')[0],
                            PasswordHash = "",
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.Tb_Users.Add(user);
                        _context.SaveChanges();
                    }

                    var jwtSettings = _config.GetSection("Jwt").Get<JWTSettings>();
                    if (jwtSettings == null)
                    {
                        return ResponseData.ErrorResponse("OAuth login failed", "JWT settings are not configured properly.");
                    }

                   
                    if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || jwtSettings.SecretKey.Length < 16)
                    {
                        return ResponseData.ErrorResponse("OAuth login failed", "JWT secret key is invalid.");
                    }

                    string token = JwtTokenHelper.GenerateToken(
                        user.Username ?? "",
                        user.Email ?? "",
                        user.Id,
                        jwtSettings
                    );

                    var response = new LoginResponse
                    {
                        Id = user.Id.ToString(),
                        Name = user.Username ?? "",
                        Email = user.Email ?? "",                      
                        CreatedAt = user.CreatedAt,
                        Token = token
                    };

                    return ResponseData.GetSuccessResponse(response, "OAuth login successful.");
                }

                return ResponseData.NotSuccessResponse("Unsupported provider.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("OAuth login failed", ex.Message);
            }
        }



        public ResponseModel UpdateUserProfile(UpdateProfileRequest request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == request.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

               
                if (!string.IsNullOrWhiteSpace(user.Username) && user.DateOfBirth != null)
                    return ResponseData.NotSuccessResponse("Profile has already been completed.");

             
                var duplicate = _context.Tb_Users.Any(u => u.Username == request.DisplayName && u.Id != request.UserId);
                if (duplicate)
                    return ResponseData.NotSuccessResponse("This username is already taken.");

        
                user.Username = request.DisplayName;
                user.DateOfBirth = request.DateOfBirth;
                user.UpdatedAt = DateTime.UtcNow;

                _context.SaveChanges();

              

                return ResponseData.GetSuccessResponse( "Profile updated & logged in.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Profile update failed", ex.Message);
            }
        }








      

    }
}
