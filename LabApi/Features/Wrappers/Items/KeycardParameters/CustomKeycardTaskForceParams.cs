using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Parameter set for <see cref="ItemType.KeycardCustomTaskForce"/>.
/// </summary>
public readonly struct CustomKeycardTaskForceParams
{
    /// <summary>
    /// The item name of the keycard.
    /// </summary>
    public readonly string ItemName;

    /// <summary>
    /// The name written as the holder of the keycard.
    /// </summary>
    public readonly string HolderName;

    /// <summary>
    /// The permission levels that the keycard has.
    /// </summary>
    public readonly KeycardLevels Permissions;

    /// <summary>
    /// The primary color of the keycard.
    /// </summary>
    public readonly Color KeycardColor;

    /// <summary>
    /// The color of the permission circles on the keycard.
    /// </summary>
    public readonly Color PermissionsColor;

    /// <summary>
    /// The 12-digit serial number written on the keycard.
    /// </summary>
    public readonly string SerialLabel;

    /// <summary>
    /// The rank level of the keycard. A number between 0-3 (inclusive).
    /// </summary>
    public readonly int RankIndex;

    /// <summary>
    /// Initializes a new instance of <see cref="CustomKeycardTaskForceParams"/>.
    /// </summary>
    /// <param name="itemName">The item name of the keycard.</param>
    /// <param name="holderName">The name written as the holder of the keycard.</param>
    /// <param name="permissions">The permission levels that the keycard has.</param>
    /// <param name="keycardColor">The primary color of the keycard.</param>
    /// <param name="permissionsColor">The color of the permission circles on the keycard.</param>
    /// <param name="serialLabel">The 12-digit serial number written on the keycard.</param>
    /// <param name="rankIndex">The rank level of the keycard. A number between 0-3 (inclusive).</param>
    public CustomKeycardTaskForceParams(
        string itemName,
        string holderName,
        KeycardLevels permissions,
        Color keycardColor,
        Color permissionsColor,
        string serialLabel,
        int rankIndex)
    {
        ItemName = itemName;
        HolderName = holderName;
        Permissions = permissions;
        KeycardColor = keycardColor;
        PermissionsColor = permissionsColor;
        SerialLabel = serialLabel;
        RankIndex = rankIndex;
    }
}
