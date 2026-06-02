namespace Identity.Api.DTO
{
    public class LoginDto
    {
        public string Identifier { get; set; } = default!; 
        public string Password { get; set; } = default!;
    }
}
