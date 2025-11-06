namespace BlazorDesktopApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? ApiToken { get; set; }
        public DateTime? TokenExpiry { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }

    }
}
