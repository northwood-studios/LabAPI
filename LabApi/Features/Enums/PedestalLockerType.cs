using LabApi.Features.Wrappers;

namespace LabApi.Features.Enums;

/// <summary>
/// Identifies prefab instances for the <see cref="PedestalLocker"/> type.
/// </summary>
public enum PedestalLockerType
{
    /// <summary>
    /// Does not represent a pedestal locker type.
    /// </summary>
    None,

    /// <summary>
    /// The SCP-018 prefab type. See <see cref="Scp018Projectile"/>.
    /// </summary>
    Scp018,

    /// <summary>
    /// The SCP-207 prefab type. See <see cref="Scp207Item"/>.
    /// </summary>
    Scp207,

    /// <summary>
    /// The SCP-244 prefab type. See <see cref="Scp244Item"/>.
    /// </summary>
    Scp244,

    /// <summary>
    /// The SCP-268 prefab type. See <see cref="Scp268Item"/>.
    /// </summary>
    Scp268,

    /// <summary>
    /// The SCP-500 prefab type. See <see cref="Scp500Item"/>.
    /// </summary>
    Scp500,

    /// <summary>
    /// The SCP-1344 prefab type. See <see cref="Scp1344Item"/>.
    /// </summary>
    Scp1344,

    /// <summary>
    /// The SCP-1576 prefab type. See <see cref="Scp1576Item"/>.
    /// </summary>
    Scp1576,

    /// <summary>
    /// The SCP-1853 prefab type. See <see cref="Scp1853Item"/>.
    /// </summary>
    Scp1853,

    /// <summary>
    /// The SCP-2176 prefab type. See <see cref="Scp2176Projectile"/>.
    /// </summary>
    Scp2176,

    /// <summary>
    /// The SCP-207 prefab type. See <see cref="AntiScp207Item"/>.
    /// </summary>
    AntiScp207,

    /// <summary>
    /// The SCP-1509 prefab type. See <see cref="Scp1509Item"/>.
    /// </summary>
    Scp1509,
}
