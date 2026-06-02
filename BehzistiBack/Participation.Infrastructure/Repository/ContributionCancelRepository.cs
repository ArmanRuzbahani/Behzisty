using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Participation.Infrastructure.Repository
{
    public class ContributionCancelRepository : GenericRepository<ContributionCancelRepository>, IContributionCancelRepository
    {
        private readonly ParticipationDbContext _context;
        private IMapper _mapper;
        public ContributionCancelRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ContributionCancelRequestTbl?> GetCancelRequestById(int cancelRequestId)
        {
            return await _context.ContributionCancelRequestTbls
                .Include(x => x.ContributionBase)
                .Include(x => x.User)
                .Include(x => x.CurrentRole)
                .Include(x => x.CancelReason)
                .FirstOrDefaultAsync(x => x.CancelRequestID == cancelRequestId);
        }

        public async Task<List<ContributionCancelRequestTbl>>GetPendingRequestsByRole(int roleId)
        {
            return await _context.ContributionCancelRequestTbls
                .Where(x =>x.CurrentRoleID == roleId && x.Status == (byte)CancelRequestStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<ContributionCancelRequestTbl> CreateCancelRequest(ContributionCancelRequestTbl entity)
        {
            await _context.ContributionCancelRequestTbls.AddAsync(entity);

            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task UpdateCancelRequest(ContributionCancelRequestTbl entity)
        {
            _context.ContributionCancelRequestTbls.Update(entity);

            await _context.SaveChangesAsync();
        }

        public async Task<List<ContributionCancelHistoryTbl>>GetRequestHistories(int cancelRequestId)
        {
            return await _context.ContributionCancelHistoryTbls
                .Where(x => x.CancelRequestID == cancelRequestId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task InsertrequestHistory(ContributionCancelHistoryTbl history)
        {
            await _context.ContributionCancelHistoryTbls.AddAsync(history);
            await _context.SaveChangesAsync();
        }

        
    }
}
