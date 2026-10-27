using Generators;
using InventorySystem.Items;
using LabApi.Features.Enums;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using NorthwoodLib.Pools;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine;
using Utils.NonAllocLINQ;
using BaseLocker = MapGeneration.Distributors.Locker;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper over the <see cref="BaseLocker"/> object.
/// </summary>
public class Locker : Structure
{
    /// <summary>
    /// List of all <see cref="BaseLocker"/> prefab instances.
    /// </summary>
    private static List<BaseLocker> prefabs = null!;

    /// <summary>
    /// <see cref="LockerStructureType"/> based on the prefabs network asset id.
    /// </summary>
    private static readonly Dictionary<uint, LockerStructureType> AssetIdToTargetType = new()
    {
        { 1964083310, LockerStructureType.Standard },
        { 2830750618, LockerStructureType.Large },
        { 3352879624, LockerStructureType.RifleRack },
        { 4040822781, LockerStructureType.PainkillerCabinet },
        { 2525847434, LockerStructureType.AdrenalineCabinet },
    };

    /// <summary>
    /// Contains all the cached lockers, accessible through their <see cref="BaseLocker"/>.
    /// </summary>
    public static new Dictionary<BaseLocker, Locker> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Locker"/> instances.
    /// </summary>
    public static new IReadOnlyCollection<Locker> List => Dictionary.Values;

    /// <inheritdoc cref="Create(LockerStructureType, Vector3, Quaternion, Vector3, bool)"/>
    public static Locker? Create(LockerStructureType type, bool networkSpawn = true)
        => Create(type, Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(LockerStructureType, Vector3, Quaternion, Vector3, bool)"/>
    public static Locker? Create(LockerStructureType type, Vector3 position, bool networkSpawn = true)
        => Create(type, position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(LockerStructureType, Vector3, Quaternion, Vector3, bool)"/>
    public static Locker? Create(LockerStructureType type, Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(type, position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new locker.
    /// </summary>
    /// <param name="type">The <see cref="LockerStructureType"/> prefab variant to spawn.</param>
    /// <param name="position">The initial position.</param>
    /// <param name="rotation">The initial rotation.</param>
    /// <param name="scale">The initial scale.</param>
    /// <param name="networkSpawn">Whether to spawn the locker on the client.</param>
    /// <returns>The created locker.</returns>
    public static Locker? Create(LockerStructureType type, Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (!prefabs.TryGetFirst(x => AssetIdToTargetType.TryGetValue(x.netIdentity.assetId, out LockerStructureType t) && t == type, out BaseLocker prefab))
        {
            Console.Logger.Warn($"No prefab with type {type} found.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the locker wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist and the provided <see cref="BaseLocker"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="baseLocker">The <see cref="Base"/> of the locker.</param>
    /// <returns>The requested wrapper or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(baseLocker))]
    public static Locker? Get(BaseLocker? baseLocker)
    {
        if (baseLocker == null)
        {
            return null;
        }

        return TryGet(baseLocker, out Locker? found) ? found : (Locker)CreateStructureWrapper(baseLocker);
    }

    /// <summary>
    /// Tries to get the <see cref="Locker"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseLocker">The <see cref="BaseLocker"/> of the locker.</param>
    /// <param name="locker">The requested locker wrapper.</param>
    /// <returns><see langword="true"/> if the locker wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseLocker? baseLocker, [NotNullWhen(true)] out Locker? locker)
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
        => SpawnablePrefabs.Register(AssetIdToTargetType, (List<BaseLocker> x) => prefabs = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseLocker">The base <see cref="BaseLocker"/> object.</param>
    internal Locker(BaseLocker baseLocker)
        : base(baseLocker)
    {
        Base = baseLocker;
        Chambers = baseLocker.Chambers.Select(static x => LockerChamber.Get(x)).ToArray();

        if (CanCache)
        {
            Dictionary.Add(baseLocker, this);
        }
    }

    /// <summary>
    /// The base <see cref="BaseLocker"/> object.
    /// </summary>
    public new BaseLocker Base { get; }

    /// <summary>
    /// Gets a readonly list of all locker's <see cref="LockerChamber"/> instances.
    /// </summary>
    public IReadOnlyList<LockerChamber> Chambers { get; }

    /// <summary>
    /// Gets or sets the <see cref="LockerLoot"/> used to fill the chamber.
    /// </summary>
    /// <remarks>
    /// Loot is used when the locker is first spawned and when calling one of the <see cref="FillChambers"/> methods.
    /// Use <see cref="LockerChamber.AddItem(ItemType)"/> or <see cref="LockerChamber.RemoveItem(Pickup)"/> if you want to edit the contents of chambers directly.
    /// </remarks>
    public LockerLoot[] Loot
    {
        get => Base.Loot;
        set => Base.Loot = value;
    }

    /// <summary>
    /// Gets or sets the minimum number of chambers to fill.
    /// </summary>
    /// <remarks>
    /// Setting this to 0 will fill all chambers.
    /// </remarks>
    public int MinChambersToFill
    {
        get => Base.MinChambersToFill;
        set => Base.MinChambersToFill = value;
    }

    /// <summary>
    /// Gets or sets the maximum number of chambers to fill.
    /// This value is ignored if <see cref="MinChambersToFill"/> is 0.
    /// </summary>
    public int MaxChambersToFill
    {
        get => Base.MaxChambersToFill;
        set => Base.MaxChambersToFill = value;
    }

    /// <summary>
    /// Gets whether all the <see cref="Chambers"/> are <see cref="LockerChamber.IsEmpty"/>.
    /// </summary>
    public bool IsEmpty => Chambers.All(x => x.IsEmpty);

    /// <summary>
    /// Gets the <see cref="LockerStructureType"/> variant.
    /// </summary>
    public LockerStructureType SpawnableType => AssetIdToTargetType.TryGetValue(Base.netIdentity.assetId, out LockerStructureType type) ? type : LockerStructureType.None;

    /// <summary>
    /// Adds a new <see cref="LockerLoot"/> entry to the possible spawnable <see cref="Loot"/>.
    /// </summary>
    /// <param name="type">The <see cref="ItemType"/> to spawn. <see cref="LockerChamber"/> might only support certain <see cref="ItemType"/> values see <see cref="LockerChamber.AcceptableItems"/>.</param>
    /// <param name="remainingUses">The number of times this loot is selected to spawn in a chamber.</param>
    /// <param name="probabilityPoints">The probability weight given for this loot to spawn over other <see cref="LockerLoot"/> instances.</param>
    /// <param name="minPerChamber">The minimum number of items to spawn per chamber.</param>
    /// <param name="maxPerChamber">The maximum number of items to spawn per chamber.</param>
    /// <remarks>
    /// Note that after a chamber is filled the <see cref="LockerLoot"/> remaining uses are modified based on how many times it was added to the locker.
    /// <see cref="LockerLoot"/> is only used for when filling a locker see <see cref="FillChambers"/>, if you want to change the contents of a locker see <see cref="LockerChamber.AddItem(ItemType)"/> and <see cref="LockerChamber.RemoveItem(Pickup)"/>.
    /// </remarks>
    public void AddLockerLoot(ItemType type, int remainingUses, int probabilityPoints, int minPerChamber, int maxPerChamber)
    {
        LockerLoot loot = new()
        {
            TargetItem = type,
            RemainingUses = remainingUses,
            ProbabilityPoints = probabilityPoints,
            MinPerChamber = minPerChamber,
            MaxPerChamber = maxPerChamber,
        };

        Base.Loot = [.. Base.Loot, loot];
    }

    /// <summary>
    /// Removes an existing <see cref="LockerLoot"/> from the possible spawnable <see cref="Loot"/>.
    /// </summary>
    /// <param name="loot">The <see cref="LockerLoot"/> instance to remove.</param>
    public void RemoveLockerLoot(LockerLoot loot) => Base.Loot = Base.Loot.Except([loot]).ToArray();

    /// <summary>
    /// Removes all <see cref="LockerLoot"/> instances from <see cref="Loot"/>.
    /// </summary>
    public void ClearLockerLoot() => Base.Loot = [];

    /// <summary>
    /// Fill chambers randomly with items chosen from <see cref="Loot"/>.
    /// </summary>
    public void FillChambers()
    {
        List<LockerChamber> chambers = ListPool<LockerChamber>.Shared.Rent();
        if (MinChambersToFill != 0 && MaxChambersToFill >= MinChambersToFill)
        {
            int removeCount = Chambers.Count - UnityEngine.Random.Range(MinChambersToFill, MaxChambersToFill + 1);
            for (int i = 0; i < removeCount; i++)
            {
                chambers.RemoveAt(UnityEngine.Random.Range(0, chambers.Count));
            }
        }

        foreach (LockerChamber chamber in chambers)
        {
            chamber.Fill();
        }

        ListPool<LockerChamber>.Shared.Return(chambers);
    }

    /// <summary>
    /// Fill all chambers randomly with items chosen from <see cref="Loot"/>.
    /// </summary>
    /// <remarks>
    /// Ignores <see cref="MinChambersToFill"/> and <see cref="MaxChambersToFill"/>.
    /// </remarks>
    public void FillAllChambers()
    {
        foreach (LockerChamber chamber in Chambers)
        {
            chamber.Fill();
        }
    }

    /// <summary>
    /// Removes all items from all chambers.
    /// </summary>
    public void ClearAllChambers()
    {
        foreach (LockerChamber chamber in Chambers)
        {
            chamber.RemoveAllItems();
        }
    }

    /// <summary>
    /// Opens all chamber doors.
    /// </summary>
    public void OpenAllChambers()
    {
        foreach (LockerChamber chamber in Chambers)
        {
            chamber.IsOpen = true;
        }
    }

    /// <summary>
    /// Closes all chamber doors.
    /// </summary>
    public void CloseAllChambers()
    {
        foreach (LockerChamber chamber in Chambers)
        {
            chamber.IsOpen = false;
        }
    }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);

        foreach (LockerChamber chamber in Chambers)
        {
            chamber.OnRemove();
        }
    }
}
