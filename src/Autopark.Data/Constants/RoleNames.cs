namespace Autopark.Data.Constants;

/// <summary>
/// Имената на трите роли в системата. Държим ги на едно място като константи,
/// за да не пишем текст на ръка в [Authorize(Roles = ...)] и да не сбъркаме буква.
/// </summary>
public static class RoleNames
{
    public const string Employee = "Employee";
    public const string FleetManager = "FleetManager";
    public const string Administrator = "Administrator";

    public static readonly string[] All = { Employee, FleetManager, Administrator };

    /// <summary>Името на ролята на български – за показване в интерфейса.</summary>
    public static string ToBulgarian(string role) => role switch
    {
        Employee => "Служител",
        FleetManager => "Мениджър на автопарка",
        Administrator => "Администратор",
        _ => role
    };
}
