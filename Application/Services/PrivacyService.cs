using Domain.Entities;
using Domain.Enums;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class PrivacyService : IPrivacyService
    {
       public bool HasAccess(long userId, Lesson lesson)
       {
            if (lesson.Privacy == PrivacyType.Public)
                return true;

            if (lesson.Privacy == PrivacyType.Private && lesson.UserId == userId)
                return true;

            if (lesson.UserLessonAccess?.Any(x => x.UserId == userId) == true)
                return true;

            return false;
       }
    }
}
