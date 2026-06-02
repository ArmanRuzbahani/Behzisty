using MediatR;
using Participation.Application.Responses;
using Participation.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.USSD.Request.Commands.CreateUSSD
{
    public sealed record CreateUSSDCommand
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

        DateTime EndDate,
        bool AnonymousDonor,
        string? DonorNationalCode,
        List<CreateUSSDPaymentDto> Ussds


    ) : IRequest<BaseCommandResponse>;
}
