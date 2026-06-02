using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Check.Request.Command.CreateCheck
{
    public sealed record CreateCheckCommand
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

        DateTime CheckDate,
        string CheckSeries,
        DateTime? DepositeDate,
        string? DonorNationalCode,
        bool AnonymousDonor

    ):IRequest<BaseCommandResponse>;
}
