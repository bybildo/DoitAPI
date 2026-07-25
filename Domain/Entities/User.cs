namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; }
        public string? Name { get; private set; }
        public string? PictureUrl { get; private set; }

        public ICollection<UserLessonSettings> UserLessonSettings { get; private set; } = [];

        private User() { }

        public User(string email, string? name, string? pictureUrl)
        {
            Id = Guid.NewGuid();
            Email = email;
            Name = name;
            PictureUrl = pictureUrl;
        }
    }
}
