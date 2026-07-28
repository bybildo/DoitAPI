using Application.Interfaces.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.AI
{
    public record ExtractProcessResponse
    {
        public string Text { get; init; }
        public IDocumentTextExtractor extractor { get; init; }
    }
}
