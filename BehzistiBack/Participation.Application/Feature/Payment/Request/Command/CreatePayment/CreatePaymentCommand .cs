using MediatR;
using Participation.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.Payment.Request.Command.CreatePayment
{
    public sealed record CreatePaymentCommand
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
         int? ParticipationProvinceOptionID,
         int? CityID,
         int? CenterID,
         string? CallbackUrl
     ) : IRequest<BaseCommandResponse>;

}
