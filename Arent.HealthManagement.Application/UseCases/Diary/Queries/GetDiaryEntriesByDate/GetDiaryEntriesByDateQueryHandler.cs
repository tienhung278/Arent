using Arent.HealthManagement.Application.Common;
using Arent.HealthManagement.Application.DTOs.Diary;
using Arent.HealthManagement.Application.Interfaces.Repositories;
using AutoMapper;
using MediatR;

namespace Arent.HealthManagement.Application.UseCases.Diary.Queries.GetDiaryEntriesByDate;

public class
    GetDiaryEntriesByDateQueryHandler : IRequestHandler<GetDiaryEntriesByDateQuery, Result<IEnumerable<DiaryEntryDto>>>
{
    private readonly IDiaryRepository _diaryRepository;
    private readonly IMapper _mapper;

    public GetDiaryEntriesByDateQueryHandler(
        IDiaryRepository diaryRepository,
        IMapper mapper)
    {
        _diaryRepository = diaryRepository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<DiaryEntryDto>>> Handle(GetDiaryEntriesByDateQuery request,
        CancellationToken cancellationToken)
    {
        // Get diary entries for the specified date
        var diaryEntries = await _diaryRepository.FindAsync(d =>
            d.UserId == request.UserId &&
            d.EntryDate.Date == request.Date.Date);

        // Map to DTOs
        var diaryEntryDtos = _mapper.Map<IEnumerable<DiaryEntryDto>>(diaryEntries);

        return Result<IEnumerable<DiaryEntryDto>>.Success(diaryEntryDtos);
    }
}