using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        _repo = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Company CreateCompany(string companyName)
    {
        ThrowIfDisposed();

        int newId = _repo.Context.Companies.Any()
            ? _repo.Context.Companies.Max(c => c.Id) + 1
            : 1;

        var company = new Company(companyName, newId);
        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ThrowIfDisposed();

        var company = _repo.GetCompany(companyId);
        if (company is null)
            return null;

        return CreateEmployee(employeeName, company);
    }

    public Employee? CreateEmployee(string employeeName, Company company)
    {
        ThrowIfDisposed();

        if (company is null)
            return null;

        int newId = company.Employees.Any()
            ? company.Employees.Max(e => e.Id) + 1
            : 1;

        var employee = new Employee(employeeName, newId, company);
        company.Employees.Add(employee);

        return employee;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CEFactory));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
