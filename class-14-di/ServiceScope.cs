namespace learning_di_v2;

public interface IServiceScope : IDisposable
{
    ServiceProvider ServiceProvider { get; }
}

public class ServiceScope : IServiceScope
{
    private readonly ServiceProvider _serviceProvider;

    public ServiceScope(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ServiceProvider ServiceProvider => _serviceProvider;

    public void Dispose()
    {
        _serviceProvider.DisposeScopedInstances();
    }
}
