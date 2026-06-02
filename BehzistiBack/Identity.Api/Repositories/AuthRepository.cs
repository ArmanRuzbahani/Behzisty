using Azure.Core;
using Identity.Api.DbContext;
using Identity.Api.DTO;
using Identity.Api.Dtos.Auth;
using Identity.Api.Models;
using Identity.Api.Services;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Drawing;
using System.Net;
using System.Text;

namespace Identity.Api.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IdentityDbContext _context;
        private readonly CryptoService _crypto;
        private readonly JwtTokenService _jwt;
        private readonly ISmsService _smsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthRepository> _logger;

        public AuthRepository(IdentityDbContext context, CryptoService crypto, JwtTokenService jwt, ISmsService smsService, IConfiguration configuration, ILogger<AuthRepository> logger)
        {
            _context = context;
            _crypto = crypto;
            _jwt = jwt;
            _configuration = configuration;
            _logger = logger;
            _smsService = smsService;

        }

        //ثبت نام نیکوکار حقیقی
        public async Task<bool> RegisterRealDonorAsync(RealDonorDto dto, CancellationToken ct = default)
        {
            var code = new Random().Next(1000, 9999).ToString();
            _logger.LogInformation("کد تایید برای {Mobile}: {Code}", dto.Mobile, code);

            await _smsService.SendAsync(dto.Mobile, code);

            var mobile = dto.Mobile;
            var nationalCode = dto.NationalCode;
            var birthDateStr = dto.BirthDate;
            var password = dto.Password;

            if (mobile.Length != 11 || !mobile.StartsWith("09"))
                return false;
            if (nationalCode.Length != 10)
                return false;
            if (birthDateStr.Length != 10)
                return false;
            if (password.Length < 6) 
                return false;

            var now = DateTime.UtcNow;

            
            var user = await _context.UserTbls.FirstOrDefaultAsync( u  => u.Mobile == mobile, ct);
            var (hash, salt) = _crypto.HashPassword(password);

            if (user == null)
            {
                
                user = new UserTbl
                {
                    Mobile = mobile,
                    UserType = false,
                    DonorType = false,
                    OrganizationId = null,
                    IsActive = true,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    PasswordSetAtUtc = now,
                    UserRoleId = 2
                };

                await _context.UserTbls.AddAsync(user, ct);
                await _context.SaveChangesAsync(ct);
            }
            else
            {
                if (!user.IsActive) 
                    return false;

                user.PasswordHash = hash;
                user.PasswordSalt = salt;
                user.PasswordSetAtUtc = now;
                user.UserType = false;
                user.DonorType = false;
                user.OrganizationId = null;
                user.UpdatedAtUtc = now;
                user.UserRoleId = 2;

                await _context.SaveChangesAsync(ct);
            }

            var real = await _context.RealDonorTbls
                .Where(r => r.UserId == user.UserId)
                .OrderByDescending(r => r.RealId)
                .FirstOrDefaultAsync(ct);

            if (real == null)
            {
                real = new RealDonorTbl
                {
                    UserId = user.UserId,
                    NationalCode = nationalCode,
                    BirthDate = birthDateStr,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now,
                };
                await _context.RealDonorTbls.AddAsync(real, ct);

            }
            else
            {
                real.NationalCode = nationalCode;
                real.BirthDate = birthDateStr;
                real.UpdatedAtUtc = now;
            }

            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> RegisterLegalDonorAsync(LegalDonorDto dto, CancellationToken ct = default)
        {

            var code = new Random().Next(1000, 9999).ToString();
            await _smsService.SendAsync(dto.Mobile, code);

            var mobile = dto.Mobile;
            var nationalId = dto.NationalId;
            var password = dto.Password;

            if (mobile.Length != 11 || !mobile.StartsWith("09"))
                return false;
            if (nationalId.Length != 11)
                return false;
            if (password.Length < 6) 
                return false;

            var now = DateTime.UtcNow;

            var user = await _context.UserTbls.FirstOrDefaultAsync(u => u.Mobile == mobile, ct);
            var (hash, salt) = _crypto.HashPassword(password);

            if (user == null)
            {
                user = new UserTbl
                {
                    Mobile = mobile,
                    UserType = false,
                    DonorType = true,
                    OrganizationId = null,
                    IsActive = true,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now,
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    PasswordSetAtUtc = now,
                    UserRoleId = 1
                };

                await _context.UserTbls.AddAsync(user, ct);
                await _context.SaveChangesAsync(ct);
            }
            else
            {
                if (!user.IsActive)
                    return false;

                user.PasswordHash = hash;
                user.PasswordSalt = salt;
                user.PasswordSetAtUtc = now;
                user.UserType = false;
                user.DonorType = true;
                user.OrganizationId = null;
                user.UpdatedAtUtc = now;
                user.UserRoleId = 1;

                await _context.SaveChangesAsync(ct);
            }

            var legal = await _context.LegalDonorTbls
                .Where(l => l.UserId == user.UserId)
                .OrderByDescending(r => r.LegalId)
                .FirstOrDefaultAsync(ct);

            if (legal == null)
            {
                legal = new LegalDonorTbl
                {
                    UserId = user.UserId,
                    NationalId = nationalId,
                    CreatedAtUtc = now,
                    UpdatedAtUtc = now,
                };
                await _context.LegalDonorTbls.AddAsync(legal, ct);

            }
            else
            {
                legal.NationalId = nationalId;
                legal.UpdatedAtUtc = now;
            }

            await _context.SaveChangesAsync(ct);
            return true;
        }


        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto, CancellationToken ct = default)
        {
            var identifier = dto.Identifier;
            var password = dto.Password;

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
                return null;

            var now = DateTime.UtcNow;
            UserTbl? user = null;

            //چک کردن اینکه آیا کاربر سازمانی . اینجا فرض کردیم نام کاربری همون شماره موبایل هست. اگر چیز دیگه ای بود کد رو براساس اون تغییر بده
            user = await _context.UserTbls.
                Include(x => x.UserRole)
                .FirstOrDefaultAsync(u => u.Mobile == identifier && u.UserType == true, ct);

            //(اگر کارشناس نبود، چک کنیم نیکوکار حقیقی هست (با کدملی
            if (user == null)
            {
                int? userId = await _context.RealDonorTbls
                    .Where(x => x.NationalCode == identifier)
                    .Select(r => (int?)r.UserId)
                    .FirstOrDefaultAsync(ct);

                if(userId != null)
                {
                    user = await _context.UserTbls
                        .Include(x => x.UserRole)
                        .FirstOrDefaultAsync(u => u.UserId == userId.Value && u.UserType == false, ct);

                }
                
            }

            //(اگر نیکوکار حقیقی نبود، چک کنیم نیکوکار حقوقی هست (با شناسه ملی
            if (user == null)
            {
                int? userId = await _context.LegalDonorTbls
                .Where(l => l.NationalId == identifier)
                .Select(l => (int?)l.UserId)
                .FirstOrDefaultAsync(ct);

                if (userId != null)
                {
                    user = await _context.UserTbls
                        .Include(x => x.UserRole)
                        .FirstOrDefaultAsync(u => u.UserId == userId.Value && u.UserType == false, ct);
                }
            }

            //اگر کاربر پیدا نشد
            if (user == null || !user.IsActive)
                return null;

            if (user.PasswordHash == null || user.PasswordSalt == null)
                return null;

            var ok = _crypto.VerifyPassword(password, user.PasswordHash, user.PasswordSalt);
            if (!ok)
            {
                return null;
            }
            var roleName = user.UserRole?.Role ?? "Unknown";
            var roles = new List<string> { roleName };


            // ساختن توکن
            var (accessToken, expiresIn) = _jwt.CreateAccessToken(user.UserId, user.Mobile, roles);
            var refreshPlain = CryptoService.GenerateRefreshToken();
            var refreshHash = _crypto.HashRefreshToken(refreshPlain);
            var refreshExpSeconds = _jwt.RefreshExpiresInSeconds();

            await _context.RefreshTokenTbls.AddAsync(new RefreshTokenTbl
            {
                UserID = user.UserId,
                TokenHash = refreshHash,
                ExpiresAtUtc = now.AddSeconds(refreshExpSeconds),
                RevokedAtUtc = null,
                CreatedAtUtc = now,
                UserAgent = "",
                IpAddress = ""
            }, ct);

            user.UpdatedAtUtc = now;
            await _context.SaveChangesAsync(ct);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = expiresIn,
                RefreshToken = refreshPlain,
                RefreshExpiresIn = refreshExpSeconds,
                UserId = user.UserId,
                Mobile = user.Mobile,
                Roles = roles.ToArray(),
                OrganizationId = user.OrganizationId,
                UserType = user.UserType,
                DonorType = user.DonorType
            };
        }



        public async Task<AuthResponseDto?> RefreshAsync(RefreshDto dto, CancellationToken ct = default)
        {
            var refreshPlain = (dto.RefreshToken ?? "").Trim();
            if (string.IsNullOrWhiteSpace(refreshPlain))
                return null;

            var now = DateTime.UtcNow;
            var hash = _crypto.HashRefreshToken(refreshPlain);

            var tokenRow = _context.RefreshTokenTbls
                .Where(t => t.RevokedAtUtc == null && t.ExpiresAtUtc > now)
                .AsEnumerable()
                .FirstOrDefault(t => t.TokenHash.SequenceEqual(hash));

            if (tokenRow is null)
                return null;

            var user = await _context.UserTbls
                 .Include(x => x.UserRole)
                 .FirstOrDefaultAsync(u => u.UserId == tokenRow.UserID, ct);

            if (user is null || !user.IsActive)
                return null;

            tokenRow.RevokedAtUtc = now;


            var roleName = user.UserRole?.Role ?? "Unknown";
            var roles = new List<string> { roleName };

            var (accessToken, expiresIn) = _jwt.CreateAccessToken(user.UserId, user.Mobile, roles);

            var newRefreshPlain = CryptoService.GenerateRefreshToken();
            var newHash = _crypto.HashRefreshToken(newRefreshPlain);
            var refreshExpSeconds = _jwt.RefreshExpiresInSeconds();

            await _context.RefreshTokenTbls.AddAsync(new RefreshTokenTbl
            {
                UserID = user.UserId,
                TokenHash = newHash,
                ExpiresAtUtc = now.AddSeconds(refreshExpSeconds),
                RevokedAtUtc = null,
                CreatedAtUtc = now,
                UserAgent = null,
                IpAddress = null
            }, ct);

            await _context.SaveChangesAsync(ct);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = expiresIn,
                RefreshToken = newRefreshPlain,
                RefreshExpiresIn = refreshExpSeconds,
                UserId = user.UserId,
                Mobile = user.Mobile,
                Roles = roles.ToArray(),
                OrganizationId = user.OrganizationId,
                UserType = user.UserType,
                DonorType = user.DonorType
            };
        }


        public async Task<bool> LogoutAsync(RefreshDto dto, CancellationToken ct = default)
        {
            var refreshPlain = (dto.RefreshToken ?? "").Trim();
            if (string.IsNullOrWhiteSpace(refreshPlain))
                return true;

            var now = DateTime.UtcNow;
            var hash = _crypto.HashRefreshToken(refreshPlain);

            var tokenRow = _context.RefreshTokenTbls
                .Where(t => t.RevokedAtUtc == null && t.ExpiresAtUtc > now)
                .AsEnumerable()
                .FirstOrDefault(t => t.TokenHash.SequenceEqual(hash));

            if (tokenRow is null) return true;

            tokenRow.RevokedAtUtc = now;
            await _context.SaveChangesAsync(ct);
            return true;
        }


        private async Task<string?> SSOGetToken(string code)
        {
            var baseUrl = _configuration["Sso:BaseUrl"];
            var clientId = _configuration["Sso:ClientId"];
            var clientSecret = _configuration["Sso:ClientSecret"];
            var redirectUri = _configuration["Sso:RedirectUri"];

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", "Basic " + credentials);

            var body = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = code,
                ["redirect_uri"] = redirectUri,
                ["scope"] = "openid profile"
            });

            var res = await client.PostAsync($"{baseUrl}/connect/token", body);
            if (!res.IsSuccessStatusCode) return null;

            var json = JObject.Parse(await res.Content.ReadAsStringAsync());
            return json["access_token"]?.ToString();
        }

        public async Task<AuthResponseDto?> SSOLoginAsync(string code, CancellationToken ct = default)
        {
            try
            {
                // گرفتن token
                var token = await SSOGetToken(code);
                if (token == null) return null;

                // گرفتن اطلاعات کاربر
                var baseUrl = _configuration["Sso:BaseUrl"];
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create($"{baseUrl}/account/userinfo");
                request.Headers.Add("Authorization", "Bearer " + token);
                request.Method = "GET";

                var response = await request.GetResponseAsync();
                var result = new StreamReader(response.GetResponseStream()).ReadToEnd();
                JObject jo = JObject.Parse(result);

                var mobile = jo["mobile"]?.ToString() ?? "";
                var nationalCode = jo["nationalCode"]?.ToString() ?? "";
                var firstName = jo["firstName"]?.ToString() ?? "";
                var lastName = jo["lastName"]?.ToString() ?? "";
                var birthDate = jo["birthDate"]?.ToString() ?? "";

                _logger.LogInformation("OrganizationAreaCharts: {Charts}",jo["OrganizationAreaCharts"]?.ToString());
                var now = DateTime.UtcNow;
                var user = await _context.UserTbls.Include(x => x.UserRole).FirstOrDefaultAsync(u => u.Mobile == mobile, ct);

                if (user == null)
                {
                    user = new UserTbl
                    {
                        Mobile = mobile,
                        UserType = true,
                        DonorType = false,
                        IsActive = true,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                        PasswordHash = Array.Empty<byte>(),
                        PasswordSalt = Array.Empty<byte>(),
                        UserRoleId = 4
                    };
                    await _context.UserTbls.AddAsync(user, ct);
                    await _context.SaveChangesAsync(ct);
                }
                else if (!user.IsActive)
                {
                    return null;
                }

                var roleName = user.UserRole?.Role ?? "Unknown";
                var roles = new List<string> { roleName };

                var (accessToken, expiresIn) = _jwt.CreateAccessToken(
                    user.UserId, user.Mobile, roles);
                var refreshPlain = CryptoService.GenerateRefreshToken();
                var refreshHash = _crypto.HashRefreshToken(refreshPlain);
                var refreshExpSeconds = _jwt.RefreshExpiresInSeconds();

                await _context.RefreshTokenTbls.AddAsync(new RefreshTokenTbl
                {
                    UserID = user.UserId,
                    TokenHash = refreshHash,
                    ExpiresAtUtc = now.AddSeconds(refreshExpSeconds),
                    CreatedAtUtc = now,
                    UserAgent = "",
                    IpAddress = ""
                }, ct);

                await _context.SaveChangesAsync(ct);

                return new AuthResponseDto
                {
                    AccessToken = accessToken,
                    ExpiresIn = expiresIn,
                    RefreshToken = refreshPlain,
                    RefreshExpiresIn = refreshExpSeconds,
                    UserId = user.UserId,
                    Mobile = user.Mobile,
                    Roles = roles.ToArray(),
                    UserType = user.UserType,
                    DonorType = user.DonorType
                };
            }
            catch (Exception e)
            {
                _logger.LogError(e, "SSO login failed");
                return null;
            }
        }


    }
}
