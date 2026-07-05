using Interactables.Interobjects;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using BaseElevatorDoor = Interactables.Interobjects.ElevatorDoor;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper representing <see cref="BaseElevatorDoor">elevator doors</see>.
/// </summary>
public class ElevatorDoor : Door
{
    /// <summary>
    /// Contains all the cached <see cref="ElevatorDoor"/> instances, accessible through their <see cref="BaseElevatorDoor"/>.
    /// </summary>
    public static new Dictionary<BaseElevatorDoor, ElevatorDoor> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="ElevatorDoor"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<ElevatorDoor> List => Dictionary.Values;

    /// <summary>
    /// Gets the <see cref="ElevatorDoor"/> wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="baseElevatorDoor">The <see cref="BaseElevatorDoor"/> of the door.</param>
    /// <returns>The requested door wrapper or null if the input was null.</returns>
    [return: NotNullIfNotNull(nameof(baseElevatorDoor))]
    public static ElevatorDoor? Get(BaseElevatorDoor? baseElevatorDoor)
    {
        if (baseElevatorDoor == null)
        {
            return null;
        }

        return TryGet(baseElevatorDoor, out ElevatorDoor? item) ? item : (ElevatorDoor)CreateDoorWrapper(baseElevatorDoor);
    }

    /// <summary>
    /// Tries to get the <see cref="ElevatorDoor"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="baseElevatorDoor">The <see cref="BaseElevatorDoor"/> of the door.</param>
    /// <param name="door">The requested door wrapper.</param>
    /// <returns><see langword="true"/> if the door wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(BaseElevatorDoor? baseElevatorDoor, [NotNullWhen(true)] out ElevatorDoor? door)
    {
        if (baseElevatorDoor == null)
        {
            door = null;
            return false;
        }

        return Dictionary.TryGetValue(baseElevatorDoor, out door) && door != null;
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="baseElevatorDoor">The base <see cref="BaseElevatorDoor"/> object.</param>
    internal ElevatorDoor(BaseElevatorDoor baseElevatorDoor)
        : base(baseElevatorDoor)
    {
        Base = baseElevatorDoor;

        if (CanCache)
        {
            Dictionary.Add(baseElevatorDoor, this);
        }
    }

    /// <summary>
    /// The base <see cref="BaseElevatorDoor"/> object.
    /// </summary>
    public new BaseElevatorDoor Base { get; }

    /// <summary>
    /// Gets the <see cref="Wrappers.Elevator"/> this door belongs to.
    /// </summary>
    public Elevator? Elevator => Elevator.GetByGroup(Base.Group).FirstOrDefault();

    /// <summary>
    /// Gets the <see cref="ElevatorGroup"/> this door belongs to.
    /// </summary>
    public ElevatorGroup Group => Base.Group;

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
