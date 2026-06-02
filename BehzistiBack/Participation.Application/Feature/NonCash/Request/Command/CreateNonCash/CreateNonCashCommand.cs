using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.NonCash.Request.Command.CreateNonCash
{
    public sealed record CreateNonCashCommand
    (
        int? UserId,
        int? CampaignId,
        int? CampaignGoalId,
        int? ContributionInputId,
        int? CashTypeId,
        int? Amount,
        DateTime? ReciveDate,
        int? ContributionPurposeId,
        //DateTime? CreditedDate,
        //int? ReceiptNumber,
        int? ProvinceID,
        int? CityID,
        int? CenterID,

        int MainItemCategoryID,
        int SubItemCategoryID,
        string? ItemName,
        int UnitAmount,
        int? TotalValue,
        bool AnonymousDonor,
        string? DonorNationalCode

    ) : IRequest<BaseCommandResponse>;
}
