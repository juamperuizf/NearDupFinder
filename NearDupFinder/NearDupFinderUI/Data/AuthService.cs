using Microsoft.AspNetCore.Components;
using Services;
using Services.DTOs;
namespace NearDupFinderUI.Data;

public class AuthService
{
    private readonly SessionLogic _session;
    private readonly UserService _service;
    public UserDto? _currentUser;
    private readonly NavigationManager _navigation;
    public bool IsLogged => _currentUser != null;
    public event Action? OnChange;
    
    public AuthService(SessionLogic session, UserService service,NavigationManager navigation)
    {
        _session = session;
        _service = service;
        _navigation = navigation;
    }

    public async Task InitializeAsync()
    {
        var email = await _session.GetCurrentUserAsync();
        if (!string.IsNullOrEmpty(email))
        {
            var user = _service.SearchUser(email);
            _currentUser = UserDto.ToDto(user);
            NotifyStateChanged();
        }
    }

    public async Task LoginAsync(string email)
    {
        var user = _service.SearchUser(email);
        if (user == null)
            throw new Exception("User does not exist.");
        _currentUser = UserDto.ToDto(user);
        await _session.SetCurrentUserAsync(email);
        NotifyStateChanged();
}

    public async Task LogoutAsync()
    {
        await _session.LogoutAsync();
        _currentUser = null;
        NotifyStateChanged();
        _navigation.NavigateTo("/Login", forceLoad: true);
    }

    public bool IsAdmin()
    {
        return _currentUser?.IsAdmin ?? false;
    }
    
    public bool IsSupervisor()
    {
        return _currentUser?.IsSupervisor ?? false;
    }
    
    public bool IsOperator()
    {
        return _currentUser?.IsOperator ?? false;
    }
    
    private void NotifyStateChanged() => OnChange?.Invoke();
}

