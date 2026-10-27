using Generators;
using Interactables.Interobjects;
using Interactables.Interobjects.DoorUtils;
using LabApi.Features.Networking;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing the <see cref="PryableDoor"/> used for the bulkhead prefab instance.
/// </summary>
public class BulkheadDoor : Gate
{
    /// <summary>
    /// Prefab used to spawn the Bulkhead Door.
    /// </summary>
    private static PryableDoor? prefab;

    /// <summary>
    /// Contains all the cached <see cref="BulkheadDoor"/> instances, accessible through their <see cref="PryableDoor"/>.
    /// </summary>
    public static new Dictionary<PryableDoor, BulkheadDoor> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="BulkheadDoor"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<BulkheadDoor> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static new BulkheadDoor? Create(bool networkSpawn = true)
        => Create(Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static new BulkheadDoor? Create(Vector3 position, bool networkSpawn = true)
        => Create(position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static new BulkheadDoor? Create(Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a new bulk head door.
    /// </summary>
    /// <param name="position">The initial local position.</param>
    /// <param name="rotation">The initial local rotation.</param>
    /// <param name="scale">The initial local scale.</param>
    /// <param name="networkSpawn">Whether to spawn the door on the client.</param>
    /// <returns>The created bulk head door.</returns>
    public static new BulkheadDoor? Create(Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (prefab == null)
        {
            Console.Logger.Warn($"prefab instance was null.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn));
    }

    /// <summary>
    /// Gets the <see cref="BulkheadDoor"/> wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="pryableDoor">The <see cref="PryableDoor"/> of the door.</param>
    /// <returns>The requested door wrapper or null if the input was null.</returns>
    [return: NotNullIfNotNull(nameof(pryableDoor))]
    public static new BulkheadDoor? Get(PryableDoor? pryableDoor)
    {
        if (pryableDoor == null)
        {
            return null;
        }

        return TryGet(pryableDoor, out BulkheadDoor? item) ? item : (BulkheadDoor)CreateDoorWrapper(pryableDoor);
    }

    /// <summary>
    /// Tries to get the <see cref="BulkheadDoor"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="pryableDoor">The <see cref="PryableDoor"/> of the door.</param>
    /// <param name="door">The requested door wrapper.</param>
    /// <returns><see langword="true"/> if the door wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(PryableDoor? pryableDoor, [NotNullWhen(true)] out BulkheadDoor? door)
    {
        if (pryableDoor == null)
        {
            door = null;
            return false;
        }

        return Dictionary.TryGetValue(pryableDoor, out door) && door != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register<PryableDoor>(x => x.name.Contains("BulkDoor"), x => prefab = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="pryableDoor">The base <see cref="PryableDoor"/> object.</param>
    internal BulkheadDoor(PryableDoor pryableDoor)
        : base(pryableDoor)
    {
        Base = pryableDoor;
        DoorCrusherExtension extension = pryableDoor.gameObject.GetComponent<DoorCrusherExtension>();
        if (extension != null)
        {
            Crusher = new DoorCrusher(extension);
        }

        if (CanCache)
        {
            Dictionary.Add(pryableDoor, this);
        }
    }

    /// <summary>
    /// The base <see cref="PryableDoor"/> object.
    /// </summary>
    public new PryableDoor Base { get; }

    /// <summary>
    /// The base <see cref="DoorCrusherExtension"/> component.
    /// </summary>
    /// <remarks>
    /// Can be null if bulkhead door crushing was disabled in the config.
    /// </remarks>
    public DoorCrusher? Crusher { get; }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
