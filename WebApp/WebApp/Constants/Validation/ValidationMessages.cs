namespace WebApp.Constants.Validation;

public static class ValidationMessages
{
    public static string Required(string field) => $"{field} is required";
    public static string MinLength(string field, int min) => $"{field} must be at least {min} characters long";
    public static string MaxLength(string field, int max) => $"{field} cannot exceed {max} characters";
    public static string LengthBetween(string field, int min, int max) => $"{field} must be between {min} and {max} characters";
    public static string SelectField(string field) => $"Please select a {field}";
    public static string UnknownEntity(string entityName) => $"Unknown {entityName}";
    public static string Invalid(string entity) => $"Invalid {entity}";
    public static string Successful(string action) => $"{action} successful";
    public static string Failed(string action, string? reason = null) =>
        $"{action} failed{(string.IsNullOrWhiteSpace(reason) ? "" : $": {reason}")}";
}