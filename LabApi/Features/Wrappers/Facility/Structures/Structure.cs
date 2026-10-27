using Generators;
using InventorySystem.Items.MicroHID;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using Mirror;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper over the <see cref="SpawnableStructure"/> object.
/// </summary>
public class Structure
{
    /// <summary>
    /// Contains all the handlers for constructing wrappers for the associated base game types.
    /// </summary>
    private static readonly Dictionary<Type, Func<SpawnableStructure, Structure>> TypeWrappers = [];

    /// <summary>
    /// Contains all the cached structures, accessible through their <see cref="SpawnableStructure"/>.
    /// </summary>
    public static Dictionary<SpawnableStructure, Structure> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Structure"/> instances.
    /// </summary>
    public static IReadOnlyCollection<Structure> List => Dictionary.Values;

    /// <summary>
    /// Gets the structure wrapper from the <see cref="Dictionary"/> or creates a new one if it doesn't exist and the provided <see cref="SpawnableStructure"/> was not null.
    /// </summary>
    /// <param name="spawnableStructure">The <see cref="Base"/> of the structure.</param>
    /// <returns>The requested structure or null.</returns>
    [return: NotNullIfNotNull(nameof(spawnableStructure))]
    public static Structure? Get(SpawnableStructure? spawnableStructure)
    {
        if (spawnableStructure == null)
        {
            return null;
        }

        return TryGet(spawnableStructure, out Structure? structure) ? structure : CreateStructureWrapper(spawnableStructure);
    }

    /// <summary>
    /// Tries to get the structure wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="spawnableStructure">The <see cref="Base"/> of the structure.</param>
    /// <param name="structure">The requested structure.</param>
    /// <returns>True of the structure exists, otherwise false.</returns>
    public static bool TryGet(SpawnableStructure? spawnableStructure, [NotNullWhen(true)] out Structure? structure)
    {
        if (spawnableStructure == null)
        {
            structure = null;
            return false;
        }

        return Dictionary.TryGetValue(spawnableStructure, out structure) && structure != null;
    }

    /// <summary>
    /// Initializes the <see cref="Structure"/> wrapper by subscribing to <see cref="SpawnableStructure"/> events.
    /// </summary>
    [InitializeWrapper]
    internal static void Initialize()
    {
        SpawnableStructure.OnAdded += OnAdded;
        SpawnableStructure.OnRemoved += OnRemoved;

        Register<SpawnableStructure>(x => x.StructureType == StructureType.Workstation ? new Workstation(x) : null!);
        Register<GeneratorBase>(x => new Generator(x));
        Register<Scp079Generator>(x => new Generator(x));
        Register<EmergencyGenerator>(x => new Generator(x));
        Register<MapGeneration.Distributors.Locker>(x =>
        {
            return x.StructureType switch
            {
                StructureType.SmallWallCabinet => new WallCabinet(x),
                StructureType.StandardLocker => new StandardLocker(x),
                StructureType.LargeGunLocker => x.Chambers.Length > 9 ? new LargeLocker(x) : new RifleRackLocker(x),
                _ => null!,
            };
        });
        Register<PedestalScpLocker>(x => new PedestalLocker(x));
        Register<MapGeneration.Distributors.ExperimentalWeaponLocker>(x => new ExperimentalWeaponLocker(x));
        Register<MicroHIDPedestal>(x => new MicroPedestal(x));
    }

    /// <summary>
    /// Creates a new wrapper from the base game object.
    /// </summary>
    /// <param name="structure">The base game structure to wrap.</param>
    /// <returns>The newly created wrapper.</returns>
    protected static Structure CreateStructureWrapper(SpawnableStructure structure)
    {
        Type targetType = structure.GetType();
        if (!TypeWrappers.TryGetValue(targetType, out Func<SpawnableStructure, Structure> handler))
        {
#if DEBUG
            Logger.Warn($"Unable to find {nameof(Structure)} wrapper for {targetType.Name}, backup up to base constructor!");
#endif
            return new Structure(structure);
        }

        Structure? wrapper = handler?.Invoke(structure);
        if (wrapper == null)
        {
            Logger.Error($"Failed to create structure wrapper. A handler returned null for type {structure.GetType()}");
            return null!;
        }

        return wrapper!;
    }

    /// <summary>
    /// Private method to handle the creation of new structures in the server.
    /// </summary>
    /// <param name="structure">The <see cref="SpawnableStructure"/> that was created.</param>
    private static void OnAdded(SpawnableStructure structure)
    {
        if (!Dictionary.ContainsKey(structure))
        {
            _ = CreateStructureWrapper(structure);
        }
    }

    /// <summary>
    /// Private method to handle the removal of structures from the server.
    /// </summary>
    /// <param name="spawnableStructure">The <see cref="SpawnableStructure"/> that was removed.</param>
    private static void OnRemoved(SpawnableStructure spawnableStructure)
    {
        if (Dictionary.TryGetValue(spawnableStructure, out Structure structure))
        {
            structure.OnRemove();
        }
    }

    /// <summary>
    /// A private method to handle the addition of wrapper handlers.
    /// </summary>
    /// <typeparam name="T">The derived base game type to handle.</typeparam>
    /// <param name="constructor">A handler to construct the wrapper with the base game instance.</param>
    private static void Register<T>(Func<T, Structure> constructor)
        where T : SpawnableStructure
    {
        TypeWrappers.Add(typeof(T), x => constructor((T)x));
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="spawnableStructure">The base <see cref="SpawnableStructure"/> object.</param>
    internal Structure(SpawnableStructure spawnableStructure)
    {
        Base = spawnableStructure;
        IsPrefab = spawnableStructure.IsSpawnablePrefab();

        if (CanCache)
        {
            Dictionary.Add(spawnableStructure, this);
        }
    }

    /// <summary>
    /// The base <see cref="SpawnableStructure"/> object.
    /// </summary>
    public SpawnableStructure Base { get; }

    /// <summary>
    /// Whether the <see cref="Base"/> is the prefab instance.
    /// </summary>
    public bool IsPrefab { get; }

    /// <summary>
    /// Gets the structure's <see cref="UnityEngine.GameObject"/>.
    /// </summary>
    public GameObject GameObject => Base.gameObject;

    /// <summary>
    /// Gets the structure's <see cref="UnityEngine.Transform"/>.
    /// </summary>
    public Transform Transform => Base.transform;

    /// <summary>
    /// Gets or sets the structure's position.
    /// </summary>
    /// <remarks>
    /// Structures may require respawning on the client via appropriate methods for it to apply correctly.
    /// </remarks>
    public Vector3 Position
    {
        get => Transform.position;
        set => Transform.position = value;
    }

    /// <summary>
    /// Gets or sets the structure's rotation around the y-axis.
    /// </summary>
    /// <remarks>
    /// Structures may require respawning on the client via appropriate methods for it to apply correctly.
    /// </remarks>
    public Quaternion Rotation
    {
        get => Transform.rotation;
        set => Transform.rotation = value;
    }

    /// <summary>
    /// Gets whether the structure was destroyed.
    /// </summary>
    public bool IsDestroyed => Base == null || GameObject == null;

    /// <summary>
    /// Whether the structure is spawned on the client.
    /// </summary>
    public bool IsNetworkSpawned => Base.netIdentity.netId != 0;

    /// <summary>
    /// Gets the <see cref="Room"/> based on the structures <see cref="Position"/>.
    /// </summary>
    public Room? Room => Room.Get(Base.ParentRoom);

    /// <summary>
    /// Whether to cache the wrapper.
    /// </summary>
    protected internal bool CanCache => !IsDestroyed && !IsPrefab && Base.isActiveAndEnabled;

    /// <summary>
    /// Spawns the structure.
    /// </summary>
    public void Spawn()
    {
        if (!IsDestroyed)
        {
            NetworkServer.Spawn(GameObject);
        }
    }

    /// <summary>
    /// Destroys the structure.
    /// </summary>
    public void Destroy()
    {
        if (!IsDestroyed)
        {
            NetworkServer.Destroy(GameObject);
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"[{GetType().Name}: Position={Position}, Rotation={Rotation.eulerAngles}, IsDestroyed={IsDestroyed}]";
    }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal virtual void OnRemove()
    {
        Dictionary.Remove(Base);
    }
}
