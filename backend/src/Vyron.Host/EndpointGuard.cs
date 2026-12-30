namespace Vyron.Host;

/// <summary>Metadata: the endpoint is protected by this feature id (checked by the entitlement engine).</summary>
public sealed record RequiresFeature(string FeatureId);

/// <summary>Metadata: the endpoint is deliberately anonymous (health checks, login).</summary>
public sealed record AnonymousEndpoint;

public static class EndpointGuard
{
    /// <summary>Fails startup when an /api endpoint declares neither a feature id nor anonymous access
    /// (deny-by-default, T-ENT-12).</summary>
    public static void Verify(EndpointDataSource source)
    {
        var undeclared = source.Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText is { } p && p.StartsWith("/api", StringComparison.Ordinal))
            .Where(e => e.Metadata.GetMetadata<RequiresFeature>() is null && e.Metadata.GetMetadata<AnonymousEndpoint>() is null)
            .Select(e => e.RoutePattern.RawText)
            .ToList();

        if (undeclared.Count > 0)
            throw new InvalidOperationException("Endpoints without a feature declaration: " + string.Join(", ", undeclared));
    }
}
