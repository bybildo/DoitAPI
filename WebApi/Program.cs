using Application.Achievement;
using Application.Achievement.Handlers;
using Application.Achievement.Rules;
using Application.Interfaces.Events;
using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Application.Services.DocumentTextExtractors;
using Application.Utils;
using DoitAPI.Infrastructure.External.Google;
using Domain.Events;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Security;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WebApi.BackgroundJobs;
using WebApi.Extensions;
using WebApi.Filters;
using WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.OperationFilter<FromQueryComplexObjectOperationFilter>();
});
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<AchievementHeaderFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000", "https://26.149.9.142:5000")
              .AllowCredentials()
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("X-Unlocked-Achievements");
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHttpClient();

#region BackgroundJobs
builder.Services.AddHostedService<PopulatingDatabaseWithTestDataJob>();
builder.Services.AddHostedService<RecommendationRecalculationJob>();
builder.Services.AddHostedService<AudioGenerationBackgroundService>();
#endregion

#region Singletons
builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddSingleton<IFsrsService, FsrsService>();
builder.Services.AddSingleton<ICollocationAudioQueue, CollocationAudioQueue>();
#endregion

#region Services
builder.Services.AddScoped<IUserTimezoneContext, UserTimezoneContext>();
builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();
builder.Services.AddScoped<IUserAuthService, UserAuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IStatisticService, StatisticService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IUserIdMapperService, UserIdMapperService>();
builder.Services.AddScoped<IQuizletService, QuizletService>();
builder.Services.AddScoped<IAiLessonGeneratorService, OpenAiLessonGeneratorService>();
builder.Services.AddScoped<IFileStorageService, CloudinaryStorageService>();
builder.Services.AddScoped<ITranslatorService, AzureTranslatorService>();
builder.Services.AddScoped<ISpeechService, AzureSpeechService>();
builder.Services.AddScoped<IAudioService, AzureCloudinaryAudioService>();
builder.Services.AddScoped<ICollocationService, CollocationService>();
builder.Services.AddScoped<IUsernameGenerator, WordUsernameGenerator>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<ILessonPrivacyService, LessonPrivacyService>();
builder.Services.AddScoped<ICollectionPrivacyService, CollectionPrivacyService>();
builder.Services.AddScoped<IAchievementService, AchievementService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IWidgetService, WidgetService>();
builder.Services.AddScoped<IAiDailyWordGenerator, OpenAiLessonGeneratorService>();
#endregion

#region Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILessonRepository, LessonRepository>();
builder.Services.AddScoped<ICollocationRepository, CollocationRepository>();
builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<ITopicRepository, TopicRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserAuthRepository, UserAuthRepository>();
builder.Services.AddScoped<ICardStatisticsRepository, CardStatisticsRepository>();
builder.Services.AddScoped<IReviewLogRepository, ReviewLogRepository>();
builder.Services.AddScoped<ITopicFsrsWeightsRepository, TopicFsrsWeightsRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<IDocumentExtractorService, DocumentExtractorService>();
builder.Services.AddScoped<ILessonDraftRepository, LessonDraftRepository>();
builder.Services.AddScoped<ICollectionRepository, CollectionRepository>();
builder.Services.AddScoped<IUserLessonAccessRepository, UserLessonAccessRepository>();
builder.Services.AddScoped<IUserCollectionAccessRepository, UserCollectionAccessRepository>();
builder.Services.AddScoped<IStatisticRepository, StatisticRepository>();
builder.Services.AddScoped<IUserAchievementRepository, UserAchievementRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IWidgetRepository, WidgetRepository>();
#endregion

#region Text extractors
builder.Services.AddScoped<IDocumentExtractorFactory, DocumentExtractorFactory>();
builder.Services.AddScoped<IDocumentTextExtractor, WordTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, ImageBase64Extractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PowerPointTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PdfTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PlainTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, ExcelTextExtractor>();
#endregion

#region Achievements
builder.Services.AddScoped<AchievementNotificationContext>();
builder.Services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();
builder.Services.AddScoped(typeof(IDomainEventHandler<>), typeof(AchievementEventHandler<>));
builder.Services.AddScoped<IAchievementRule<LessonCreatedEvent>, FirstLessonCreatedRule>();
builder.Services.AddScoped<IAchievementRule<LessonCreatedEvent>, NumberOfLessonRule>();
builder.Services.AddScoped<IAchievementRule<LessonCreatedEvent>, DuplicateLessonTitleRule>();
builder.Services.AddScoped<IAchievementRule<LessonCreatedEvent>, PolyglotRule>();
builder.Services.AddScoped<IAchievementRule<LessonCreatedEvent>, LessonGeneratedRule>();
builder.Services.AddScoped<IAchievementRule<LessonErrorEvent>, LessonCreationErrorRule>();
builder.Services.AddScoped<IAchievementRule<LessonEditedEvent>, OnlyTitleEditRule>();
builder.Services.AddScoped<IAchievementRule<LessonCompletedEvent>, EarlyBirdDeadlineRule>();
builder.Services.AddScoped<IAchievementRule<CardProcessedEvent>, ReviewCardsCountRule>();
builder.Services.AddScoped<IAchievementRule<CardProcessedEvent>, NightOwlRule>();
builder.Services.AddScoped<IAchievementRule<CardProcessedEvent>, WelcomeBackRule>();
builder.Services.AddScoped<IAchievementRule<CardProcessedEvent>, OverdueReviewtRule>();
builder.Services.AddScoped<IAchievementRule<CardProcessedEvent>, AccuracyStreakRule>();
builder.Services.AddScoped<IAchievementRule<EnergyUpdateEvent>, OverchargedEnergyRule>();
builder.Services.AddScoped<IAchievementRule<StreakUpdatedEvent>, MaxFlameStreakRule>();
builder.Services.AddScoped<IAchievementRule<NetworkManipulationEvent>, NetworkExplorerRule>();
#endregion

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{   
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost3000");

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<UserTimezoneMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
