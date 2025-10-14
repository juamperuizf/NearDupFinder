using System.Threading.Tasks;

namespace NearDupFinderUI.Data;
using System;
using System.Threading.Tasks;


public class AuthService
{
    private readonly SessionLogic _session;


    public AuthService(SessionLogic session)
    {
        _session = session;
    }


    public event Action? OnLoginChanged;


    public async Task LoginAsync(string email)
    {
        await _session.SetCurrentUserAsync(email);
        OnLoginChanged?.Invoke();
    }


    public async Task LogoutAsync()
    {
        await _session.LogoutAsync();
        OnLoginChanged?.Invoke();
    }


    public async Task<bool> IsLoggedInAsync()
    {
        return await _session.IsUserActiveAsync();
    }
}
