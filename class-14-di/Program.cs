using learning_di_v2;

// var notificationService = ObjectFactory.GetRequiredService<NotificationService>();

var services = new CustomServiceCollection();

services.AddTransient<ITransientService, TransientService>();
services.AddScoped<IScopedService, ScopedService>();
services.AddSingleton<ISingletonService, SingletonService>();

var serviceProvider = services.BuildServiceProvider();

var transientService1 = serviceProvider.GetRequiredService<ITransientService>();
Console.WriteLine($"Transient Service ID: {transientService1.Id}");
var transientService2 = serviceProvider.GetRequiredService<ITransientService>();
Console.WriteLine($"Transient Service ID: {transientService2.Id}");

Console.WriteLine();

using (var scope = serviceProvider.CreateScope())
{
    var scopedService1 = scope.ServiceProvider.GetRequiredService<IScopedService>();
    Console.WriteLine($"Scoped Service ID: {scopedService1.Id}");
    var scopedService2 = scope.ServiceProvider.GetRequiredService<IScopedService>();
    Console.WriteLine($"Scoped Service ID: {scopedService2.Id}");
}

using (var scope = serviceProvider.CreateScope())
{
    var scopedService1 = scope.ServiceProvider.GetRequiredService<IScopedService>();
    Console.WriteLine($"Scoped Service ID: {scopedService1.Id}");
    var scopedService2 = scope.ServiceProvider.GetRequiredService<IScopedService>();
    Console.WriteLine($"Scoped Service ID: {scopedService2.Id}");

    var singletonService3 = serviceProvider.GetRequiredService<ISingletonService>();
    Console.WriteLine($"Singleton Service ID: {singletonService3.Id}");
}

Console.WriteLine();

var singletonService1 = serviceProvider.GetRequiredService<ISingletonService>();
Console.WriteLine($"Singleton Service ID: {singletonService1.Id}");
var singletonService2 = serviceProvider.GetRequiredService<ISingletonService>();
Console.WriteLine($"Singleton Service ID: {singletonService2.Id}");