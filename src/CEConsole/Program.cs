using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CEConsole;
using libCompEmp;


var (context, repo, factory) = AppContextInitializer.Initialize();

using (context)
using (factory)
{
    var menu = new Menu(context, repo);
    menu.Run();
}
