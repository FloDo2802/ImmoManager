namespace ImmoManager.Logic.Validation;

public sealed class ValidationResult
{
    public IReadOnlyList<string> Errors { get; }

    public bool IsValid => Errors.Count == 0;

    public ValidationResult(IEnumerable<string> errors)
    {
        Errors = errors.ToList();
    }

    public static ValidationResult Success() => new([]);
}
