using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Commands.CheckRegisterNeed
{
	public class CheckRegisterNeedCommandHandler : IRequestHandler<CheckRegisterNeedCommand, BaseCommandResponse>
	{
		private readonly IRegisterNeedRepository _repository;
		private readonly ILogger<CheckRegisterNeedCommandHandler> _logger;

		public CheckRegisterNeedCommandHandler(IRegisterNeedRepository repository, ILogger<CheckRegisterNeedCommandHandler> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<BaseCommandResponse> Handle(CheckRegisterNeedCommand request, CancellationToken cancellationToken)
		{
			var response = new BaseCommandResponse();

			// فقط کاربر با UserId = 7 میتونه تایید کنه
			if (request.UserId != 7)
			{
				response.Success = false;
				response.Message = "شما مجاز به انجام این عملیات نیستید. فقط کاربر شماره 7 می تواند تایید کند.";
				return response;
			}

			var entity = await _repository.GetByIdAsync(request.Id);
			if (entity == null)
			{
				response.Success = false;
				response.Message = $"RegisterNeed with Id {request.Id} not found";
				return response;
			}

			var result = await _repository.CheckByExpertAsync(request.Id, true);

			if (!result)
			{
				response.Success = false;
				response.Message = "Failed to update IsCheckByExpert";
				return response;
			}

			response.Success = true;
			response.Id = request.Id;
			response.Message = "RegisterNeed checked by expert successfully";
			_logger.LogInformation($"RegisterNeed with Id {request.Id} checked by UserId {request.UserId}");

			return response;
		}
	}
}