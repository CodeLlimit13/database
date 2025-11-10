using Matric2You.Data;
using Matric2You.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Matric2You.Helpers
{
    public class SimpleVideoSeeder
    {
        private readonly M2YDbContext _context;

        public SimpleVideoSeeder(M2YDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Seeds database with videos from Resources/Raw/Videos folder
        /// Automatically copies videos to app storage
        /// </summary>
        public async Task SeedVideosFromResources()
        {
            try
            {
                // Check if already seeded
                if (_context.Videos.Any())
                {
                    Console.WriteLine("⚠️ Videos already exist in database. Skipping seed.");
                    return;
                }

                Console.WriteLine("🌱 Starting video seeding from Resources...");

                // Step 1: Create base structure (Subject, Topic, Lesson)
                await CreateBaseStructure();

                // Step 2: Copy videos from Resources to App storage
                await CopyVideosFromResources();

                // Step 3: Add videos to database
                await AddVideosToDatabase();

                Console.WriteLine("✅ Video seeding completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error seeding videos: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine($"Error details: {ex}");
                // Don't throw - let the app continue even if seeding fails
            }
        }

        private async Task CreateBaseStructure()
        {
            // Create a default subject
            var subject = new Subject
            {
                Name = "General",
                Description = "General learning content"
            };
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            // Create a default topic
            var topic = new Topic
            {
                SubjectId = subject.SubjectId,
                Title = "Introduction",
                Description = "Introductory lessons"
            };
            _context.Topics.Add(topic);
            await _context.SaveChangesAsync();

            // Create a default lesson
            var lesson = new Lesson
            {
                TopicId = topic.TopicId,
                Title = "Getting Started",
                Content = "Welcome to your learning journey"
            };
            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            Console.WriteLine("✅ Created base structure (Subject → Topic → Lesson)");
        }

        private async Task CopyVideosFromResources()
        {
            // Create Videos folder in app storage
            string appVideoFolder = Path.Combine(FileSystem.AppDataDirectory, "Videos");
            Directory.CreateDirectory(appVideoFolder);

            // List of video files in Resources/Raw/Videos
            // IMPORTANT: Replace these with YOUR actual video filenames
            string[] videos = new[]
            {
                 "Part_1_Arithmetic_Sequences_2.mp4"  // ← CHANGE THIS to your actual video filename
                // Add more videos here as you add them:
                // "algebra_lesson1.mp4",
                // "physics_intro.mp4",
            };

            foreach (string videoFile in videos)
            {
                try
                {
                    // Path in Resources
                    string resourcePath = $"Videos/{videoFile}";

                    // Destination path in app storage
                    string destPath = Path.Combine(appVideoFolder, videoFile);

                    // Check if already copied
                    if (File.Exists(destPath))
                    {
                        Console.WriteLine($"⏭️ Skipping {videoFile} (already exists)");
                        continue;
                    }

                    // Copy from Resources to app storage
                    Console.WriteLine($"📹 Copying {videoFile}...");

                    using var stream = await FileSystem.OpenAppPackageFileAsync(resourcePath);
                    using var fileStream = File.Create(destPath);
                    await stream.CopyToAsync(fileStream);

                    Console.WriteLine($"✅ Copied {videoFile}");
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine($"⚠️ Video not found in Resources: {videoFile}");
                    Console.WriteLine($"   Make sure the file exists in Resources/Raw/Videos/");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error copying {videoFile}: {ex.Message}");
                }
            }
        }

        private async Task AddVideosToDatabase()
        {
            // Get the first lesson (created in CreateBaseStructure)
            var lesson = _context.Lessons.FirstOrDefault();
            if (lesson == null)
            {
                Console.WriteLine("❌ No lesson found to attach videos to");
                return;
            }

            string appVideoFolder = Path.Combine(FileSystem.AppDataDirectory, "Videos");

            // Define your videos with metadata
            // IMPORTANT: Update this list with YOUR video details
            var videoMetadata = new[]
            {
                new
                {
                    FileName = "Part_1_Arithmetic_Sequences_2.mp4",
                    Title = "Arithmetic Sequences - Part 1",
                    Description = "Introduction to arithmetic sequences and their properties"
                }
            };

            foreach (var videoInfo in videoMetadata)
            {
                string videoPath = Path.Combine(appVideoFolder, videoInfo.FileName);

                // Check if video file exists
                if (!File.Exists(videoPath))
                {
                    Console.WriteLine($"⚠️ Video file not found: {videoInfo.FileName}");
                    continue;
                }

                // Add to database
                var video = new Videos
                {
                    LessonId = lesson.LessonId,
                    Title = videoInfo.Title,
                    FilePath = videoPath,
                    Description = videoInfo.Description
                };

                _context.Videos.Add(video);
                Console.WriteLine($"✅ Added to database: {videoInfo.Title}");
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Helper method to add more videos later without re-seeding everything
        /// </summary>
        public async Task AddNewVideo(string fileName, string title, string description, int lessonId)
        {
            try
            {
                string appVideoFolder = Path.Combine(FileSystem.AppDataDirectory, "Videos");
                Directory.CreateDirectory(appVideoFolder);

                // Copy from Resources
                string resourcePath = $"Videos/{fileName}";
                string destPath = Path.Combine(appVideoFolder, fileName);

                if (!File.Exists(destPath))
                {
                    using var stream = await FileSystem.OpenAppPackageFileAsync(resourcePath);
                    using var fileStream = File.Create(destPath);
                    await stream.CopyToAsync(fileStream);
                }

                // Add to database
                var video = new Videos
                {
                    LessonId = lessonId,
                    Title = title,
                    FilePath = destPath,
                    Description = description
                };

                _context.Videos.Add(video);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ New video added: {title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error adding video: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Reset database (useful for testing)
        /// </summary>
        public async Task ResetDatabase()
        {
            _context.Videos.RemoveRange(_context.Videos);
            _context.Lessons.RemoveRange(_context.Lessons);
            _context.Topics.RemoveRange(_context.Topics);
            _context.Subjects.RemoveRange(_context.Subjects);
            await _context.SaveChangesAsync();
            Console.WriteLine("🗑️ Database reset complete");
        }
    }
}