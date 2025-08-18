using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.DailyAchievements;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using Arent.HealthManagement.Domain.Entities;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.DailyAchievements.Queries.GetDailyAchievement;

public class GetDailyAchievementQueryHandler : IRequestHandler<GetDailyAchievementQuery, Result<DailyAchievementDto>>
{
    private readonly IBodyMeasurementRepository _bodyMeasurementRepository;
    private readonly IDailyAchievementRepository _dailyAchievementRepository;
    private readonly IExerciseRepository _exerciseRepository;
    private readonly IMapper _mapper;
    private readonly IMealRepository _mealRepository;

    public GetDailyAchievementQueryHandler(
        IDailyAchievementRepository dailyAchievementRepository,
        IMealRepository mealRepository,
        IExerciseRepository exerciseRepository,
        IBodyMeasurementRepository bodyMeasurementRepository,
        IMapper mapper)
    {
        _dailyAchievementRepository = dailyAchievementRepository;
        _mealRepository = mealRepository;
        _exerciseRepository = exerciseRepository;
        _bodyMeasurementRepository = bodyMeasurementRepository;
        _mapper = mapper;
    }

    public async Task<Result<DailyAchievementDto>> Handle(GetDailyAchievementQuery request,
        CancellationToken cancellationToken)
    {
        var achievement = await _dailyAchievementRepository.GetByUserIdAndDateAsync(request.UserId, request.Date.Date);

        if (achievement == null)
        {
            // Calculate achievement data if not exists
            var consumedCalories = await _mealRepository.GetTotalCaloriesByDateAsync(request.UserId, request.Date.Date);
            var burnedCalories =
                await _exerciseRepository.GetTotalCaloriesBurnedByDateAsync(request.UserId, request.Date.Date);
            var mealsLogged =
                (await _mealRepository.GetByUserIdAndDateAsync(request.UserId, request.Date.Date)).Count();
            var exercisesLogged = (await _exerciseRepository.GetByUserIdAndDateAsync(request.UserId, request.Date.Date))
                .Count();
            var weightLogged =
                await _bodyMeasurementRepository.GetByUserIdAndDateAsync(request.UserId, request.Date.Date) != null;

            var calculatedAchievement = new DailyAchievement
            {
                UserId = request.UserId,
                AchievementDate = request.Date.Date,
                TargetCalories = 2000, // Default target
                ConsumedCalories = consumedCalories,
                BurnedCalories = burnedCalories,
                MealsLogged = mealsLogged,
                ExercisesLogged = exercisesLogged,
                WeightLogged = weightLogged
            };

            calculatedAchievement.AchievementRate = calculatedAchievement.CalculateAchievementRate();

            var achievementDto = _mapper.Map<DailyAchievementDto>(calculatedAchievement);
            achievementDto.NetCalories = calculatedAchievement.GetNetCalories();
            achievementDto.AchievementLevel = calculatedAchievement.GetAchievementLevel();

            return Result<DailyAchievementDto>.Success(achievementDto);
        }

        var existingAchievementDto = _mapper.Map<DailyAchievementDto>(achievement);
        existingAchievementDto.NetCalories = achievement.GetNetCalories();
        existingAchievementDto.AchievementLevel = achievement.GetAchievementLevel();

        return Result<DailyAchievementDto>.Success(existingAchievementDto);
    }
}