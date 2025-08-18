using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.DailyAchievements;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.DailyAchievements.Queries.GetDailyAchievement;

public class GetDailyAchievementQuery : IRequest<Result<DailyAchievementDto>>
{
    public GetDailyAchievementQuery(int userId, DateTime date)
    {
        UserId = userId;
        Date = date;
    }

    public int UserId { get; set; }
    public DateTime Date { get; set; }
}