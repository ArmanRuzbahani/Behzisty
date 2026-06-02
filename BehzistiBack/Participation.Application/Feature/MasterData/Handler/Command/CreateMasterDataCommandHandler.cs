using MediatR;
using Microsoft.EntityFrameworkCore;
using Participation.Application.Feature.Campaign.Request.Commands.CreateCampaign;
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
    public class CreateMasterDataCommandHandler(ParticipationDbContext _dbContext) : IRequestHandler<CreateMasterDataCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateMasterDataCommand request, CancellationToken cancellationToken)

        {
            var response = new BaseCommandResponse();

            try
            {
                switch (request.EntityType)
                {
                    case "CampaignGoalItem":
                        var golItem = new CampaignGoalItemTbl { Title = request.Title, IsActive = true };
                        _dbContext.Set<CampaignGoalItemTbl>().Add(golItem);
                        break;

                    case "Measurement":
                        var measurement = new MeasurementTbl { Title = request.Title, IsActive = true };
                        _dbContext.Set<MeasurementTbl>().Add(measurement);
                        break;

                    default:
                        response.Success = false;
                        response.Message = $"نوع موجودیت {request.EntityType} پشتیبانی نمی‌شود";
                        return response;
                }
                await _dbContext.SaveChangesAsync(cancellationToken);

                response.Success = true;
                response.Message = "آیتم با موفقیت اضافه شد";

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "خطا در ایجاد آیتم" +ex.Message;
               

            }

            return response;

        }
    }
}
