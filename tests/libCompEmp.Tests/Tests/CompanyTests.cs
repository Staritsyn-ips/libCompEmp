using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    private readonly ApplicationContext _context;
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public CompanyTests()
    {
        _context = new ApplicationContext();
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        var result = repo.AddCompany("Test Company");
        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_AddsCompanyToContext()
    {
        _repository.FactoryRegistration(_factory);
        var result = _repository.AddCompany("Test Company");
        Assert.NotNull(result);
        Assert.Equal("Test Company", result.Name);
        Assert.Single(_context.Companies);
    }

    [Fact]
    public void AddCompanies_AddsMultipleCompanies()
    {
        _repository.FactoryRegistration(_factory);
        var companies = new List<Company>
        {
            new Company("Company A", 0),
            new Company("Company B", 0)
        };
        var count = _repository.AddCompanies(companies);
        Assert.Equal(2, count);
        Assert.Equal(2, _context.Companies.Count);
        Assert.Equal(1, _context.Companies[0].Id);
        Assert.Equal(2, _context.Companies[1].Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        _repository.FactoryRegistration(_factory);
        _repository.AddCompany("Company A");
        _repository.AddCompany("Company B");

        var companies = _repository.GetCompanies();

        Assert.Equal(2, companies.Count());
    }

    [Fact]
    public void GetCompany_ByValidId_ReturnsCompany()
    {
        _repository.FactoryRegistration(_factory);
        var addedCompany = _repository.AddCompany("Company A");

        var company = _repository.GetCompany(addedCompany!.Id);

        Assert.NotNull(company);
        Assert.Equal("Company A", company.Name);
    }

    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        var company = _repository.GetCompany(999);

        Assert.Null(company);
    }

    [Fact]
    public void UpdateCompany_UpdatesName()
    {
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Old Name");
        company!.Name = "New Name";

        var updated = _repository.UpdateCompany(company);

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("New Name", _context.Companies.First().Name);
    }

    [Fact]
    public void RemoveCompany_DeletesFromContext()
    {
        _repository.FactoryRegistration(_factory);
        var company = _repository.AddCompany("Company A");

        _repository.RemoveCompany(company!);

        Assert.Empty(_context.Companies);
    }
}
