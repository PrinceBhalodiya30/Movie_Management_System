namespace MovieMangementFrontend.Helpers;

public class SessionHelper
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public void SaveToken(string token) => Session.SetString("JWTToken", token);
    public string? GetToken() => Session.GetString("JWTToken");

    public void SaveUserRole(string role) => Session.SetString("UserRole", role);
    public string? GetUserRole() => Session.GetString("UserRole");

    public void SaveUserId(int userId) => Session.SetInt32("UserId", userId);
    public int? GetUserId() => Session.GetInt32("UserId");

    public void SaveFullName(string fullName) => Session.SetString("FullName", fullName);
    public string? GetFullName() => Session.GetString("FullName");

    public void ClearSession() => Session.Clear();
}