using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="Generator"/> type.
/// </summary>
public enum GeneratorType
{
    /// <summary>
    /// Does not represent a generator type.
    /// </summary>
    None,

    /// <summary>
    /// The Surface Zone Emergency generator prefab type. see <see cref="MapGeneration.Distributors.EmergencyGenerator"/>.
    /// </summary>
    EmergencyGenerator,

    /// <summary>
    /// The SCP-079 recontainment generator prefab type. see <see cref="MapGeneration.Distributors.Scp079Generator"/>.
    /// </summary>
    Scp079Generator,
}
