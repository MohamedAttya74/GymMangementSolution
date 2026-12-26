using GymMangement.BLL;
using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories =[];
        public ISessionRepository SessionRepository { get; }
        public IMembershipRepository MembershipRepository { get; }
        public IBookingRepository BookingRepository { get; }

        public UnitOfWork(GymDbContext dbContext, ISessionRepository sessionRepository , IMembershipRepository membershipRepository , IBookingRepository bookingRepository)
        {
            _dbContext = dbContext;
            SessionRepository = sessionRepository;
            MembershipRepository = membershipRepository;
            BookingRepository = bookingRepository;
        }


        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            // Check TEntity = ??  // Plan , Member , Trainer
            var TypeName = typeof(TEntity).Name;
            // If Exist - Return 
            if (_repositories.TryGetValue(TypeName, out object? Value))
                return  (IGenericRepository<TEntity>)Value;  // Safe Casting
            else 
            {
            //if Not  - Create - store - Return 
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[TypeName] = repo;
                return repo;

            }


        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
                      => await _dbContext.SaveChangesAsync(ct);
       
    }
}
