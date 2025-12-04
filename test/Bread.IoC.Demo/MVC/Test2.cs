using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bread.Ioc.Demo;

public interface ITest2Model
{
    string Config { get; }
}


public class Test2Model : ITest2Model, IAutoInstance
{
    public string Config { get; set; } = string.Empty;

    public Test2Model()
    {
    }
}

public class Test2Contrller : IAutoInstance
{
    ITest2Model _model;
    public Test2Contrller(ITest2Model model) : base()
    {
        _model = model;
        Console.WriteLine($"Test2Contrller created with config: {model.Config}");
    }
}

public partial class Test2Container : Bread.Ioc.IoCContainer
{
    protected override void Bootstrap(Bread.Ioc.IBootstrapper ioc)
    {
        ioc.Regist<ITest2Model, Test2Model>();
        ioc.Regist<Test2Contrller>();
    }

}
