namespace TaskFlow.Domain.Common;

/// <summary>
/// Entity with full audit trail - CRITICAL for fintech/regulated industries.
///
/// INTERVIEW TALKING POINTS:
/// 1. Why audit? Regulatory compliance (SOX, GDPR, PCI-DSS)
/// 2. CreatedBy/ModifiedBy tracks WHO made changes
/// 3. These fields are set by Infrastructure layer (not domain)
/// 4. Immutable audit trail - never delete, only soft-delete
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public string? CreatedBy { get; set; }
    public string? LastModifiedBy { get; set; }
}

public abstract class AuditableEntity<TId> : BaseEntity<TId> where TId : notnull
{
    public string? CreatedBy { get; set; }
    public string? LastModifiedBy { get; set; }
}
