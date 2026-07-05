using LightContainmentZoneDecontamination;

namespace LabApi.Features.Wrappers;

/// <summary>
/// Static wrapper for LCZ decontamination.
/// </summary>
public static class Decontamination
{
    /// <summary>
    /// Gets or sets the decontamination status.
    /// </summary>
    public static DecontaminationStatus Status
    {
        get => DecontaminationController.Singleton.DecontaminationOverride;
        set => DecontaminationController.Singleton.DecontaminationOverride = value;
    }

    /// <summary>
    /// Gets the the current elapsed time and synchronizes it to the client aswell.
    /// </summary>
    /// <remarks>
    /// Announcements will not be played for 1 second after the set in order to prevent multiple announcements to play at once.
    /// </remarks>
    public static float ElapsedTime
    {
        get => DecontaminationController.ElapsedTime;
        set => DecontaminationController.ElapsedTime = value;
    }

    /// <summary>
    /// Gets or sets the text of the wall elevator display in HCZ part of the elevators.
    /// Setting this to <see cref="string.Empty"/> or <see langword="null"/> will reset both texts to the default one.
    /// </summary>s
    public static string ElevatorsText
    {
        get => DecontaminationController.Singleton.ElevatorDisplayCustomText;
        set => DecontaminationController.Singleton.ElevatorDisplayCustomText = value;
    }

    /// <summary>
    /// Gets whether the LCZ is currently being decontaminated.
    /// </summary>
    public static bool IsDecontaminating => DecontaminationController.Singleton.IsDecontaminating;
}