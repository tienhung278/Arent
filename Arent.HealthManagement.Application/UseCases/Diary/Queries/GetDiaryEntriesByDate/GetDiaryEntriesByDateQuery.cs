using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Diary;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Diary.Queries.GetDiaryEntriesByDate;

public class GetDiaryEntriesByDateQuery : IRequest<Result<IEnumerable<DiaryEntryDto>>>
{
    public GetDiaryEntriesByDateQuery(int userId, DateTime date)
    {
        UserId = userId;
        Date = date;
    }

    public int UserId { get; set; }
    public DateTime Date { get; set; }
}