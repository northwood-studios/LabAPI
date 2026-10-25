using LabApi.Features.Wrappers;
using NorthwoodLib.Pools;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace LabApi.Features.Stores;

/// <summary>
/// Represents a Custom Data Store that plugins can use to store data with a player.
/// </summary>
public abstract class CustomDataStore
{
    private static readonly Dictionary<Type, Dictionary<Player, CustomDataStore>> StoreInstances = [];

    /// <summary>
    /// Gets the <see cref="CustomDataStore"/> for the specified <see cref="Player"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> to get the <see cref="CustomDataStore"/> for.</param>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    /// <returns>The <see cref="CustomDataStore"/> for the specified <see cref="Player"/>.</returns>
    public static TStore GetOrAdd<TStore>(Player player)
        where TStore : CustomDataStore
    {
        Type type = typeof(TStore);

        if (!StoreInstances.TryGetValue(type, out Dictionary<Player, CustomDataStore>? playerStores))
        {
            playerStores = [];
            StoreInstances[type] = playerStores;
        }

        if (playerStores.TryGetValue(player, out CustomDataStore? store))
        {
            return (TStore)store;
        }

        store = (TStore)Activator.CreateInstance(type, player);
        playerStores[player] = store;
        store.InternalOnInstanceCreated();

        return (TStore)store;
    }

    /// <summary>
    /// Gets the <see cref="CustomDataStore"/> for the specified <see cref="Player"/> if it exists.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> to get the <see cref="CustomDataStore"/> for.</param>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    /// <returns>The <see cref="CustomDataStore"/> for the specified <see cref="Player"/> or null if it doesn't exist.</returns>
    public static TStore? Get<TStore>(Player player)
        where TStore : CustomDataStore
    {
        Type type = typeof(TStore);

        if (!StoreInstances.TryGetValue(type, out Dictionary<Player, CustomDataStore>? playerStores))
        {
            return null;
        }

        if (playerStores.TryGetValue(player, out CustomDataStore? store))
        {
            return (TStore)store;
        }

        return null;
    }

    /// <summary>
    /// Tries to get the <see cref="CustomDataStore"/> for the specified <see cref="Player"/>.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> to get the <see cref="CustomDataStore"/> for.</param>
    /// <param name="store">The <see cref="CustomDataStore"/> for the specified <see cref="Player"/>.</param>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    /// <returns>Whether the <see cref="CustomDataStore"/> was successfully retrieved.</returns>
    public static bool TryGet<TStore>(Player player, [NotNullWhen(true)] out TStore? store)
        where TStore : CustomDataStore
    {
        store = Get<TStore>(player);
        return store != null;
    }

    /// <summary>
    /// Destroys the <see cref="CustomDataStore"/> for the specified <see cref="Player"/>.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> to destroy the <see cref="CustomDataStore"/> for.</param>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    /// <returns>Whether the <see cref="CustomDataStore"/> was successfully destroyed.</returns>
    public static bool Destroy<TStore>(Player player)
        where TStore : CustomDataStore
    {
        if (!StoreInstances.TryGetValue(typeof(TStore), out Dictionary<Player, CustomDataStore>? playerStores))
        {
            return false;
        }

        if (!playerStores.TryGetValue(player, out CustomDataStore? store))
        {
            return false;
        }

        store.Destroy();
        return true;
    }

    /// <summary>
    /// Checks if the <see cref="CustomDataStore"/> for the specified <see cref="Player"/> exists.
    /// </summary>
    /// <param name="player"> The <see cref="Player"/> to check the <see cref="CustomDataStore"/> for.</param>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/></typeparam>
    /// <returns>True if the <see cref="CustomDataStore"/> exists for the specified <see cref="Player"/>, false if not.</returns>
    public static bool Exists<TStore>(Player player)
        where TStore : CustomDataStore
    {
        Type type = typeof(TStore);

        if (!StoreInstances.TryGetValue(type, out Dictionary<Player, CustomDataStore>? playerStores))
        {
            return false;
        }

        return playerStores.ContainsKey(player);
    }

    /// <summary>
    /// Gets all instances of the <see cref="CustomDataStore"/> for the specified type.
    /// </summary>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    /// <returns>An <see cref="IEnumerable{TStore}"/> of all instances of the <see cref="CustomDataStore"/>.</returns>
    public static IEnumerable<(Player Player, TStore Store)> GetAll<TStore>()
        where TStore : CustomDataStore
    {
        if (!StoreInstances.TryGetValue(typeof(TStore), out Dictionary<Player, CustomDataStore>? playerStores))
        {
            return [];
        }

        return playerStores.Select(entry => (entry.Key, (TStore)entry.Value));
    }

    /// <summary>
    /// Destroys all instances of the <see cref="CustomDataStore"/> for the specified type.
    /// </summary>
    /// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
    internal static void DestroyAll<TStore>()
    {
        List<CustomDataStore>? storesToRemove = ListPool<CustomDataStore>.Shared.Rent(StoreInstances.SelectMany(static entry =>
            entry.Value.Where(static playerStore => playerStore.Value.GetType() == typeof(TStore)).Select(playerStore => playerStore.Value)));

        foreach (CustomDataStore? store in storesToRemove)
        {
            store.Destroy();
        }

        ListPool<CustomDataStore>.Shared.Return(storesToRemove);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomDataStore"/> class.
    /// </summary>
    /// <param name="owner">The <see cref="Player"/> that this instance is associated with.</param>
    protected CustomDataStore(Player owner)
    {
        Owner = owner;
    }

    /// <summary>
    /// Gets the <see cref="Player"/> that this instance is associated with.
    /// </summary>
    public Player Owner { get; internal set; }

    /// <summary>
    /// Called when a new instance of the <see cref="CustomDataStore"/> is created.
    /// </summary>
    protected virtual void OnInstanceCreated()
    {
    }

    /// <summary>
    /// Called when an instance of the <see cref="CustomDataStore"/> is going to be destroyed.
    /// </summary>
    protected virtual void OnInstanceDestroyed()
    {
    }

    /// <summary>
    /// Destroys this instance of the <see cref="CustomDataStore"/>.
    /// </summary>
    private void Destroy()
    {
        OnInstanceDestroyed();
        StoreInstances[GetType()].Remove(Owner);
    }

    private void InternalOnInstanceCreated() => OnInstanceCreated();
}