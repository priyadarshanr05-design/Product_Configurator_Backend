namespace Product_Configurator_Backend.Models
{
    // Models/ProductConfiguratorOptions.cs
    public class BackendOptions
    {
        public string BackendHost { get; set; }
    }

    // Models/JwtSettings.cs
    public class JwtSettings
    {
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }

    // Models/GoogleAuthSettings.cs
    public class GoogleAuthSettings
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }

    // Models/GoogleRecaptchaSettings.cs
    public class GoogleRecaptchaSettings
    {
        public bool Enabled { get; set; } = true;
        public string SiteKey { get; set; }
        public string SecretKey { get; set; }
    }

}
