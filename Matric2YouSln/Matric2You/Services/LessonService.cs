using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matric2You.Data;
using Matric2You.Models;

namespace Matric2You.Services
{
    public class LessonService
    {
        private readonly M2YDbContext _context;

        public LessonService(M2YDbContext context)
        {
            _context = context;
        }

        // Get all lessons
        public async Task<List<Lesson>> GetAllLessons()
        {
            return await _context.Lessons.ToListAsync();
        }

        // Get lesson by ID
        public async Task<Lesson?> GetLessonById(int lessonId)
        {
            return await _context.Lessons
                .Include(l => l.Topic)
                .FirstOrDefaultAsync(l => l.LessonId == lessonId);
        }

        // Get lessons by topic
        public async Task<List<Lesson>> GetLessonsByTopic(int topicId)
        {
            return await _context.Lessons
                .Where(l => l.TopicId == topicId)
                .ToListAsync();
        }

        // Add new lesson
        public async Task<Lesson> AddLesson(int topicId, string title, string content)
        {
            var lesson = new Lesson
            {
                TopicId = topicId,
                Title = title,
                Content = content
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return lesson;
        }

        // Update lesson
        public async Task<bool> UpdateLesson(int lessonId, string title, string content)
        {
            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null)
                return false;

            lesson.Title = title;
            lesson.Content = content;
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete lesson
        public async Task<bool> DeleteLesson(int lessonId)
        {
            var lesson = await _context.Lessons.FindAsync(lessonId);
            if (lesson == null)
                return false;

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get videos for a lesson
        public async Task<List<Videos>> GetLessonVideos(int lessonId)
        {
            return await _context.Videos
                .Where(v => v.LessonId == lessonId)
                .ToListAsync();
        }

        // Get audio files for a lesson
        public async Task<List<AudioFile>> GetLessonAudioFiles(int lessonId)
        {
            return await _context.AudioFiles
                .Where(a => a.LessonId == lessonId)
                .ToListAsync();
        }

        // Add video to lesson
        public async Task<Videos> AddVideoToLesson(int lessonId, string title, string filePath, string? description)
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

        // Add audio to lesson
        public async Task<AudioFile> AddAudioToLesson(int lessonId, string title, string filePath, string? description)
        {
            var audio = new AudioFile
            {
                LessonId = lessonId,
                Title = title,
                FilePath = filePath,
                Description = description
            };

            _context.AudioFiles.Add(audio);
            await _context.SaveChangesAsync();

            return audio;
        }
    }
}