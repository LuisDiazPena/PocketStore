using PocketStore.Application.Common;
using PocketStore.Application.DTOs;
using PocketStore.Domain.Entities;
using PocketStore.Domain.Enums;

namespace PocketStore.Application.Interfaces.Repositories;

/// <summary>Order aggregate persistence and order read models.</summary>
public interface IOrderRepository
{
    /// <summary>Finds a customer's order by idempotency key, with vendor orders, items and history.</summary>
    /// <param name="customerId">Customer.</param>
    /// <param name="idempotencyKey">Key from the request header.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order, or <see langword="null"/>.</returns>
    Task<Order?> FindByIdempotencyKeyAsync(Guid customerId, string idempotencyKey, CancellationToken cancellationToken);

    /// <summary>Gets an order with vendor orders, items and history, only if the customer owns it.</summary>
    /// <param name="orderId">Order id.</param>
    /// <param name="customerId">Customer.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked order, or <see langword="null"/>.</returns>
    Task<Order?> GetForCustomerAsync(Guid orderId, Guid customerId, CancellationToken cancellationToken);

    /// <summary>
    /// Locks the order row until the current transaction ends, then loads the full aggregate, so concurrent
    /// sub-order changes derive the parent status from fresh data. Call inside a transaction.
    /// </summary>
    /// <param name="orderId">Order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The tracked order, or <see langword="null"/>.</returns>
    Task<Order?> GetForUpdateAsync(Guid orderId, CancellationToken cancellationToken);

    /// <summary>Finds the parent order of a vendor order owned by the vendor.</summary>
    /// <param name="vendorOrderId">Vendor order id.</param>
    /// <param name="vendorId">Vendor (from claims).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order id, or <see langword="null"/>.</returns>
    Task<Guid?> FindOrderIdForVendorAsync(Guid vendorOrderId, Guid vendorId, CancellationToken cancellationToken);

    /// <summary>Lists a customer's orders, newest first.</summary>
    /// <param name="customerId">Customer.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of summaries.</returns>
    Task<PagedResult<OrderSummaryDto>> ListForCustomerAsync(Guid customerId, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Lists a vendor's vendor orders, newest first.</summary>
    /// <param name="vendorId">Vendor (from claims).</param>
    /// <param name="status">Optional status filter.</param>
    /// <param name="page">1-based page.</param>
    /// <param name="pageSize">Page size.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of vendor orders.</returns>
    Task<PagedResult<VendorPanelOrderDto>> ListForVendorAsync(
        Guid vendorId, VendorOrderStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Gets one vendor order owned by the vendor.</summary>
    /// <param name="vendorOrderId">Vendor order id.</param>
    /// <param name="vendorId">Vendor (from claims).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The vendor order, or <see langword="null"/>.</returns>
    Task<VendorPanelOrderDto?> GetForVendorAsync(Guid vendorOrderId, Guid vendorId, CancellationToken cancellationToken);

    /// <summary>Tracks a new order with its vendor orders.</summary>
    /// <param name="order">The order.</param>
    void Add(Order order);
}
