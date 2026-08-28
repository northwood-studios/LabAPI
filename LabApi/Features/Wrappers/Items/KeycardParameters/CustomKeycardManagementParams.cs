using Interactables.Interobjects.DoorUtils;
using InventorySystem.Items;
using UnityEngine;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Parameter set for <see cref="ItemType.KeycardCustomManagement"/>.
/// </summary>
public readonly struct CustomKeycardManagementParams
{
    /// <summary>
    /// The item name of the keycard.
    /// </summary>
    public readonly string ItemName;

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
    /// Initializes a new instance of <see cref="CustomKeycardManagementParams"/>.
    /// </summary>
    /// <param name="itemName">The item name of the keycard.</param>
    /// <param name="cardLabel">The label written on the keycard.</param>
    /// <param name="permissions">The permission levels that the keycard has.</param>
    /// <param name="keycardColor">The primary color of the keycard.</param>
    /// <param name="permissionsColor">The color of the permission circles on the keycard.</param>
    /// <param name="labelColor">The color of the <paramref name="cardLabel"/>.</param>
    public CustomKeycardManagementParams(
        string itemName,
        string cardLabel,
        KeycardLevels permissions,
        Color keycardColor,
        Color permissionsColor,
        Color labelColor)
    {
        ItemName = itemName;
        CardLabel = cardLabel;
        Permissions = permissions;
        KeycardColor = keycardColor;
        PermissionsColor = permissionsColor;
        LabelColor = labelColor;
    }
}
