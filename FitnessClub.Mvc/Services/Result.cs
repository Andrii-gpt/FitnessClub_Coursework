namespace FitnessClub.Mvc.Services;

public sealed class Result
{
    private Result(bool succeeded, string? error, string? field)
    {
        Succeeded = succeeded;
        Error = error;
        Field = field;
    }

    public bool Succeeded { get; }
    public string? Error { get; }
    public string? Field { get; }

    public static Result Ok() => new(true, null, null);

    public static Result Fail(string error, string? field = null) => new(false, error, field);
}
