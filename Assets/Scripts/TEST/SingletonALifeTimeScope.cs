using VContainer;
using VContainer.Unity;

public class SingletonALifeTimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<UISingleton>();
    }
}
