namespace Nxa.Avalonia.Router;

public sealed class RouteMatch
{
    public required Route Route { get; init; }

    public required Route.Context Context { get; init; }

    public string RemainingPath { get; init; } = "/";
}