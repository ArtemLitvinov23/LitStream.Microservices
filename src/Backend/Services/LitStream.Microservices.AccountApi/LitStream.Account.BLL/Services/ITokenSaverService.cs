
namespace LitApp.Account.BLL.Services
{
    public interface ITokenSaverService
    {
        static string SavedToken { get; set; }

        public string GetToken();

        public void SetToken(string token);
    }
}
