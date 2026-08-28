using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Parameter set for <see cref="ItemType.KeycardCustomMetalCase"/>.
/// </summary>
public readonly struct CustomKeycardMetalParams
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
    /// The label written on the keycard.
    /// </summary>
    public readonly string CardLabel;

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
    /// The color of the <see cref="CardLabel"/>.
    /// </summary>
    public readonly Color LabelColor;

    /// <summary>
    /// The 12-digit serial number written on the keycard.
    /// </summary>
    public readonly string SerialLabel;

    /// <summary>
    /// Initializes a new instance of <see cref="CustomKeycardMetalParams"/>.
    /// </summary>
    /// <param name="itemName">The item name of the keycard.</param>
    /// <param name="holderName">The name written as the holder of the keycard.</param>
    /// <param name="cardLabel">The label written on the keycard.</param>
    /// <param name="permissions">The permission levels that the keycard has.</param>
    /// <param name="keycardColor">The primary color of the keycard.</param>
    /// <param name="permissionsColor">The color of the permission circles on the keycard.</param>
    /// <param name="labelColor">The color of the <paramref name="cardLabel"/>.</param>
    /// <param name="serialLabel">The 12-digit serial number written on the keycard.</param>
    public CustomKeycardMetalParams(
        string itemName,
        string holderName,
        string cardLabel,
        KeycardLevels permissions,
        Color keycardColor,
        Color permissionsColor,
        Color labelColor,
        string serialLabel)
    {
        ItemName = itemName;
        HolderName = holderName;
        CardLabel = cardLabel;
        Permissions = permissions;
        KeycardColor = keycardColor;
        PermissionsColor = permissionsColor;
        LabelColor = labelColor;
        SerialLabel = serialLabel;
    }
}
