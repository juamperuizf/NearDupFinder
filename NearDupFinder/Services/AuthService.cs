namespace Services;

public class AuthService
{
        public bool IsLoggedIn { get; private set; } = false;
        public string? LoggedUserEmail { get; private set; }

        
        public void Login(string email)
        {
            IsLoggedIn = true;
            LoggedUserEmail = email;
        }

        public void Logout()
        {
            IsLoggedIn = false;
            LoggedUserEmail = null;
        }
        
}
