using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bread.IoC.Demo;


public class Test2Model
{
    public string Config { get; set; } = string.Empty;

    public Test2Model()
    {
    }
}

public class Test2Contrller : Controller
{
    Test2Model _model;
    public Test2Contrller(Test2Model model)
    {
        _model = model;
        Console.WriteLine($"Test2Contrller created with config: {model.Config}");
    }
}

public partial class Test2Container : Bread.IoC.IoCContainer
{
    protected override void Bootstrap(Bread.IoC.IBootstrapper ioc)
    {
        ioc.Regist<Test2Model>();
        ioc.Regist<Test2Contrller>();
    }

}
