namespace MRP_Schauer.BusinessLogic;

internal static class CredentialRules
{
    private const int MinUsernameLength = 3;
    private const int MaxUsernameLength = 50;
    private const int MinPasswordLength = 8;

    public static bool IsValidUsername(string? username)
    {
        return !string.IsNullOrWhiteSpace(username) && username.Length >= MinUsernameLength && username.Length <= MaxUsernameLength;
    }

    public static bool IsValidPassword(string? password)
    {
        return password != null && password.Length >= MinPasswordLength;
    }
}
