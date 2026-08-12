using System.Reflection;
using web_app_scratch.DI;

namespace web_app_scratch.ModelBinder;

public class HandlerInvoker(ServiceProvider services)
{
    private readonly JsonModelBinder _modelBinder = new();

    public string Invoke(Delegate handler, RequestContext context)
    {
        return InvokeMethod(handler.Method, handler.Target, context);
    }

    public string InvokeMethod(MethodInfo method, object? target, RequestContext context)
    {
        var parameters = method.GetParameters();
        var args = new object?[parameters.Length];

        for (var i = 0; i < parameters.Length; i++)
        {
            var p = parameters[i];

            // 1. RequestContext injection
            if (p.ParameterType == typeof(RequestContext))
            {
                args[i] = context;
                continue;
            }

            // 2. DI injection
            try
            {
                var service = services.GetService(p.ParameterType);
                if (service != null)
                {
                    args[i] = service;
                    continue;
                }
            }
            catch
            {

            }

            // 3. Model binding from JSON body
            if (_modelBinder.CanBind(context))
            {
                args[i] = _modelBinder.Bind(context, p.ParameterType);
                continue;
            }

            // 4. fallback
            args[i] = null;
        }

        var result = method.Invoke(target, args);
        return result?.ToString() ?? "";
    }
}