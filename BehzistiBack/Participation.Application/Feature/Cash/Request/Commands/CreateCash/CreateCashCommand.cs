using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Cash.Request.Commands.CreateCash
{
    public sealed record CreateCashCommand
    (
        int? UserId,
        int? CampaignId,
        int? CampaignGoalId,
        int? ContributionInputId,
        int? CashTypeId,
        int? Amount,
        DateTime? ReciveDate,
        int? ContributionPurposeId,
        DateTime? CreditedDate,
        string? ReceiptNumber,
        int? ProvinceID,
        int? CityID,
        int? CenterID,

        bool AnonymousDonor,
        string? DonorNationalCode

    ) : IRequest<BaseCommandResponse>;
}
