using Domain.Entities.Witdgets;

namespace Domain.Entities
{
    public class User
    {
        public long Id { get; private set; }
        public Guid PublicId { get; private set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string? Name { get; set; }
        public string? PictureUrl { get; set; }

        public ICollection<Lesson> Lessons { get; private set; } = [];
        public ICollection<UserLessonActivity> UserLessonActivities { get; private set; } = [];
        public ICollection<UserActivity> UserActivities { get; private set; } = [];
        public ICollection<UserLessonSettings> UserLessonSettings { get; private set; } = [];
        public ICollection<UserLessonAccess> UserLessonAccess { get; private set; } = [];
        public ICollection<UserCollectionAccess> UserCollectionAccess { get; private set; } = []; 
        public ICollection<UserCollectionSettings> UserCollectionSettings { get; private set; } = [];
        public ICollection<UserCollectionSubscriptions> UserCollectionSubscriptions { get; private set; } = [];
        public ICollection<UserAchievement> UserAchievements { get; private set; } = [];
        public ICollection<Notification> UserNotification { get; private set; } = [];
        public ICollection<NotificationRead> UserGlobalNotification { get; private set; } = [];
        public ICollection<DailyPollVote> DailyPollVotes { get; private set; } = [];

        public UserSettings UserSettings { get; private set; }

        private User() { }

        public User(string email, string username, string? name, string? pictureUrl)
        {
            PublicId = Guid.NewGuid();
            Username = username;
            Email = email;
            Name = name;
            PictureUrl = pictureUrl;
        }
    }
}
