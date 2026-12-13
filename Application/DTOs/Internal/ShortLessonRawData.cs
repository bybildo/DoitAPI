using System;
using System.Collections.Generic;namespace Application.DTOs.Internal
{
    public record ShortLessonRawData
    {
        public long InternalId { get; init; }
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public string Topic { get; init; } = string.Empty;
        public int CardsCount { get; init; }
        public DateTime UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        public bool IsHavePictures { get; init; }
        public required DateOnly? Deadline { get; init; }
    }
}
