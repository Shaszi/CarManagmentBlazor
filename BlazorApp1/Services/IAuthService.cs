namespace BlazorApp1.Services
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string username, string password);
    }
}
