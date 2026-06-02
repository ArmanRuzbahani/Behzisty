namespace Identity.Api.Dtos.Auth;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = default!;
    public int ExpiresIn { get; set; }

    public string RefreshToken { get; set; } = default!;
    public int RefreshExpiresIn { get; set; }

    public int UserId { get; set; }
    public string Mobile { get; set; } = default!;
    public string[] Roles { get; set; } = Array.Empty<string>();

    public int? OrganizationId { get; set; }
    public bool UserType { get; set; }
    public bool? DonorType { get; set; }
}
