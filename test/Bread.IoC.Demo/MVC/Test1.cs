using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bread.Ioc.Demo;

public class Test1Model
{
    public string Config { get; set; } = string.Empty;

    public Test1Model(string config)
    {
        Config = config;
    }
}

public class Test1Contrller
{
    Test1Model _t1;
    Test3Model _t3;
    public Test1Contrller(Test1Model t1, Test3Model t3)
    {
        _t1 = t1;
        _t3 = t3;

        Console.WriteLine($"Test1Contrller-1 created with t1 config: {t1.Config} and t3 config: {t3.Config}");
    }
}


public partial class Test1Container : Bread.Ioc.IoCContainer
{
    Test1Model _model;
    public Test1Container(string config)
    {
        _model = new Test1Model(config);
    }

    protected override void Bootstrap(Bread.Ioc.IBootstrapper ioc)
    {
        ioc.Regist<Test1Model>(_model);
        ioc.Regist<Test1Contrller>();
    }
}
