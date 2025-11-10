using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matric2You.Data;
using Matric2You.Models;

namespace Matric2You.Services
{
    public class SubjectService
    {
        private readonly M2YDbContext _context;

        public SubjectService(M2YDbContext context)
        {
            _context = context;
        }

        // Get all subjects
        public async Task<List<Subject>> GetAllSubjects()
        {
            return await _context.Subjects.ToListAsync();
        }

        // Get subject by ID
        public async Task<Subject?> GetSubjectById(int subjectId)
        {
            return await _context.Subjects.FindAsync(subjectId);
        }

        // Get subject with its topics
        public async Task<Subject?> GetSubjectWithTopics(int subjectId)
        {
            return await _context.Subjects
                .Include(s => s.Topics)
                .FirstOrDefaultAsync(s => s.SubjectId == subjectId);
        }

        // Get subject with topics and lessons
        public async Task<Subject?> GetSubjectWithTopicsAndLessons(int subjectId)
        {
            return await _context.Subjects
                .Include(s => s.Topics)
                    .ThenInclude(t => t.Lessons)
                .FirstOrDefaultAsync(s => s.SubjectId == subjectId);
        }

        // Add a new subject
        public async Task<Subject> AddSubject(string name, string description)
        {
            var subject = new Subject
            {
                Name = name,
                Description = description
            };

            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();

            return subject;
        }

        // Update subject
        public async Task<bool> UpdateSubject(int subjectId, string name, string description)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject == null)
                return false;

            subject.Name = name;
            subject.Description = description;
            await _context.SaveChangesAsync();
            return true;
        }

        // Delete subject
        public async Task<bool> DeleteSubject(int subjectId)
        {
            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject == null)
                return false;

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get subjects assigned to a teacher
        public async Task<List<Subject>> GetSubjectsByTeacher(int teacherId)
        {
            return await _context.TeacherAssignments
                .Where(ta => ta.TeacherId == teacherId)
                .Include(ta => ta.Subject)
                .Select(ta => ta.Subject!)
                .ToListAsync();
        }
    }
}