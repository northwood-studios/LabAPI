using LabApi.Features.Wrappers;
using System;
using System.Collections.Generic;

namespace LabApi.Features.Stores;

/// <summary>
/// Handles the registration and management of custom data stores.
/// </summary>
public static class CustomDataStoreManager
{
    private static readonly Dictionary<Type, StoreHandler> Handlers = [];

    /// <summary>
    /// Registers a custom data store.
    /// </summary>
    /// <typeparam name="TStore">The type of the custom data store.</typeparam>
    /// <returns>Whether the store was successfully registered.</returns>
    /// <remarks>Once registered, the store will be automatically created for all players when they join the server.</remarks>
    public static bool RegisterStore<TStore>()
        where TStore : CustomDataStore
    {
        Type type = typeof(TStore);
        if (Handlers.ContainsKey(type))
        {
            return false;
        }

        StoreHandler handler = new()
        {
            AddPlayer = player => CustomDataStore.GetOrAdd<TStore>(player),
            RemovePlayer = player => CustomDataStore.Destroy<TStore>(player),
            DestroyAll = CustomDataStore.DestroyAll<TStore>,
        };

        Handlers.Add(type, handler);

        return true;
    }

    /// <summary>
    /// Unregisters a custom data store.
    /// </summary>
    /// <typeparam name="TStore">The type of the custom data store.</typeparam>
    public static void UnregisterStore<TStore>()
        where TStore : CustomDataStore
    {
        Type type = typeof(TStore);
        if (Handlers.Remove(type, out StoreHandler handler))
        {
            handler.DestroyAll();
        }
    }

    /// <summary>
    /// Method used to initialize stores when a new player joins the server.
    /// </summary>
    /// <param name="player">The player added to the game.</param>
    internal static void AddPlayer(Player player)
    {
        foreach (StoreHandler? handler in Handlers.Values)
        {
            handler.AddPlayer(player);
        }
    }

    /// <summary>
    /// Method used to destroy stores when an existing player leaves the server.
    /// </summary>
    /// <param name="player">The player removed from the game.</param>
    internal static void RemovePlayer(Player player)
    {
        foreach (StoreHandler? handler in Handlers.Values)
        {
            handler.RemovePlayer(player);
        }
    }
}