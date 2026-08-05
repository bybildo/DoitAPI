using Application.DTOs.Cards.Responses;
using Application.DTOs.External.QuizletExport;

namespace Infrastructure.Services
{
    public interface IQuizletService
    {
       Task<List<CardResponse>?> ExportCardFromQuizlet(QuizletExportRequest request, CancellationToken ct);
    }
}