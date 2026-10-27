using Generators;
using Hazards;
using LabApi.Features.Networking;
using Mirror;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// A class representing the <see cref="SinkholeEnvironmentalHazard"/>.
/// Note that this is static hazard and position, rotation and scale isn't applied on clients unless you respawn this object via <see cref="NetworkServer"/>.
/// </summary>
public class SinkholeHazard : Hazard
{
    /// <summary>
    /// Prefab used to spawn the hazard.
    /// </summary>
    private static SinkholeEnvironmentalHazard? prefab;

    /// <summary>
    /// Contains all the cached items, accessible through their <see cref="Base"/>.
    /// </summary>
    public static new Dictionary<SinkholeEnvironmentalHazard, SinkholeHazard> Dictionary { get; } = [];

    /// <summary>
    /// Gets all currently active sinkholes.
    /// </summary>
    public static new IReadOnlyCollection<SinkholeHazard> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static SinkholeHazard? Create(bool networkSpawn = true)
        => Create(Vector3.zero, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static SinkholeHazard? Create(Vector3 position, bool networkSpawn = true)
        => Create(position, Quaternion.identity, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, bool)"/>
    public static SinkholeHazard? Create(Vector3 position, Quaternion rotation, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, networkSpawn);

    /// <summary>
    /// Creates a <see cref="SinkholeHazard"/> at specified position with specified rotation and scale.
    /// <para> Do note that changing scale doesn't change the effect size. Use the <see cref="Hazard.MaxDistance"/> and <see cref="Hazard.MaxHeightDistance"/> to match the visual size.</para>
    /// </summary>
    /// <param name="position">The target position to spawn this hazard at.</param>
    /// <param name="rotation">The target rotation to spawn this hazard with.</param>
    /// <param name="scale">The target scale to spawn with. Also affects the size of the decal.</param>
    /// <param name="networkSpawn">Whether to spawn the hazard on the client.</param>
    /// <returns>The created sinkhole hazard.</returns>
    public static SinkholeHazard? Create(Vector3 position, Quaternion rotation, Vector3 scale, bool networkSpawn = true)
    {
        if (prefab == null)
        {
            Console.Logger.Warn($"prefab instance was null.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, null, networkSpawn, x => x.IsActive = true));
    }

    /// <summary>
    /// Gets the sinkhole wrapper from the <see cref="Dictionary"/> or creates a new one if it doesn't exist and the provided <see cref="SinkholeEnvironmentalHazard"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="hazard">The <see cref="Base"/> of the hazard.</param>
    /// <returns>The requested hazard or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(hazard))]
    public static SinkholeHazard? Get(SinkholeEnvironmentalHazard? hazard)
    {
        if (hazard == null)
        {
            return null;
        }

        return TryGet(hazard, out SinkholeHazard? sinkhole) ? sinkhole : (SinkholeHazard)CreateItemWrapper(hazard)!;
    }

    /// <summary>
    /// Tries to get the <see cref="SinkholeHazard"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseHazard">The <see cref="SinkholeEnvironmentalHazard"/> of the hazard.</param>
    /// <param name="hazard">The requested hazard wrapper.</param>
    /// <returns><see langword="true"/> if the hazard wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(SinkholeEnvironmentalHazard? baseHazard, [NotNullWhen(true)] out SinkholeHazard? hazard)
    {
        if (baseHazard == null)
        {
            hazard = null;
            return false;
        }

        return Dictionary.TryGetValue(baseHazard, out hazard) && hazard != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register<SinkholeEnvironmentalHazard>(x => prefab = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="hazard">The base <see cref="SinkholeEnvironmentalHazard"/> object.</param>
    internal SinkholeHazard(SinkholeEnvironmentalHazard hazard)
        : base(hazard)
    {
        Base = hazard;

        if (CanCache)
        {
            Dictionary.Add(hazard, this);
        }
    }

    /// <summary>
    /// The base object.
    /// </summary>
    public new SinkholeEnvironmentalHazard Base { get; }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}