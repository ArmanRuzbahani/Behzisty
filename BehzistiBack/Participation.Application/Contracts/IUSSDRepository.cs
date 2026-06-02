using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface IUSSDRepository
    {    
        Task<USSDTbl> GetUSSDById(int ussdId);
        Task<IReadOnlyList<USSDTbl>> GetAllUSSSDs();
        Task<USSDTbl> InsertUSSD(USSDTbl ussd);
        Task<bool> DeleteUSSD(USSDTbl ussd);
        Task<List<USSDPaymentTbl>> InsertUSSDPaymentss(List<USSDPaymentTbl> ussd);
        Task<IReadOnlyList<USSDPaymentMethodTbl>> GetAllUSSDPaymentMethod();
    }
}
