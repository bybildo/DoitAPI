using Application.DTOs.Search.Requests;
using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Collection.Response
{
    public record SearchAddableCollectionsRequest : SearchRequest
    {
        [Required]
        public Guid TargetCollectionId { get; set; }
        [Required]
        public AddableCollectionSourceType SourceType { get; set; }
    }
}
