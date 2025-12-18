using Microsoft.AspNetCore.Http;

namespace ASPNET1.Services
{
    public class LoginRedirectService : ILoginRedirectService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginRedirectService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetRedirectUrl(bool isAuthenticated)
        {
            if (!isAuthenticated)
                return "/Identity/Account/Login"; // Si pas connecté

            // Si déjà connecté → vers la page principale (ex: /Students)
            return "/Students";
        }
    }
}
