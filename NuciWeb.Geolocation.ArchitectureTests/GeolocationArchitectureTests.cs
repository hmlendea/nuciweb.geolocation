using System;
using System.Linq;
using System.Runtime.CompilerServices;

using ArchUnitNET.Fluent;
using ArchUnitNET.NUnit;

using NUnit.Framework;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace NuciWeb.Geolocation.ArchitectureTests
{
    [TestFixture]
    public sealed class GeolocationArchitectureTests
    {
        [Test]
        public void GivenProductionAssembly_WhenLoaded_ThenOnlyExpectedPublicTypesAreExposed()
        {
            string[] typeNames = ProductionArchitecture.Assembly.GetTypes()
                .Where(type => type.IsPublic)
                .Select(type => type.FullName!)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();

            Assert.That(typeNames, Is.EquivalentTo(new[]
            {
                "NuciWeb.Geolocation.GeolocationLookup",
                "NuciWeb.Geolocation.GeolocationResult",
                "NuciWeb.Geolocation.GeolocationSettings",
                "NuciWeb.Geolocation.IGeolocationLookup",
            }));
        }

        [Test]
        public void GivenProductionAssembly_WhenChecked_ThenFriendAssembliesAreAbsent()
            => Assert.That(
                ProductionArchitecture.Assembly.GetCustomAttributesData()
                    .Where(attribute => attribute.AttributeType == typeof(InternalsVisibleToAttribute)),
                Is.Empty);

        [Test]
        public void GivenProductionTypes_WhenChecked_ThenTheyUseTheProductionNamespace()
            => Types().That().ResideInAssembly(ProductionArchitecture.Assembly).Should()
                .ResideInNamespace("NuciWeb.Geolocation")
                .Check(ProductionArchitecture.Model);
    }
}