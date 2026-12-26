using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.DAL.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository 
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext) :base(dbContext)
                {
            _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetMemberShipsWithMembersAndPlans(Expression<Func<MemberShip, bool>>? Filter = null, CancellationToken ct = default)
        {
            var Query = _dbContext.MemberShips.AsNoTracking().Include(X => X.Member).Include(X => X.Plan);
            if (Filter is not null) Query.Where(Filter);
            return  await Query.ToListAsync(ct);
        }
    }
}
