using System;
using System.Threading.Tasks;

namespace BlazorDesktopApp.Services
{
    public class UserSessionService
    {
        public string? Email { get; private set; }
        public string? ApiToken { get; private set; }
        public DateTime? TokenExpiry { get; private set; }
        public string? Password { get; private set; }

        public Task SetUser(string email, string? apiToken = null, DateTime? tokenExpiry = null, string? password = null)
        {
            Email = email;
            ApiToken = apiToken;
            TokenExpiry = tokenExpiry;
            Password = password;
            return Task.CompletedTask;
        }

        public Task UpdateToken(string apiToken, DateTime? tokenExpiry)
        {
            ApiToken = apiToken;
            TokenExpiry = tokenExpiry;
            return Task.CompletedTask;
        }

        public Task Logout()
        {
            Email = null;
            ApiToken = null;
            TokenExpiry = null;
            Password = null;
            return Task.CompletedTask;
        }

        public bool IsLoggedIn =>
            !string.IsNullOrEmpty(Email) &&
            !string.IsNullOrEmpty(ApiToken);

        public bool IsTokenValid =>
            !string.IsNullOrEmpty(ApiToken) &&
            TokenExpiry.HasValue &&
            TokenExpiry > DateTime.UtcNow;
    }
}
