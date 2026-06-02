using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Responses;
using Participation.Domain.Models;

namespace Participation.Application.Feature.RegisterNeed.Commands.CreateRegisterNeed
{
	public class CreateRegisterNeedCommandHandler : IRequestHandler<CreateRegisterNeedCommand, BaseCommandResponse>
	{
		private readonly IRegisterNeedRepository _repository;
		private readonly IMapper _mapper;

		public CreateRegisterNeedCommandHandler(IRegisterNeedRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		public async Task<BaseCommandResponse> Handle(CreateRegisterNeedCommand request, CancellationToken cancellationToken)
		{
			var response = new BaseCommandResponse();

			var entity = _mapper.Map<RegisterNeedTbl>(request);
			var result = await _repository.InsertAsync(entity);

			response.Success = true;
			response.Id = result.Id;
			response.Message = "Creation Successful";

			return response;
		}
	}
}