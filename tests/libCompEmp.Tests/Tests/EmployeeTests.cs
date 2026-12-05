using libCompEmp;
using Xunit;
namespace libCompEmp.Tests.Tests;
public class EmployeeTests
{
    [Fact]
    public void Employee_Constructor_WithCompany_Works()
    {
        var c = new Company("Test", 5);
        var e = new Employee("Ivan", 1, c);
        Assert.Equal(5, e.CompanyId);
        Assert.Same(c, e.Company);
    }
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Employee_InvalidName_Throws(string? name)
    {
        Assert.Throws<ArgumentException>(() => new Employee(name!, 1, 5));
    }
}