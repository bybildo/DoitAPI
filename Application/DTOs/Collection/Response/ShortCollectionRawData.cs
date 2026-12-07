using Application.DTOs.Internal;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public record ShortCollectionRawData
    {
        public Guid Id { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
        public int LessonCount { get; init; }
        public int CollectionCount { get; init; }
        public int CardCount { get; init; }
        public DateTime UpdatedAt { get; init; }
        public DateTime? OpenedAt { get; init; }
        public int FsrsDueCount { get; init; }
        public int FsrsNewCount { get; init; }
        public MasteryProgressPercentDto MasteryProgressPercent { get; init; }
        public bool IsSubscribe { get; init; }
    }
}
