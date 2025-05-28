using System.ComponentModel.DataAnnotations;

namespace GamePlanBackend.Application.DTOs.AuthDtos
{
   
        public class RegisterRequest
        {
 
            public string Name { get; set; } = string.Empty;

       
             [EmailAddress]
             public string Email { get; set; } = string.Empty;

             public string Password { get; set; } = string.Empty;
        }
    
}
