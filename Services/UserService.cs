using System;
using Glory77.Data;
using Glory77.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace Glory77.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(User user, string password);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> HasLockScreenPinAsync(int userId);
        Task<bool> SetLockScreenPinAsync(int userId, string pin);
        Task<bool> VerifyLockScreenPinAsync(int userId, string pin);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var input = email?.Trim() ?? string.Empty;
            var isEmail = input.Contains('@');
            var canConnect = await _context.Database.CanConnectAsync();
            if (!canConnect)
            {
                throw new InvalidOperationException("Database connection failed.");
            }
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.IsActive && (u.Email == input || (!isEmail && u.Email.StartsWith(input + "@"))));

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            // Update last login time
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> CreateUserAsync(User user, string password)
        {
            // Hash the password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null) return false;

                // Soft delete - just deactivate the user
                user.IsActive = false;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Where(u => u.IsActive)
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                    return false;

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> HasLockScreenPinAsync(int userId)
        {
            var user = await _context.Users.AsNoTracking()
                .Select(u => new { u.Id, u.LockScreenPinHash })
                .FirstOrDefaultAsync(u => u.Id == userId);
            return user != null && !string.IsNullOrEmpty(user.LockScreenPinHash);
        }

        public async Task<bool> SetLockScreenPinAsync(int userId, string pin)
        {
            if (string.IsNullOrWhiteSpace(pin) || pin.Length < 4)
                return false;
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;
            user.LockScreenPinHash = BCrypt.Net.BCrypt.HashPassword(pin.Trim());
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyLockScreenPinAsync(int userId, string pin)
        {
            if (string.IsNullOrWhiteSpace(pin)) return false;
            var user = await _context.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.LockScreenPinHash))
                return false;
            return BCrypt.Net.BCrypt.Verify(pin.Trim(), user.LockScreenPinHash);
        }
    }
}