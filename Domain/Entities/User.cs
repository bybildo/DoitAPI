namespace Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        private User() { }

        public User(string email)
        {
            Id = Guid.NewGuid();
        }
    }
}
