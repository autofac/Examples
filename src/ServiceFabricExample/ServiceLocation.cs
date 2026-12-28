using System.Fabric;

namespace ServiceFabricExample;

/// <summary>
/// Describes the service instance that handled a call. It needs the
/// <see cref="ServiceContext"/>, which only exists inside a service's own
/// lifetime scope.
/// </summary>
public class ServiceLocation(ServiceContext context)
{
    public override string ToString() => $"{context.ServiceName} on {context.NodeContext.NodeName}";
}
