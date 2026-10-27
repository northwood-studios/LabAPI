using AdminToys;
using Generators;
using LabApi.Features.Enums;
using LabApi.Features.Networking;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Utils.NonAllocLINQ;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Wrapper for the <see cref="ShootingTarget"/> class.
/// </summary>
public class ShootingTargetToy : AdminToy
{
    private static List<ShootingTarget> prefabs = null!;

    private static readonly Dictionary<uint, ShootingTargetToyType> AssetIdToTargetType = new()
    {
        { 3613149668, ShootingTargetToyType.Binary },
        { 858699872, ShootingTargetToyType.DBoy },
        { 1704345398, ShootingTargetToyType.Sport },
    };

    /// <summary>
    /// Contains all the shooting target toys, accessible through their <see cref="Base"/>.
    /// </summary>
    public static new Dictionary<ShootingTarget, ShootingTargetToy> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all instances of <see cref="ShootingTargetToy"/>.
    /// </summary>
    public static new IReadOnlyCollection<ShootingTargetToy> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static ShootingTargetToy? Create(Transform? parent = null, bool networkSpawn = true)
        => Create(Vector3.zero, parent, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static ShootingTargetToy? Create(Vector3 position, Transform? parent = null, bool networkSpawn = true)
        => Create(position, Quaternion.identity, parent, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static ShootingTargetToy? Create(Vector3 position, Quaternion rotation, Transform? parent = null, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, parent, networkSpawn);

    /// <inheritdoc cref="Create(ShootingTargetToyType, Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static ShootingTargetToy? Create(Vector3 position, Quaternion rotation, Vector3 scale, Transform? parent = null, bool networkSpawn = true)
        => Create(ShootingTargetToyType.DBoy, position, rotation, scale, parent, networkSpawn);

    /// <summary>
    /// Creates a new shooting target toy.
    /// </summary>
    /// <param name="type">The <see cref="ShootingTargetToyType"/> prefab variant to spawn.</param>
    /// <param name="position">The initial local position.</param>
    /// <param name="rotation">The initial local rotation.</param>
    /// <param name="scale">The initial local scale.</param>
    /// <param name="parent">The parent transform.</param>
    /// <param name="networkSpawn">Whether to spawn the toy on the client.</param>
    /// <returns>The created shooting target toy.</returns>
    public static ShootingTargetToy? Create(ShootingTargetToyType type, Vector3 position, Quaternion rotation, Vector3 scale, Transform? parent = null, bool networkSpawn = true)
    {
        if (!prefabs.TryGetFirst(x => AssetIdToTargetType.TryGetValue(x.netIdentity.assetId, out ShootingTargetToyType t) && t == type, out ShootingTarget prefab))
        {
            Console.Logger.Warn($"No prefab with type {type} found.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, parent, networkSpawn));
    }

    /// <summary>
    /// Gets the shooting target toy wrapper from the <see cref="Dictionary"/> or creates a new one if it doesn't exist and the provided <see cref="ShootingTarget"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="shootingTarget">The <see cref="Base"/> of the shooting target toy.</param>
    /// <returns>The requested shooting target toy or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(shootingTarget))]
    public static ShootingTargetToy? Get(ShootingTarget? shootingTarget)
    {
        if (shootingTarget == null)
        {
            return null;
        }

        return TryGet(shootingTarget, out ShootingTargetToy? toy) ? toy : (ShootingTargetToy)CreateAdminToyWrapper(shootingTarget);
    }

    /// <summary>
    /// Tries to get the shooting target toy wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="shootingTarget">The <see cref="Base"/> of the shooting target toy.</param>
    /// <param name="shootingTargetToy">The requested shooting target toy.</param>
    /// <returns><see langword="true"/> if the shooting target exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(ShootingTarget? shootingTarget, [NotNullWhen(true)] out ShootingTargetToy? shootingTargetToy)
    {
        if (shootingTarget == null)
        {
            shootingTargetToy = null;
            return false;
        }

        return Dictionary.TryGetValue(shootingTarget, out shootingTargetToy) && shootingTargetToy != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register(AssetIdToTargetType, (List<ShootingTarget> x) => prefabs = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="shootingTarget">The base <see cref="ShootingTarget"/> object.</param>
    internal ShootingTargetToy(ShootingTarget shootingTarget)
        : base(shootingTarget)
    {
        Base = shootingTarget;

        if (CanCache)
        {
            Dictionary.Add(shootingTarget, this);
        }
    }

    /// <summary>
    /// The <see cref="ShootingTarget"/> object.
    /// </summary>
    public new ShootingTarget Base { get; }

    /// <summary>
    /// Gets the <see cref="ShootingTargetToyType"/> of the target.
    /// </summary>
    public ShootingTargetToyType SpawnableType => AssetIdToTargetType.TryGetValue(Base.netIdentity.assetId, out ShootingTargetToyType type) ? type : ShootingTargetToyType.None;

    /// <summary>
    /// Gets or sets whether other players can see your interactions.
    /// </summary>
    public bool IsGlobal
    {
        get => Base.Network_syncMode;
        set => Base.Network_syncMode = value;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[ShootingTargetToy: IsGlobal={IsGlobal}]";
    }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
