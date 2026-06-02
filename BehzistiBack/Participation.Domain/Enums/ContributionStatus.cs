using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Domain.Enums
{
    public enum ContributionStatus : byte
    {
        PendingPayment = 0,             //در انتظار پرداخت درگاه پرداخت
        Accept = 1,                    // انجام شده
        Reject = 2,                    // رد شده
        PendingCancelApproval = 3,    //منتظز اقدام
        Cancelled = 4               // لغو شده
                
    }
}
