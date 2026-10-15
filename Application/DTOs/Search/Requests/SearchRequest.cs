using Application.DTOs.Internal;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Search.Requests
{
    public record SearchRequest : PaginationSortRequest
    {
        public string? Text { get; set; }
        public bool InteractedOnly { get; set; } = false;
    }
}
