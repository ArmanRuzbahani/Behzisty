using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Domain.DbContext;
using Participation.Domain.Entity;
using Participation.Domain.Models;

namespace Participation.Infrastructure.Repository
{
    public class CampaignRepository : GenericRepository<CampaignTbl>, ICampaignRepository
    {
        private readonly ParticipationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CampaignRepository> _logger;


        public CampaignRepository(ParticipationDbContext context, IMapper mapper, ILogger<CampaignRepository> logger) : base(context)
        {
            _context = context ?? throw new ArgumentException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger;
        }

        public async Task<CampaignTbl> GetCampaignById(int campaignId)
        {
            return await _context.CampaignTbls
                .Include(x => x.CampaignGoalTbls)
                .Include(x => x.CampaignProvinceTbls)
                .Include(x => x.FileTbls)
                .Include(x => x.Province)
                .FirstOrDefaultAsync(x => x.CampaignID == campaignId);
        }

        public async Task<IReadOnlyList<CampaignTbl>> GetAllCampaigns()
        {
            return await _context.Set<CampaignTbl>()
                .Include(x => x.CampaignGoalTbls)
                .Include(x => x.CampaignProvinceTbls)
                .Include(x => x.FileTbls)
                .Include(x => x.Province)
                .ToListAsync();

        }

        public async Task<CampaignTbl> InsertCampaign(CampaignTbl model)
        {
            try
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InsertCampaign: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");

                return null;
            }

        }
        public async Task<CampaignTbl> UpdateCampaign(CampaignTbl model)
        {
            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return model;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateCampaign: {ex.Message}");
                return null;
            }

        }

        public async Task<bool> DeleteCampaign(CampaignTbl model)
        {
            try
            {
                var data = _context.CampaignTbls.Find(model.CampaignID);
                _context.CampaignTbls.Remove(data);
                await _context.SaveChangesAsync();
                return true;

            }
            catch 
            {
                return false;
            }

        }

        public async Task<CampaignProvinceTbl> AddCampaignProvince(CampaignProvinceTbl entity)
        {
            try
            {
                _context.CampaignProvinceTbls.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<CampaignGoalTbl> InsertCampaignGoal(CampaignGoalTbl goal)
        {
            try
            {
                _context.Add(goal);
                await _context.SaveChangesAsync();
                return goal;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InsertCampaignGoals failed");
                throw new Exception($"InsertCampaignGoals failed: {ex.InnerException?.Message ?? ex.Message}", ex);
            }

        }

        public async Task<List<CampaignGoalTbl>> InsertCampaignGoals(List<CampaignGoalTbl> goals)
        {
            try
            {
                await _context.CampaignGoalTbls.AddRangeAsync(goals);
                await _context.SaveChangesAsync();
                return goals;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "FULL ERROR");
                throw;
            }
        }

        public async Task<List<CampaignTbl>> GetExpiredCampaignsAsync()
        {
            return await _context.CampaignTbls
                .Where(c => c.EndAt != null && c.EndAt < DateTime.Now && c.IsActive == true)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<CampaignGoalItemTbl>> GetAllCampaignGoalItem()
        {
            return await _context.Set<CampaignGoalItemTbl>().AsNoTracking().ToListAsync();
        }
    }
}
