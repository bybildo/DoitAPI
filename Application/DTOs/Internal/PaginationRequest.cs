namespace Application.DTOs.Internal
{
    public record PaginationRequest
    {
        public int Skip { get; init; } = 0;
        public int Take { get; init; } = 10;
    }
}
