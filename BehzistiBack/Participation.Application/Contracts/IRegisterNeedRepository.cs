using Participation.Domain.Models;

namespace Participation.Application.Contracts
{
	public interface IRegisterNeedRepository
	{
		Task<List<RegisterNeedTbl>> GetAllAsync();
		Task<RegisterNeedTbl?> GetByIdAsync(int id);
		Task<RegisterNeedTbl> InsertAsync(RegisterNeedTbl entity);
		Task<RegisterNeedTbl> UpdateAsync(RegisterNeedTbl entity);
		Task<bool> DeleteAsync(int id);
		Task<bool> CheckByExpertAsync(int id, bool isCheckByExpert);
	}
}