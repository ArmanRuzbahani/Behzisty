using Identity.Api.DTO;
using Identity.Api.Dtos.Auth;

namespace Identity.Api.Repositories
{
    public interface IAuthRepository
    {
        Task<bool> RegisterRealDonorAsync(RealDonorDto dto, CancellationToken ct = default);
        Task<bool> RegisterLegalDonorAsync(LegalDonorDto dto, CancellationToken ct = default);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto, CancellationToken ct = default);
        Task<AuthResponseDto?> RefreshAsync(RefreshDto dto, CancellationToken ct = default);
        Task<bool> LogoutAsync(RefreshDto dto, CancellationToken ct = default);
        Task<AuthResponseDto?> SSOLoginAsync(string code, CancellationToken ct = default);

    }
}
