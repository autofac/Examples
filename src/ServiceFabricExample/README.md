# ServiceFabricExample

An ASP.NET Core stateless service, a stateful service, and an actor resolved from one Autofac container, sharing a component that depends on the `ServiceContext` each service gets from Service Fabric.

Packages: [`Autofac.ServiceFabric`](https://github.com/autofac/Autofac.ServiceFabric), [`Autofac.Extensions.DependencyInjection`](https://github.com/autofac/Autofac.Extensions.DependencyInjection)

`dotnet publish src/ServiceFabricExample` builds the application package into `artifacts/ServiceFabricExample` on any OS. Running it needs a Windows Service Fabric cluster, such as the [local development cluster](https://learn.microsoft.com/azure/service-fabric/service-fabric-get-started), because Linux clusters run .NET 10 only from Service Fabric 12. Deploy it with [`sfctl`](https://learn.microsoft.com/azure/service-fabric/service-fabric-cli), passing the `ImageStoreConnectionString` from `sfctl cluster manifest` as the image store:

```powershell
pip install sfctl "setuptools<81"
sfctl cluster select --endpoint http://localhost:19080
sfctl application upload --path artifacts/ServiceFabricExample --imagestore-string <image store>
sfctl application provision --application-type-build-path ServiceFabricExample
sfctl application create --app-name fabric:/ServiceFabricExample --app-type ServiceFabricExampleType --app-version 1.0.0 --parameters '{"ReplicaSetSize": "1"}'
```

Then browse to <http://localhost:8080/visit/you> a few times. The actor counts visits per name, the stateful service counts them all, and each reports the service that handled it.

`PackageRoot/ServiceManifest.xml` and `PackageRoot/Config/Settings.xml` hold the actor service entries that `FabActUtil` from `Microsoft.ServiceFabric.Actors` generates. Visual Studio regenerates them on build; elsewhere, keep them in step with the actor by hand.

See [Service Fabric](https://autofac.readthedocs.io/en/latest/integration/servicefabric.html) for the documentation this example follows.
