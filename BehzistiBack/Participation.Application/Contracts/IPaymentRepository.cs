using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IPaymentRepository
    {
        Task<PaymentAttemptTbl> GetPaymentAttemptById(int Paymentid);
        Task<PaymentAttemptTbl?> GetPaymentByAuthority(string authority);//برای بازگشت از درگاه بانکی Authority کد
        Task<IReadOnlyList<PaymentAttemptTbl>> GetAllPaymentAttempts();
        Task<PaymentAttemptTbl> InsertPaymentAttempt(PaymentAttemptTbl paymentAttempt);
        Task<PaymentAttemptTbl> UpdatePaymentAttempt(PaymentAttemptTbl paymentAttempt);
        Task<bool> DeletePaymentAttempt(PaymentAttemptTbl paymentAttempt);
    }
}
