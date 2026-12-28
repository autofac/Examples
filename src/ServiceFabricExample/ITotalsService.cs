using Microsoft.ServiceFabric.Services.Remoting;

namespace ServiceFabricExample;

public interface ITotalsService : IService
{
    Task<Visit> RecordVisitAsync();
}
