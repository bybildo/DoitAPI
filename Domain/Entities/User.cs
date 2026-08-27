namespace Domain.Entities
{
    public class User
    {
        public long Id { get; private set; }
        public Guid PublicId { get; private set; }
        public string Email { get; private set; }
        public string Username { get; private set; }
        public string? Name { get; private set; }
        public string? PictureUrl { get; private set; }

        public ICollection<UserLessonSettings> UserLessonSettings { get; private set; } = [];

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
