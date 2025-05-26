namespace GamePlanBackend.Infrastructure.Auth.JWT
{
    public class JWTSettings
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public double AuthTokenDurationInMinutes { get; set; }
        public double RefreshTokenDurationInDays { get; set; }
    }
}
