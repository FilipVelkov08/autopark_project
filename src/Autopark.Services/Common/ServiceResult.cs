namespace Autopark.Services.Common;

/// <summary>
/// Резултат от операция в слоя Services: успех или грешка с обяснение на български.
/// FieldName казва към кое поле от формата се отнася грешката (null = обща грешка).
/// Така услугата не знае нищо за уеб формите, а контролерът показва грешката на правилното място.
/// </summary>
public class ServiceResult
{
    public bool Succeeded { get; private init; }
    public string? ErrorMessage { get; private init; }
    public string? FieldName { get; private init; }

    /// <summary>Id на създадения запис (при добавяне).</summary>
    public int? Id { get; private init; }

    public static ServiceResult Success(int? id = null) => new() { Succeeded = true, Id = id };

    public static ServiceResult Failure(string message, string? fieldName = null) =>
        new() { Succeeded = false, ErrorMessage = message, FieldName = fieldName };
}
