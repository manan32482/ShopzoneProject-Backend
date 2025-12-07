namespace WebApplication1.Models
{
    public interface IUserDataBaseSettings
    {
        public string? ConnectionString { get; set; }
        public string? DataBaseName { get; set; }
    }
}
