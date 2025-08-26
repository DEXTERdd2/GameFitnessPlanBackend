using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.AuthDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IAuthService;
using GamePlanBackend.Infrastructure.Auth.JWT;
using GamePlanBackend.Infrastructure.Data;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;


namespace GamePlanBackend.Infrastructure.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly GamePlanBackendDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(GamePlanBackendDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public ResponseModel Register(RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))

                {
                    return ResponseData.NotSuccessResponse("Email and " +
                        "" +
                        "" +
                        "Password are required.");
                }

                

                if (!string.IsNullOrWhiteSpace(request.Username) &&
                    _context.Tb_Users.Any(u => u.Username == request.Username))
                {
                    return ResponseData.NotSuccessResponse("Name already exists.");
                }

                if (_context.Tb_Users.Any(u => u.Email == request.Email))
                {
                    return ResponseData.NotSuccessResponse("User already exists with this email.");
                }

                var newUser = new Tb_User
                {
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = request.Password,                   
                    LastLifeClaimed = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Tb_Users.Add(newUser);
                _context.SaveChanges();

                return ResponseData.GetSuccessResponse("User registered successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Registration failed", ex.Message);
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








        public ResponseModel Login(LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.email) || string.IsNullOrWhiteSpace(request.password))
                    return ResponseData.NotSuccessResponse("Email/Username and Password required.");

                Tb_User? user = null;
                if (!request.email.Contains("@"))
                {
                    user = _context.Tb_Users.FirstOrDefault(u => u.Username == request.email);
                }
                else
                {
                    user = _context.Tb_Users.FirstOrDefault(u => u.Email == request.email);
                }

                if (user == null || user.PasswordHash.Trim() != request.password.Trim())
                    return ResponseData.NotSuccessResponse("Invalid email/username or password.");

                string secretKey = _config["Jwt:SecretKey"];

                if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 16)
                {
                    throw new ArgumentException("Secret key is invalid. Minimum 16 characters.");
                }

                var jwtSettings = _config.GetSection("Jwt").Get<JWTSettings>();
                if (jwtSettings == null)
                {
                    return ResponseData.ErrorResponse("Login failed", "JWT settings are not configured properly.");
                }

                // Ensure jwtSettings is not null before passing it to GenerateToken
                if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey) || jwtSettings.SecretKey.Length < 16)
                {
                    return ResponseData.ErrorResponse("Login failed", "JWT secret key is invalid.");
                }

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
                    CreatedAt = user.CreatedAt,
                    Token = token
                };

                return ResponseData.GetSuccessResponse(loginResponse, "Login successful.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Login failed", ex.Message);
            }
        }

    }
}
