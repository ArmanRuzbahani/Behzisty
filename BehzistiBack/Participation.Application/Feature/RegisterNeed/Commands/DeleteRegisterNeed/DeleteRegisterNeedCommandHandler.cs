using MediatR;
using Microsoft.Extensions.Logging;
using Participation.Application.Contracts;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Commands.DeleteRegisterNeed
{
	public class DeleteRegisterNeedCommandHandler : IRequestHandler<DeleteRegisterNeedCommand, BaseCommandResponse>
	{
		private readonly IRegisterNeedRepository _repository;
		private readonly ILogger<DeleteRegisterNeedCommandHandler> _logger;

		public DeleteRegisterNeedCommandHandler(IRegisterNeedRepository repository, ILogger<DeleteRegisterNeedCommandHandler> logger)
		{
			_repository = repository;
			_logger = logger;
		}

		public async Task<BaseCommandResponse> Handle(DeleteRegisterNeedCommand request, CancellationToken cancellationToken)
		{
			var response = new BaseCommandResponse();

			var result = await _repository.DeleteAsync(request.Id);

			if (!result)
			{
				response.Success = false;
				response.Message = $"RegisterNeed with Id {request.Id} not found";
				return response;
			}

			response.Success = true;
			response.Message = "Delete Successful";
			_logger.LogInformation($"RegisterNeed with Id {request.Id} deleted");

			return response;
		}
	}
}