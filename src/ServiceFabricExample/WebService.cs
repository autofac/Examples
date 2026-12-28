using System.Fabric;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.ServiceFabric.Actors;
using Microsoft.ServiceFabric.Actors.Client;
using Microsoft.ServiceFabric.Services.Communication.AspNetCore;
using Microsoft.ServiceFabric.Services.Communication.Runtime;
using Microsoft.ServiceFabric.Services.Remoting.Client;
using Microsoft.ServiceFabric.Services.Runtime;

namespace ServiceFabricExample;

/// <summary>
/// An ASP.NET Core front end that records each visit with the actor and the
/// stateful service.
/// </summary>
public class WebService(StatelessServiceContext context, ILifetimeScope scope) : StatelessService(context)
{
    protected override IEnumerable<ServiceInstanceListener> CreateServiceInstanceListeners()
    {
        return
        [
            new ServiceInstanceListener(serviceContext =>
                new KestrelCommunicationListener(serviceContext, "WebEndpoint", CreateWebApplication)),
        ];
    }

    private WebApplication CreateWebApplication(string url, AspNetCoreCommunicationListener listener)
    {
        var builder = WebApplication.CreateBuilder();

        // The injected scope is this service's own lifetime scope, so rooting
        // ASP.NET Core in a child of it lets endpoints resolve anything that
        // depends on the ServiceContext.
        builder.Host.UseServiceProviderFactory(new AutofacChildLifetimeScopeServiceProviderFactory(scope));

        builder.WebHost
            .UseKestrel()
            .UseServiceFabricIntegration(listener, ServiceFabricIntegrationOptions.None)
            .UseUrls(url);

        // Picks up the FabricTelemetryInitializer registered in Program.
        builder.Services.AddApplicationInsightsTelemetry();

        var app = builder.Build();
        app.MapGet("/visit/{name}", VisitAsync);
        return app;
    }

    private async Task<object> VisitAsync(string name, ServiceInfo serviceInfo)
    {
        var applicationName = Context.CodePackageActivationContext.ApplicationName;

        var counter = ActorProxy.Create<ICounterActor>(new ActorId(name), new Uri($"{applicationName}/CounterActorService"));
        var totals = ServiceProxy.Create<ITotalsService>(new Uri($"{applicationName}/TotalsService"));

        var visit = await counter.IncrementAsync();
        var total = await totals.RecordVisitAsync();

        return new
        {
            name,
            visits = visit.Count,
            totalVisits = total.Count,
            web = serviceInfo.ToString(),
            counter = visit.ServedBy,
            totals = total.ServedBy,
        };
    }
}
