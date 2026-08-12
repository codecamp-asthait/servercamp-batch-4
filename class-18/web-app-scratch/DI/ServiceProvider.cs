namespace web_app_scratch.DI;

public enum ServiceLifetime
{
    Singleton,
    Scoped,
    Transient
}

public class ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
{
    public Type ServiceType { get; } = serviceType;
    public Type ImplementationType { get; } = implementationType;
    public ServiceLifetime Lifetime { get; set; } = lifetime;
    internal object? SingletonInstance { get; set; }
    internal object SingletonLock { get; } = new();
}

public class ServiceProvider
{
    private readonly IReadOnlyList<ServiceDescriptor> _services;
    private readonly Dictionary<Type, object>? _scopedCache;
    private readonly Lock _lock = new();

    public ServiceProvider(IReadOnlyList<ServiceDescriptor> services)
    {
        _services = services;
    }

    private ServiceProvider(IReadOnlyList<ServiceDescriptor> services, bool isScope)
    {
        _services = services;
        if (isScope)
            _scopedCache = new Dictionary<Type, object>();
    }

    public T GetRequiredService<T>() => (T)GetService(typeof(T));

    public object GetService(Type serviceType)
    {
        var descriptor = _services.FirstOrDefault(x => x.ServiceType == serviceType)
                         ?? throw new Exception($"Service {serviceType.Name} isn'nt registered");

        return descriptor.Lifetime switch
        {
            ServiceLifetime.Transient => CreateInstance(descriptor.ImplementationType),
            ServiceLifetime.Singleton => GetSingletonInstance(descriptor),
            ServiceLifetime.Scoped => GetScopedInstance(descriptor),
            _ => throw new Exception("Unknown lifetime")
        };
    }

    public IServiceScope CreateScope()
    {
        var scopeProvider = new ServiceProvider(_services, isScope: true);
        return new ServiceScope(scopeProvider);
    }

    private object GetSingletonInstance(ServiceDescriptor descriptor)
    {
        lock (descriptor.SingletonLock)
        {
            descriptor.SingletonInstance ??= CreateInstance(descriptor.ImplementationType);
            return descriptor.SingletonInstance;
        }
    }

    private object GetScopedInstance(ServiceDescriptor descriptor)
    {
        if (_scopedCache == null)
            throw new InvalidOperationException("Cannot resolve scoped service from root provider");

        lock (_lock)
        {
            if (_scopedCache.TryGetValue(descriptor.ServiceType, out var instance)) return instance;
            instance = CreateInstance(descriptor.ImplementationType);
            _scopedCache[descriptor.ServiceType] = instance;
            return instance;
        }
    }

    private object CreateInstance(Type implType)
    {
        var ctor = implType.GetConstructors();
        var firstConstructor = ctor.First();
        var deps = firstConstructor.GetParameters()
            .Select(p => GetService(p.ParameterType))
            .ToArray();

        return Activator.CreateInstance(implType, deps)!;
    }

    /// <summary>
    /// Returns a list of registered controller types.
    /// Controllers are identified by class names ending with 'Controller'.
    /// </summary>
    /// <returns>List of controller types</returns>
    public List<Type> GetControllerTypes()
    {
        return _services
            .Where(d => d.ServiceType.Name.EndsWith("Controller"))
            .Select(d => d.ServiceType)
            .ToList();
    }

    internal void DisposeScopedInstances()
    {
        if (_scopedCache == null) return;

        lock (_lock)
        {
            foreach (var instance in _scopedCache.Values)
            {
                if (instance is IDisposable disposable)
                    disposable.Dispose();
            }
            _scopedCache.Clear();
        }
    }
}