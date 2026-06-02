using domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Contract.Services
{
	public interface IVolunteerJobService
	{
		Task<List<VolunteerJobDto>> GetAllVolunteerJobsAsync(CancellationToken cancellationToken);
	}
}
