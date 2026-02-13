namespace TaskFlow.Application.Common.Interfaces;

/// <summary>
/// Service to get information about the currently authenticated user.
///
/// INTERVIEW CONCEPT: Service abstraction
/// - Abstracts HttpContext access from business logic
/// - Makes code testable (can mock this in tests)
/// - Implementation is in Infrastructure/API layer
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? UserName { get; }
    bool IsAuthenticated { get; }
}
