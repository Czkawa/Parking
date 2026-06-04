namespace AppCore.Authorization;

public enum AppPolicies
{
    AdminOnly,
    RegisteredUser,
    ActiveUser
}

public static class AppPoliciesExtensions
{
    public static string Name(this AppPolicies policy)
    {
        return policy.ToString();
    }
}