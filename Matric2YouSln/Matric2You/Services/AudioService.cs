using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matric2You.Data;
using Matric2You.Models;

namespace Matric2You.Services
{
    public class AudioService
    {
        private readonly M2YDbContext _context;

        public AudioService(M2YDbContext context)
        {
            _context = context;
        }

        // Get all audio files
        public async Task<List<AudioFile>> GetAllAudioFiles()
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Topic)
                .ToListAsync();
        }

        // Get audio by ID
        public async Task<AudioFile?> GetAudioById(int audioId)
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Topic)
                .FirstOrDefaultAsync(a => a.AudioId == audioId);
        }

        // Get audio files by lesson
        public async Task<List<AudioFile>> GetAudioFilesByLesson(int lessonId)
        {
            return await _context.AudioFiles
                .Where(a => a.LessonId == lessonId)
                .Include(a => a.Lesson)
                .ToListAsync();
        }

        // Get audio files by topic
        public async Task<List<AudioFile>> GetAudioFilesByTopic(int topicId)
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                .Where(a => a.Lesson!.TopicId == topicId)
                .ToListAsync();
        }

        // Get audio files by subject
        public async Task<List<AudioFile>> GetAudioFilesBySubject(int subjectId)
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Topic)
                .Where(a => a.Lesson!.Topic!.SubjectId == subjectId)
                .ToListAsync();
        }

        // Add new audio file
        public async Task<AudioFile> AddAudioFile(int lessonId, string title, string filePath, string? description = null)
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

        // Update audio file
        public async Task<bool> UpdateAudioFile(int audioId, string title, string filePath, string? description)
        {
            var audio = await _context.AudioFiles.FindAsync(audioId);
            if (audio == null)
                return false;

            audio.Title = title;
            audio.FilePath = filePath;
            audio.Description = description;

            await _context.SaveChangesAsync();
            return true;
        }

        // Delete audio file
        public async Task<bool> DeleteAudioFile(int audioId)
        {
            var audio = await _context.AudioFiles.FindAsync(audioId);
            if (audio == null)
                return false;

            _context.AudioFiles.Remove(audio);
            await _context.SaveChangesAsync();
            return true;
        }

        // Search audio files by title
        public async Task<List<AudioFile>> SearchAudioFiles(string searchTerm)
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Topic)
                .Where(a => a.Title.Contains(searchTerm) ||
                           (a.Description != null && a.Description.Contains(searchTerm)))
                .ToListAsync();
        }

        // Get recent audio files (last 10)
        public async Task<List<AudioFile>> GetRecentAudioFiles(int count = 10)
        {
            return await _context.AudioFiles
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Topic)
                .OrderByDescending(a => a.AudioId)
                .Take(count)
                .ToListAsync();
        }
    }
}