using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Infrastructure.Repository
{
    public class PaymentRepository : GenericRepository<PaymentAttemptTbl>, IPaymentRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;
        public PaymentRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaymentAttemptTbl> GetPaymentAttemptById(int paymentid)
        {
            return await _context.Set<PaymentAttemptTbl>().FindAsync(paymentid);
        }

        public async Task<PaymentAttemptTbl?> GetPaymentByAuthority(string authority)
        {
            return await _context.Set<PaymentAttemptTbl>().FirstOrDefaultAsync(p => p.Authority == authority);  
        }

        public async Task<IReadOnlyList<PaymentAttemptTbl>> GetAllPaymentAttempts()
        {
            return await _context.Set<PaymentAttemptTbl>().ToListAsync();
        }

        public async Task<PaymentAttemptTbl> InsertPaymentAttempt(PaymentAttemptTbl paymentAttempt)
        {
            try
            {
                _context.Add(paymentAttempt);
                await _context.SaveChangesAsync();
                return paymentAttempt;
            }
            catch (Exception ex) 
            {
                return null;
            }

        }
        public async Task<PaymentAttemptTbl> UpdatePaymentAttempt(PaymentAttemptTbl paymentAttempt)
        {
            try
            {
                _context.Update(paymentAttempt);
                await _context.SaveChangesAsync();
                return paymentAttempt;
            }
            catch (Exception ex) 
            {
                return null;
            }
        }
        public async Task<bool> DeletePaymentAttempt(PaymentAttemptTbl paymentAttempt)
        {
            try
            {
                var data = _context.PaymentAttemptTbls.Find(paymentAttempt.PaymentID);
                _context.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

            
        }
    }
}
