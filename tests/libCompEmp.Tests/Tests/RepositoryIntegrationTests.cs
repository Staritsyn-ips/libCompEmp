using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void Integration_FullLifecycle_Scenario()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("IT Corp");
        var emp1 = repo.AddEmployee("Alice", company!);
        var emp2 = repo.AddEmployee("Bob", company!.Id);

        Assert.NotNull(company);
        Assert.NotNull(emp1);
        Assert.NotNull(emp2);
        Assert.Equal(2, company.Employees.Count);
        Assert.Equal(2, repo.GetEmployees(company).Count());

        company.Name = "IT Corp Updated";
        emp1!.Name = "Alice Smith";
        repo.UpdateCompany(company);
        repo.UpdateEmployee(emp1, company);

        Assert.Equal("IT Corp Updated", repo.GetCompany(company.Id)!.Name);
        Assert.Equal("Alice Smith", repo.GetEmployee(emp1.Id, company.Id)!.Name);

        repo.RemoveEmployee(emp2!, company);

        Assert.Single(company.Employees);
    }

    [Fact]
    public void Integration_RemoveCompany_ShouldRemoveCompanyFromContext()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var company = repo.AddCompany("To Be Deleted");
        repo.AddEmployee("Employee 1", company!);

        repo.RemoveCompany(company!);

        Assert.Empty(context.Companies);
        Assert.Null(repo.GetCompany(company!.Id));
        Assert.Null(repo.GetEmployee(1, company.Id));
    }
}
