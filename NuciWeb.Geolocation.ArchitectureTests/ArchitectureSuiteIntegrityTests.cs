using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

namespace NuciWeb.Geolocation.ArchitectureTests
{
    [TestFixture]
    public sealed class ArchitectureSuiteIntegrityTests
    {
        [Test]
        public void GivenEmbeddedSources_WhenLoaded_ThenAllThreeSourceSetsArePresent()
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    ArchitectureResources.GetResourcePaths(ArchitectureResources.ProductionSourcePrefix),
                    Is.Not.Empty,
                    "No production sources were embedded.");
                Assert.That(
                    ArchitectureResources.GetResourcePaths(ArchitectureResources.UnitTestSourcePrefix),
                    Is.Not.Empty,
                    "No unit test sources were embedded.");
                Assert.That(
                    ArchitectureResources.GetResourcePaths(ArchitectureResources.ArchitectureTestSourcePrefix),
                    Is.Not.Empty,
                    "No architecture test sources were embedded.");
                Assert.That(
                    ArchitectureResources.GetResourcePaths(ArchitectureResources.IntegrationTestSourcePrefix),
                    Is.Not.Empty,
                    "No integration test sources were embedded.");
            });
        }

        [Test]
        public void GivenEmbeddedResources_WhenLoaded_ThenEverySourceIsABlockNamespaceCSharpFile()
        {
            IReadOnlyList<string> sources = SourceAnalysis.GetSources(ArchitectureResources.ProductionSourcePrefix);

            Assert.That(
                sources.Where(source => !source.EndsWith(".cs", StringComparison.Ordinal)),
                Is.Empty,
                "Only C# production sources may be embedded.");
        }

        [Test]
        public void GivenEmbeddedProjectFiles_WhenLoaded_ThenAllProjectsAndTheSolutionArePresent()
        {
            Assert.Multiple(() =>
            {
                Assert.That(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProjectFilePrefix, "NuciWeb.Geolocation.slnx"),
                    Is.Not.Empty);
                Assert.That(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProjectFilePrefix, "NuciWeb.Geolocation/NuciWeb.Geolocation.csproj"),
                    Is.Not.Empty);
                Assert.That(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProjectFilePrefix, "NuciWeb.Geolocation.UnitTests/NuciWeb.Geolocation.UnitTests.csproj"),
                    Is.Not.Empty);
                Assert.That(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProjectFilePrefix, "NuciWeb.Geolocation.ArchitectureTests/NuciWeb.Geolocation.ArchitectureTests.csproj"),
                    Is.Not.Empty);
                Assert.That(
                    ArchitectureResources.ReadResource(ArchitectureResources.ProjectFilePrefix, "NuciWeb.Geolocation.IntegrationTests/NuciWeb.Geolocation.IntegrationTests.csproj"),
                    Is.Not.Empty);
            });
        }

        [Test]
        public void GivenMissingResource_WhenRead_ThenItThrows()
            => Assert.Throws<InvalidOperationException>(
                () => ArchitectureResources.ReadResource(
                    ArchitectureResources.ProjectFilePrefix,
                    "NuciWeb.Geolocation.DoesNotExist.csproj"));

        [Test]
        public void GivenUnknownPrefix_WhenRead_ThenItThrows()
            => Assert.Throws<InvalidOperationException>(
                () => ArchitectureResources.ReadResource(
                    "DoesNotExist/",
                    "Missing.cs"));
    }
}
