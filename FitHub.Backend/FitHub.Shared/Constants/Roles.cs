namespace FitHub.Shared.Constants;

public static class RoleIds
{
    public const int User = 1;
    public const int Manager = 2;
    public const int Admin = 3;
}

public static class RoleNames
{
    public const string Employee = "Employee";
    public const string Manager = "Manager";
    public const string Admin = "Admin";

    public static string FromId(int roleId) => roleId switch
    {
        RoleIds.Admin => Admin,
        RoleIds.Manager => Manager,
        _ => Employee
    };
}
