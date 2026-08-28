namespace Application.Interfaces.Services
{
    public interface IUserAuthService
    {
        Task<string> LoginOrCreateUserAsync(string googleToken, CancellationToken ct);
        Task<string> UpdateEmailAsync(long userId, string googleToken, CancellationToken ct);
    }
}