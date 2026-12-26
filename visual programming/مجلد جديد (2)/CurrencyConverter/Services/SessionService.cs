using CurrencyConverter.Interfaces;

namespace CurrencyConverter.Services
{
    /// <summary>جلسة المستخدم: التحقق من الدخول، والمفضلة تُمسح عند الخروج.</summary>
    public class SessionService : IAuthenticator
    {
        private const string ValidUser = "Admin";
        private const string ValidPassword = "123";

        private readonly FavoritesService _favorites = new FavoritesService();
        private string _currentUser;

        public string CurrentUser { get { return _currentUser; } }
        public bool IsLoggedIn { get { return _currentUser != null; } }
        public FavoritesService Favorites { get { return _favorites; } }

        public bool Login(string userName, string password)
        {
            bool ok = (userName ?? string.Empty).Trim() == ValidUser && password == ValidPassword;
            _currentUser = ok ? ValidUser : null;
            return ok;
        }

        public void Logout()
        {
            _currentUser = null;
            _favorites.Clear();
        }
    }
}
