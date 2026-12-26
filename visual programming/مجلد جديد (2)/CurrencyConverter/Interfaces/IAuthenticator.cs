namespace CurrencyConverter.Interfaces
{
    /// <summary>واجهة التحقق من بيانات الدخول.</summary>
    public interface IAuthenticator
    {
        bool Login(string userName, string password);
        void Logout();
        bool IsLoggedIn { get; }
        string CurrentUser { get; }
    }
}
