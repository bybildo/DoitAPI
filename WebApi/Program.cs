using Application.Interfaces.External;
using Application.Interfaces.Internal;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Application.Services.DocumentTextExtractors;
using Application.Utils;
using DoitAPI.Infrastructure.External.Google;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Security;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WebApi.BackgroundJobs;
using WebApi.Extensions;
using WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<FromQueryComplexObjectOperationFilter>();
});
builder.Services.AddControllers()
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
              .AllowAnyMethod();
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHttpClient();

builder.Services.AddHostedService<PopulatingDatabaseWithTestDataJob>();
builder.Services.AddHostedService<RecommendationRecalculationJob>();
builder.Services.AddHostedService<AudioGenerationBackgroundService>();
builder.Services.AddSingleton<IJwtService, JwtService>();
builder.Services.AddSingleton<IFsrsService, FsrsService>();
builder.Services.AddSingleton<ICollocationAudioQueue, CollocationAudioQueue>();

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

builder.Services.AddScoped<IDocumentExtractorFactory, DocumentExtractorFactory>();
builder.Services.AddScoped<IDocumentTextExtractor, WordTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, ImageBase64Extractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PowerPointTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PdfTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, PlainTextExtractor>();
builder.Services.AddScoped<IDocumentTextExtractor, ExcelTextExtractor>();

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

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
