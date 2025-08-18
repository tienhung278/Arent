using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Meals;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Meals.Queries.GetRecentMeals;

public class GetRecentMealsQueryHandler : IRequestHandler<GetRecentMealsQuery, Result<IEnumerable<MealDto>>>
{
    private readonly IMapper _mapper;
    private readonly IMealRepository _mealRepository;

    public GetRecentMealsQueryHandler(
        IMealRepository mealRepository,
        IMapper mapper)
    {
        _mealRepository = mealRepository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<MealDto>>> Handle(GetRecentMealsQuery request,
        CancellationToken cancellationToken)
    {
        // Get recent meals by user ID
        var meals = await _mealRepository.GetRecentMealsAsync(request.UserId, request.Count);

        // Map to DTOs
        var mealDtos = _mapper.Map<IEnumerable<MealDto>>(meals);

        return Result<IEnumerable<MealDto>>.Success(mealDtos);
    }
}