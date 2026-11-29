namespace ArquiteturaBaseApi.Settings;

public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public int ExpirationInHours { get; set; } = 2;
}
