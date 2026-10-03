namespace Application.DTOs.Lessons.Requests
{
    public record UpdateUserAccessRequest
    {
        public List<Guid> UserIds { get; set; } = new();
    }
}
