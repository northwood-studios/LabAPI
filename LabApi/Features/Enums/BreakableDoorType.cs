using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="BreakableDoor"/> type.
/// </summary>
public enum BreakableDoorType
{
    /// <summary>
    /// Does not represent a door type.
    /// </summary>
    None,

    /// <summary>
    /// The entrance zone prefab door type.
    /// </summary>
    Ez,

    /// <summary>
    /// The heavy containment zone door type.
    /// </summary>
    Hcz,

    /// <summary>
    /// The light containment zone door type.
    /// </summary>
    Lcz,
}