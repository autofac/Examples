using Microsoft.ServiceFabric.Actors;
using Microsoft.ServiceFabric.Actors.Runtime;

namespace ServiceFabricExample;

/// <summary>
/// Counts the visits for one name, with one actor per name.
/// </summary>
[StatePersistence(StatePersistence.Persisted)]
public class CounterActor(ActorService actorService, ActorId actorId, ServiceInfo serviceInfo)
    : Actor(actorService, actorId), ICounterActor
{
    public async Task<Visit> IncrementAsync()
    {
        var count = await StateManager.AddOrUpdateStateAsync("count", 1, (_, current) => current + 1);
        return new Visit { Count = count, ServedBy = serviceInfo.ToString() };
    }
}
