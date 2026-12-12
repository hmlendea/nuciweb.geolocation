using System.Reflection;

using ArchUnitNET.Domain;
using ArchUnitNET.Loader;

using NuciWeb.Geolocation;

using ReflectionAssembly = System.Reflection.Assembly;

namespace NuciWeb.Geolocation.ArchitectureTests
{
    internal static class ProductionArchitecture
    {
        internal static ReflectionAssembly Assembly { get; } = typeof(GeolocationLookup).Assembly;

        internal static Architecture Model { get; } = new ArchLoader()
            .LoadAssemblies(Assembly)
            .Build();
    }
}