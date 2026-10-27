using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="Locker"/> type.
/// </summary>
public enum LockerStructureType
{
    /// <summary>
    /// Does not represent a locker type.
    /// </summary>
    None,

    /// <summary>
    /// The misc/standard prefab locker type. see <see cref="StandardLocker"/>.
    /// </summary>
    Standard,

    /// <summary>
    /// The large gun locker prefab type. see <see cref="LargeLocker"/>.
    /// </summary>
    Large,

    /// <summary>
    /// The rifle rack prefab type. see <see cref="RifleRackLocker"/>.
    /// </summary>
    RifleRack,

    /// <summary>
    /// The painkiller medkit cabinet prefab type. see <see cref="WallCabinet"/>.
    /// </summary>
    PainkillerCabinet,

    /// <summary>
    /// The adrenaline medkit cabinet prefab type. see <see cref="WallCabinet"/>.
    /// </summary>
    AdrenalineCabinet,
}
