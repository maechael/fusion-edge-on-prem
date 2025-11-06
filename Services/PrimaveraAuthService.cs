using BlazorDesktopApp.Data;
using BlazorDesktopApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

public class PrimaveraAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly DatabaseContext _context;

    // Add class-level fields for these
    private readonly string? _serverUrl;
    private readonly string? _scopeUrl;

    public string? AccessToken { get; private set; }
    public DateTime? TokenExpiry { get; private set; }
    public string? ErrorMessage { get; private set; }

    public PrimaveraAuthService(HttpClient httpClient, IConfiguration configuration, DatabaseContext context)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _context = context;

        // Load from environment variables
        _serverUrl = Environment.GetEnvironmentVariable("PRIMAVERA_API_URL") 
                     ?? _configuration["PRIMAVERA_API_URL"];

        _scopeUrl = Environment.GetEnvironmentVariable("PRIMAVERA_SCOPE") 
                    ?? _configuration["PRIMAVERA_SCOPE"];

        if (string.IsNullOrEmpty(_serverUrl))
            throw new InvalidOperationException("PRIMAVERA_API_URL is not set in environment variables or configuration.");

        if (string.IsNullOrEmpty(_scopeUrl))
            throw new InvalidOperationException("PRIMAVERA_SCOPE is not set in environment variables or configuration.");

        // Set base address for HttpClient
        _httpClient.BaseAddress = new Uri(_serverUrl);
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        try
        {
            var requestUrl = $"{_serverUrl}/primediscovery/apitoken/request?scope={_scopeUrl}";

            // Encode Primavera credentials as Basic Auth
            var basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{password}"));
            var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", basicAuth);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = $"Primavera API rejected credentials: {response.StatusCode}";
                return null;
            }

            // Parse JSON for token
            var json = await response.Content.ReadAsStringAsync();
            var data = JObject.Parse(json);
            AccessToken = data["access_token"]?.ToString();
            var expiresIn = data["expires_in"]?.ToObject<int>() ?? 3600;
            TokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn);

            // Upsert user in database
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (existingUser == null)
            {
                existingUser = new User
                {
                    Email = email,
                    Password = BCrypt.Net.BCrypt.HashPassword(password),
                    ApiToken = AccessToken,
                    TokenExpiry = TokenExpiry,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Users.Add(existingUser);
            }
            else
            {
                existingUser.Password = BCrypt.Net.BCrypt.HashPassword(password);
                existingUser.ApiToken = AccessToken;
                existingUser.TokenExpiry = TokenExpiry;
                existingUser.LastLogin = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return existingUser;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return null;
        }
    }

    public async Task<string?> GetAccessTokenAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user != null && user.TokenExpiry.HasValue && user.TokenExpiry > DateTime.UtcNow)
            return user.ApiToken; // token still valid

        var refreshedUser = await AuthenticateAsync(email, password);
        return refreshedUser?.ApiToken;
    }
}
