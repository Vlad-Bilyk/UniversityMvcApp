namespace Model.DTOs;

/// <summary>
/// Represents the result of a delete operation.
/// </summary>
/// <param name="IsSuccess">Indicates whether the operation was successful.</param>
/// <param name="ErrorMessage">Error message if the operation failed; otherwise null.</param>
public record DeleteResult(bool IsSuccess, string? ErrorMessage);
