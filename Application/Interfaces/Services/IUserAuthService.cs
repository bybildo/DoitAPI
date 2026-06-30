namespace Application.Interfaces.Services
{
    public interface IUserAuthService
    {
        Task<string> LoginOrCreateUserAsync(string googleToken, CancellationToken ct);
    }
}