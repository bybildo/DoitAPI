using DocumentFormat.OpenXml.Drawing;
using Domain.Entities;
using Domain.Entities.Witdgets;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure.Persistence
{
    /*
    dotnet ef migrations add AddDailyPoll --project Infrastructure --startup-project WebApi -o Migrations
    dotnet ef database update --project Infrastructure --startup-project WebApi
    */
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Collocation> Collocations { get; set; }
        public DbSet<CardStatistics> CardStatistics { get; set; }
        public DbSet<ReviewLog> ReviewLogs { get; set; }
        public DbSet<TopicFsrsWeights> TopicFsrsWeights { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<LessonTag> LessonTags { get; set; }
        public DbSet<UserLessonSettings> UserLessonSettings { get; set; }
        public DbSet<LessonDraft> LessonDrafts { get; set; }
        public DbSet<CollocationAudio> CollocationAudios { get; set; }
        public DbSet<Collection> Collections { get; set; }
        public DbSet<CollectionLesson> CollectionLessons { get; set; }
        public DbSet<UserLessonAccess> UserLessonAccesses { get; set; }
        public DbSet<UserCollectionAccess> UserCollectionAccesses { get; set; }
        public DbSet<UserCollectionSettings> UserCollectionSettings { get; set; }
        public DbSet<UserCollectionSubscriptions> UserCollectionSubscriptions { get; set; }
        public DbSet<UserSettings> UserSettings { get; set; }
        public DbSet<UserLessonActivity> UserLessonActivities { get; set; }
        public DbSet<UserActivity> UserActivities { get; set; }
        public DbSet<UserAchievement> UserAchievements { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationRead> NotificationReads { get; set; }
        public DbSet<DailyWord> DailyWords { get; set; }
        public DbSet<DailyPoll> DailyPolls { get; set; }
        public DbSet<DailyPollOption> DailyPollOptions { get; set; }
        public DbSet<DailyPollVote> DailyPollVotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasPostgresExtension("pg_trgm");
        }
    }
}