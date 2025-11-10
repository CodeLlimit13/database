using Matric2You.Data;
using Matric2You.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Matric2You.Services
{
    public class VideoService
    {
        private readonly M2YDbContext _context;

        public VideoService(M2YDbContext context)
        {
            _context = context;
        }

        // Get all videos
        public async Task<List<Videos>> GetAllVideos()
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .ToListAsync();
        }

        // Get video by ID
        public async Task<Videos?> GetVideoById(int videoId)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .FirstOrDefaultAsync(v => v.VideoId == videoId);
        }

        // Get videos by lesson
        public async Task<List<Videos>> GetVideosByLesson(int lessonId)
        {
            return await _context.Videos
                .Where(v => v.LessonId == lessonId)
                .Include(v => v.Lesson)
                .ToListAsync();
        }

        // Get videos by topic
        public async Task<List<Videos>> GetVideosByTopic(int topicId)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                .Where(v => v.Lesson!.TopicId == topicId)
                .ToListAsync();
        }

        // Get videos by subject
        public async Task<List<Videos>> GetVideosBySubject(int subjectId)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .Where(v => v.Lesson!.Topic!.SubjectId == subjectId)
                .ToListAsync();
        }

        // Add new video by file path
        public async Task<Videos> AddVideo(int lessonId, string title, string filePath, string? description = null)
        {
            var video = new Videos
            {
                LessonId = lessonId,
                Title = title,
                FilePath = filePath,
                Description = description
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return video;
        }

        // Add new video as binary (BLOB)
        public async Task<Videos> AddVideoAsBlob(int lessonId, string title, string filePath, string? description = null)
        {
            byte[] videoBytes = await File.ReadAllBytesAsync(filePath);

            var video = new Videos
            {
                LessonId = lessonId,
                Title = title,
                VideoData = videoBytes,
                Description = description
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return video;
        }

        // Add video from file path (embeds video in database)
        public async Task<Videos> AddVideoFromFile(int lessonId, string title, string sourceFilePath, string? description = null)
        {
            if (!File.Exists(sourceFilePath))
                throw new FileNotFoundException("Video file not found", sourceFilePath);

            // Read video file as bytes
            byte[] videoBytes = await File.ReadAllBytesAsync(sourceFilePath);

            // Get file info
            FileInfo fileInfo = new FileInfo(sourceFilePath);
            string contentType = GetContentType(fileInfo.Extension);

            var video = new Videos
            {
                LessonId = lessonId,
                Title = title,
                Description = description,
                VideoData = videoBytes,
                ContentType = contentType,
                FileSize = fileInfo.Length,
                FilePath = fileInfo.Name // Store original filename
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return video;
        }

        // Helper method to determine content type
        private string GetContentType(string extension)
        {
            return extension.ToLower() switch
            {
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                ".mkv" => "video/x-matroska",
                _ => "application/octet-stream"
            };
        }

        // Get video with data
        public async Task<Videos?> GetVideoWithData(int videoId)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .FirstOrDefaultAsync(v => v.VideoId == videoId);
        }

        // Update video
        public async Task<bool> UpdateVideo(int videoId, string title, string filePath, string? description)
        {
            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
                return false;

            video.Title = title;
            video.FilePath = filePath;
            video.Description = description;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete video
        public async Task<bool> DeleteVideo(int videoId)
        {
            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
                return false;

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();
            return true;
        }

        // Search videos by title
        public async Task<List<Videos>> SearchVideos(string searchTerm)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .Where(v => v.Title.Contains(searchTerm) ||
                           (v.Description != null && v.Description.Contains(searchTerm)))
                .ToListAsync();
        }

        // Get recent videos (last 10)
        public async Task<List<Videos>> GetRecentVideos(int count = 10)
        {
            return await _context.Videos
                .Include(v => v.Lesson)
                    .ThenInclude(l => l.Topic)
                .OrderByDescending(v => v.VideoId)
                .Take(count)
                .ToListAsync();
        }
    }
}
