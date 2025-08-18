using Arent.HealthManagement.Application.DTOs.BodyMeasurements;
using Arent.HealthManagement.Application.DTOs.DailyAchievements;
using Arent.HealthManagement.Application.DTOs.Diary;
using Arent.HealthManagement.Application.DTOs.Exercises;
using Arent.HealthManagement.Application.DTOs.HealthArticles;
using Arent.HealthManagement.Application.DTOs.Meals;
using Arent.HealthManagement.Application.DTOs.Users;
using Arent.HealthManagement.Domain.Entities;
using AutoMapper;

namespace Arent.HealthManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Profile, opt => opt.MapFrom(src => src.Profile));

        CreateMap<UserProfile, UserProfileDto>()
            .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.GetAge()))
            .ForMember(dest => dest.BMR, opt => opt.MapFrom(src => src.CalculateBMR()));

        // Body Measurement mappings
        CreateMap<BodyMeasurement, BodyMeasurementDto>()
            .ForMember(dest => dest.BmiCategory, opt => opt.MapFrom(src => src.GetBMICategory()));

        // Meal mappings
        CreateMap<Meal, MealDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        // Exercise mappings
        CreateMap<Exercise, ExerciseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        // Daily Achievement mappings
        CreateMap<DailyAchievement, DailyAchievementDto>()
            .ForMember(dest => dest.NetCalories, opt => opt.MapFrom(src => src.GetNetCalories()))
            .ForMember(dest => dest.AchievementLevel, opt => opt.MapFrom(src => src.GetAchievementLevel()));

        // Diary Entry mappings
        CreateMap<DiaryEntry, DiaryEntryDto>()
            .ForMember(dest => dest.MoodRating, opt => opt.MapFrom(src => src.MoodRating.ToString()))
            .ForMember(dest => dest.MoodDescription, opt => opt.MapFrom(src => src.GetMoodDescription()));

        // Health Article mappings
        CreateMap<HealthArticle, HealthArticleDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.IsFavorited, opt => opt.Ignore());

        CreateMap<HealthArticle, ArticleSummaryDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.IsFavorited, opt => opt.Ignore());

        CreateMap<HealthCategory, HealthCategoryDto>()
            .ForMember(dest => dest.ArticleCount, opt => opt.MapFrom(src => src.Articles.Count));
    }
}