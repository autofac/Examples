using System.Fabric;
using Autofac;
using Autofac.Integration.ServiceFabric;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.ApplicationInsights.ServiceFabric;
using ServiceFabricExample;

var builder = new ContainerBuilder();

// Service Fabric creates a lifetime scope tagged "ServiceFabric" for each
// service and actor, and registers its ServiceContext there. Anything that
// depends on the context has to live in that scope; SingleInstance would root
// it in the container, where there is no ServiceContext to inject.
builder.RegisterType<ServiceLocation>()
    .InstancePerMatchingLifetimeScope("ServiceFabric");

// The configuration action runs as each service and actor scope is built, for
// registrations that can only be made once the ServiceContext exists.
builder.RegisterServiceFabricSupport(configurationAction: scopeBuilder =>
    scopeBuilder.Register(c => FabricTelemetryInitializerExtension.CreateFabricTelemetryInitializer(c.Resolve<ServiceContext>()))
        .As<ITelemetryInitializer>()
        .SingleInstance());

// Each service type name matches a ServiceTypeName in ServiceManifest.xml.
// The actor's type name comes from the class name: CounterActorServiceType.
builder.RegisterStatelessService<WebService>("WebServiceType");
builder.RegisterStatefulService<TotalsService>("TotalsServiceType");
builder.RegisterActor<CounterActor>();

// Building the container registers the services with Service Fabric. Keep it
// alive for as long as the process runs.
using var container = builder.Build();
Thread.Sleep(Timeout.Infinite);
