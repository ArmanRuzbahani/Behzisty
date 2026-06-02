using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Contracts
{
    public interface ICampaignRepository
    {
        Task<CampaignTbl> GetCampaignById(int campaignId);
        Task<IReadOnlyList<CampaignTbl>> GetAllCampaigns();
        Task<CampaignTbl> InsertCampaign(CampaignTbl campaign);
        Task<CampaignTbl> UpdateCampaign(CampaignTbl campaign);
        Task<bool> DeleteCampaign(CampaignTbl campaign);
        Task<CampaignProvinceTbl> AddCampaignProvince(CampaignProvinceTbl entity);
        Task<CampaignGoalTbl> InsertCampaignGoal(CampaignGoalTbl goal);
        Task<List<CampaignGoalTbl>> InsertCampaignGoals(List<CampaignGoalTbl> goals);
        Task<List<CampaignTbl>> GetExpiredCampaignsAsync();
        Task<IReadOnlyList<CampaignGoalItemTbl>> GetAllCampaignGoalItem();
      

    }
}
