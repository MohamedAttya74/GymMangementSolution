using GymMangement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.DAL.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {

        Task<List<MemberShip>> GetMemberShipsWithMembersAndPlans(Expression<Func<MemberShip, bool>>? Filter = null , CancellationToken ct = default);


    }
}
