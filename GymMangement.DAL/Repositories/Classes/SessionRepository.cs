using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbcontext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbcontext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategory(CancellationToken ct = default)
        {
             var Query  = _dbcontext.Sessions.AsNoTracking().Include(S=>S.Trainer).Include(S => S.Category);
            return await Query.ToListAsync(ct);
        }

        public async Task<int> GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct = default)
        {
          return await _dbcontext.Bookings.AsNoTracking().CountAsync(B => B.SessionId == sessionId, ct);
        }

        public async Task<Session?> GetSessionWithTrainerAndCategoryByIdAsync(int sessionId, CancellationToken ct = default)
        {
          var Query = await _dbcontext.Sessions.AsNoTracking().Include(S => S.Trainer).Include(S => S.Category).FirstOrDefaultAsync(S => S.Id == sessionId, ct);
          return Query;
        }
    }
}
