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
                    builder.WithOrigins("https://e771-185-107-56-105.ngrok-free.app" , "http://localhost:3000", "https://game-fitness-frontend-code-gl9j.vercel.app", "https://gameplanfitness.netlify.app") // your React app's origin
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials();
                });
            });


            return services;
        }
    }
}
