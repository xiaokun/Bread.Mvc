namespace Bread.Ioc.Demo;

public class Test3Model
{
    public string Config => _t2.Config;

    private Test2Model _t2;
    public Test3Model(Test2Model t2)
    {
        _t2 = t2;
    }
}

public class Test3Contrller
{
    Test3Model _model;
    public Test3Contrller(Test3Model model)
    {
        _model = model;
        Console.WriteLine($"Test3Contrller created with config: {model.Config}");
    }
}

public partial class Test3Container : Bread.Ioc.IoCContainer
{
    protected override void Bootstrap(Bread.Ioc.IBootstrapper ioc)
    {
        ioc.Regist<Test3Model>();
        ioc.Regist<Test3Contrller>();
    }
}
