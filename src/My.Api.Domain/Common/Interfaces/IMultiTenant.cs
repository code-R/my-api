namespace My.Api.Domain.Common.Interfaces;

/// <summary>
/// Interface for entities that belong to a specific tenant in a multi-tenant system.
/// </summary>
public interface IMultiTenant
{
    int TenantId { get; set; }
}
