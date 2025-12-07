namespace WebApplication1.Models
{
    public class UserDataBaseSettings : IUserDataBaseSettings
    {
        public string? ConnectionString { get; set; }
        public string? DataBaseName { get; set; }
    }
}
