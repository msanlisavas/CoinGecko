namespace CoinGecko.Api.Serialization.JsonApi;

/// <summary>A resource whose relationships can be populated from the envelope's <c>included</c> list.</summary>
internal interface IHasRelationships
{
    /// <summary>Every resource reference held by this resource.</summary>
    IEnumerable<JsonApiResourceRef?> References { get; }
}

/// <summary>Copies the attributes of side-loaded resources onto the references that point at them.</summary>
internal static class IncludedResolver
{
    public static void Resolve(object data, IReadOnlyList<JsonApiResource>? included)
    {
        if (included is null || included.Count == 0)
        {
            return;
        }

        var lookup = new Dictionary<(string?, string?), JsonApiResource>();
        foreach (var resource in included)
        {
            lookup[(resource.Type, resource.Id)] = resource;
        }

        var resources = data as IEnumerable<IHasRelationships> ?? (data is IHasRelationships single ? [single] : []);
        foreach (var reference in resources.SelectMany(static r => r.References))
        {
            if (reference is not null && lookup.TryGetValue((reference.Type, reference.Id), out var match))
            {
                reference.Attributes = match.Attributes;
            }
        }
    }
}
