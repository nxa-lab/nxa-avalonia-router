
using Nxa.Avalonia.Router;

public interface IBackNavigationStrategy
{
    void OnNavigate(RouteMatch match);

    RouteMatch? GetBackRoute(RouteMatch current);
}

public class HistoryBackStrategy : IBackNavigationStrategy
{
    private readonly Stack<RouteMatch> _history = new();

    public void OnNavigate(RouteMatch match)
    {
        if (_history.Count > 0 &&
            _history.Peek().RemainingPath == match.RemainingPath)
            return;

        _history.Push(match);
    }

    public RouteMatch? GetBackRoute(RouteMatch current)
    {
        if (_history.Count <= 1)
            return null;

        _history.Pop();
        return _history.Peek();
    }
}

// public class HierarchicalBackStrategy(Router router) : IBackNavigationStrategy
// {
//     public void OnNavigate(RouteMatch match)
//     {
//         // No history required.
//     }

//     public RouteMatch? GetBackRoute(RouteMatch current)
//     {
//         return router.FindParent(current);
//     }
// }
