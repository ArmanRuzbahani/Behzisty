using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.ContributionCancel.Request.Command.ContributionsCancel;
using Participation.Application.Responses;
using Participation.Domain.DbContext;
using Participation.Domain.Enums;
using Participation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Participation.Application.Feature.ContributionCancel.Handler.Command
{
    public class RejectCancelRequestCommandHandler(IContributionCancelRepository _cancelRepository, IContributionBaseRepository _contributionRepository, IContributionService _contributionService, IFileRepository _fileRepository,
        ParticipationDbContext _context, IHttpContextAccessor _httpContextAccessor, ILogger<RejectCancelRequestCommandHandler> _logger
    ) : IRequestHandler<RejectCancelRequestCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(RejectCancelRequestCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            //var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId)) بعد که فرانت توکن گرفت اینو از کامنت در بیار

            var userId = request.UserID;

            if (userId == null)
            {
                response.Success = false;
                response.Message = "کاربر شناسایی نشد.";
                return response;
            }

            var currentUser = await _context.UserTbls.Include(x => x.UserRole)
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (currentUser == null)
            {
                response.Success = false;
                response.Message = "کاربر یافت نشد.";
                return response;
            }

            var cancelRequest = await _cancelRepository.GetCancelRequestById(request.CancelRequestID);

            if (cancelRequest == null)
            {
                response.Success = false;
                response.Message = "درخواست لغو یافت نشد.";
                return response;
            }

            if (cancelRequest.Status != (byte)CancelRequestStatus.Pending)
            {
                response.Success = false;
                response.Message = "این درخواست قبلاً بررسی شده است.";
                return response;
            }

            // فقط نقش مجاز بتواند رد کند
            if (currentUser.UserRoleId != cancelRequest.CurrentRoleID)
            {
                response.Success = false;
                response.Message = "شما مجاز به رد این درخواست نیستید.";
                return response;
            }

            var contribution = await _contributionRepository.GetContributionById(cancelRequest.ContributionBaseID);

            if (contribution == null)
            {
                response.Success = false;
                response.Message = "مشارکت یافت نشد.";

                return response;
            }

            // رد درخواست
            cancelRequest.Status =(byte)CancelRequestStatus.Rejected;

            cancelRequest.RejectDescription = request.RejectDescription;

            cancelRequest.FinalizedAt = DateTime.Now;

            await _cancelRepository.UpdateCancelRequest(cancelRequest);

            // برگشت وضعیت مشارکت
            contribution.Status = (byte)ContributionStatus.Accept;

            contribution.UpdatedAt = DateTime.Now;

            await _contributionService.UpdateContribution(contribution);

            // ثبت تاریخچه
            await _cancelRepository.InsertrequestHistory(
                    new ContributionCancelHistoryTbl
                    {
                        CancelRequestID = cancelRequest.CancelRequestID,
                        UserID = userId,
                        ActionType = (byte)CancelActionType.Reject,
                        Description = request.RejectDescription,
                        CreatedAt =DateTime.Now
                    });


            response.Success = true;

            response.Message ="درخواست لغو رد شد.";

            response.Id = cancelRequest.CancelRequestID;

            _logger.LogInformation($"Cancel request {request.CancelRequestID} rejected by user {userId}");

            return response;
        }
    }
}