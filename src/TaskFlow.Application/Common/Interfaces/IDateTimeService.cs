namespace TaskFlow.Application.Common.Interfaces;

/// <summary>
/// Service abstraction for date/time - makes code testable.
///
/// INTERVIEW CONCEPT: Why abstract DateTime?
/// - DateTime.Now is not testable (changes every call)
/// - With this interface, you can:
///   1. Mock specific dates in tests
///   2. Test edge cases (midnight, end of month, leap years)
///   3. Ensure consistent time across distributed systems
/// </summary>
public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
