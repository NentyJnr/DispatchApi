namespace DispatchApi.Models
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public int TokenLifeTime { get; set; }
        public int RefreshTokenLifeTime { get; set; }
    }
}
