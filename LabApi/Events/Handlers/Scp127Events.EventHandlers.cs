using LabApi.Events.Arguments.Scp127Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to the SCP-127.
/// </summary>
public static partial class Scp127Events
{
    /// <summary>
    /// Gets called when the SCP-127 is gaining experience.
    /// </summary>
    public static LabEvent<Scp127GainingExperienceEventArgs> GainingExperience = new();

    /// <summary>
    /// Gets called when the SCP-127 is gained experience.
    /// </summary>
    public static LabEvent<Scp127GainExperienceEventArgs> GainExperience = new();

    /// <summary>
    /// Gets called when the SCP-127 is levelling up.
    /// </summary>
    public static LabEvent<Scp127LevellingUpEventArgs> LevellingUp = new();

    /// <summary>
    /// Gets called when the SCP-127 level up.
    /// </summary>
    public static LabEvent<Scp127LevelUpEventArgs> LevelUp = new();

    /// <summary>
    /// Gets called when SCP-127 is about to play a voiceline.
    /// </summary>
    public static LabEvent<Scp127TalkingEventArgs> Talking = new();

    /// <summary>
    /// Gets called when SCP-127 played a voiceline.
    /// </summary>
    public static LabEvent<Scp127TalkedEventArgs> Talked = new();
}
