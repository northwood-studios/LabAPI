using Generators;
using Interactables.Interobjects.DoorUtils;
using LabApi.Features.Enums;
using LabApi.Features.Networking;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Utils.NonAllocLINQ;
using BaseBreakableDoor = Interactables.Interobjects.BreakableDoor;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing the <see cref="BaseBreakableDoor"/>.
/// </summary>
public class BreakableDoor : Door
{
    private static List<BaseBreakableDoor> prefabs = null!;

    private static readonly Dictionary<uint, BreakableDoorType> AssetIdToTargetType = new()
    {
        { 1883254029, BreakableDoorType.Ez },
        { 2295511789, BreakableDoorType.Hcz },
        { 3038351124, BreakableDoorType.Lcz },
    };

    /// <summary>
    /// Contains all the cached <see cref="BreakableDoor"/> instances, accessible through their <see cref="BaseBreakableDoor"/>.
    /// </summary>
    public static new Dictionary<BaseBreakableDoor, BreakableDoor> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="BreakableDoor"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<BreakableDoor> List => Dictionary.Values;

    /// <inheritdoc cref="Create(BreakableDoorType, Vector3, Quaternion, Vector3, bool)"/>
    public static BreakableDoor? Create(BreakableDoorType type, bool networkSpawn = true)
        => Create(type, networkSpawn);

    /// <inheritdoc cref="Create(BreakableDoorType, Vector3, Quaternion, Vector3, bool)"/>
    public static BreakableDoor? Create(BreakableDoorType type, Vector3 position, bool networkSpawn = true)
        => Create(type, position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(BreakableDoorType, Vector3, Quaternion, Vector3, bool)"/>
    public static BreakableDoor? Create(BreakableDoorType type, Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(type, position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new breakable door.
    /// </summary>
    /// <param name="type">The <see cref="BreakableDoorType"/> prefab variant to spawn.</param>
    /// <param name="position">The initial local position.</param>
    /// <param name="rotation">The initial local rotation.</param>
    /// <param name="scale">The initial local scale.</param>
    /// <param name="networkSpawn">Whether to spawn the door on the client.</param>
    /// <returns>The created breakable door.</returns>
    public static BreakableDoor? Create(BreakableDoorType type, Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (!prefabs.TryGetFirst(x => AssetIdToTargetType.TryGetValue(x.netIdentity.assetId, out BreakableDoorType t) && t == type, out BaseBreakableDoor prefab))
        {
            Console.Logger.Warn($"No prefab with type {type} found.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the <see cref="BreakableDoor"/> wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="baseBreakableDoor">The <see cref="BaseBreakableDoor"/> of the door.</param>
    /// <returns>The requested door wrapper or null if the input was null.</returns>
    [return: NotNullIfNotNull(nameof(baseBreakableDoor))]
    public static BreakableDoor? Get(BaseBreakableDoor? baseBreakableDoor)
    {
        if (baseBreakableDoor == null)
        {
            return null;
        }

        return TryGet(baseBreakableDoor, out BreakableDoor? item) ? item : (BreakableDoor)CreateDoorWrapper(baseBreakableDoor);
    }

    /// <summary>
    /// Tries to get the <see cref="BreakableDoor"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseBreakableDoor">The <see cref="BaseBreakableDoor"/> of the door.</param>
    /// <param name="door">The requested door wrapper.</param>
    /// <returns><see langword="true"/> if the door wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseBreakableDoor? baseBreakableDoor, [NotNullWhen(true)] out BreakableDoor? door)
    {
        if (baseBreakableDoor == null)
        {
            door = null;
            return false;
        }

        return Dictionary.TryGetValue(baseBreakableDoor, out door) && door != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register(AssetIdToTargetType, (List<BaseBreakableDoor> x) => prefabs = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseBreakableDoor">The base <see cref="BaseBreakableDoor"/> object.</param>
    internal BreakableDoor(BaseBreakableDoor baseBreakableDoor)
        : base(baseBreakableDoor)
    {
        Base = baseBreakableDoor;

        if (CanCache)
        {
            Dictionary.Add(baseBreakableDoor, this);
        }
    }

    /// <summary>
    /// The base <see cref="BaseBreakableDoor"/> object.
    /// </summary>
    public new BaseBreakableDoor Base { get; }

    /// <summary>
    /// The <see cref="BreakableDoorType"/> of this door.
    /// </summary>
    /// <remarks>
    /// Only applies to doors that are spawned dynamically between rooms or through plugins.
    /// </remarks>
    public BreakableDoorType SpawnableType => AssetIdToTargetType.TryGetValue(Base.netIdentity.assetId, out BreakableDoorType type) ? type : BreakableDoorType.None;

    /// <summary>
    /// Gets or sets whether SCP-106 can pass through the door when it's not closed and locked.
    /// </summary>
    public bool Is106Passable
    {
        get => Base.IsScp106Passable;
        set => Base.IsScp106Passable = value;
    }

    /// <summary>
    /// Gets or sets the max health used when spawning.
    /// </summary>
    public float MaxHealth
    {
        get => Base.MaxHealth;
        set => Base.MaxHealth = value;
    }

    /// <summary>
    /// Gets or sets the remaining health of the door.
    /// </summary>
    public float Health
    {
        get => Base.RemainingHealth;
        set => Base.RemainingHealth = value;
    }

    /// <summary>
    /// Gets or sets whether the door is broken.
    /// </summary>
    /// <remarks>
    /// Some doors can not be unbroken.
    /// </remarks>
    public bool IsBroken
    {
        get => Base.IsDestroyed;
        set => Base.IsDestroyed = value;
    }

    /// <summary>
    /// Gets or sets the <see cref="DoorDamageType"/> to block from taking health away from the door.
    /// </summary>
    public DoorDamageType IgnoreDamageSources
    {
        get => Base.IgnoredDamageSources;
        set => Base.IgnoredDamageSources = value;
    }

    /// <summary>
    /// Damage the door by specified amount.
    /// </summary>
    /// <param name="damage">The amount of damage to apply.</param>
    /// <param name="type">The <see cref="DoorDamageType"/> to apply.</param>
    /// <returns>True if the doors took damage, otherwise false.</returns>
    public bool TryDamage(float damage, DoorDamageType type = DoorDamageType.ServerCommand)
        => Base.ServerDamage(damage, type);

    /// <summary>
    /// Break the door.
    /// </summary>
    /// <param name="type">The <see cref="DoorDamageType"/> to apply.</param>
    /// <returns>True if the doors took damage, otherwise false.</returns>
    public bool TryBreak(DoorDamageType type = DoorDamageType.ServerCommand)
        => TryDamage(float.MaxValue, type);

    /// <summary>
    /// Tries to repair the door.
    /// <remarks>Sets the doors health back to <see cref="MaxHealth"/> if the door is broken otherwise it does nothing.</remarks>
    /// </summary>
    /// <returns>True if the door was repaired, otherwise false.</returns>
    public bool TryRepair() => Base.ServerRepair();

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
