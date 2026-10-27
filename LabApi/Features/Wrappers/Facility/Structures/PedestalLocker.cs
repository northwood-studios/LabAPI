using Generators;
using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using LabApi.Features.Enums;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine;
using Utils.NonAllocLINQ;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Represents the PedestalLocker prefab instances.
/// </summary>
public class PedestalLocker : Locker
{
    /// <summary>
    /// List of all <see cref="PedestalLocker"/> prefab instances.
    /// </summary>
    private static List<PedestalScpLocker> prefabs = null!;

    /// <summary>
    /// <see cref="PedestalLockerType"/> based on the prefabs network asset id.
    /// </summary>
    private static readonly Dictionary<uint, PedestalLockerType> AssetIdToTargetType = new()
    {
        { 2286635216, PedestalLockerType.Scp018 },
        { 664776131, PedestalLockerType.Scp207 },
        { 3724306703, PedestalLockerType.Scp244 },
        { 3849573771, PedestalLockerType.Scp268 },
        { 373821065, PedestalLockerType.Scp500 },
        { 1763950070, PedestalLockerType.Scp1344 },
        { 3372339835, PedestalLockerType.Scp1576 },
        { 3962534659, PedestalLockerType.Scp1853 },
        { 3578915554, PedestalLockerType.Scp2176 },
        { 2399831573, PedestalLockerType.AntiScp207 },
        { 1712001893, PedestalLockerType.Scp1509 },
    };

    /// <summary>
    /// Contains all the cached pedestal lockers, accessible through their <see cref="PedestalScpLocker"/>.
    /// </summary>
    public static new Dictionary<PedestalScpLocker, PedestalLocker> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="PedestalLocker"/> instances.
    /// </summary>
    public static new IReadOnlyCollection<PedestalLocker> List => Dictionary.Values;

    /// <inheritdoc cref="Create(PedestalLockerType, Vector3, Quaternion, Vector3, bool)"/>
    public static PedestalLocker? Create(PedestalLockerType type, bool networkSpawn = true)
        => Create(type, Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(PedestalLockerType, Vector3, Quaternion, Vector3, bool)"/>
    public static PedestalLocker? Create(PedestalLockerType type, Vector3 position, bool networkSpawn = true)
        => Create(type, position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(PedestalLockerType, Vector3, Quaternion, Vector3, bool)"/>
    public static PedestalLocker? Create(PedestalLockerType type, Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(type, position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new pedestal locker.
    /// </summary>
    /// <param name="type">The <see cref="PedestalLockerType"/> prefab variant to spawn.</param>
    /// <param name="position">The initial position.</param>
    /// <param name="rotation">The initial rotation.</param>
    /// <param name="scale">The initial scale.</param>
    /// <param name="networkSpawn">Whether to spawn the locker on the client.</param>
    /// <returns>The created pedestal locker.</returns>
    public static PedestalLocker? Create(PedestalLockerType type, Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (!prefabs.TryGetFirst(x => AssetIdToTargetType.TryGetValue(x.netIdentity.assetId, out PedestalLockerType t) && t == type, out PedestalScpLocker prefab))
        {
            Console.Logger.Warn($"No prefab with type {type} found.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the pedestal wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist and the provided <see cref="PedestalScpLocker"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="basePedestal">The <see cref="Base"/> of the pedestal locker.</param>
    /// <returns>The requested wrapper or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(basePedestal))]
    public static PedestalLocker? Get(PedestalScpLocker? basePedestal)
    {
        if (basePedestal == null)
        {
            return null;
        }

        return TryGet(basePedestal, out PedestalLocker? found) ? found : (PedestalLocker)CreateStructureWrapper(basePedestal);
    }

    /// <summary>
    /// Tries to get the <see cref="PedestalLocker"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseLocker">The <see cref="PedestalScpLocker"/> of the locker.</param>
    /// <param name="locker">The requested locker wrapper.</param>
    /// <returns><see langword="true"/> if the locker wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(PedestalScpLocker? baseLocker, [NotNullWhen(true)] out PedestalLocker? locker)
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
        => SpawnablePrefabs.Register(AssetIdToTargetType, (List<PedestalScpLocker> x) => prefabs = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="pedestalScpLocker">The base <see cref="PedestalScpLocker"/> object.</param>
    internal PedestalLocker(PedestalScpLocker pedestalScpLocker)
        : base(pedestalScpLocker)
    {
        Base = pedestalScpLocker;

        if (CanCache)
        {
            Dictionary.Add(pedestalScpLocker, this);
        }
    }

    /// <summary>
    /// The base <see cref="PedestalScpLocker"/> object.
    /// </summary>
    public new PedestalScpLocker Base { get; }

    /// <summary>
    /// The pedestal's chamber.
    /// </summary>
    public LockerChamber Chamber => Chambers.First();

    /// <summary>
    /// The <see cref="PedestalLockerType"/> variant.
    /// </summary>
    public new PedestalLockerType SpawnableType => AssetIdToTargetType.TryGetValue(Base.netIdentity.assetId, out PedestalLockerType type) ? type : PedestalLockerType.None;

    /// <summary>
    /// Gets or sets whether the pedestal is open.
    /// </summary>
    public bool IsOpen
    {
        get => Chamber.IsOpen;
        set => Chamber.IsOpen = value;
    }

    /// <summary>
    /// Gets whether the pedestal can be interacted with by a <see cref="Player"/>.
    /// </summary>
    public bool CanInteract => Chamber.CanInteract;

    /// <summary>
    /// Gets or sets the <see cref="DoorPermissionFlags"/> required by the <see cref="Player"/> to open/close the pedestal.
    /// </summary>
    public DoorPermissionFlags RequiredPermissions
    {
        get => Chamber.RequiredPermissions;
        set => Chamber.RequiredPermissions = value;
    }

    /// <summary>
    /// Gets or sets the latest cooldown duration on the pedestal.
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
    /// Gets or sets the array of acceptable <see cref="ItemType">item types</see> that can spawn when filling the pedestal with loot.
    /// </summary>
    public ItemType[] AcceptableItems
    {
        get => Chamber.AcceptableItems;
        set => Chamber.AcceptableItems = value;
    }

    /// <summary>
    /// Fill the pedestal with random loot from <see cref="Locker.Loot"/> filtered by the <see cref="AcceptableItems"/>.
    /// </summary>
    public void Fill() => Chamber.Fill();

    /// <summary>
    /// Gets all <see cref="Pickup"/> instances currently in the pedestal.
    /// </summary>
    /// <returns>An <see cref="IEnumerable{T}"/> containing every <see cref="Pickup"/> in this pedestal.</returns>
    public IEnumerable<Pickup> GetAllItems() => Chamber.GetAllItems();

    /// <summary>
    /// Removes all <see cref="Pickup"/> instances from the pedestal.
    /// </summary>
    public void RemoveAllItems() => Chamber.RemoveAllItems();

    /// <summary>
    /// Removes the specified <see cref="Pickup"/> from the pedestal.
    /// </summary>
    /// <param name="pickup">The <see cref="Pickup"/> instance to remove.</param>
    public void RemoveItem(Pickup pickup) => Chamber.RemoveItem(pickup);

    /// <summary>
    /// Creates a new <see cref="Pickup"/> of the specified <see cref="ItemType"/> to add to the pedestal.
    /// </summary>
    /// <param name="type">The <see cref="ItemType"/> of the new pickup.</param>
    /// <returns>The created <see cref="Pickup"/>.</returns>
    public Pickup AddItem(ItemType type) => Chamber.AddItem(type);

    /// <summary>
    /// Interact with the pedestal.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> that trigged the interaction.</param>
    public void Interact(Player player) => Chamber.Interact(player);

    /// <summary>
    /// Plays the Access Denied sound for the pedestal.
    /// </summary>
    /// <param name="flags">The <see cref="DoorPermissionFlags"/> that will be shown on the keycard reader.</param>
    public void PlayDeniedSound(DoorPermissionFlags flags = DoorPermissionFlags.None) => Chamber.PlayDeniedSound(flags);

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
