using AutoMapper;
using MediatR;
using Participation.Application.Contracts;
using Participation.Application.Responses;

namespace Participation.Application.Feature.RegisterNeed.Queries
{
	public class GetRegisterNeedByIdQueryHandler : IRequestHandler<GetRegisterNeedByIdQuery, RegisterNeedDto?>
	{
		private readonly IRegisterNeedRepository _repository;
		private readonly IMapper _mapper;

		public GetRegisterNeedByIdQueryHandler(IRegisterNeedRepository repository, IMapper mapper)
		{
			_repository = repository;
			_mapper = mapper;
		}

		public async Task<RegisterNeedDto?> Handle(GetRegisterNeedByIdQuery request, CancellationToken cancellationToken)
		{
			var entity = await _repository.GetByIdAsync(request.Id);
			return _mapper.Map<RegisterNeedDto?>(entity);
		}
	}
}