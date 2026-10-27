using Generators;
using Interactables.Interobjects.DoorUtils;
using LabApi.Features.Enums;
using LabApi.Features.Networking;
using MapGeneration;
using MapGeneration.Distributors;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Utils.NonAllocLINQ;
using static MapGeneration.Distributors.GeneratorBase;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="GeneratorBase">generators</see>, the in-game generators.
/// </summary>
public class Generator : Structure
{
    /// <summary>
    /// List of all <see cref="GeneratorBase"/> prefab instances.
    /// </summary>
    private static List<GeneratorBase> prefabs = null!;

    /// <summary>
    /// <see cref="GeneratorType"/> based on the prefabs network asset id.
    /// </summary>
    private static readonly Dictionary<uint, GeneratorType> AssetIdToTargetType = new()
    {
        { 370796892, GeneratorType.EmergencyGenerator },
        { 2724603877, GeneratorType.Scp079Generator },
    };

    /// <summary>
    /// Contains all the cached <see cref="GeneratorBase">generators</see> in the game, accessible through their <see cref="GeneratorBase"/>.
    /// </summary>
    public static new Dictionary<GeneratorBase, Generator> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Generator"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<Generator> List => Dictionary.Values;

    /// <summary>
    /// Contains generators in a list by room they are in. Generators that have been spawned without an assigned room are not inside of this collection.
    /// </summary>
    private static Dictionary<Room, List<Generator>> GeneratorsByRoom { get; } = [];

    /// <inheritdoc cref="Create(GeneratorType, Vector3, Quaternion, Vector3, bool)"/>
    public static Generator? Create(GeneratorType type, bool networkSpawn = true)
        => Create(type, Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(GeneratorType, Vector3, Quaternion, Vector3, bool)"/>
    public static Generator? Create(GeneratorType type, Vector3 position, bool networkSpawn = true)
        => Create(type, position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(GeneratorType, Vector3, Quaternion, Vector3, bool)"/>
    public static Generator? Create(GeneratorType type, Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(type, position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new generator.
    /// </summary>
    /// <param name="type">The <see cref="GeneratorType"/> prefab variant to spawn.</param>
    /// <param name="position">The initial position.</param>
    /// <param name="rotation">The initial rotation.</param>
    /// <param name="scale">The initial scale.</param>
    /// <param name="networkSpawn">Whether to spawn the generator on the client.</param>
    /// <returns>The created generator.</returns>
    public static Generator? Create(GeneratorType type, Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (!prefabs.TryGetFirst(x => AssetIdToTargetType.TryGetValue(x.netIdentity.assetId, out GeneratorType t) && t == type, out GeneratorBase prefab))
        {
            Console.Logger.Warn($"No prefab with type {type} found.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the generator wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist and the provided <see cref="GeneratorBase"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="baseGenerator">The <see cref="GeneratorBase"/> of the generator.</param>
    /// <returns>The requested wrapper or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(baseGenerator))]
    public static Generator? Get(GeneratorBase? baseGenerator)
    {
        if (baseGenerator == null)
        {
            return null;
        }

        return TryGet(baseGenerator, out Generator? generator) ? generator : (Generator)CreateStructureWrapper(baseGenerator);
    }

    /// <summary>
    /// Tries to get the <see cref="Generator"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseGenerator">The <see cref="GeneratorBase"/> of the generator.</param>
    /// <param name="generator">The requested generator wrapper.</param>
    /// <returns><see langword="true"/> if the generator wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(GeneratorBase? baseGenerator, [NotNullWhen(true)] out Generator? generator)
    {
        if (baseGenerator == null)
        {
            generator = null;
            return false;
        }

        return Dictionary.TryGetValue(baseGenerator, out generator) && generator != null;
    }

    /// <summary>
    /// Gets the generator wrapper from the <see cref="GeneratorsByRoom"/> or returns <see langword="null"/> if specified room does not have any.
    /// </summary>
    /// <param name="room">Target room.</param>
    /// <param name="generators">Generators found.</param>
    /// <returns>Whether the generator was found.</returns>
    public static bool TryGetFromRoom(Room room, [NotNullWhen(true)] out List<Generator>? generators) => GeneratorsByRoom.TryGetValue(room, out generators);

    /// <summary>
    /// Initializes the generators by room caching for map generation.
    /// </summary>
    [InitializeWrapper]
    internal static void InitializeCaching()
    {
        SeedSynchronizer.OnGenerationFinished += SeedSynchronizer_OnGenerationFinished;
        SpawnablePrefabs.Register(AssetIdToTargetType, (List<GeneratorBase> x) => prefabs = x);
    }

    private static void SeedSynchronizer_OnGenerationFinished()
    {
        foreach (Generator generator in List)
        {
            generator.TryRegisterByRoom();
        }
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="generator">The <see cref="GeneratorBase"/> of the generator.</param>
    internal Generator(GeneratorBase generator)
        : base(generator)
    {
        Base = generator;

        if (CanCache)
        {
            Dictionary.Add(generator, this);
            TryRegisterByRoom();
        }
    }

    /// <summary>
    /// The base object.
    /// </summary>
    public new GeneratorBase Base { get; }

    /// <summary>
    /// Gets or sets the activation time it takes for generator to go from <see cref="TotalActivationTime">maximum time</see> (this value) to 0.
    /// </summary>
    public float TotalActivationTime
    {
        get => Base.TotalActivationTime;
        set => Base.TotalActivationTime = value;
    }

    /// <summary>
    /// Gets or sets the activation time it takes for generator to go from 0 to <see cref="TotalActivationTime">maximum time</see>.
    /// </summary>
    public float TotalDeactivationTime
    {
        get => Base.TotalDeactivationTime;
        set => Base.TotalDeactivationTime = value;
    }

    /// <summary>
    /// Gets or sets the required <see cref="DoorPermissionFlags"/> to unlock the generator.
    /// </summary>
    public DoorPermissionFlags RequiredPermissions
    {
        get => Base.RequiredPermissions;
        set => Base.RequiredPermissions = value;
    }

    /// <summary>
    /// Gets the dropdown speed at which is generator countdown going back up to the maximum value.
    /// </summary>
    public float DropdownSpeed => Base.DropdownSpeed;

    /// <summary>
    /// Gets whether the generation is ready to be activated.
    /// </summary>
    public bool ActivationReady => Base.ActivationReady;

    /// <summary>
    /// Gets or sets whether the generator is opened.
    /// </summary>
    public bool IsOpen
    {
        get => Base.IsOpen;
        set => Base.IsOpen = value;
    }

    /// <summary>
    /// Gets or sets whether the generator is unlocked.
    /// </summary>
    public bool IsUnlocked
    {
        get => Base.IsUnlocked;
        set => Base.IsUnlocked = value;
    }

    /// <summary>
    /// Gets the time it takes the generator to be activated (lever pulled).
    /// </summary>
    public float ActivationTime => Base.ActivationTime;

    /// <summary>
    /// Gets or sets whether the generator is engaged.
    /// </summary>
    public bool Engaged
    {
        get => Base.Engaged;
        set => Base.Engaged = value;
    }

    /// <summary>
    /// Gets or sets whether the generator is activating.
    /// </summary>
    public bool Activating
    {
        get => Base.Activating;
        set => Base.Activating = value;
    }

    /// <summary>
    /// Gets or sets the remaining amount of seconds till activation.
    /// </summary>
    public short RemainingTime
    {
        get => Base.RemainingTime;
        set => Base.RemainingTime = value;
    }

    /// <summary>
    /// Runs the interaction of specified <see cref="Player"/> on specified <see cref="GeneratorColliderId"/> collider.
    /// </summary>
    /// <param name="player">The player to trigger the interaction.</param>
    /// <param name="collider">The <see cref="GeneratorColliderId"/> triggered.</param>
    public void ServerInteract(Player player, GeneratorColliderId collider) => Base.ServerInteract(player.ReferenceHub, (byte)collider);

    /// <summary>
    /// Plays the denied sound cue on the client.
    /// </summary>
    /// <param name="flags">The permissions used to attempt opening the generator. Used to animate the generator panel.</param>
    public void PlayerDeniedBeep(DoorPermissionFlags flags) => Base.RpcDenied(flags);

    /// <summary>
    /// An internal method remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();

        if (Base.ParentRoom == null)
        {
            Dictionary.Remove(Base);
            return;
        }

        Room? room = Room.Get(Base.ParentRoom);

        // Room is null after round restart, try find it by iterating over the existing dictionary
        if (room == null)
        {
            Room? potentialRoom = null;
            foreach (var kvp in GeneratorsByRoom)
            {
                if (kvp.Value.Contains(this))
                {
                    potentialRoom = kvp.Key;
                    break;
                }
            }

            room = potentialRoom;
        }

        if (room != null && GeneratorsByRoom.TryGetValue(room, out List<Generator> list))
        {
            list.Remove(this);

            if (list.Count == 0)
            {
                GeneratorsByRoom.Remove(room);
            }
        }

        Dictionary.Remove(Base);
    }

    private void TryRegisterByRoom()
    {
        foreach (var kvp in GeneratorsByRoom)
        {
            if (kvp.Value.Contains(this))
            {
                return;
            }
        }

        if (Base.ParentRoom == null)
        {
            return;
        }

        Room? room = Room.Get(Base.ParentRoom);

        if (room == null)
        {
            return;
        }

        if (!GeneratorsByRoom.TryGetValue(room, out List<Generator> list))
        {
            list = [];
            GeneratorsByRoom.Add(room, list);
        }

        list.Add(this);
    }
}