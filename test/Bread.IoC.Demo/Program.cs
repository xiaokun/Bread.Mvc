// See https://aka.ms/new-console-template for more information
using Bread.Ioc;
using Bread.Ioc.Demo;


Console.WriteLine("Hello, World!");

IoC.Init(
    new Test1Container("Config for Test1"),
    new Test2Container(),
    new Test3Container()
);



var t1 = IoC.Get<Test1Model>();
Console.WriteLine($"Resolved Test1Model with config: {t1.Config}");

t1.Config = "Updated Config for Test1";
Console.WriteLine($"update Test1Model with config: {t1.Config}");

var t1_1 = IoC.Get<Test1Model>();
Console.WriteLine($"reget Test1Model with config: {t1_1.Config}");

var t2 = IoC.Get<ITest2Model>();
Console.WriteLine($"reget Test2Model with config: {t2.Config}");

var t3 = IoC.Get<Test3Model>();
Console.WriteLine($"Resolved Test3Model with config: {t3.Config}");