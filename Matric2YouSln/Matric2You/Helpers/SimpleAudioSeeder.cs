using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Matric2You.Data;
using Matric2You.Models;

namespace Matric2You.Helpers
{
    public class SimpleAudioSeeder
    {
        private readonly M2YDbContext _context;

        public SimpleAudioSeeder(M2YDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Seeds database with audio files from Resources/Raw/Audios folder
        /// </summary>
        public async Task SeedAudioFromResources()
        {
            try
            {
                // Check if already seeded
                if (_context.AudioFiles.Any())
                {
                    Console.WriteLine("⚠️ Audio files already exist in database. Skipping seed.");
                    return;
                }

                Console.WriteLine("🌱 Starting audio seeding from Resources...");

                // Copy audio files from Resources to App storage
                await CopyAudioFromResources();

                // Add audio files to database
                await AddAudioToDatabase();

                Console.WriteLine("✅ Audio seeding completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error seeding audio: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine($"Error details: {ex}");
            }
        }

        private async Task CopyAudioFromResources()
        {
            // Create Audio folder in app storage
            string appAudioFolder = Path.Combine(FileSystem.AppDataDirectory, "Audio");
            Directory.CreateDirectory(appAudioFolder);

            // List of audio files in Resources/Raw/Audios
            // IMPORTANT: Replace these with YOUR actual audio filenames
            string[] audioFiles = new[]
            {
                "chris_brown_sensational_official_video_ft._davido_lojay_mp3_36807.mp3" // ← CHANGE THIS to your actual audio filename
                // Add more audio files here as you add them:
                // "lesson1.mp3",
                // "pronunciation.mp3",
            };

            foreach (string audioFile in audioFiles)
            {
                try
                {
                    // Path in Resources (logical asset path under Raw)
                    string resourcePath = $"Audios/{audioFile}";

                    // Destination path in app storage
                    string destPath = Path.Combine(appAudioFolder, audioFile);

                    // Check if already copied
                    if (File.Exists(destPath))
                    {
                        Console.WriteLine($"⏭️ Skipping {audioFile} (already exists)");
                        continue;
                    }

                    // Copy from Resources to app storage
                    Console.WriteLine($"🎵 Copying {audioFile}...");

                    using var stream = await FileSystem.OpenAppPackageFileAsync(resourcePath);
                    using var fileStream = File.Create(destPath);
                    await stream.CopyToAsync(fileStream);

                    Console.WriteLine($"✅ Copied {audioFile}");
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine($"⚠️ Audio not found in Resources: {audioFile}");
                    Console.WriteLine($"   Make sure the file exists in Resources/Raw/Audios/");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error copying {audioFile}: {ex.Message}");
                }
            }
        }

        private async Task AddAudioToDatabase()
        {
            // Get the first lesson (should exist from video seeding)
            var lesson = _context.Lessons.FirstOrDefault();
            if (lesson == null)
            {
                Console.WriteLine("❌ No lesson found to attach audio to");
                return;
            }

            string appAudioFolder = Path.Combine(FileSystem.AppDataDirectory, "Audio");

            // Define your audio files with metadata
            // IMPORTANT: Update this list with YOUR audio details
            var audioMetadata = new[]
            {
                new
                {
                    FileName = "chris_brown_sensational_official_video_ft._davido_lojay_mp3_36807.mp3",
                    Title = "Music Track",  // Generic title
                    Description = "Audio file"
                }
                // Add more audio files here later:
                // new
                // {
                //     FileName = "lesson1.mp3",
                //     Title = "Lesson1 Audio",
                //     Description = "Audio explanation of lesson1"
                // },
            };

            foreach (var audioInfo in audioMetadata)
            {
                string audioPath = Path.Combine(appAudioFolder, audioInfo.FileName);

                // Check if audio file exists
                if (!File.Exists(audioPath))
                {
                    Console.WriteLine($"⚠️ Audio file not found: {audioInfo.FileName}");
                    continue;
                }

                // Add to database
                var audio = new AudioFile
                {
                    LessonId = lesson.LessonId,
                    Title = audioInfo.Title,
                    FilePath = audioPath,
                    Description = audioInfo.Description
                };

                _context.AudioFiles.Add(audio);
                Console.WriteLine($"✅ Added to database: {audioInfo.Title}");
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Helper method to add more audio files later
        /// </summary>
        public async Task AddNewAudio(string fileName, string title, string description, int lessonId)
        {
            try
            {
                string appAudioFolder = Path.Combine(FileSystem.AppDataDirectory, "Audio");
                Directory.CreateDirectory(appAudioFolder);

                // Copy from Resources
                string resourcePath = $"Audios/{fileName}";
                string destPath = Path.Combine(appAudioFolder, fileName);

                if (!File.Exists(destPath))
                {
                    using var stream = await FileSystem.OpenAppPackageFileAsync(resourcePath);
                    using var fileStream = File.Create(destPath);
                    await stream.CopyToAsync(fileStream);
                }

                // Add to database
                var audio = new AudioFile
                {
                    LessonId = lessonId,
                    Title = title,
                    FilePath = destPath,
                    Description = description
                };

                _context.AudioFiles.Add(audio);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ New audio added: {title}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error adding audio: {ex.Message}");
                throw;
            }
        }
    }
}