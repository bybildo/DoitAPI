using Application.DTOs.Cards.Request;
using Application.DTOs.Internal;
using Application.DTOs.Lessons.Requests;
using Application.DTOs.Search.Requests;
using Application.DTOs.Topics.Reqests;
using Application.Interfaces.Services;
using Domain.Constants;
using Domain.Enums;

namespace WebApi.BackgroundJobs
{
    public class PopulatingDatabaseWithTestDataJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public PopulatingDatabaseWithTestDataJob(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            return;

            using var scope = _scopeFactory.CreateScope();

            var _searchService = scope.ServiceProvider.GetRequiredService<ISearchService>();
            var _userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var _topicService = scope.ServiceProvider.GetRequiredService<ITopicService>();
            var _lessonService = scope.ServiceProvider.GetRequiredService<ILessonService>();

            var userExist = await _searchService.SearchUserShortListAsync(0, new SearchRequest() { Text = "autouser", Take = 1 }, ct);
            if (userExist.Count > 0) return;

            await _topicService.CreateTopicAsync(new AddTopicRequest() { Name = "Language" }, ct);
            await _topicService.CreateTopicAsync(new AddTopicRequest() { Name = "Geography" }, ct);
            await _topicService.CreateTopicAsync(new AddTopicRequest() { Name = "History" }, ct);
            await _topicService.CreateTopicAsync(new AddTopicRequest() { Name = "Mathematics" }, ct);

            var userId1 = await _userService.CreateUser(new CreateUserRequest()
            {
                Email = "autouser@gmail.com",
                Name = "autouser",
                Username = "autouser",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQydEKt99Yb_in84WgBviUwV786rmeu6cAu_vS_bYqApw&s=10"
            }, ct);

            var userId2 = await _userService.CreateUser(new CreateUserRequest()
            {
                Email = "maria.kovalenko@gmail.com",
                Name = "Maria Kovalenko",
                Username = "maria_k",
                ImageUrl = "https://www.magnific.com/ru/free-photos-vectors/bot"
            }, ct);

            var userId3 = await _userService.CreateUser(new CreateUserRequest()
            {
                Email = "alex.polyglot@gmail.com",
                Name = "Alexey Bondar",
                Username = "alex_b",
                ImageUrl = "https://www.istockphoto.com/ru/%D1%84%D0%BE%D1%82%D0%BE%D0%B3%D1%80%D0%B0%D1%84%D0%B8%D0%B8/%D0%B1%D0%BE%D1%82"
            }, ct);

            await _lessonService.AddAsync(userId1, new AddLessonRequest()
            {
                Title = "IT English: Backend & Architecture",
                Description = "Базові терміни для розробників програмного забезпечення.",
                Privacy = PrivacyType.Public,
                Topic = "Language",
                Tags = new List<string>() { "english", "it", "backend" },
                FromLanguage = "en",
                ToLanguage = "uk",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQk_-pbTjSRw5tBJG2u38wl5luAT9JKDIifWUBaOKdqeQ&s=10",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "Scalability", Definition = "Масштабованість" },
                    new() { Term = "Concurrency", Definition = "Паралелізм / конкурентність" },
                    new() { Term = "Latency", Definition = "Затримка" },
                    new() { Term = "Dependency Injection", Definition = "Впровадження залежностей" }
                }
            }, ct);

            await _lessonService.AddAsync(userId3, new AddLessonRequest()
            {
                Title = "Spanish for Travel",
                Description = "Найнеобхідніші фрази для подорожі Іспанією.",
                Privacy = PrivacyType.Public,
                Topic = "Language",
                Tags = new List<string>() { "spanish", "travel", "phrases" },
                FromLanguage = "es",
                ToLanguage = "uk",
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQUx7yqavwCKI3zSfcRAw1CUb93m_GqKCGeTEEppHdTOQ&s",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "¿Cuánto cuesta?", Definition = "Скільки це коштує?" },
                    new() { Term = "La cuenta, por favor", Definition = "Рахунок, будь ласка" },
                    new() { Term = "¿Dónde está el baño?", Definition = "Де знаходиться вбиральня?" },
                    new() { Term = "Muchas gracias", Definition = "Дуже дякую" }
                }
            }, ct);

            await _lessonService.AddAsync(userId2, new AddLessonRequest()
            {
                Title = "Capitals of Europe",
                Description = "Столиці європейських держав для швидкого повторення.",
                Privacy = PrivacyType.Public,
                Topic = "Geography",
                Tags = new List<string>() { "europe", "capitals", "geography" },
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQM4-MrzVG06oHgWR1Yn5nz3Vzq_t3_S0D8kOZnOucYKuXGmZgWF4F1WT8&s=10",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "Україна", Definition = "Київ" },
                    new() { Term = "Польща", Definition = "Варшава" },
                    new() { Term = "Німеччина", Definition = "Берлін" },
                    new() { Term = "Франція", Definition = "Париж" },
                    new() { Term = "Італія", Definition = "Рим" }
                }
            }, ct);

            await _lessonService.AddAsync(userId2, new AddLessonRequest()
            {
                Title = "Key Dates in Ukrainian History",
                Description = "Важливі історичні події та дати становлення державності.",
                Privacy = PrivacyType.Public,
                Topic = "History",
                Tags = new List<string>() { "ukraine", "history", "dates" },
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTtgo6AupCmPiDVqz62XYAQzkGfdaK4uE1o9_sqX-VJxKjEpZeKVfsdthfu&s=10",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "988 рік", Definition = "Хрещення Київської Русі" },
                    new() { Term = "1648 рік", Definition = "Початок Національно-визвольної війни під проводом Б. Хмельницького" },
                    new() { Term = "24 серпня 1991 року", Definition = "Проголошення незалежності України" },
                    new() { Term = "28 червня 1996 року", Definition = "Прийняття Конституції України" }
                }
            }, ct);

            await _lessonService.AddAsync(userId1, new AddLessonRequest()
            {
                Title = "Derivatives & Integrals",
                Description = "Таблиця основних похідних для підготовки до іспиту.",
                Privacy = PrivacyType.Public,
                Topic = "Mathematics",
                Tags = new List<string>() { "math", "calculus", "formulas" },
                ImageUrl = "https://image.mel.fm/i/c/c5G71EhRvm/590.png",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "(x^n)'", Definition = "n * x^(n-1)" },
                    new() { Term = "(sin x)'", Definition = "cos x" },
                    new() { Term = "(cos x)'", Definition = "-sin x" },
                    new() { Term = "(e^x)'", Definition = "e^x" },
                    new() { Term = "(ln x)'", Definition = "1 / x" }
                }
            }, ct);

            await _lessonService.AddAsync(userId3, new AddLessonRequest()
            {
                Title = "Private Math Notes",
                Description = "Особистий набір формул з геометрії.",
                Privacy = PrivacyType.Private,
                Topic = "Mathematics",
                Tags = new List<string>() { "geometry", "math" },
                ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQQf9Pk6YlIuOMVmDIthSkr58KU78Q2tqUjsxkfCMSbvzUWciV-mxMtIAU&s=10",
                Cards = new List<CardRequest>()
                {
                    new() { Term = "Площа кола", Definition = "S = π * r^2" },
                    new() { Term = "Теорема Піфагора", Definition = "a^2 + b^2 = c^2" }
                }
            }, ct);
        }
    }
}
