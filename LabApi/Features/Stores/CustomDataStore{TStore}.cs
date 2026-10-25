using LabApi.Features.Wrappers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LabApi.Features.Stores;

/// <summary>
/// Represents a Custom Data Store that plugins can use to store data with a player.
/// </summary>
/// <typeparam name="TStore">The type of the <see cref="CustomDataStore"/>.</typeparam>
public abstract class CustomDataStore<TStore> : CustomDataStore
    where TStore : CustomDataStore<TStore>
{
    /// <inheritdoc cref="CustomDataStore.GetOrAdd{TStore}"/>
    public static TStore GetOrAdd(Player player) => GetOrAdd<TStore>(player);

    /// <inheritdoc cref="CustomDataStore.Get{TStore}"/>
    public static TStore? Get(Player player) => Get<TStore>(player);

    /// <inheritdoc cref="CustomDataStore.TryGet{TStore}"/>
    public static bool TryGet(Player player, [NotNullWhen(true)] out TStore? store) => TryGet<TStore>(player, out store);

    /// <inheritdoc cref="CustomDataStore.Destroy{TStore}"/>
    public static bool Destroy(Player player) => Destroy<TStore>(player);

    /// <inheritdoc cref="CustomDataStore.GetAll{TStore}"/>
    public static IEnumerable<(Player Player, TStore Store)> GetAll() => CustomDataStore.GetAll<TStore>();

    /// <inheritdoc cref="CustomDataStore.Exists{TStore}"/>
    public static bool Exists(Player player) => Exists<TStore>(player);

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomDataStore"/> class.
    /// </summary>
    /// <param name="owner">The <see cref="Player"/> that this instance is associated with.</param>
    protected CustomDataStore(Player owner)
        : base(owner)
    {
    }

}
