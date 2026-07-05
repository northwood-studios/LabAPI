using Interactables.Interobjects;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LabApi.Features.Wrappers;

/// <summary>
/// A wrapper representing the <see cref="PryableDoor"/>.
/// </summary>
public class Gate : Door
{
    /// <summary>
    /// Contains all the cached <see cref="Gate"/> instances, accessible through their <see cref="PryableDoor"/>.
    /// </summary>
    public static new Dictionary<PryableDoor, Gate> Dictionary { get; } = [];

    /// <summary>
    /// A reference to all <see cref="Gate"/> instances currently in the game.
    /// </summary>
    public static new IReadOnlyCollection<Gate> List => Dictionary.Values;

    /// <summary>
    /// Gets the <see cref="Gate"/> wrapper from the <see cref="Dictionary"/>, or creates a new one if it doesn't exist.
    /// </summary>
    /// <param name="pryableDoor">The <see cref="PryableDoor"/> of the door.</param>
    /// <returns>The requested door wrapper or null if the input was null.</returns>
    [return: NotNullIfNotNull(nameof(pryableDoor))]
    public static Gate? Get(PryableDoor? pryableDoor)
    {
        if (pryableDoor == null)
        {
            return null;
        }

        return TryGet(pryableDoor, out Gate? item) ? item : (Gate)CreateDoorWrapper(pryableDoor);
    }

    /// <summary>
    /// Tries to get the <see cref="Gate"/> wrapper from the <see cref="Dictionary"/>.
    /// </summary>
    /// <param name="pryableDoor">The <see cref="PryableDoor"/> of the door.</param>
    /// <param name="door">The requested door wrapper.</param>
    /// <returns><see langword="true"/> if the door wrapper exists, otherwise <see langword="false"/>.</returns>
    public static bool TryGet(PryableDoor? pryableDoor, [NotNullWhen(true)] out Gate? door)
    {
        if (pryableDoor == null)
        {
            door = null;
            return false;
        }

        return Dictionary.TryGetValue(pryableDoor, out door) && door != null;
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="pryableDoor">The base <see cref="PryableDoor"/> object.</param>
    internal Gate(PryableDoor pryableDoor)
        : base(pryableDoor)
    {
        Base = pryableDoor;

        if (CanCache)
        {
            Dictionary.Add(pryableDoor, this);
        }
    }

    /// <summary>
    /// The base <see cref="PryableDoor"/> object.
    /// </summary>
    public new PryableDoor Base { get; }

    /// <summary>
    /// Gets or sets whether SCP-106 can pass through the door when its not closed and locked.
    /// </summary>
    public bool Is106Passable
    {
        get => Base.IsScp106Passable;
        set => Base.IsScp106Passable = value;
    }

    /// <summary>
    /// Try pry the gate with the specified player.
    /// </summary>
    /// <param name="player">The player to pry the gate.</param>
    /// <returns>True if the player can pry the gate, otherwise false.</returns>
    public bool TryPry(Player player) => Base.TryPryGate(player.ReferenceHub);

    /// <summary>
    /// Play the Pry animation.
    /// </summary>
    public void Pry() => Base.RpcPryGate();

    /// <summary>
    /// An internal method to remove itself from the cache when the base object is destroyed.
    /// </summary>
    internal override void OnRemove()
    {
        base.OnRemove();
        Dictionary.Remove(Base);
    }
}
