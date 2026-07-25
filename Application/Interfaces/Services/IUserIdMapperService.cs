namespace Application.Interfaces.Services
{
    public interface IUserIdMapperService
    {
        Task<long?> GetInternalUserIdAsync(Guid? userId, CancellationToken cancellationToken);
    }
}