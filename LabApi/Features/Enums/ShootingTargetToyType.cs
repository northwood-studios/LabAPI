using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="ShootingTargetToy"/> type.
/// </summary>
public enum ShootingTargetToyType
{
    /// <summary>
    /// Does not represent a shooting target type.
    /// </summary>
    None,

    /// <summary>
    /// The binary prefab target type.
    /// </summary>
    /// <remarks>
    /// Circular black target with only the very center being white.
    /// </remarks>
    Binary,

    /// <summary>
    /// The DBoy prefab target type.
    /// </summary>
    DBoy,

    /// <summary>
    /// The sport prefab target type.
    /// </summary>
    /// <remarks>
    /// A classic bullseye target with circles scored from 1 to 10.
    /// </remarks>
    Sport,
}
