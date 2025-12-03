using System;
using System.Collections.Generic;
using System.Linq;
using sovashop.Models;

namespace sovashop.Services
{
    public class UserService
    {
        // In a real application, this would use a database
        // For demo, we'll use in-memory storage
        private List<UserProfile> _users = new List<UserProfile>
        {
            new UserProfile
            {
                Id = 1,
                Email = "demo@user.com",
                FullName = "Demo User",
                Phone = "+639123456789",
                Address = "123 Main Street",
                City = "Manila",
                PostalCode = "1000",
                DateCreated = DateTime.Now,
                LastLogin = DateTime.Now
            }
        };

        public UserProfile GetUserByEmail(string email)
        {
            return _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public UserProfile GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public bool CreateUser(RegisterViewModel model)
        {
            if (_users.Any(u => u.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase)))
                return false;

            var newUser = new UserProfile
            {
                Id = _users.Count + 1,
                Email = model.Email,
                FullName = model.FullName,
                Phone = model.Phone,
                DateCreated = DateTime.Now,
                LastLogin = DateTime.Now
            };

            _users.Add(newUser);
            return true;
        }

        public bool UpdateUser(UserProfile user)
        {
            var existingUser = GetUserByEmail(user.Email);
            if (existingUser != null)
            {
                existingUser.FullName = user.FullName;
                existingUser.Phone = user.Phone;
                existingUser.Address = user.Address;
                existingUser.City = user.City;
                existingUser.PostalCode = user.PostalCode;
                return true;
            }
            return false;
        }

        public bool ValidateUser(string email, string password)
        {
            // For demo, using simple validation
            // In real app, use proper password hashing
            var user = GetUserByEmail(email);
            return user != null && password == "password"; // Default password for demo
        }

        // Additional helper methods
        public List<UserProfile> GetAllUsers()
        {
            return _users;
        }

        public bool UserExists(string email)
        {
            return _users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
    }
}