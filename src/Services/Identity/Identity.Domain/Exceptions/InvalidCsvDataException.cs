using Shared.Exceptions;

namespace Identity.Domain.Exceptions;

/// <summary>
/// Exception thrown when CSV data is invalid or malformed
/// </summary>
public class InvalidCsvDataException : DomainException
{
    public InvalidCsvDataException(string reason)
        : base(
            $"Invalid CSV data: {reason}",
            "INVALID_CSV_DATA"
        )
    {
    }

    public InvalidCsvDataException(int rowNumber, string reason)
        : base(
            $"Invalid CSV data at row {rowNumber}: {reason}",
            "INVALID_CSV_DATA"
        )
    {
    }
}
