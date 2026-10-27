using Generators;
using InventorySystem.Items.Firearms.Attachments;
using InventorySystem.Items.MicroHID;
using LabApi.Features.Networking;
using MapGeneration.Distributors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper over the <see cref="WorkstationController"/> object.
/// </summary>
public class Workstation : Structure
{
    private static SpawnableStructure? prefab;

    /// <summary>
    /// Contains all the cached workstations, accessible through their <see cref="SpawnableStructure"/>.
    /// </summary>
    public static new Dictionary<SpawnableStructure, Workstation> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Workstation"/> instances.
    /// </summary>
    public static new IReadOnlyCollection<Workstation> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static Workstation? Create(bool networkSpawn = true)
        => Create(Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static Workstation? Create(Vector3 position, bool networkSpawn = true)
        => Create(position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static Workstation? Create(Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new workstation structure.
    /// </summary>
    /// <param name="position">The initial position.</param>
    /// <param name="rotation">The initial rotation.</param>
    /// <param name="scale">The initial scale.</param>
    /// <param name="networkSpawn">Whether to spawn the structure on the client.</param>
    /// <returns>The created workstation structure.</returns>
    public static Workstation? Create(Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (prefab == null)
        {
            Console.Logger.Warn($"prefab instance was null.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the workstation wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist and the provided <see cref="SpawnableStructure"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="spawnableStructure">The <see cref="Structure.Base"/> of the workstation.</param>
    /// <returns>The requested wrapper or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(spawnableStructure))]
    public static new Workstation? Get(SpawnableStructure? spawnableStructure)
    {
        if (spawnableStructure == null)
        {
            return null;
        }

        return TryGet(spawnableStructure, out Workstation? found) ? found : (Workstation)CreateStructureWrapper(spawnableStructure);
    }

    /// <summary>
    /// Tries to get the <see cref="Workstation"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="spawnableStructure">The <see cref="SpawnableStructure"/> of the workstation.</param>
    /// <param name="workstation">The requested workstation wrapper.</param>
    /// <returns><see langword="true"/> if the workstation wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(SpawnableStructure? spawnableStructure, [NotNullWhen(true)] out Workstation? workstation)
    {
        if (spawnableStructure == null)
        {
            workstation = null;
            return false;
        }

        return Dictionary.TryGetValue(spawnableStructure, out workstation) && workstation != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register<SpawnableStructure>(x => x.GetType() == typeof(SpawnableStructure), x => prefab = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="spawnableStructure">The base <see cref="SpawnableStructure"/> object.</param>
    internal Workstation(SpawnableStructure spawnableStructure)
        : base(spawnableStructure)
    {
        BaseController = spawnableStructure.GetComponent<WorkstationController>();

        if (CanCache)
        {
            Dictionary.Add(spawnableStructure, this);
        }
    }

    /// <summary>
    /// Gets the base <see cref="WorkstationController"/> object.
    /// </summary>
    public WorkstationController BaseController { get; }

    /// <summary>
    /// Gets or sets the current <see cref="WorkstationController.WorkstationStatus"/> of the workstation.
    /// </summary>
    public WorkstationController.WorkstationStatus Status
    {
        get => (WorkstationController.WorkstationStatus)BaseController.Status;
        set => BaseController.NetworkStatus = (byte)value;
    }

    /// <summary>
    /// Gets the stopwatch used by the workstation for logic such as powering up/down, inactive time etc.
    /// </summary>
    public Stopwatch Stopwatch => BaseController.ServerStopwatch;

    /// <summary>
    /// Gets or sets the current user keeping the workstation on.
    /// </summary>
    public Player KnownUser
    {
        get => Player.Get(BaseController.KnownUser);
        set => BaseController.KnownUser = value.ReferenceHub;
    }

    /// <summary>
    /// Gets whether the specified <see cref="Player"/> is close enough to the workstation to keep it on.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> to test.</param>
    /// <returns>Whether the player was close enough.</returns>
    public bool IsInRange(Player player)
        => BaseController.IsInRange(player.ReferenceHub);

    /// <summary>
    /// Interact with the workstation.
    /// </summary>
    /// <param name="player">The <see cref="Player"/> that interacted.</param>
    public void Interact(Player player)
        => BaseController.ServerInteract(player.ReferenceHub, BaseController.ActivateCollider.ColliderId);

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
