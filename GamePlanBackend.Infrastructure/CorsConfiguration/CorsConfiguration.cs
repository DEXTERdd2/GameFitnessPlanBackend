using Microsoft.Extensions.DependencyInjection;


namespace GamePlanBackend.Infrastructure.CorsConfiguration
{
    public static class CorsConfiguration
    {
        public static IServiceCollection AddCorsPolicies(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", builder =>
                {
                    builder.WithOrigins("https://e771-185-107-56-105.ngrok-free.app" , "http://localhost:3000", "https://game-fitness-frontend-code.vercel.app", "https://gameplanfitnessapp.vercel.app", "https://localhost:44336", "http://localhost:44336", "https://orange-beach-04f004910.2.azurestaticapps.net", "https://gemfinds.shop") // your React app's origin
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials();
                });
            });


            return services;
        }
    }
}
