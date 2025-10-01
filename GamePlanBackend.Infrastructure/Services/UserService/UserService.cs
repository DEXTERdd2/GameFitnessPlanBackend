using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.Tb_UserDto;
using GamePlanBackend.Application.DTOs.Tb_UserDtos;
using GamePlanBackend.Domain.Interference.IUserService;
using GamePlanBackend.Infrastructure.Data;
using Newtonsoft.Json;

namespace GamePlanBackend.Infrastructure.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly GamePlanBackendDbContext _context;

        public UserService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel GetAll()
        {
            try
            {
                var users = _context.Tb_Users
                    .Select(u => new UserDto
                    {
                        //Id = u.Id,
                        Username = u.Username ?? "",
                        Email = u.Email ?? ""
                        //CreatedAt = u.CreatedAt

                    }).ToList();

                return ResponseData.GetSuccessResponse(users, "User list fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching users", ex.Message);
            }
        }

        public ResponseModel GetById(int id)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                var dto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username ?? "",
                    Email = user.Email ?? "",
                    CreatedAt = user.CreatedAt
                };

                return ResponseData.GetSuccessResponse(dto, "User fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching user", ex.Message);
            }
        }

        public ResponseModel Update(UpdateAccountRequest request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == request.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");


                if (!string.IsNullOrEmpty(request.NewEmail))
                {

                    if (user.PasswordHash != request.EmailPassword)
                        return ResponseData.NotSuccessResponse("Incorrect email password.");

                    user.Email = request.NewEmail;
                }


                if (!string.IsNullOrEmpty(request.NewPassword))
                {

                    if (user.PasswordHash != request.CurrentPassword)
                        return ResponseData.NotSuccessResponse("Incorrect current password.");

                    if (request.NewPassword != request.ConfirmPassword)
                        return ResponseData.NotSuccessResponse("New password and confirm password do not match.");


                    user.PasswordHash = request.NewPassword;
                }


                _context.SaveChanges();

                return ResponseData.SaveResponse("User updated successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error updating user", ex.Message);
            }
        }


        public ResponseModel GetProfile(int userId)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == userId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                var profileData = string.IsNullOrEmpty(user.ProfileJson)
                    ? new UserProfileData()
                    : JsonConvert.DeserializeObject<UserProfileData>(user.ProfileJson!);

                var dto = new UserProfileDto
                {
                    Id = user.Id,
                    Username = user.Username ?? "",
                    Profile = profileData!
                };

                return ResponseData.GetSuccessResponse(dto, "Profile fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching user profile", ex.Message);
            }
        }

        public ResponseModel UpdateProfile(UpdateUserProfileRequest request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == request.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                if (!string.IsNullOrEmpty(request.Username))
                    user.Username = request.Username;

                if (request.Profile != null)
                    user.ProfileJson = JsonConvert.SerializeObject(request.Profile);

                user.UpdatedAt = DateTime.UtcNow;
                _context.SaveChanges();

                return ResponseData.SaveResponse("Profile updated successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error updating user profile", ex.Message);
            }
        }





        public ResponseModel GetUserAssets(int userId)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(x => x.Id == userId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found");

                TimeSpan? refillTime = null;

              
                int maxHearts = 3;

                if (user.Hearts < maxHearts)
                {
                  
                    int missingHearts = maxHearts - user.Hearts;

                    if (!user.LastLifeClaimed.HasValue)
                    {
                        
                        user.LastLifeClaimed = DateTime.UtcNow;
                        _context.SaveChanges();

                      
                        refillTime = TimeSpan.FromHours(3 * missingHearts);
                    }
                    else
                    {
                       
                        var initialRefillTime = TimeSpan.FromHours(3 * missingHearts); 

                        
                        var timeElapsed = DateTime.UtcNow - user.LastLifeClaimed.Value;

                       
                        var remainingTime = initialRefillTime - timeElapsed;

                        if (remainingTime > TimeSpan.Zero)
                        {
                           
                            refillTime = remainingTime;
                        }
                        else
                        {
                            
                            user.Hearts += 1;
                            user.LastLifeClaimed = DateTime.UtcNow;
                            _context.SaveChanges();

                           
                            if (user.Hearts == maxHearts)
                            {
                                refillTime = TimeSpan.Zero;
                            }
                            else
                            {
                                
                                refillTime = TimeSpan.FromHours(3 * (maxHearts - user.Hearts)); 
                            }
                        }
                    }
                }
                else if (user.Hearts == maxHearts)
                {
                 
                    refillTime = TimeSpan.Zero;
                }

              
                var dto = new UserAssetsDto
                {
                    Username = user.Username ?? "",
                    Points = user.Points,
                    Hearts = user.Hearts,
                    
                    NextRefill = refillTime.HasValue ? refillTime.Value.ToString(@"hh\:mm\:ss") : "00:00:00"
                };

               
                _context.SaveChanges();

                return ResponseData.GetSuccessResponse(dto, "User assets fetched");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching user assets", ex.Message);
            }
        }








        public ResponseModel GetUserPoints(int userId)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == userId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                return ResponseData.GetSuccessResponse(new
                {
                    Points = user.Points
                }, "User points fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching user points", ex.Message);
            }
        }



        public ResponseModel DeductHearts(DeductHeartsRequest request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(x => x.Id == request.UserId);
                if (user == null) return ResponseData.NotSuccessResponse("User not found");

                var now = DateTime.UtcNow;

            
                if (user.UnlimitedLivesUntil.HasValue && user.UnlimitedLivesUntil <= now)
                {
                    
                    user.UnlimitedLivesUntil = null;
                    _context.SaveChanges();
                }

             
                if (user.UnlimitedLivesUntil.HasValue && user.UnlimitedLivesUntil > now)
                {
                    return ResponseData.GetSuccessResponse(new
                    {
                        RemainingHearts = user.Hearts,
                        NoLifeConsumed = true,
                        Reason = "Quiz Frenzy active",
                        ExpiresAt = user.UnlimitedLivesUntil
                    }, "No lives consumed (Quiz Frenzy active)");
                }

              
                if (user.Hearts < request.HeartCost)
                    return ResponseData.NotSuccessResponse("Not enough hearts");

                user.Hearts -= request.HeartCost;
                user.LastLifeClaimed = DateTime.UtcNow;

                _context.SaveChanges();
                return ResponseData.GetSuccessResponse(new
                {
                    RemainingHearts = user.Hearts
                }, "Hearts deducted");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error deducting hearts", ex.Message);
            }
        }



        //public ResponseModel DeductHearts(DeductHeartsRequest request)
        //{
        //    try
        //    {
        //        var user = _context.Tb_Users.FirstOrDefault(x => x.Id == request.UserId);
        //        if (user == null)
        //            return ResponseData.NotSuccessResponse("User not found");


        //        if (user.Hearts < request.HeartCost)
        //            return ResponseData.NotSuccessResponse("Not enough hearts");


        //        user.Hearts -= request.HeartCost;


        //        user.LastLifeClaimed = DateTime.UtcNow;


        //        _context.SaveChanges();


        //        return ResponseData.GetSuccessResponse(new
        //        {
        //            RemainingHearts = user.Hearts
        //        }, "Hearts deducted");
        //    }
        //    catch (Exception ex)
        //    {
        //        return ResponseData.ErrorResponse("Error deducting hearts", ex.Message);
        //    }
        //}



        public ResponseModel Delete(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return ResponseData.NotSuccessResponse("Email is required.");

                var normalized = email.Trim().ToLowerInvariant();

                var user = _context.Tb_Users
                    .FirstOrDefault(u => u.Email.ToLower() == normalized);

                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                _context.Tb_Users.Remove(user);
                _context.SaveChanges();

              
                return ResponseData.DeleteSuccessResponse("User deleted successfully.");
                // OR
                // return ResponseData.SaveResponse(model: null, message: "User deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error deleting user", ex.Message);
            }
        }


    }

}