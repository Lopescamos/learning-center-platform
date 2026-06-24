using pc27426u20241d958.API.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace pc27426u20241d958.API.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}