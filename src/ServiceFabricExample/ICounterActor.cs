using Microsoft.ServiceFabric.Actors;

namespace ServiceFabricExample;

public interface ICounterActor : IActor
{
    Task<Visit> IncrementAsync();
}
