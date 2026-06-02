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
    public class PaymentCancelRepository : GenericRepository<PaymentCancelRequestTbl>, IPaymentCancelRepository
    {
        private readonly ParticipationDbContext _context;
        private readonly IMapper _mapper;

        public PaymentCancelRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context ?? throw new ArgumentException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }
        public async Task<IReadOnlyList<PaymentCancelRequestTbl>> GetAllPaymentCancel()
        {
            return await _context.Set<PaymentCancelRequestTbl>().ToListAsync();
            
        }

        public async Task<PaymentCancelRequestTbl> GetPaymentCancleById(int cancleRequestid)
        {
            return await _context.Set<PaymentCancelRequestTbl>().FindAsync(cancleRequestid);
        }

        public async Task<PaymentCancelRequestTbl> InsertPaymentCancelRequest(PaymentCancelRequestTbl model)
        {
            try
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return model;

            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public Task UpdatePaymentCancelAsync(PaymentCancelRequestTbl entity)
        {
            throw new NotImplementedException();
        }
    }
}
