
using Azure;
using Microsoft.AspNetCore.Http;

namespace LitApp.Account.BLL.Services
{
    public class TokenSaverService : ITokenSaverService
    {
        public string? SavedToken { get; private set; }
        private readonly IHttpContextAccessor _httpContextAccessor;
        public TokenSaverService(IHttpContextAccessor httpContextAccessor) =>
            _httpContextAccessor = httpContextAccessor;

        public string GetToken()
        {
            if (SavedToken == null && _httpContextAccessor.HttpContext != null)
            {
                var token = _httpContextAccessor.HttpContext.Request.Cookies["token"];

                SavedToken = token ?? null;
            }

            return SavedToken;
        }

        public void SetToken(string token)
        {
            var httpRequsetCookies = _httpContextAccessor.HttpContext.Request.Cookies;
            var httpResponseCookies = _httpContextAccessor.HttpContext.Response.Cookies;
            if (httpRequsetCookies.ContainsKey("token"))
            {
                httpResponseCookies.Delete("token");

                httpResponseCookies.Append("token", token);
            }
            else
            {
                httpResponseCookies.Append("token", token);
            }
            SavedToken = token;
        }

    }
}
