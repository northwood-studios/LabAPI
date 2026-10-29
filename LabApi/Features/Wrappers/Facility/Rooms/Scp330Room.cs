using Interactables.Interobjects;
using MapGeneration;
using PlayerRoles;
using System.Linq;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper over the <see cref="RoomIdentifier"/> that represents the Lcz 330 room.
/// </summary>
public class Scp330Room : Room
{
    /// <summary>
    /// Gets the current <see cref="Scp330Room"/> instance.
    /// </summary>
    /// <remarks>
    /// May be <see langword="null"/> if the map has not been generated yet or was previously destroyed.
    /// </remarks>
    public static Scp330Room? Instance { get; private set; }

    /// <summary>
    /// Gets or sets the max number of candies that can be taken before being punished.
    /// </summary>
    public static int MaxTakeCount
    {
        get => Scp330Interobject.MaxAmountPerLife;
        set => Scp330Interobject.MaxAmountPerLife = value;
    }

    /// <summary>
    /// Gets or sets the cooldown is seconds between taking candies.
    /// </summary>
    public static float TakeCooldown
    {
        get => Scp330Interobject.TakeCooldown;
        set => Scp330Interobject.TakeCooldown = value;
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="roomIdentifier">The room identifier of the Lcz330 room.</param>
    internal Scp330Room(RoomIdentifier roomIdentifier)
        : base(roomIdentifier)
    {
        if (CanCache)
        {
            Instance = this;
        }

        Scp330Base = roomIdentifier.GetComponentInChildren<Scp330Interobject>();
    }

    /// <summary>
    /// The base <see cref="Scp330Interobject"/> component.
    /// </summary>
    public Scp330Interobject Scp330Base { get; }

    /// <summary>
    /// Gets the number of candies taken from the bowl for the current life.
    /// </summary>
    /// <param name="player">The player to check the number of taken candies for.</param>
    /// <returns>The number of candies taken.</returns>
    public int Taken(Player player)
    {
        if (player.RoleBase is PlayerRoleBase prb)
        {
            return Scp330Base.PreviousUses.Count(x => x.LifeIdentifier == prb.UniqueLifeIdentifier);
        }

        return 0;
    }

    /// <summary>
    /// Resets the number of candies taken from the bowl for the specified player.
    /// </summary>
    /// <param name="player">The player to reset their taken status on.</param>
    public void ResetTaken(Player player)
    {
        if (player.RoleBase is PlayerRoleBase prb)
        {
            Scp330Base.ClearUsesForRole(prb);
        }
    }

    /// <summary>
    /// Forces a player to interact with SCP-330.
    /// </summary>
    /// <remarks>
    /// Player must meet the requirements for distance and role for the interaction to take place.
    /// </remarks>
    /// <param name="player">The player to force the interaction on.</param>
    public void Interact(Player player) => Scp330Base.ServerInteract(player.ReferenceHub, 0);

    /// <summary>
    /// Plays the taken candy sound from the SCP-330 bowl.
    /// </summary>
    public void PlayTakenSound() => Scp330Base.RpcMakeSound();

    /// <summary>
    /// An internal method to set the instance to <see langword="null"/> when the base object is destroyed.
    /// </summary>
    internal override void OnRemoved()
    {
        base.OnRemoved();
        Instance = null;
    }
}
