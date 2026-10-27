using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="TantrumHazard"/> type.
/// </summary>
public enum TantrumType
{
    /// <summary>
    /// Does not represent a tantrum type.
    /// </summary>
    None,

    /// <summary>
    /// The most common prefab target type.
    /// </summary>
    Tantrum,

    /// <summary>
    /// The brown candy prefab target type.
    /// </summary>
    BrownCandy,

    /// <summary>
    /// The snow prefab target type.
    /// </summary>
    SnowTrantrum,
}
