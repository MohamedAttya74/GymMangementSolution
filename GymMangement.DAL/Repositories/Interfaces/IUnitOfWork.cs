using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new(); 
        Task<int> SaveChangesAsync(CancellationToken ct =default);
        public ISessionRepository SessionRepository { get;  }
        public IMembershipRepository MembershipRepository { get; }
        public IBookingRepository BookingRepository { get;  }
    }
}
