using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Feature.Contribution.Handler.Command.CreateContribution;
using Participation.Application.Feature.Contribution.Request.Command.CreateContribution;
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
    public class CreateCancelRequestCommandHandler(IContributionCancelRepository _cancelRepository, IContributionBaseRepository _contributionRepository, IContributionService _contributionService,
        IFileRepository _fileRepository,ParticipationDbContext _context,IHttpContextAccessor _httpContextAccessor,ILogger<CreateCancelRequestCommandHandler> _logger
        ) : IRequestHandler<CreateCancelRequestCommand, BaseCommandResponse>
    {
        public async Task<BaseCommandResponse> Handle(CreateCancelRequestCommand request, CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            //var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            //if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId)) بعد که فرامت توکن گرفت اینو از کامنت در بیار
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

            var contribution = await _contributionRepository.GetContributionById(request.ContributionBaseID);

            if (contribution == null)
            {
                response.Success = false;
                response.Message = "مشارکت یافت نشد.";

                return response;
            }

            if (contribution.Status != (byte)ContributionStatus.Accept)
            {
                response.Success = false;
                response.Message = "این مشارکت قابل لغو نیست.";

                return response;
            }

            var hasPendingRequest = await _context.ContributionCancelRequestTbls.AnyAsync(x =>
                 x.ContributionBaseID == request.ContributionBaseID && x.Status == (byte)CancelRequestStatus.Pending, cancellationToken);
            if (hasPendingRequest)
            {
                response.Success = false;
                response.Message = "برای این مشارکت درخواست لغو فعال وجود دارد.";

                return response;
            }


            var cancelRequest = new ContributionCancelRequestTbl
            {
                ContributionBaseID = request.ContributionBaseID,

                UserID = userId,

                CancelReasonID = request.CancelReasonID,

                RequestDescription = request.RequestDescription,

                CreatedAt = DateTime.Now
            };

            var nextRoleId = GetNextRoleId(currentUser.UserRoleId);

            if (nextRoleId == null)
            {
                // تایید خودکار
                cancelRequest.Status = (byte)CancelRequestStatus.Approved;

                cancelRequest.FinalizedAt = DateTime.Now;

                contribution.Status = (byte)ContributionStatus.Cancelled;
            }
            else
            {
                // ارسال به سطح بالاتر
                cancelRequest.CurrentRoleID = nextRoleId.Value;

                cancelRequest.Status = (byte)CancelRequestStatus.Pending;

                contribution.Status = (byte)ContributionStatus.PendingCancelApproval;
            }

            var savedRequest = await _cancelRepository.CreateCancelRequest(cancelRequest);

            contribution.UpdatedAt = DateTime.Now;
            await _contributionService.UpdateContribution(contribution);

            await _cancelRepository.InsertrequestHistory(new ContributionCancelHistoryTbl
            {
                CancelRequestID = savedRequest.CancelRequestID,

                UserID = userId,

                ActionType = (byte)CancelActionType.CreateRequest,

                Description = request.RequestDescription,

                CreatedAt = DateTime.Now
            });


            response.Success = true;

            response.Id = savedRequest.CancelRequestID;

            response.Message = "درخواست لغو با موفقیت ثبت شد.";

            _logger.LogInformation(
                $"Cancel request created for contribution {request.ContributionBaseID}");

            return response;
        }

        private int? GetNextRoleId(int roleId)
        {
            return roleId switch
            {
                4 => 5,
                5 => 6,
                6 => 7,
                7 => 8,
                8 => null,
                _ => null
            };
        }

    }
}

