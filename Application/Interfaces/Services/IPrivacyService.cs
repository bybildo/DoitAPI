using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IPrivacyService
    {
        bool HasAccess(long userId, Lesson lesson);
    }
}
