namespace Application.Interfaces.Internal
{
    public interface IUsernameGenerator
    {
        Task<string> GenerateRandomAsync(CancellationToken ct = default);
    }
}
