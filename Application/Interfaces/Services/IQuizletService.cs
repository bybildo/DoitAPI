using Application.DTOs.Cards.Responses;
using Application.DTOs.External;

namespace Infrastructure.Services
{
    public interface IQuizletService
    {
       Task<List<CardResponse>?> ExportCardFromQuizlet(QuizletExportRequest request, CancellationToken ct);
    }
}