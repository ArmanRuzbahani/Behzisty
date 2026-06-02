namespace Identity.Api.DTO
{
    public class VerifyOtpDto
    {
        public string Mobile { get; set; } = default!;
        public string Code { get; set; } = default!;
    }
}
