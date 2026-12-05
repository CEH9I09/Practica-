using libCompEmp;
using Xunit;
namespace libCompEmp.Tests.Tests;
public class CompanyTests
{
    [Fact]
    public void Company_Constructor_ValidName_CreatesCompany()
    {
        var c = new Company("Test", 1);
        Assert.Equal("Test", c.Name);
        Assert.Equal(1, c.Id);
        Assert.NotNull(c.Employees);
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Company_Constructor_InvalidName_Throws(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Company(name!, 1));
    }
}