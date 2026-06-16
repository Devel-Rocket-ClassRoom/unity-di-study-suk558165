using VContainer;
using VContainer.Unity;

public class AppBootLifeTimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<GlobalCounterService>(Lifetime.Singleton);
        builder.RegisterComponentInHierarchy<UISingleton>();
    }
}
