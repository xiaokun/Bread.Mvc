// See https://aka.ms/new-console-template for more information
using Bread.IoC;

Console.WriteLine("Hello, World!");

public class  Tes1tModel
{
    public string Config { get; set; } = string.Empty;
    public Tes1tModel(string config)
    {
        Config = config;
    }
}

public class Test1Contrller : Controller
{
    Tes1tModel _model;
    public Test1Contrller(Tes1tModel model)
    {
        _model = model;
        Console.WriteLine($"TestContrller created with config: {model.Config}");
    }
}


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
        Console.WriteLine($"TestContrller created with config: {model.Config}");
    }
}


//public partial class TestContainer : Bread.IoC.IoCContainer
//{
//    TestModel _model;
//    public TestContainer(string config) : base()
//    {
//        _model = new TestModel(config);
//    }

//    protected override void Bootstrap(Bread.IoC.IBootstrapper ioc)
//    {
//        ioc.Regist<TestModel>(_model);
//        ioc.Regist<TestContrller>();
//    }
//}


public partial class Test2Container : Bread.IoC.IoCContainer
{
    protected override void Bootstrap(Bread.IoC.IBootstrapper ioc)
    {
        ioc.Regist<Test2Model>();
        ioc.Regist<Test2Contrller>();
    }

}