using domain.Contract;
using domain.Dtos;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace Infrastructure.Repositories
{
	public class RealDonorProfileRepository : IRealDonorProfileRepository
	{
		private readonly ILogger<RealDonorProfileRepository> _logger;
		private readonly AppDbContext _appDbContext;

		public RealDonorProfileRepository(ILogger<RealDonorProfileRepository> logger, AppDbContext appDbContext)
		{
			_logger = logger;
			_appDbContext = appDbContext;
		}

		public async Task<RealDonorProfileDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
		{
			try
			{
				var profile = await _appDbContext.RealDonorProfileTbls
					.FirstOrDefaultAsync(r => r.RdonorId == id, cancellationToken);

				if (profile == null) return null;

				var realDonor = await _appDbContext.RealDonorTbls
					.FirstOrDefaultAsync(r => r.UserId == profile.UserID, cancellationToken);

				return new RealDonorProfileDto
				{
					Id = profile.RdonorId,
					DonorId = profile.DonorId,
					UserId = profile.UserID,
					FirstName = profile.FirstName,
					LastName = profile.LastName,
					NationalCode = profile.NationalCode,
					BirthDate = DateTime.Parse(profile.BirthDate),
					Gender = profile.Gender,
					Skills = profile.Skills,
					Email = profile.Email,
					ProvinceId = profile.ProvinceId,
					CityId = profile.CityId,
					PostalCode = profile.PostalCode,
					Address = profile.Address,
					AddressDetails = profile.AddressDetails,
					DegreeId = profile.DegreeId,
					VolunteerJobId = profile.VolunteerJobId,
					CreatedAt = profile.CreatedAt,
					UpdatedAt = profile.UpdatedAt
				};
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error retrieving RealDonorProfile with Id {Id}", id);
				throw;
			}
		}

		public async Task CreateAsync(RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			using var transaction = await _appDbContext.Database.BeginTransactionAsync(cancellationToken);

			try
			{
				var now = DateTime.UtcNow;

				var donorBase = new DonorBaseTbl
				{
					DonorType = false,
					ProfileStatus = false,
					CreatedAt = now,
					UpdatedAt = now,
					CompletedAt = null
				};

				await _appDbContext.DonorBaseTbls.AddAsync(donorBase, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				_logger.LogInformation("DonorBase created with Id: {DonorId}", donorBase.DonorId);

				var realProfile = new RealDonorProfileTbl
				{
					DonorId = donorBase.DonorId,
					UserID = dto.UserId,
					FirstName = dto.FirstName,
					LastName = dto.LastName,
					NationalCode = dto.NationalCode,
					BirthDate = dto.BirthDate.ToString("yyyy-MM-dd"),
					Gender = dto.Gender,
					Skills = dto.Skills,
					Email = dto.Email,
					ProvinceId = dto.ProvinceId,
					CityId = dto.CityId,
					PostalCode = dto.PostalCode,
					Address = dto.Address,
					AddressDetails = dto.AddressDetails,
					DegreeId = dto.DegreeId,
					VolunteerJobId = dto.VolunteerJobId,
					CreatedAt = now,
					UpdatedAt = now
				};

				await _appDbContext.RealDonorProfileTbls.AddAsync(realProfile, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				dto.Id = realProfile.RdonorId;
				dto.DonorId = donorBase.DonorId;

				var realDonor = new RealDonorTbl
				{
					UserId = dto.UserId,
					NationalCode = dto.NationalCode,
					BirthDate = dto.BirthDate.ToString("yyyy-MM-dd"),
					CreatedAtUtc = now,
					UpdatedAtUtc = now
				};

				await _appDbContext.RealDonorTbls.AddAsync(realDonor, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				_logger.LogInformation("RealDonorTbl created with Id: {RealId}", realDonor.RealId);

				await transaction.CommitAsync(cancellationToken);

				_logger.LogInformation("RealDonorProfile created successfully with Id: {Id}", realProfile.RdonorId);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync(cancellationToken);
				_logger.LogError(ex, "Error creating RealDonorProfile. Error: {Message}", ex.Message);
				throw;
			}
		}

		public async Task UpdateAsync(RealDonorProfileDto dto, CancellationToken cancellationToken)
		{
			using var transaction = await _appDbContext.Database.BeginTransactionAsync(cancellationToken);

			try
			{
				var now = DateTime.UtcNow;

				var realProfile = await _appDbContext.RealDonorProfileTbls
					.FirstOrDefaultAsync(r => r.RdonorId == dto.Id, cancellationToken);

				if (realProfile == null)
				{
					_logger.LogWarning("RealDonorProfile with Id: {Id} not found", dto.Id);
					throw new Exception($"RealDonorProfile with Id {dto.Id} not found");
				}

				realProfile.FirstName = dto.FirstName;
				realProfile.LastName = dto.LastName;
				realProfile.NationalCode = dto.NationalCode;
				realProfile.BirthDate = dto.BirthDate.ToString("yyyy-MM-dd");
				realProfile.Gender = dto.Gender;
				realProfile.Skills = dto.Skills;
				realProfile.Email = dto.Email;
				realProfile.ProvinceId = dto.ProvinceId;
				realProfile.CityId = dto.CityId;
				realProfile.PostalCode = dto.PostalCode;
				realProfile.Address = dto.Address;
				realProfile.AddressDetails = dto.AddressDetails;
				realProfile.DegreeId = dto.DegreeId;
				realProfile.VolunteerJobId = dto.VolunteerJobId;
				realProfile.UpdatedAt = now;

				var realDonor = await _appDbContext.RealDonorTbls
					.FirstOrDefaultAsync(r => r.UserId == dto.UserId, cancellationToken);

				if (realDonor != null)
				{
					realDonor.NationalCode = dto.NationalCode;
					realDonor.BirthDate = dto.BirthDate.ToString("yyyy-MM-dd");
					realDonor.UpdatedAtUtc = now;
				}

				var donorBase = await _appDbContext.DonorBaseTbls
					.FirstOrDefaultAsync(d => d.DonorId == realProfile.DonorId, cancellationToken);

				if (donorBase != null)
				{
					donorBase.UpdatedAt = now;
				}

				await _appDbContext.SaveChangesAsync(cancellationToken);
				await transaction.CommitAsync(cancellationToken);

				_logger.LogInformation("RealDonorProfile with Id: {Id} updated successfully", dto.Id);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync(cancellationToken);
				_logger.LogError(ex, "Error updating RealDonorProfile with Id: {Id}. Error: {Message}", dto.Id, ex.Message);
				throw;
			}
		}
	}
}