using libCompEmp;
using Xunit;
namespace libCompEmp.Tests.Tests;
public class RepositoryIntegrationTests
{
    private (ApplicationContext ctx, Repository repo, CEFactory factory) Setup()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (ctx, repo, factory);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        Assert.Null(repo.AddCompany("Test"));
    }

    [Fact]
    public void AddCompany_WithFactory_AddsAndAssignsId()
    {
        var (ctx, repo, _) = Setup();
        var c = repo.AddCompany("Test");
        Assert.NotNull(c);
        Assert.Equal(1, c!.Id);
        Assert.Single(ctx.Companies);
    }

    [Fact]
    public void AddMultipleEmployees_IdsIncrementWithinCompany()
    {
        var (_, repo, _) = Setup();
        var c = repo.AddCompany("A")!;
        var e1 = repo.AddEmployee("X", c)!;
        var e2 = repo.AddEmployee("Y", c)!;
        Assert.Equal(1, e1.Id);
        Assert.Equal(2, e2.Id);
    }
}