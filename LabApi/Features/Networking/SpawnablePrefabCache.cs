using Mirror;
using System.Collections.Generic;
using UnityEngine;

namespace LabApi.Features.Networking;

/// <summary>
/// Static cache for network spawnable prefab instances based on their component types.
/// </summary>
/// <typeparam name="TComponent">The component type of the prefab.</typeparam>
public static class SpawnablePrefabCache<TComponent>
    where TComponent : NetworkBehaviour
{
    private static List<TComponent>? prefabs = null;

    /// <summary>
    /// Set of all spawnable prefab instances for the component type <typeparamref name="TComponent"/>.
    /// </summary>
    public static List<TComponent> Prefabs
    {
        get
        {
            if (prefabs == null)
            {
                CachePrefabsWithComponent();
            }

            return prefabs!;
        }
    }

    /// <summary>
    /// Clears the current prefabs cache.
    /// </summary>
    internal static void Clear()
        => prefabs = null;

    private static void CachePrefabsWithComponent()
    {
        prefabs = [];

        foreach (GameObject prefab in SpawnablePrefabs.List)
        {
            if (!prefab.TryGetComponent(out TComponent component))
            {
                continue;
            }

            prefabs.Add(component);
        }
    }
}