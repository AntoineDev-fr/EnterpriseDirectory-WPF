namespace ASPNET1.Services
{
    public interface ILoginRedirectService
    {
        string GetRedirectUrl(bool isAuthenticated);
    }
}
