using Infrastrucur.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastrucur.Interface
{
	public interface IProvinceRepository
	{
		Task<IEnumerable<ProvinceTbl>> GetAllProvincesAsync();
	}
}
