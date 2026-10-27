using Generators;
using LabApi.Features.Networking;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using BaseCapybaraToy = AdminToys.CapybaraToy;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Wrapper for the <see cref="BaseCapybaraToy"/> class.
/// </summary>
public class CapybaraToy : AdminToy
{
    private static BaseCapybaraToy? prefab;

    /// <summary>
    /// Contains all the capybara toys, accessible through their <see cref="Base"/>.
    /// </summary>
    public static new Dictionary<BaseCapybaraToy, CapybaraToy> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all instances of <see cref="CapybaraToy"/>.
    /// </summary>
    public static new IReadOnlyCollection<CapybaraToy> List => Dictionary.Values;

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static CapybaraToy? Create(Transform? parent = null, bool networkSpawn = true)
        => Create(Vector3.zero, parent, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static CapybaraToy? Create(Vector3 position, Transform? parent = null, bool networkSpawn = true)
        => Create(position, Quaternion.identity, parent, networkSpawn);

    /// <inheritdoc cref="Create(Vector3, Quaternion, Vector3, Transform?, bool)"/>
    public static CapybaraToy? Create(Vector3 position, Quaternion rotation, Transform? parent = null, bool networkSpawn = true)
        => Create(position, rotation, Vector3.one, parent, networkSpawn);

    /// <summary>
    /// Creates a new capybara toy.
    /// </summary>
    /// <param name="position">The initial local position.</param>
    /// <param name="rotation">The initial local rotation.</param>
    /// <param name="scale">The initial local scale.</param>
    /// <param name="parent">The parent transform.</param>
    /// <param name="networkSpawn">Whether to spawn the toy on the client.</param>
    /// <returns>The created capybara toy.</returns>
    public static CapybaraToy? Create(Vector3 position, Quaternion rotation, Vector3 scale, Transform? parent = null, bool networkSpawn = true)
    {
        if (prefab == null)
        {
            Console.Logger.Warn($"prefab instance was null.");
            return null;
        }

        return Get(SpawnablePrefabs.Spawn(prefab, position, rotation, scale, parent, networkSpawn));
    }

    /// <summary>
    /// Gets the capybara toy wrapper from the <see cref="Dictionary"/> or creates a new one if it doesn't exist and the provided <see cref="BaseCapybaraToy"/> was not <see langword="null"/>.
    /// </summary>
    /// <param name="baseCapybaraToy">The <see cref="Base"/> of the speaker toy.</param>
    /// <returns>The requested capybara toy or <see langword="null"/>.</returns>
    [return: NotNullIfNotNull(nameof(baseCapybaraToy))]
    public static CapybaraToy? Get(BaseCapybaraToy? baseCapybaraToy)
    {
        if (baseCapybaraToy == null)
        {
            return null;
        }

        return TryGet(baseCapybaraToy, out CapybaraToy? toy) ? toy : (CapybaraToy)CreateAdminToyWrapper(baseCapybaraToy);
    }

    /// <summary>
    /// Tries to get the capybara toy wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseCapybaraToy">The <see cref="Base"/> of the capybara toy.</param>
    /// <param name="capybaraToy">The requested capybara toy.</param>
    /// <returns><see langword="true"/> if the capybara toy exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseCapybaraToy? baseCapybaraToy, [NotNullWhen(true)] out CapybaraToy? capybaraToy)
    {
        if (baseCapybaraToy == null)
        {
            capybaraToy = null;
            return false;
        }

        return Dictionary.TryGetValue(baseCapybaraToy, out capybaraToy) && capybaraToy != null;
    }

    /// <summary>
    /// Internal method used to initialize wrapper.
    /// </summary>
    [InitializeWrapper]
    internal static new void Initialize()
        => SpawnablePrefabs.Register<BaseCapybaraToy>(x => prefab = x);

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseCapybaraToy">The base <see cref="BaseCapybaraToy"/> object.</param>
    internal CapybaraToy(BaseCapybaraToy baseCapybaraToy)
        : base(baseCapybaraToy)
    {
        Base = baseCapybaraToy;

        if (CanCache)
        {
            Dictionary.Add(baseCapybaraToy, this);
        }
    }

    /// <summary>
    /// The <see cref="BaseCapybaraToy"/> object.
    /// </summary>
    public new BaseCapybaraToy Base { get; }

    /// <summary>
    /// Gets or sets whether the capybara has enabled colliders.
    /// </summary>
    public bool CollidersEnabled
    {
        get => Base.CollisionsEnabled;
        set => Base.CollisionsEnabled = value;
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
