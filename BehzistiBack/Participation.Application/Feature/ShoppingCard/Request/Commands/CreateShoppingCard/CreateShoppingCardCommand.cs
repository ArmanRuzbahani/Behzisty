using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ShoppingCard.Request.Commands.CreateShoppingCard
{

    public sealed record CreateShoppingCardCommand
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

        int? SumAmount, 
        int CountCard, 
        DateTime? ExpireDate, 
        int ShoppingID, 
        bool AnonymousDonor, 
        string? DonorNationalCode

    ) : IRequest<BaseCommandResponse>;
}
