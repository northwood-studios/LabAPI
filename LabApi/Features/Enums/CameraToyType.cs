using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identities prefab instances for the <see cref="CameraToy"/> type.
/// </summary>
public enum CameraToyType
{
    /// <summary>
    /// Does not represent a camera type.
    /// </summary>
    None,

    /// <summary>
    /// The entrance zone camera with a long arm type.
    /// </summary>
    EzArm,

    /// <summary>
    /// The entrance zone camera type.
    /// </summary>
    Ez,

    /// <summary>
    /// The heavy containment zone camera type.
    /// </summary>
    Hcz,

    /// <summary>
    /// The light containment zone camera type.
    /// </summary>
    Lcz,

    /// <summary>
    /// The surface zone camera type.
    /// </summary>
    Sz,
}
