using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Dtos
{
	public class CityDto
	{
		public int CityId { get; set; }

		public string? CityName { get; set; }

		public int? CountryId { get; set; }
	}
}
