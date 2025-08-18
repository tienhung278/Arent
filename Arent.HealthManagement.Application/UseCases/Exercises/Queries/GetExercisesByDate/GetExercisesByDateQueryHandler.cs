using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Exercises;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Exercises.Queries.GetExercisesByDate;

public class GetExercisesByDateQueryHandler : IRequestHandler<GetExercisesByDateQuery, Result<IEnumerable<ExerciseDto>>>
{
    private readonly IExerciseRepository _exerciseRepository;
    private readonly IMapper _mapper;

    public GetExercisesByDateQueryHandler(
        IExerciseRepository exerciseRepository,
        IMapper mapper)
    {
        _exerciseRepository = exerciseRepository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<ExerciseDto>>> Handle(GetExercisesByDateQuery request,
        CancellationToken cancellationToken)
    {
        var exercises = await _exerciseRepository.GetByUserIdAndDateAsync(request.UserId, request.Date.Date);
        var exerciseDtos = _mapper.Map<IEnumerable<ExerciseDto>>(exercises);

        return Result<IEnumerable<ExerciseDto>>.Success(exerciseDtos);
    }
}