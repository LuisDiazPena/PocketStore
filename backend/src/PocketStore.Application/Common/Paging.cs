namespace PocketStore.Application.Common;

/// <summary>A page of results in the API list shape <c>{ items, page, pageSize, total }</c>.</summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="Items">The items on this page.</param>
/// <param name="Page">The 1-based page number.</param>
/// <param name="PageSize">The requested page size.</param>
/// <param name="Total">The total number of matching items.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

/// <summary>Paging parameters shared by list requests.</summary>
public static class Paging
{
    /// <summary>The largest page size a client may request (§6).</summary>
    public const int MaxPageSize = 50;

    /// <summary>The page size used when the client sends none.</summary>
    public const int DefaultPageSize = 20;

    /// <summary>Clamps client paging values so services stay safe even without validation.</summary>
    /// <param name="page">The requested 1-based page.</param>
    /// <param name="pageSize">The requested page size.</param>
    /// <returns>A valid page and page size.</returns>
    public static (int Page, int PageSize) Normalize(int page, int pageSize) =>
        (Math.Max(1, page), pageSize <= 0 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize));
}
