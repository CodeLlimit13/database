using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Matric2You.Data;
using Matric2You.Models;

namespace Matric2You.Services
{
    public class UserService
    {
        private readonly M2YDbContext _context;

        public UserService(M2YDbContext context)
        {
            _context = context;
        }

        // Register a new user
        public async Task<User> RegisterUser(string name, string surname, string email, string phoneNumber, string password)
        {
            // Check if email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email already registered");
            }

            var user = new User
            {
                Name = name,
                Surname = surname,
                Email = email,
                PhoneNumber = phoneNumber,
                Password = password // TODO: Hash password in production!
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        // Get user by email (for login)
        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        // Validate login credentials
        public async Task<User?> ValidateLogin(string email, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
        }

        // Get user by ID
        public async Task<User?> GetUserById(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        // Update user preferences
        public async Task UpdateUserPreferences(int userId, string preferences)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Preferences = preferences;
                await _context.SaveChangesAsync();
            }
        }

        // Get all users
        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // Delete user
        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}