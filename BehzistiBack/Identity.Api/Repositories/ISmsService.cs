namespace Identity.Api.Repositories
{
    public interface ISmsService
    {
        Task SendAsync(string mobile, string code);
    }
}
