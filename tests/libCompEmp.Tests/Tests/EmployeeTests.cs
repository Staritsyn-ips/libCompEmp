using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    private readonly ApplicationContext _context;
    private readonly Repository _repository;
    private readonly CEFactory _factory;
    private readonly Company _testCompany;

    public EmployeeTests()
    {
        _context = new ApplicationContext();
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
        _repository.FactoryRegistration(_factory);

        _testCompany = _repository.AddCompany("Test Company")!;
    }

    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        var company = new Company("Test", 1);

        var result = repo.AddEmployee("John Doe", company);

        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_AddsEmployee()
    {
        var employee = _repository.AddEmployee("John Doe", _testCompany);

        Assert.NotNull(employee);
        Assert.Equal("John Doe", employee.Name);
        Assert.Single(_testCompany.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsEmployee()
    {
        var employee = _repository.AddEmployee("Jane Doe", _testCompany.Id);

        Assert.NotNull(employee);
        Assert.Equal("Jane Doe", employee.Name);
        Assert.Equal(_testCompany.Id, employee.CompanyId);
        Assert.Single(_testCompany.Employees);
    }

    [Fact]
    public void AddEmployees_AddsMultipleEmployees()
    {
        var employees = new List<Employee>
        {
            new Employee("Emp A", 0, _testCompany.Id),
            new Employee("Emp B", 0, _testCompany.Id)
        };

        var count = _repository.AddEmployees(employees, _testCompany);

        Assert.Equal(2, count);
        Assert.Equal(2, _testCompany.Employees.Count);
        Assert.Equal(1, _testCompany.Employees[0].Id);
        Assert.Equal(2, _testCompany.Employees[1].Id);
    }

    [Fact]
    public void GetEmployees_ByCompany_ReturnsAllEmployees()
    {
        _repository.AddEmployee("Emp A", _testCompany);
        _repository.AddEmployee("Emp B", _testCompany);

        var employees = _repository.GetEmployees(_testCompany);

        Assert.Equal(2, employees.Count());
    }

    [Fact]
    public void GetEmployee_ByValidIds_ReturnsEmployee()
    {
        var emp = _repository.AddEmployee("Emp A", _testCompany);

        var result = _repository.GetEmployee(emp!.Id, _testCompany.Id);

        Assert.NotNull(result);
        Assert.Equal("Emp A", result.Name);
    }

    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        var result1 = _repository.GetEmployee(999, _testCompany.Id); 
        var result2 = _repository.GetEmployee(1, 999); 

        Assert.Null(result1);
        Assert.Null(result2);
    }

    [Fact]
    public void UpdateEmployee_UpdatesName()
    {
        var emp = _repository.AddEmployee("Old Name", _testCompany);
        emp!.Name = "New Name";

        var updated = _repository.UpdateEmployee(emp, _testCompany);

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("New Name", _testCompany.Employees.First().Name);
    }

    [Fact]
    public void RemoveEmployee_DeletesFromCompany()
    {
        var emp = _repository.AddEmployee("Emp A", _testCompany);

        _repository.RemoveEmployee(emp!, _testCompany);

        Assert.Empty(_testCompany.Employees);
    }
}
