using System;
using System.Collections.Generic;

namespace ArtDealerSimulator.Core
{
    /// <summary>
    /// Lightweight service registry for project bootstrap.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<TService>(TService implementation)
        {
            Services[typeof(TService)] = implementation;
        }

        public static TService Get<TService>()
        {
            if (Services.TryGetValue(typeof(TService), out object service))
            {
                return (TService)service;
            }

            throw new InvalidOperationException($"Service not registered: {typeof(TService).Name}");
        }

        public static bool TryGet<TService>(out TService service)
        {
            if (Services.TryGetValue(typeof(TService), out object obj))
            {
                service = (TService)obj;
                return true;
            }

            service = default;
            return false;
        }

        public static void Clear()
        {
            Services.Clear();
        }
    }
}
