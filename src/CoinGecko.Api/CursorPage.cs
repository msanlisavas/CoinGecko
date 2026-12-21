using System.Collections;

namespace CoinGecko.Api;

/// <summary>One page of a cursor-paginated endpoint.</summary>
/// <typeparam name="T">Item type.</typeparam>
public sealed class CursorPage<T> : IReadOnlyList<T>
{
    private readonly IReadOnlyList<T> _items;

    /// <summary>Creates a page.</summary>
    /// <param name="items">Items on this page.</param>
    /// <param name="nextCursor">Cursor of the next page, or <c>null</c> on the last page.</param>
    public CursorPage(IReadOnlyList<T> items, string? nextCursor)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items;
        NextCursor = nextCursor;
    }

    /// <summary>Pass back unchanged as <c>Cursor</c> to fetch the next page; <c>null</c> on the last page.</summary>
    public string? NextCursor { get; }

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public T this[int index] => _items[index];

    /// <inheritdoc/>
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
