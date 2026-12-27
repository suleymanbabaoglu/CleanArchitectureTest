using CAT.Application;
using CAT.Application.Contracts.Persistence;
using CAT.Domain.Entities;
using System.Reflection;

namespace CAT.Architecture.Tests
{
    public class LayerDependencyTests
    {
        private static readonly Assembly Domain = typeof(Product).Assembly;
        private static readonly Assembly Application = typeof(ApplicationAssembly).Assembly;

        private static List<string> GetReferences(Assembly assembly) =>
            assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        [Fact]
        public void Domain_DoesNotDependOnOtherProjects()
        {
            var list = GetReferences(Domain);

            Assert.DoesNotContain(list, name => name.StartsWith("CAT."));
        }

        [Fact]
        public void Application_DependsOnlyOnDomain()
        {
            var list = GetReferences(Application);

            Assert.Equal(["CAT.Domain"], list.Where(name => name.StartsWith("CAT.")));
        }

        [Theory]
        [InlineData("Microsoft.EntityFrameworkCore")]
        [InlineData("Microsoft.AspNetCore")]
        [InlineData("MassTransit")]
        [InlineData("StackExchange.Redis")]
        public void Application_DoesNotDependOnInfrastructureLibraries(string library)
        {
            var list = GetReferences(Application);

            Assert.DoesNotContain(list, name => name.StartsWith(library));
        }

        [Fact]
        public void RepositoryContract_DoesNotExposeIQueryable()
        {
            var methods = typeof(IGenericRepository<,>).GetMethods()
                .Where(m => typeof(IQueryable).IsAssignableFrom(m.ReturnType))
                .Select(m => m.Name);

            Assert.Empty(methods);
        }
    }
}
