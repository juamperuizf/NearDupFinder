using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Threading.Tasks;


namespace NearDupFinderUI.Data
{
    public class SessionLogic
    {
        private readonly ProtectedLocalStorage _localStorage;
        private const string CURRENT_USER_KEY = "currentUserEmail";


        public SessionLogic(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }


        public async Task<bool> IsUserActiveAsync()
        {
            var result = await _localStorage.GetAsync<string>(CURRENT_USER_KEY);
            return result.Success && !string.IsNullOrEmpty(result.Value);
        }

        
        public async Task<string?> GetCurrentUserAsync()
        {
            var result = await _localStorage.GetAsync<string>(CURRENT_USER_KEY);
            return result.Success ? result.Value : null;
        }


        public async Task SetCurrentUserAsync(string email)
        {
            await _localStorage.SetAsync(CURRENT_USER_KEY, email);
        }


        public async Task LogoutAsync()
        {
            await _localStorage.DeleteAsync(CURRENT_USER_KEY);
        }
    }
}