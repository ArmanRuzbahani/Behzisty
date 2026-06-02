using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Queries
{
	public class GetAllRegisterNeedsQueryHandler : IRequestHandler<GetAllRegisterNeedsQuery, List<RegisterNeedDto>>
	{
		private readonly IRegisterNeedRepository _repository;
		private readonly IMapper _mapper;

		public GetAllRegisterNeedsQueryHandler(IRegisterNeedRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		public async Task<List<RegisterNeedDto>> Handle(GetAllRegisterNeedsQuery request, CancellationToken cancellationToken)
		{
			var entities = await _repository.GetAllAsync();
			return _mapper.Map<List<RegisterNeedDto>>(entities);
		}
	}
}