using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRPO12.Data;
using TRPO12.Models;

namespace TRPO12.Service
{
    public class UsersService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public static ObservableCollection<User> Users { get; set; } = new();
        public UsersService()
        {
            GetAll();
        }
        public void Add(User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = DateTime.Now,
                UserProfile = user.UserProfile,
                RoleId = user.RoleId,
                Role = user.Role,
                UserInterestGroups = user.UserInterestGroups,
            };
            _db.Add<User>(_user);
            Commit();
            Users.Add(_user);
        }
        public int Commit() => _db.SaveChanges();
        public void GetAll()
        {
            var users = _db.Users
                .Include(s => s.UserProfile)
                .Include(s => s.Role)
                .Include(s => s.UserInterestGroups)
                    .ThenInclude(s => s.InterestGroup)
                .ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove(User user)
        {
            _db.Remove<User>(user);
            if (Commit() > 0)
                if (Users.Contains(user))
                    Users.Remove(user);
        }
    }
}
