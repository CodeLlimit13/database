using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matric2You.Models;

namespace Matric2You.Data
{
    public class M2YDbContext : DbContext
    {
        public M2YDbContext(DbContextOptions<M2YDbContext> options) : base(options)
        {
        }

        public DbSet<Videos> Video { get; set; }

        // For design-time migration generation
        public M2YDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback for migrations - adjust path as needed
                string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "matric2you.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        // DbSets for all models
        public DbSet<User> Users { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Videos> Videos { get; set; }
        public DbSet<AudioFile> AudioFiles { get; set; }
        public DbSet<Models.Location> Locations { get; set; }
        public DbSet<ProgressTracking> ProgressTrackings { get; set; }
        public DbSet<AIInteractionHistory> AIInteractionHistories { get; set; }
        public DbSet<Leaderboard> Leaderboards { get; set; }
        public DbSet<Rewards> Rewards { get; set; }
        public DbSet<TeacherAssignment> TeacherAssignments { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<TestQuestion> TestQuestions { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<GoalsNotification> GoalsNotifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table names are configured implicitly by EF Core conventions
            // If you need custom table names, use: modelBuilder.Entity<User>(entity => { entity.ToTable("Users"); });

            // ============================================
            // Configure Primary Keys
            // ============================================
            modelBuilder.Entity<User>().HasKey(u => u.UserId);
            modelBuilder.Entity<Subject>().HasKey(s => s.SubjectId);
            modelBuilder.Entity<Topic>().HasKey(t => t.TopicId);
            modelBuilder.Entity<Lesson>().HasKey(l => l.LessonId);
            modelBuilder.Entity<Videos>().HasKey(v => v.VideoId);
            modelBuilder.Entity<AudioFile>().HasKey(a => a.AudioId);
            modelBuilder.Entity<Models.Location>().HasKey(l => l.LocationId);
            modelBuilder.Entity<ProgressTracking>().HasKey(p => p.ProgressTrackingId);
            modelBuilder.Entity<AIInteractionHistory>().HasKey(ai => ai.InteractionId);
            modelBuilder.Entity<Leaderboard>().HasKey(l => l.LeaderboardId);
            modelBuilder.Entity<Rewards>().HasKey(r => r.RewardId);
            modelBuilder.Entity<TeacherAssignment>().HasKey(ta => ta.AssignmentId);
            modelBuilder.Entity<Test>().HasKey(t => t.TestId);
            modelBuilder.Entity<TestQuestion>().HasKey(tq => tq.QuestionId);
            modelBuilder.Entity<TestResult>().HasKey(tr => tr.TestResultId);
            modelBuilder.Entity<GoalsNotification>().HasKey(gn => gn.NotificationId);

            // ============================================
            // Configure User Entity
            // ============================================
            modelBuilder.Entity<User>()
                .Property(u => u.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Surname)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Password)
                .HasMaxLength(255)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Preferences)
                .HasMaxLength(4000);

            // Soft delete for User (optional - add IsDeleted property to User model if needed)
            // modelBuilder.Entity<User>().Property<bool>("IsDeleted").HasDefaultValue(false);
            // modelBuilder.Entity<User>().HasQueryFilter(u => !EF.Property<bool>(u, "IsDeleted"));

            // ============================================
            // Configure Subject Entity
            // ============================================
            modelBuilder.Entity<Subject>()
                .Property(s => s.Name)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<Subject>()
                .Property(s => s.Description)
                .HasMaxLength(1000)
                .IsRequired();

            // ============================================
            // Configure Topic Entity
            // ============================================
            modelBuilder.Entity<Topic>()
                .Property(t => t.Title)
                .HasMaxLength(300)
                .IsRequired();

            modelBuilder.Entity<Topic>()
                .Property(t => t.Description)
                .HasMaxLength(1000);

            // ============================================
            // Configure Lesson Entity
            // ============================================
            modelBuilder.Entity<Lesson>()
                .Property(l => l.Title)
                .HasMaxLength(300)
                .IsRequired();

            modelBuilder.Entity<Lesson>()
                .Property(l => l.Content)
                .HasMaxLength(8000)
                .IsRequired();

            // ============================================
            // Configure Videos Entity
            // ============================================
            modelBuilder.Entity<Videos>()
                .Property(v => v.Title)
                .HasMaxLength(300)
                .IsRequired();

            modelBuilder.Entity<Videos>()
                .Property(v => v.FilePath)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<Videos>()
                .Property(v => v.Description)
                .HasMaxLength(1000);

            // ============================================
            // Configure AudioFile Entity
            // ============================================
            modelBuilder.Entity<AudioFile>()
                .Property(a => a.Title)
                .HasMaxLength(300)
                .IsRequired();

            modelBuilder.Entity<AudioFile>()
                .Property(a => a.FilePath)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<AudioFile>()
                .Property(a => a.Description)
                .HasMaxLength(1000);

            // ============================================
            // Configure Location Entity
            // ============================================
            // Note: SQLite doesn't support HasPrecision for double/real types
            // It stores all floating point as REAL (8-byte IEEE floating point)
            modelBuilder.Entity<Models.Location>()
                .Property(l => l.Latitude)
                .IsRequired();

            modelBuilder.Entity<Models.Location>()
                .Property(l => l.Longitude)
                .IsRequired();

            modelBuilder.Entity<Models.Location>()
                .Property(l => l.Address)
                .HasMaxLength(500);

            // ============================================
            // Configure ProgressTracking Entity
            // ============================================
            // SQLite doesn't support decimal precision, stores as REAL
            modelBuilder.Entity<ProgressTracking>()
                .Property(p => p.CompletionPercent)
                .IsRequired();

            // ============================================
            // Configure AIInteractionHistory Entity
            // ============================================
            modelBuilder.Entity<AIInteractionHistory>()
                .Property(ai => ai.Prompt)
                .HasMaxLength(4000)
                .IsRequired();

            modelBuilder.Entity<AIInteractionHistory>()
                .Property(ai => ai.Response)
                .HasMaxLength(8000)
                .IsRequired();

            // ============================================
            // Configure Rewards Entity
            // ============================================
            modelBuilder.Entity<Rewards>()
                .Property(r => r.RewardName)
                .HasMaxLength(200)
                .IsRequired();

            // ============================================
            // Configure Test Entity
            // ============================================
            modelBuilder.Entity<Test>()
                .Property(t => t.Title)
                .HasMaxLength(300)
                .IsRequired();

            // ============================================
            // Configure TestQuestion Entity
            // ============================================
            modelBuilder.Entity<TestQuestion>()
                .Property(tq => tq.QuestionText)
                .HasMaxLength(2000)
                .IsRequired();

            modelBuilder.Entity<TestQuestion>()
                .Property(tq => tq.CorrectAnswer)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<TestQuestion>()
                .Property(tq => tq.OptionsJson)
                .HasMaxLength(2000);

            // ============================================
            // Configure TestResult Entity
            // ============================================
            // SQLite doesn't support decimal precision, stores as REAL
            modelBuilder.Entity<TestResult>()
                .Property(tr => tr.Score)
                .IsRequired();

            // ============================================
            // Configure GoalsNotification Entity
            // ============================================
            modelBuilder.Entity<GoalsNotification>()
                .Property(gn => gn.Goal)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<GoalsNotification>()
                .Property(gn => gn.Message)
                .HasMaxLength(1000)
                .IsRequired();

            // ============================================
            // Configure Relationships
            // ============================================

            // Subject -> Topics (One-to-Many)
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.Subject)
                .WithMany(s => s.Topics)
                .HasForeignKey(t => t.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // Topic -> Lessons (One-to-Many)
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Topic)
                .WithMany(t => t.Lessons)
                .HasForeignKey(l => l.TopicId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson -> Videos (One-to-Many)
            modelBuilder.Entity<Videos>()
                .HasOne(v => v.Lesson)
                .WithMany()
                .HasForeignKey(v => v.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson -> AudioFiles (One-to-Many)
            modelBuilder.Entity<AudioFile>()
                .HasOne(a => a.Lesson)
                .WithMany()
                .HasForeignKey(a => a.LessonId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Location (One-to-Many)
            modelBuilder.Entity<Models.Location>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> ProgressTracking (One-to-Many)
            modelBuilder.Entity<ProgressTracking>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Lesson -> ProgressTracking (One-to-Many)
            modelBuilder.Entity<ProgressTracking>()
                .HasOne(p => p.Lesson)
                .WithMany()
                .HasForeignKey(p => p.LessonId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> AIInteractionHistory (One-to-Many)
            modelBuilder.Entity<AIInteractionHistory>()
                .HasOne(ai => ai.User)
                .WithMany()
                .HasForeignKey(ai => ai.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Leaderboard (One-to-Many)
            modelBuilder.Entity<Leaderboard>()
                .HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> Rewards (One-to-Many)
            modelBuilder.Entity<Rewards>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TeacherAssignment relationships
            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Teacher)
                .WithMany()
                .HasForeignKey(ta => ta.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Subject)
                .WithMany()
                .HasForeignKey(ta => ta.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Topic -> Test (One-to-Many)
            modelBuilder.Entity<Test>()
                .HasOne(t => t.Topic)
                .WithMany()
                .HasForeignKey(t => t.TopicId)
                .OnDelete(DeleteBehavior.Cascade);

            // Test -> TestQuestions (One-to-Many)
            modelBuilder.Entity<TestQuestion>()
                .HasOne(tq => tq.Test)
                .WithMany(t => t.Questions)
                .HasForeignKey(tq => tq.TestId)
                .OnDelete(DeleteBehavior.Cascade);

            // User -> TestResults (One-to-Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.User)
                .WithMany()
                .HasForeignKey(tr => tr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Test -> TestResults (One-to-Many)
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Test)
                .WithMany()
                .HasForeignKey(tr => tr.TestId)
                .OnDelete(DeleteBehavior.Restrict);

            // User -> GoalsNotifications (One-to-Many)
            modelBuilder.Entity<GoalsNotification>()
                .HasOne(gn => gn.User)
                .WithMany()
                .HasForeignKey(gn => gn.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================
            // Configure Indexes
            // ============================================

            // User indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber);

            // Topic indexes
            modelBuilder.Entity<Topic>()
                .HasIndex(t => t.SubjectId);

            // Lesson indexes
            modelBuilder.Entity<Lesson>()
                .HasIndex(l => l.TopicId);

            // Videos indexes
            modelBuilder.Entity<Videos>()
                .HasIndex(v => v.LessonId);

            // AudioFile indexes
            modelBuilder.Entity<AudioFile>()
                .HasIndex(a => a.LessonId);

            // ProgressTracking indexes
            modelBuilder.Entity<ProgressTracking>()
                .HasIndex(p => new { p.UserId, p.LessonId })
                .IsUnique();

            modelBuilder.Entity<ProgressTracking>()
                .HasIndex(p => p.UserId);

            modelBuilder.Entity<ProgressTracking>()
                .HasIndex(p => p.LessonId);

            // AIInteractionHistory indexes
            modelBuilder.Entity<AIInteractionHistory>()
                .HasIndex(ai => ai.UserId);

            modelBuilder.Entity<AIInteractionHistory>()
                .HasIndex(ai => ai.Timestamp);

            // Leaderboard indexes
            // Note: SQLite supports indexes but IsDescending() may not work in older versions
            modelBuilder.Entity<Leaderboard>()
                .HasIndex(l => l.Score);

            modelBuilder.Entity<Leaderboard>()
                .HasIndex(l => l.UserId);

            // Rewards indexes
            modelBuilder.Entity<Rewards>()
                .HasIndex(r => r.UserId);

            modelBuilder.Entity<Rewards>()
                .HasIndex(r => r.EarnedDate);

            // TeacherAssignment indexes
            modelBuilder.Entity<TeacherAssignment>()
                .HasIndex(ta => ta.TeacherId);

            modelBuilder.Entity<TeacherAssignment>()
                .HasIndex(ta => ta.SubjectId);

            modelBuilder.Entity<TeacherAssignment>()
                .HasIndex(ta => new { ta.TeacherId, ta.SubjectId })
                .IsUnique();

            // Test indexes
            modelBuilder.Entity<Test>()
                .HasIndex(t => t.TopicId);

            // TestQuestion indexes
            modelBuilder.Entity<TestQuestion>()
                .HasIndex(tq => tq.TestId);

            // TestResult indexes
            modelBuilder.Entity<TestResult>()
                .HasIndex(tr => new { tr.UserId, tr.TestId });

            modelBuilder.Entity<TestResult>()
                .HasIndex(tr => tr.UserId);

            modelBuilder.Entity<TestResult>()
                .HasIndex(tr => tr.TestId);

            modelBuilder.Entity<TestResult>()
                .HasIndex(tr => tr.TakenAt);

            // GoalsNotification indexes
            modelBuilder.Entity<GoalsNotification>()
                .HasIndex(gn => gn.UserId);

            modelBuilder.Entity<GoalsNotification>()
                .HasIndex(gn => gn.IsRead);

            modelBuilder.Entity<GoalsNotification>()
                .HasIndex(gn => gn.CreatedAt);

            modelBuilder.Entity<Videos>()
                .Property(v => v.ContentType)
                .HasMaxLength(50);

        }
    }
}