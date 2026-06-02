using domain.Contract.Repository;
using domain.Dtos;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly AppDbContext _appDbContext;
		private readonly ILogger<UserRepository> _logger;

		public UserRepository(AppDbContext appDbContext, ILogger<UserRepository> logger)
		{
			_appDbContext = appDbContext;
			_logger = logger;
		}

		public async Task<UserDto?> GetByIdAsync(int userId, CancellationToken cancellationToken)
		{
			try
			{
				var user = await _appDbContext.UserTbls
					.AsNoTracking()
					.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

				if (user == null)
				{
					_logger.LogWarning("User with Id: {UserId} not found", userId);
					return null;
				}

				return new UserDto
				{
					UserId = user.UserId,
					Mobile = user.Mobile,
					UserType = user.UserType,
					DonorType = user.DonorType,
					OrganizationId = user.OrganizationId,
					IsActive = user.IsActive,
					CreatedAtUtc = user.CreatedAtUtc,
					UpdatedAtUtc = user.UpdatedAtUtc,
					UserRoleId = user.UserRoleId
				};
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error retrieving User with Id: {UserId}", userId);
				throw;
			}
		}
	}
}
