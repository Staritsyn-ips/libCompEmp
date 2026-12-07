using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static (ApplicationContext context, Repository repo, CEFactory factory) Initialize()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        return (context, repo, factory);
    }
}
