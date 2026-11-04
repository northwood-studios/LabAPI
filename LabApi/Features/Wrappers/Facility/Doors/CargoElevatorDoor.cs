using LabApi.Features.Console;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BaseCargoDoor = Interactables.Interobjects.DiagonalCargoElevatorDoor;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="BaseCargoDoor">cargo elevator doors</see>.
/// </summary>
public class CargoElevatorDoor : ElevatorDoor
{
    /// <summary>
    /// Contains all the cached <see cref="CargoElevatorDoor"/> instances, accessible through their <see cref="BaseCargoDoor"/>.
    /// </summary>
    public static new Dictionary<BaseCargoDoor, CargoElevatorDoor> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="CargoElevatorDoor"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<CargoElevatorDoor> List => Dictionary.Values;

    /// <summary>
    /// Gets the <see cref="CargoElevatorDoor"/> wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="baseDoor">The <see cref="BaseCargoDoor"/> of the door.</param>
    /// <returns>The requested door wrapper or null if the input was null.</returns>
    [return: NotNullIfNotNull(nameof(baseDoor))]
    public static CargoElevatorDoor? Get(BaseCargoDoor? baseDoor)
    {
        if (baseDoor == null)
        {
            return null;
        }

        return TryGet(baseDoor, out CargoElevatorDoor? item) ? item : (CargoElevatorDoor)CreateDoorWrapper(baseDoor);
    }

    /// <summary>
    /// Tries to get the <see cref="CargoElevatorDoor"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseDoor">The <see cref="BaseCargoDoor"/> of the door.</param>
    /// <param name="door">The requested door wrapper.</param>
    /// <returns><see langword="true"/> if the door wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseCargoDoor? baseDoor, [NotNullWhen(true)] out CargoElevatorDoor? door)
    {
        if (baseDoor == null)
        {
            door = null;
            return false;
        }

        return Dictionary.TryGetValue(baseDoor, out door) && door != null;
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseDoor">The base <see cref="BaseCargoDoor"/> object.</param>
    internal CargoElevatorDoor(BaseCargoDoor baseDoor)
        : base(baseDoor)
    {
        Base = baseDoor;

        if (CanCache)
        {
            Dictionary.Add(baseDoor, this);
        }
    }

    /// <summary>
    /// The base <see cref="BaseCargoDoor"/> object.
    /// </summary>
    public new BaseCargoDoor Base { get; }

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
