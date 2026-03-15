using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRPO12.Data;
using TRPO12.Models;

namespace TRPO12.Service
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public bool IsUserInGroup(int userId, int interestGroupId)
        {
            return _db.UserInterestGroups
                .Any(uig => uig.UserId == userId && uig.InterestGroupId == interestGroupId);
        }

        public void Add(UserInterestGroup userInterestGroup)
        {
            // Проверка на дублирование
            if (IsUserInGroup(userInterestGroup.UserId, userInterestGroup.InterestGroupId))
            {
                throw new InvalidOperationException();
            }

            var _userInterestGroup = new UserInterestGroup
            {
                InterestGroupId = userInterestGroup.InterestGroupId,
                InterestGroup = userInterestGroup.InterestGroup,
                UserId = userInterestGroup.UserId,
                User = userInterestGroup.User,
                JoinedAt = userInterestGroup.JoinedAt,
                IsModerator = userInterestGroup.IsModerator,
            };
            _db.Add<UserInterestGroup>(_userInterestGroup);
            _db.SaveChanges();
        }
        public void Remove(UserInterestGroup userInterestGroup)
        {
            var existing = _db.UserInterestGroups
                .FirstOrDefault(uig => uig.UserId == userInterestGroup.UserId &&
                                      uig.InterestGroupId == userInterestGroup.InterestGroupId);

            if (existing != null)
            {
                _db.Remove(existing);
                _db.SaveChanges();
            }
        }
    }
}
