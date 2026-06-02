using MediatR;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Feature.MasterData.Request.Command;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.MasterData.Handler.Command
{
    public class DeleteMasterDataCommandHandler(ParticipationDbContext _dbContext) : IRequestHandler<DeleteMasterDataCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(DeleteMasterDataCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            try
            {
                switch (request.EntityType)
                {
                    case "CampaignGoalItem":
                        var goalItem = await _dbContext.Set<CampaignGoalItemTbl>().FindAsync(request.Id);
                        if (goalItem != null) _dbContext.Set<CampaignGoalItemTbl>().Remove(goalItem);
                        break;

                    case "Measurement":
                        var measurement = await _dbContext.Set<MeasurementTbl>().FindAsync(request.Id);
                        if (measurement != null) _dbContext.Set<MeasurementTbl>().Remove(measurement);
                        break;

                    default:
                        response.Success = false;
                        response.Message = $"نوع موجودیت {request.EntityType} پشتیبانی نمی‌شود";
                        return response;
                }
                await _dbContext.SaveChangesAsync(cancellationToken);

                response.Success = true;
                response.Message = "آیتم با موفقیت حذف شد";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "خطا در حذف آیتم: " + ex.Message;
            }

            return response;
        }
    }
}
