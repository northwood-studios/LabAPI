using LabApi.Features.Wrappers;
using System;

namespace LabApi.Features.Stores;

/// <summary>
/// Internal wrapper object for storing delegates for adding, removing and destroying a custom data store.
/// </summary>
internal class StoreHandler
{
    /// <summary>
    /// Delegate to run when an player is added.
    /// </summary>
    internal required Action<Player> AddPlayer { get; init; }

    /// <summary>
    /// Delegate to run when player is removed.
    /// </summary>
    internal required Action<Player> RemovePlayer { get; init; }

    /// <summary>
    /// Delegate to run when all data stores are being destroyed.
    /// </summary>
    internal required Action DestroyAll { get; init; }
}