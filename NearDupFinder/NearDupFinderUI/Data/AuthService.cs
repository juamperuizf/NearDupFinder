using System.Threading.Tasks;
using Services;
using Services.DTOs;

namespace NearDupFinderUI.Data;
using System;
using System.Threading.Tasks;


public class AuthService
{
    private readonly SessionLogic _session;
    private readonly UserService _service;
    private UserDto? _currentUser;


    public AuthService(SessionLogic session, UserService service)
    {
        _session = session;
        _service = service;
    }


    public event Action? OnLoginChanged;


    public async Task LoginAsync(string email)
    {
        var user = _service.SearchUser(email);
        if (user == null)
            throw new Exception ("Usuario no existe");
        _currentUser = UserDto.ToDto(user);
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

    public async Task<bool> IsAdminAsync()
    {
        return _currentUser?.IsAdmin ?? false;
    }
    public async Task<bool> IsSupervisorAsync()
    {
        return _currentUser?.IsSupervisor ?? false;
    }
    public async Task<bool> IsOperatorAsync()
    {
        return _currentUser?.IsOperator ?? false;
    }

}
