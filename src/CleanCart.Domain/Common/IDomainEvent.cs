using MediatR;

namespace CleanCart.Domain.Common;

/// <summary>
/// Marker interface for domain events. Implements MediatR's INotification
/// so events can be dispatched via the mediator pipeline.
/// </summary>
public interface IDomainEvent : INotification { }
