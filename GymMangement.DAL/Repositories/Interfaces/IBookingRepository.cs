using GymMangement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GymMangement.DAL.Repositories.Interfaces
{
    public interface IBookingRepository :IGenericRepository<Booking>
    {
        Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default);   

    }
}
