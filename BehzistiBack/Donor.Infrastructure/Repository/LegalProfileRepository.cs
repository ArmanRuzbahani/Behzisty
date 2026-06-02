using domain.Contract;
using domain.Contract.Repository;
using domain.Dtos;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace Infrastructure.Repositories
{
	public class LegalProfileRepository : ILegalProfileRepository
	{
		private readonly ILogger<LegalProfileRepository> _logger;
		private readonly AppDbContext _appDbContext;

		public LegalProfileRepository(ILogger<LegalProfileRepository> logger, AppDbContext appDbContext)
		{
			_logger = logger;
			_appDbContext = appDbContext;
		}

		public async Task<LegalProfileDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
		{
			try
			{
				var profile = await _appDbContext.LegalDonorProfileTbls
					.FirstOrDefaultAsync(r => r.LdonorId == id, cancellationToken);

				if (profile == null) return null;

				var legalDonor = await _appDbContext.LegalDonorTbls
					.FirstOrDefaultAsync(l => l.UserId == profile.DonorId, cancellationToken);

				return new LegalProfileDto
				{
					Id = profile.LdonorId,
					DonorId = profile.DonorId,
					UserId = legalDonor?.UserId ?? 0,
					AgentNationalCode = profile.AgentNationalCode,
					AgentFirstName = profile.AgentFirstName,
					AgentLastName = profile.AgentLastName,
					AgentBirthDate = DateTime.Parse(profile.AgentBirthDate),
					CompanyNationalId = profile.CompanyNationalId,
					CompanyActivityField = profile.CompanyActivityField,
					CompanyName = profile.CompanyName,
					CompanyEmail = profile.CompanyEmail,
					PostalCode = profile.PostalCode,
					ProvinceId = profile.ProvinceId,
					CityId = profile.CityId,
					Address = profile.Address,
					AddressDetails = profile.AddressDetails,
					Skills = profile.Skills
				};
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error retrieving LegalProfile with Id {Id}", id);
				throw;
			}
		}

		public async Task CreateAsync(LegalProfileDto dto, CancellationToken cancellationToken)
		{
			using var transaction = await _appDbContext.Database.BeginTransactionAsync(cancellationToken);

			try
			{
				var now = DateTime.UtcNow;

				// 1. ایجاد در DonorBaseTbl
				var donorBase = new DonorBaseTbl
				{
					DonorType = true,
					ProfileStatus = false,
					CreatedAt = now,
					UpdatedAt = now,
					CompletedAt = null
				};

				await _appDbContext.DonorBaseTbls.AddAsync(donorBase, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				_logger.LogInformation("DonorBase created with Id: {DonorId}", donorBase.DonorId);

				// 2. ایجاد در LegalDonorProfileTbl
				var legalProfile = new LegalDonorProfileTbl
				{
					DonorId = donorBase.DonorId,
					AgentNationalCode = dto.AgentNationalCode,
					AgentFirstName = dto.AgentFirstName,
					AgentLastName = dto.AgentLastName,
					AgentBirthDate = dto.AgentBirthDate.ToString("yyyy-MM-dd"),
					CompanyNationalId = dto.CompanyNationalId,
					CompanyActivityField = dto.CompanyActivityField,
					CompanyName = dto.CompanyName,
					CompanyEmail = dto.CompanyEmail,
					PostalCode = dto.PostalCode,
					ProvinceId = dto.ProvinceId,
					CityId = dto.CityId,
					Address = dto.Address,
					AddressDetails = dto.AddressDetails,
					Skills = dto.Skills,
					CreatedAt = now,
					UpdateAt = now
				};

				await _appDbContext.LegalDonorProfileTbls.AddAsync(legalProfile, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				// 3. ایجاد در LegalDonorTbl - بدون مقداردهی LegalId
				var legalDonor = new LegalDonorTbl
				{
					UserId = dto.UserId,
					NationalId = dto.CompanyNationalId,
					CreatedAtUtc = now,
					UpdatedAtUtc = now
				};

				await _appDbContext.LegalDonorTbls.AddAsync(legalDonor, cancellationToken);
				await _appDbContext.SaveChangesAsync(cancellationToken);

				// به روز رسانی DTO با IDهای ایجاد شده
				dto.Id = legalProfile.LdonorId;
				dto.DonorId = donorBase.DonorId;

				await transaction.CommitAsync(cancellationToken);

				_logger.LogInformation("LegalProfile created successfully with Id: {Id}", legalProfile.LdonorId);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync(cancellationToken);
				_logger.LogError(ex, "Error creating LegalProfile. Error: {Message}", ex.Message);
				throw;
			}
		}

		public async Task UpdateAsync(LegalProfileDto dto, CancellationToken cancellationToken)
		{
			using var transaction = await _appDbContext.Database.BeginTransactionAsync(cancellationToken);

			try
			{
				var now = DateTime.UtcNow;

				// پیدا کردن پروفایل
				var legalProfile = await _appDbContext.LegalDonorProfileTbls
					.FirstOrDefaultAsync(r => r.LdonorId == dto.Id, cancellationToken);

				if (legalProfile == null)
				{
					_logger.LogWarning("LegalProfile with Id: {Id} not found", dto.Id);
					throw new Exception($"LegalProfile with Id {dto.Id} not found");
				}

				// بروزرسانی LegalDonorProfileTbl
				legalProfile.AgentNationalCode = dto.AgentNationalCode;
				legalProfile.AgentFirstName = dto.AgentFirstName;
				legalProfile.AgentLastName = dto.AgentLastName;
				legalProfile.AgentBirthDate = dto.AgentBirthDate.ToString("yyyy-MM-dd");
				legalProfile.CompanyNationalId = dto.CompanyNationalId;
				legalProfile.CompanyActivityField = dto.CompanyActivityField;
				legalProfile.CompanyName = dto.CompanyName;
				legalProfile.CompanyEmail = dto.CompanyEmail;
				legalProfile.PostalCode = dto.PostalCode;
				legalProfile.ProvinceId = dto.ProvinceId;
				legalProfile.CityId = dto.CityId;
				legalProfile.Address = dto.Address;
				legalProfile.AddressDetails = dto.AddressDetails;
				legalProfile.Skills = dto.Skills;
				legalProfile.UpdateAt = now;

				// بروزرسانی LegalDonorTbl
				var legalDonor = await _appDbContext.LegalDonorTbls
					.FirstOrDefaultAsync(l => l.UserId == dto.UserId, cancellationToken);

				if (legalDonor != null)
				{
					legalDonor.NationalId = dto.CompanyNationalId;
					legalDonor.UpdatedAtUtc = now;
				}

				// بروزرسانی DonorBaseTbl
				var donorBase = await _appDbContext.DonorBaseTbls
					.FirstOrDefaultAsync(d => d.DonorId == legalProfile.DonorId, cancellationToken);

				if (donorBase != null)
				{
					donorBase.UpdatedAt = now;
				}

				await _appDbContext.SaveChangesAsync(cancellationToken);
				await transaction.CommitAsync(cancellationToken);

				_logger.LogInformation("LegalProfile with Id: {Id} updated successfully", dto.Id);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync(cancellationToken);
				_logger.LogError(ex, "Error updating LegalProfile with Id: {Id}. Error: {Message}", dto.Id, ex.Message);
				throw;
			}
		}
	}
}