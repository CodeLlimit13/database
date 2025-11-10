using Azure;
using Azure.AI.Inference;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Maui;
using Matric2You.Views;
using Matric2You.ViewModels;
using Matric2You.ModelView;
using Matric2You.Services;
using Matric2You.Data;

namespace Matric2You
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() // Add CommunityToolkit
                .UseMauiCommunityToolkitMediaElement() // Add MediaElement support
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // --- CONFIGURE SQLITE DATABASE ---
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "matric2you.db");

            builder.Services.AddDbContext<M2YDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // --- ADD EXISTING DEPENDENCY INJECTION ---
            builder.Services.AddSingleton(provider =>
            {
                // You could also read from SecureStorage here if needed
                var endpoint = "https://chatbotdemo1172553590.cognitiveservices.azure.com/openai/deployments/gpt-35-turbo-2/chat/completions?api-version=2025-01-01-preview";
                var apiKey = "5Wz7eysXp8zf6SVoKLWCgmG3aQArHKdM5VrJKs53w5hI9nFErnJhJQQJ99BHACHYHv6XJ3w3AAAAACOGl48z";
                return new YourApp.Services.AzureChatService(endpoint, apiKey);
            });

            builder.Services.AddSingleton<ChatBotViewModel>();
            builder.Services.AddSingleton<ChatBotPage>();

            // --- REGISTER YOUR SERVICES ---
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<SubjectService>();
            builder.Services.AddScoped<LessonService>();
            builder.Services.AddScoped<VideoService>();
            builder.Services.AddScoped<AudioService>(); // Add AudioService

            // --- REGISTER VIEWMODELS ---
            builder.Services.AddTransient<VideoListViewModel>();
            builder.Services.AddTransient<AudioListViewModel>(); // Add AudioListViewModel

            // --- REGISTER PAGES ---
            builder.Services.AddTransient<VideoListPage>();
            builder.Services.AddTransient<AudioListPage>(); // Add AudioListPage
            builder.Services.AddTransient<Content>();

            // Register App with dependency injection
            builder.Services.AddSingleton<App>();

            var app = builder.Build();

            // --- INITIALIZE DATABASE ---
            InitializeDatabase(app.Services);

            // --- INITIALIZE SECURE STORAGE ---
            InitializeSecureStorage();

            return app;
        }

        private static void InitializeDatabase(IServiceProvider services)
        {
            // Ensure database exists quickly (synchronous, short)
            using (var scope = services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<M2YDbContext>();
                db.Database.EnsureCreated();
            }

#if DEBUG
            // Run seeding in background with fresh scopes to avoid blocking UI thread
            Task.Run(async () =>
            {
                try
                {
                    using var scope1 = services.CreateScope();
                    var db1 = scope1.ServiceProvider.GetRequiredService<M2YDbContext>();
                    await SeedVideosFromResources(db1);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error seeding videos: {ex}");
                }

                try
                {
                    using var scope2 = services.CreateScope();
                    var db2 = scope2.ServiceProvider.GetRequiredService<M2YDbContext>();
                    await SeedAudioFromResources(db2);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error seeding audio: {ex}");
                }
            });
#endif
        }

        private static async Task SeedVideosFromResources(M2YDbContext db)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🌱 Attempting to seed videos...");
                var seeder = new Helpers.SimpleVideoSeeder(db);
                await seeder.SeedVideosFromResources();
                System.Diagnostics.Debug.WriteLine("✅ Seeding completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error seeding videos: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                // Don't crash the app - continue even if seeding fails
            }
        }

        private static void SeedSampleData(M2YDbContext db)
        {
            // Only seed if database is empty
            if (db.Subjects.Any())
                return; // Already has data

            try
            {
                // Add a sample subject
                var subject = new Models.Subject
                {
                    Name = "Mathematics",
                    Description = "Learn mathematics from basics to advanced"
                };
                db.Subjects.Add(subject);
                db.SaveChanges();

                // Add a sample topic
                var topic = new Models.Topic
                {
                    SubjectId = subject.SubjectId,
                    Title = "Algebra Basics",
                    Description = "Introduction to algebraic concepts"
                };
                db.Topics.Add(topic);
                db.SaveChanges();

                // Add a sample lesson
                var lesson = new Models.Lesson
                {
                    TopicId = topic.TopicId,
                    Title = "Introduction to Variables",
                    Content = "Learn about variables and their uses in algebra"
                };
                db.Lessons.Add(lesson);
                db.SaveChanges();

                // Add sample videos with PUBLIC URLs (for testing)
                var videos = new[]
                {
                    new Models.Videos
                    {
                        LessonId = lesson.LessonId,
                        Title = "Big Buck Bunny - Sample Video",
                        FilePath = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4",
                        Description = "A short animated film for testing video playback"
                    },
                    new Models.Videos
                    {
                        LessonId = lesson.LessonId,
                        Title = "Elephant's Dream - Sample Video",
                        FilePath = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4",
                        Description = "Another sample video for testing"
                    },
                    new Models.Videos
                    {
                        LessonId = lesson.LessonId,
                        Title = "For Bigger Blazes - Sample",
                        FilePath = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                        Description = "Sample 4K video"
                    }
                };

                db.Videos.AddRange(videos);
                db.SaveChanges();

                System.Diagnostics.Debug.WriteLine("✅ Sample data seeded successfully!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error seeding data: {ex.Message}");
            }
        }

        private static async Task SeedAudioFromResources(M2YDbContext db)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("🌱 Attempting to seed audio...");
                var seeder = new Helpers.SimpleAudioSeeder(db);
                await seeder.SeedAudioFromResources();
                System.Diagnostics.Debug.WriteLine("✅ Audio seeding completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error seeding audio: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private static async void InitializeSecureStorage()
        {
            await SecureStorage.SetAsync("AzureEndpoint", "https://chatbotdemo1172553590.cognitiveservices.azure.com/openai/deployments/gpt-35-turbo-2/chat/completions?api-version=2025-01-01-preview");
            await SecureStorage.SetAsync("AzureApiKey", "5Wz7eysXp8zf6SVoKLWCgmG3aQArHKdM5VrJKs53w5hI9nFErnJhJQQJ99BHACHYHv6XJ3w3AAAAACOGl48z");
        }
    }
}