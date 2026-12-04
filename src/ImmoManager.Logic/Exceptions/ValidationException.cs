namespace ImmoManager.Logic.Exceptions;

/// <summary>
/// Fachliche Ausnahme bei Verletzung von Validierungsregeln.
/// </summary>
public sealed class ValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base(string.Join(Environment.NewLine, errors))
    {
        Errors = errors.ToList();
    }

    public ValidationException(string error)
        : this([error])
    {
    }
}
