using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Infrastructure.Repository
{
    public class ContributionBaseRepository : GenericRepository<ContributionBaseTbl>,IContributionBaseRepository 
    {
        private readonly ParticipationDbContext _context;
        private readonly IMapper _mapper;
        public ContributionBaseRepository(ParticipationDbContext context, IMapper mapper) : base(context)
        {
            _context = context ?? throw new ArgumentException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<ContributionBaseTbl> GetContributionById(int contributionid)
        {
            return await _context.Set<ContributionBaseTbl>().FindAsync(contributionid);
        }

        public async Task<IReadOnlyList<ContributionBaseTbl>> GetAllContributions(int? userId = null)
        {
            var query = _context.Set<ContributionBaseTbl>().AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(c => c.UserID == userId.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<ContributionBaseTbl> InsertContribution(ContributionBaseTbl contribution)
        {
            try
            {
                _context.Add(contribution);
                await _context.SaveChangesAsync();
                return contribution;

            }   
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<ContributionBaseTbl> UpdateContribution(ContributionBaseTbl contribution)
        {
            try
            {
                _context.Update(contribution);
                await _context.SaveChangesAsync();
                return contribution;

            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public async Task<IReadOnlyList<CashTypeTbl>> GetAllCashType()
        {
            return await _context.Set<CashTypeTbl>().AsNoTracking().ToListAsync();
        }


        public async Task<IReadOnlyList<ContributionPurposeTbl>> GetAllContributionPurpose()
        {
            return await _context.Set<ContributionPurposeTbl>().AsNoTracking().ToListAsync();
        }

        public async Task<bool> DeleteContribution(int contributionId)
        {
            try
            {
                var data = await _context.ContributionBaseTbls
                    .FindAsync(contributionId);

                if (data == null)
                    return false;

                _context.Remove(data);

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

        }


        public async Task<long> GetNextReceiptSequence()
        {
            var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = connection.CreateCommand();

            command.CommandText = "SELECT NEXT VALUE FOR ContributionReceiptSequence";

            var currentTransaction = _context.Database.CurrentTransaction;

            if (currentTransaction != null)
            {
                command.Transaction = currentTransaction.GetDbTransaction();
            }

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt64(result);
        }

        //public async Task<bool> DeleteContribution(ContributionBaseTbl contribution)
        //{
        //    try
        //    {
        //        var data = _context.ContributionBaseTbls.Find(contribution.ContributionBaseID);
        //        _context.Remove(data);
        //        await _context.SaveChangesAsync();
        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        return false; 
        //    }

        //}
    }
}
