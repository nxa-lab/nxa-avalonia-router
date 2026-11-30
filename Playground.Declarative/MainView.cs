namespace Playground.Declarative;

public class MainView() : ViewBase
{
    protected override object Build()
        => ViewFactory.Create<HostView>()
            .Name("MainView", Scope);
}