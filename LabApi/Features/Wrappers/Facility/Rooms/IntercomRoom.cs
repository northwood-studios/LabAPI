using MapGeneration;
using Mirror;
using PlayerRoles.Voice;

namespace LabApi.Features.Wrappers;

/// <summary>
/// The wrapper over the <see cref="RoomIdentifier"/> that represents the intercom room.
/// </summary>
public class IntercomRoom : Room
{
    /// <summary>
    /// Gets the current <see cref="IntercomRoom"/> instance.
    /// </summary>
    /// <remarks>
    /// May be <see langword="null"/> if the map has not been generated yet or was previously destroyed.
    /// </remarks>
    public static IntercomRoom? Instance { get; private set; } = null;

    /// <summary>
    /// Whether the player has global intercom.
    /// </summary>
    /// <remarks>
    /// <see cref="TrySetGlobalIntercom(Player, bool)"/> to set the global intercom state.
    /// </remarks>
    /// <param name="player">The player to check for global intercom.</param>
    /// <returns><see langword="true"/> if they have global intercom, otherwise <see langword="false"/>.</returns>
    public static bool HasGlobalIntercom(Player player)
    {
        if (Instance == null)
        {
            return false;
        }

        return Intercom.HasOverride(player.ReferenceHub);
    }

    /// <summary>
    /// Sets the global intercom state for the player.
    /// </summary>
    /// <param name="player">The player to set the global intercom state on.</param>
    /// <param name="newState"><see langword="true"/> to enable global intercom.</param>
    /// <returns>Whether setting the global intercom state was successful.</returns>
    public static bool TrySetGlobalIntercom(Player player, bool newState)
    {
        if (Instance == null)
        {
            return false;
        }

        return Intercom.TrySetOverride(player.ReferenceHub, newState);
    }

    /// <summary>
    /// An internal constructor to prevent external instantiation.
    /// </summary>
    /// <param name="roomIdentifier">The room identifier for the intercom room.</param>
    internal IntercomRoom(RoomIdentifier roomIdentifier)
        : base(roomIdentifier)
    {
        if (CanCache)
        {
            Instance = this;
        }

        IntercomBase = roomIdentifier.GetComponentInChildren<Intercom>();
        DisplayBase = roomIdentifier.GetComponentInChildren<IntercomDisplay>();
    }

    /// <summary>
    /// The base <see cref="Intercom"/> component.
    /// </summary>
    public Intercom IntercomBase { get; }

    /// <summary>
    /// The base <see cref="IntercomDisplay"/> component.
    /// </summary>
    public IntercomDisplay DisplayBase { get; }

    /// <summary>
    /// Gets or sets the <see cref="IntercomState"/>.
    /// </summary>
    public IntercomState State
    {
        get => Intercom.State;
        set => Intercom.State = value;
    }

    /// <summary>
    /// Gets or sets the remaining cooldown in seconds for the current <see cref="State"/>.
    /// </summary>
    public double StateCooldown
    {
        get => IntercomBase.Network_nextTime - NetworkTime.time;
        set => IntercomBase.Network_nextTime = value + NetworkTime.time;
    }

    /// <summary>
    /// Gets or sets the override text used on the display.
    /// </summary>
    /// <remarks>
    /// Text is unused if its <see cref="string.IsNullOrEmpty(string)"/>.
    /// </remarks>
    public string OverrideDisplayText
    {
        get => DisplayBase.Network_overrideText;
        set => DisplayBase.Network_overrideText = value;
    }

    /// <summary>
    /// An internal method to set the instance to <see langword="null"/> when the base object is destroyed.
    /// </summary>
    internal override void OnRemoved()
    {
        base.OnRemoved();
        Instance = null;
    }
}
