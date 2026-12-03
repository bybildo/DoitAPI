namespace Application.DTOs.Internal
{
    public record CreateUserRequest
    {
        public string Email { get; init; }
        public string Name { get; init; }
        public string Username { get; init; }
        public string ImageUrl { get; init; }
    }
}
