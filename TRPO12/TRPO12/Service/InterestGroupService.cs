using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TRPO12.Data;
using TRPO12.Models;

namespace TRPO12.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public static ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();
        public int Commit() => _db.SaveChanges();
        public void Add(InterestGroup group)
        {
            var _group = new InterestGroup
            {
                Title = group.Title,
                Description = group.Description,
            };
            _db.Add<InterestGroup>(_group);
            Commit();
            InterestGroups.Add(_group);
        }
        public void GetAll()
        {
            var groups = _db.InterestGroups
                .Include(c=> c.UserInterestGroups)
                .ThenInclude(cs => cs.User)
                .ToList();
            InterestGroups.Clear();
            foreach (var group in groups)
            {
                InterestGroups.Add(group);
            }
        }
        public InterestGroupService()
        {
            GetAll();
        }
        public void Remove(InterestGroup group)
        {
            _db.Remove<InterestGroup>(group);
            if (Commit() > 0)
                if (InterestGroups.Contains(group))
                    InterestGroups.Remove(group);
        }
        public void LoadWithRelations(InterestGroup group)
        {
            _db.Entry(group)
                .Collection(g => g.UserInterestGroups)
                .Query()
                .Include(s => s.User)
                .Include(s => s.InterestGroup)
                .Load();
        }
    }
}
