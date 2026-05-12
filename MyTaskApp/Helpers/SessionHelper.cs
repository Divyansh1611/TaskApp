
namespace MyTaskApp.Helpers;

public static class SessionHelper
{
    // ─────────────────────────────────────────────
    // KEYS — Session mein store karne ke liye names
    //
    // String directly likhne ki jagah constants use
    // karo — ek jagah change karo sab change ho jaaye
    // ─────────────────────────────────────────────
    private const string KEY_USER_ID = "UserId";
    private const string KEY_USER_NAME = "UserName";
    private const string KEY_USER_EMAIL = "UserEmail";

    // ─────────────────────────────────────────────
    // WRITE METHODS — Session mein data save karo
    // Login ke waqt yeh call honge
    // ─────────────────────────────────────────────

    public static void SetUserId(ISession session, int userId)
    {
        // int store karne ke liye SetInt32
        session.SetInt32(KEY_USER_ID, userId);
    }

    public static void SetUserName(ISession session, string name)
    {
        // string store karne ke liye SetString
        session.SetString(KEY_USER_NAME, name);
    }

    public static void SetUserEmail(ISession session, string email)
    {
        session.SetString(KEY_USER_EMAIL, email);
    }

    // ─────────────────────────────────────────────
    // READ METHODS — Session se data nikalo
    // Har request pe yeh call honge
    // ─────────────────────────────────────────────

    public static int? GetUserId(ISession session)
    {
        // int? → nullable int
        // Session mein nahi hai toh null milega
        return session.GetInt32(KEY_USER_ID);
    }

    public static string? GetUserName(ISession session)
    {
        return session.GetString(KEY_USER_NAME);
    }

    public static string? GetUserEmail(ISession session)
    {
        return session.GetString(KEY_USER_EMAIL);
    }

    // ─────────────────────────────────────────────
    // CHECK — Logged in hai ya nahi?
    // Controller mein guard lagane ke liye
    // ─────────────────────────────────────────────
    public static bool IsLoggedIn(ISession session)
    {
        // UserId session mein hai → logged in ✅
        // UserId nahi hai → logged out ❌
        return session.GetInt32(KEY_USER_ID).HasValue;
    }

    // ─────────────────────────────────────────────
    // CLEAR — Logout ke waqt
    // SQL Server ke Sessions table se bhi
    // automatically delete ho jaayega
    // ─────────────────────────────────────────────
    public static void ClearSession(ISession session)
    {
        session.Clear();
    }
}
