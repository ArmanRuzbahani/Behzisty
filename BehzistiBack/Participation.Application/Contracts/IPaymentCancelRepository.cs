using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IPaymentCancelRepository
    {
        Task<PaymentCancelRequestTbl> GetPaymentCancleById(int cancleRequestid);
        Task<PaymentCancelRequestTbl> InsertPaymentCancelRequest(PaymentCancelRequestTbl model);
        Task UpdatePaymentCancelAsync(PaymentCancelRequestTbl entity);
    }
}
