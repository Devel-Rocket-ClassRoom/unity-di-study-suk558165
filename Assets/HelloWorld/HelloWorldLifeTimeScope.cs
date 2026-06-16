using UnityEngine;
using VContainer;
using VContainer.Unity;


public class HelloWorldLifeTimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
       builder.Register<GreetingService>(Lifetime.Singleton); // 등록하는 역할 
       builder.RegisterEntryPoint<GreetingEntryPoint>(); // 등록하며 동시에 리졸브 
    }
}
