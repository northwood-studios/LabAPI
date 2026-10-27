using Generators;
using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine;
using BaseExperimentalWeaponLocker = MapGeneration.Distributors.ExperimentalWeaponLocker;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Represents the ExperimentalWeaponLocker prefab instance.
/// </summary>
public class ExperimentalWeaponLocker : Locker
{
    private static BaseExperimentalWeaponLocker? prefab;

    /// <summary>
    /// Contains all the cached experimental weapon lockers, accessible through their <see cref="BaseExperimentalWeaponLocker"/>.
    /// </summary>
    public static new Dictionary<BaseExperimentalWeaponLocker, ExperimentalWeaponLocker> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="ExperimentalWeaponLocker"/> instances.
    /// </summary>
    public static new IReadOnlyCollection<ExperimentalWeaponLocker> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static ExperimentalWeaponLocker? Create(bool networkSpawn = true)
        => Create(Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static ExperimentalWeaponLocker? Create(Vector3 position, bool networkSpawn = true)
        => Create(position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static ExperimentalWeaponLocker? Create(Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new experimental weapon locker.
    /// </summary>
    /// <param name="position">The initial position.</param>
    /// <param name="rotation">The initial rotation.</param>
    /// <param name="scale">The initial scale.</param>
    /// <param name="networkSpawn">Whether to spawn the locker on the client.</param>
    /// <returns>The created experimental weapon locker.</returns>
    public static ExperimentalWeaponLocker? Create(Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (prefab == null)
        {
            Console.Logger.Warn($"prefab instance was null.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the experimental weapon locker wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist and the provided <see cref="BaseExperimentalWeaponLocker"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="baseLocker">The <see cref="Base"/> of the experimental weapon locker.</param>
    /// <returns>The requested wrapper or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(baseLocker))]
    public static ExperimentalWeaponLocker? Get(BaseExperimentalWeaponLocker? baseLocker)
    {
        if (baseLocker == null)
        {
            return null;
        }

        return TryGet(baseLocker, out ExperimentalWeaponLocker? found) ? found : (ExperimentalWeaponLocker)CreateStructureWrapper(baseLocker);
    }

    /// <summary>
    /// Tries to get the <see cref="ExperimentalWeaponLocker"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseLocker">The <see cref="BaseExperimentalWeaponLocker"/> of the locker.</param>
    /// <param name="locker">The requested experimental weapon locker wrapper.</param>
    /// <returns><see langword="true"/> if the experimental weapon locker wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseExperimentalWeaponLocker? baseLocker, [NotNullWhen(true)] out ExperimentalWeaponLocker? locker)
    {
        if (baseLocker == null)
        {
            locker = null;
            return false;
        }

        return Dictionary.TryGetValue(baseLocker, out locker) && locker != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register<BaseExperimentalWeaponLocker>(x => prefab = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseExperimentalWeaponLocker">The base <see cref="BaseExperimentalWeaponLocker"/> object.</param>
    internal ExperimentalWeaponLocker(BaseExperimentalWeaponLocker baseExperimentalWeaponLocker)
        : base(baseExperimentalWeaponLocker)
    {
        Base = baseExperimentalWeaponLocker;

        if (CanCache)
        {
            Dictionary.Add(baseExperimentalWeaponLocker, this);
        }
    }

    /// <summary>
    /// The base <see cref="BaseExperimentalWeaponLocker"/> object.
    /// </summary>
    public new BaseExperimentalWeaponLocker Base { get; }

    /// <summary>
    /// The experimental weapon's chamber.
    /// </summary>
    public LockerChamber Chamber => Chambers.First();

    /// <summary>
    /// Gets or sets whether the experimental weapon locker is open.
    /// </summary>
    public bool IsOpen
    {
        get => Chamber.IsOpen;
        set => Chamber.IsOpen = value;
    }

    /// <summary>
    /// Gets whether the experimental weapon locker can be interacted with by a <see cref="Player"/>.
    /// </summary>
    public bool CanInteract => Chamber.CanInteract;

    /// <summary>
    /// Gets or sets the <see cref="DoorPermissionFlags"/> required by the <see cref="Player"/> to open/close the experimental weapon locker.
    /// </summary>
    public DoorPermissionFlags RequiredPermissions
    {
        get => Chamber.RequiredPermissions;
        set => Chamber.RequiredPermissions = value;
    }

    /// <summary>
    /// Gets or sets the latest cooldown duration on the experimental weapon locker.
    /// </summary>
    /// <remarks>
    /// Cooldown for door open/close and denied interactions.
    /// </remarks>
    public float TargetCooldown
    {
        get => Chamber.TargetCooldown;
        set => Chamber.TargetCooldown = value;
    }

    /// <summary>
    /// Gets or sets the array of acceptable <see cref="ItemType">item types</see> that can spawn when filling the experimental weapon locker with loot.
    /// </summary>
    public ItemType[] AcceptableItems
    {
        get => Chamber.AcceptableItems;
        set => Chamber.AcceptableItems = value;
    }

    /// <summary>
    /// Fill the experimental weapon locker with random loot from <see cref="Locker.Loot"/> filtered by the <see cref="AcceptableItems"/>.
    /// </summary>
    public void Fill() => Chamber.Fill();

    /// <summary>
    /// Gets all <see cref="Pickup"/> instances currently in the experimental weapon locker.
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> containing all <see cref="Pickup"/> instances.</returns>
    public IEnumerable<Pickup> GetAllItems() => Chamber.GetAllItems();

    /// <summary>
    /// Removes all <see cref="Pickup"/> instances from the experimental weapon locker.
    /// </summary>
    public void RemoveAllItems() => Chamber.RemoveAllItems();

    /// <summary>
    /// Removes the specified <see cref="Pickup"/> from the experimental weapon locker.
    /// </summary>
    /// <param name="pickup">The <see cref="Pickup"/> instance to remove.</param>
    public void RemoveItem(Pickup pickup) => Chamber.RemoveItem(pickup);

    /// <summary>
    /// Creates a new <see cref="Pickup"/> of the specified <see cref="ItemType"/> to add to the experimental weapon locker.
    /// </summary>
    /// <param name="type">The <see cref="ItemType"/> of the new pickup.</param>
    /// <returns>The created <see cref="Pickup"/>.</returns>
    public Pickup AddItem(ItemType type) => Chamber.AddItem(type);

    /// <summary>
    /// Interact with the experimental weapon locker.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> that trigged the interaction.</param>
    public void Interact(Player player) => Chamber.Interact(player);

    /// <summary>
    /// Plays the Access Denied sound for the experimental weapon locker.
    /// </summary>
    /// <param name="flags">The <see cref="DoorPermissionFlags"/> that will be shown on the keycard reader.</param>
    public void PlayDeniedSound(DoorPermissionFlags flags = DoorPermissionFlags.None) => Chamber.PlayDeniedSound(flags);

    /// <summary>
    /// An internal method to remove itself from the cache when the abase object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
