using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.ViewModels.BookingViewModels
{
    public class MemberForSessionViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public int SessionId { get; set; }
        public string BookingDate { get; set; } = default!;
        public bool IsAttended { get; set; } = false;

    }
}
