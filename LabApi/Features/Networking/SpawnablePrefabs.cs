using Generators;
using Mirror;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEngine;
using Log = LabApi.Features.Console.Logger;

namespace LabApi.Features.Networking;

/// <summary>
/// Utility for managing base game network spawnable prefab instances.
/// </summary>
/// <remarks>
/// Internally used to track if prefab instances are associated with a create function.
/// </remarks>
public static class SpawnablePrefabs
{
    private static readonly List<Action<HashSet<GameObject>>> RegistrationHandlers = [];

    /// <summary>
    /// Gets a reference to all network spawnable <see cref="GameObject"/> prefab instances.
    /// </summary>
    public static IEnumerable<GameObject> List => NetworkClient.prefabs.Values;

    /// <summary>
    /// Gets all network spawnable prefab instances with a <see cref="NetworkBehaviour"/> component of type <typeparamref name="TPrefab"/>.
    /// </summary>
    /// <typeparam name="TPrefab">The component type.</typeparam>
    /// <returns>A cached list of components for all prefab instances with the component.</returns>
    public static List<TPrefab> GetAll<TPrefab>()
        where TPrefab : NetworkBehaviour
        => SpawnablePrefabCache<TPrefab>.Prefabs;

    /// <summary>
    /// Whether the component is on a prefab instance.
    /// </summary>
    /// <typeparam name="TPrefab">The component type.</typeparam>
    /// <param name="component">The component instance.</param>
    /// <returns><see langword="true"/> if the instance is the prefab instance, otherwise <see langword="false"/>.</returns>
    public static bool IsSpawnablePrefab<TPrefab>(this TPrefab component)
        where TPrefab : NetworkBehaviour
        => NetworkClient.prefabs.TryGetValue(component.netIdentity.assetId, out GameObject obj) && component.gameObject == obj;

    /// <summary>
    /// Creates a new instance from the prefab.
    /// </summary>
    /// <typeparam name="TPrefab">The component type of the prefab.</typeparam>
    /// <param name="prefab">The prefab instance to instantiate.</param>
    /// <param name="position">The initial local position.</param>
    /// <param name="rotation">The initial local rotation.</param>
    /// <param name="scale">The initial local scale.</param>
    /// <param name="parent">The initial parent transform or <see langword="null"/>.</param>
    /// <param name="networkSpawn">Whether to spawn the instance on the client.</param>
    /// <param name="setUp">Setup method called before network spawning.</param>
    /// <returns>The created instance.</returns>
    [return: NotNullIfNotNull(nameof(prefab))]
    public static TPrefab? Spawn<TPrefab>(
        TPrefab? prefab,
        Vector3 position,
        Quaternion rotation,
        Vector3 scale,
        Transform? parent = null,
        bool networkSpawn = true,
        Action<TPrefab>? setUp = null)
        where TPrefab : NetworkBehaviour
    {
        if (prefab == null)
        {
            return null;
        }

        TPrefab instance = UnityEngine.Object.Instantiate(prefab, parent);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.transform.localScale = scale;

        setUp?.Invoke(instance);

        if (networkSpawn)
        {
            NetworkServer.Spawn(instance.gameObject);
        }

        return instance;
    }

    /// <summary>
    /// Initializer used to set up this manager.
    /// </summary>
    [InitializeWrapper]
    internal static void Initialize()
    {
        Utils.Networking.NetworkUtils.RegisterHandlers += RegisterAllAndValidate;
    }

    /// <summary>
    /// Registers a prefab instance of component type to be used in runtime spawning.
    /// </summary>
    /// <typeparam name="TPrefab">The component type of the prefab.</typeparam>
    /// <param name="setter">Callback event for when the prefab instance is found.</param>
    internal static void Register<TPrefab>(Action<TPrefab> setter)
        where TPrefab : NetworkBehaviour
    {
        RegistrationHandlers.Add(x =>
        {
            SpawnablePrefabCache<TPrefab>.Clear();
            List<TPrefab> prefabs = GetAll<TPrefab>();

            if (prefabs.Count == 0)
            {
                Log.InternalError($"No prefab with component {typeof(TPrefab).Name} found.");
                return;
            }
            else if (prefabs.Count > 1)
            {
                Log.InternalWarn($"Multiple prefabs with component {typeof(TPrefab).Name} are unaccounted for. {string.Join(", ", prefabs.Select(prefab => $"{prefab.name} - {prefab.netIdentity.assetId}"))}");
            }

            TPrefab first = prefabs.First();
            setter(first);
            x.Add(first.gameObject);
        });
    }

    /// <summary>
    /// Registers the first prefab instance of component type that matches a predicate to be used in runtime spawning.
    /// </summary>
    /// <typeparam name="TPrefab">The component type of the prefab.</typeparam>
    /// <param name="firstPredicate">The predicate to select a the prefab instance.</param>
    /// <param name="setter">Callback event for when the prefab instance if found.</param>
    internal static void Register<TPrefab>(Func<TPrefab, bool> firstPredicate, Action<TPrefab> setter)
        where TPrefab : NetworkBehaviour
    {
        RegistrationHandlers.Add(x =>
        {
            SpawnablePrefabCache<TPrefab>.Clear();
            TPrefab? first = GetAll<TPrefab>().FirstOrDefault(firstPredicate);

            if (first == null)
            {
                Log.InternalError($"No prefab with component {typeof(TPrefab).Name} found.");
                return;
            }

            setter(first);
            x.Add(first.gameObject);
        });
    }

    /// <summary>
    /// Registers many prefab instance with component type and asset id to be used in runtime spawning.
    /// </summary>
    /// <typeparam name="TPrefab">The component type of the prefabs.</typeparam>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="assetIdToEnum">Dictionary of assetIds and enum values of the prefabs to register.</param>
    /// <param name="setter">Callback event for when the set of prefab instance is found.</param>
    internal static void Register<TPrefab, TEnum>(Dictionary<uint, TEnum> assetIdToEnum, Action<List<TPrefab>> setter)
        where TPrefab : NetworkBehaviour
        where TEnum : Enum
    {
        RegistrationHandlers.Add(x =>
        {
            SpawnablePrefabCache<TPrefab>.Clear();

            List<TPrefab> list = GetAll<TPrefab>().ToList();

            list = list.Where(x => assetIdToEnum.ContainsKey(x.netIdentity.assetId)).ToList();

            setter(list);
            x.UnionWith(list.Select(static x => x.gameObject));
        });
    }

    /// <summary>
    /// Ignores all prefab instance with component type during validation to suppress missing registration messages.
    /// </summary>
    /// <typeparam name="TPrefab">The component type of the prefab.</typeparam>
    /// <remarks>
    /// Should only be used of the prefabs are truly unspawnable, i.e. there is no way to spawn them on the client.
    /// </remarks>
    internal static void Ignore<TPrefab>()
        where TPrefab : NetworkBehaviour
    {
        RegistrationHandlers.Add(x =>
        {
            SpawnablePrefabCache<TPrefab>.Clear();
            x.UnionWith(GetAll<TPrefab>().Select(static x => x.gameObject));
        });
    }

    /// <summary>
    /// Handles registration and checks if all prefab instances were registered or explicitly ignored.
    /// </summary>
    internal static void RegisterAllAndValidate()
    {
        HashSet<GameObject> accountedPrefabs = [];
        foreach (Action<HashSet<GameObject>> handler in RegistrationHandlers)
        {
            handler(accountedPrefabs);
        }

#if DEBUG
        foreach (GameObject prefab in List.Except(accountedPrefabs))
        {
            if (!prefab.TryGetComponent(out NetworkIdentity identity))
            {
                continue;
            }

            Log.InternalWarn($"Prefab '{prefab.name}' assetId '{identity.assetId}' with components [{string.Join(", ", prefab.GetComponents<Component>().Select(x => x.GetType().Name))}] was never registered by the LabAPI.");
        }
#endif
    }
}
