using System.Fabric;
using Microsoft.ServiceFabric.Data.Collections;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Remoting.Runtime;
using Microsoft.ServiceFabric.Services.Runtime;

namespace ServiceFabricExample;

/// <summary>
/// Counts the visits for every name together, in a reliable dictionary.
/// </summary>
public class TotalsService(StatefulServiceContext context, ServiceInfo serviceInfo)
    : StatefulService(context), ITotalsService
{
    public async Task<Visit> RecordVisitAsync()
    {
        var totals = await StateManager.GetOrAddAsync<IReliableDictionary<string, int>>("totals");
        using var transaction = StateManager.CreateTransaction();
        var count = await totals.AddOrUpdateAsync(transaction, "visits", 1, (_, current) => current + 1);
        await transaction.CommitAsync();
        return new Visit { Count = count, ServedBy = serviceInfo.ToString() };
    }

    protected override IEnumerable<ServiceReplicaListener> CreateServiceReplicaListeners()
    {
        return this.CreateServiceRemotingReplicaListeners();
    }
}
