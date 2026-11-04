using LabApi.Events.Arguments.Scp079Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-079.
/// </summary>
public static partial class Scp079Events
{
    /// <summary>
    /// Gets called when SCP-079 is blacking out a room.
    /// </summary>
    public static LabEvent<Scp079BlackingOutRoomEventArgs> BlackingOutRoom = new();

    /// <summary>
    /// Gets called when SCP-079 has blacked out a room.
    /// </summary>
    public static LabEvent<Scp079BlackedOutRoomEventArgs> BlackedOutRoom = new();

    /// <summary>
    /// Gets called when SCP-079 is blacking out a zone.
    /// </summary>
    public static LabEvent<Scp079BlackingOutZoneEventArgs> BlackingOutZone = new();

    /// <summary>
    /// Gets called when SCP-079 has blacked out a zone.
    /// </summary>
    public static LabEvent<Scp079BlackedOutZoneEventArgs> BlackedOutZone = new();

    /// <summary>
    /// Gets called when SCP-079 is changing a camera.
    /// </summary>
    public static LabEvent<Scp079ChangingCameraEventArgs> ChangingCamera = new();

    /// <summary>
    /// Gets called when SCP-079 has changed a camera.
    /// </summary>
    public static LabEvent<Scp079ChangedCameraEventArgs> ChangedCamera = new();

    /// <summary>
    /// Gets called when SCP-079 is cancelling a room lockdown.
    /// </summary>
    public static LabEvent<Scp079CancellingRoomLockdownEventArgs> CancellingRoomLockdown = new();

    /// <summary>
    /// Gets called when SCP-079 has cancelled a room lockdown.
    /// </summary>
    public static LabEvent<Scp079CancelledRoomLockdownEventArgs> CancelledRoomLockdown = new();

    /// <summary>
    /// Gets called when SCP-079 is gaining experience.
    /// </summary>
    public static LabEvent<Scp079GainingExperienceEventArgs> GainingExperience = new();

    /// <summary>
    /// Gets called when SCP-079 has gained experience.
    /// </summary>
    public static LabEvent<Scp079GainedExperienceEventArgs> GainedExperience = new();

    /// <summary>
    /// Gets called when SCP-079 is leveling up.
    /// </summary>
    public static LabEvent<Scp079LevelingUpEventArgs> LevelingUp = new();

    /// <summary>
    /// Gets called when SCP-079 has leveled up.
    /// </summary>
    public static LabEvent<Scp079LeveledUpEventArgs> LeveledUp = new();

    /// <summary>
    /// Gets called when SCP-079 is locking a door.
    /// </summary>
    public static LabEvent<Scp079LockingDoorEventArgs> LockingDoor = new();

    /// <summary>
    /// Gets called when SCP-079 has locked a door.
    /// </summary>
    public static LabEvent<Scp079LockedDoorEventArgs> LockedDoor = new();

    /// <summary>
    /// Gets called when SCP-079 is locking down a room.
    /// </summary>
    public static LabEvent<Scp079LockingDownRoomEventArgs> LockingDownRoom = new();

    /// <summary>
    /// Gets called when SCP-079 has locked down a room.
    /// </summary>
    public static LabEvent<Scp079LockedDownRoomEventArgs> LockedDownRoom = new();

    /// <summary>
    /// Gets called when SCP-079 is being recontained.
    /// </summary>
    public static LabEvent<Scp079RecontainingEventArgs> Recontaining = new();

    /// <summary>
    /// Gets called when SCP-079 has been recontained.
    /// </summary>
    public static LabEvent<Scp079RecontainedEventArgs> Recontained = new();

    /// <summary>
    /// Gets called when SCP-079 is unlocking a door.
    /// </summary>
    public static LabEvent<Scp079UnlockingDoorEventArgs> UnlockingDoor = new();

    /// <summary>
    /// Gets called when SCP-079 has unlocked a door.
    /// </summary>
    public static LabEvent<Scp079UnlockedDoorEventArgs> UnlockedDoor = new();

    /// <summary>
    /// Gets called when SCP-079 is using a tesla.
    /// </summary>
    public static LabEvent<Scp079UsingTeslaEventArgs> UsingTesla = new();

    /// <summary>
    /// Gets called when SCP-079 has used a tesla.
    /// </summary>
    public static LabEvent<Scp079UsedTeslaEventArgs> UsedTesla = new();

    /// <summary>
    /// Gets called when SCP-079 is using ping ability.
    /// </summary>
    public static LabEvent<Scp079PingingEventArgs> Pinging = new();

    /// <summary>
    /// Gets called when SCP-079 used ping ability.
    /// </summary>
    public static LabEvent<Scp079PingedEventArgs> Pinged = new();

    /// <summary>
    /// Gets called when SCP-079's auxiliary power is changing.
    /// </summary>
    public static LabEvent<Scp079AuxChangingEventArgs> AuxChanging = new();

    /// <summary>
    /// Gets called when SCP-079's auxiliary power has changed.
    /// </summary>
    public static LabEvent<Scp079AuxChangedEventArgs> AuxChanged = new();

    /// <summary>
    /// Gets called when SCP-079 is about to lose or regain signal from an SCP-2176 projectile.
    /// </summary>
    public static LabEvent<Scp079LostSignalChangingEventArgs> LostSignalChanging = new();

    /// <summary>
    /// Gets called when SCP-079 has lost or regained signal from an SCP-2176 projectile.
    /// </summary>
    public static LabEvent<Scp079LostSignalChangedEventArgs> LostSignalChanged = new();

    /// <summary>
    /// Gets called when SCP-079 toggles their map.
    /// </summary>
    public static LabEvent<Scp079MapToggledEventArgs> MapToggled = new();

    /// <summary>
    /// Gets called when SCP-079's nearest speaker changes upon switching cameras.
    /// </summary>
    public static LabEvent<Scp079SpeakerChangedEventArgs> SpeakerChanged = new();

    /// <summary>
    /// Gets called when the SCP-079 breach scanner countdown is restarted either by changing zone selection or the scan completing.
    /// </summary>
    public static LabEvent<Scp079ScanCountdownRestartedEventArgs> ScanCountdownRestarted = new();

    /// <summary>
    /// Gets called when SCP-079's breach scanner fails to find any targets.
    /// </summary>
    public static LabEvent<Scp079ScanFailedEventArgs> ScanFailed = new();

    /// <summary>
    /// Gets called when SCP-079's breach scanner begins scanning for targets after the countdown.
    /// </summary>
    public static LabEvent<Scp079ScanStartedEventArgs> ScanStarted = new();

    /// <summary>
    /// Gets called when SCP-079's breach scanner successfully finds a target.
    /// </summary>
    public static LabEvent<Scp079ScanSuccessfulEventArgs> ScanSuccessful = new();

    /// <summary>
    /// Gets called when SCP-079 selects/deselects a team for breach scanner.
    /// </summary>
    public static LabEvent<Scp079ScanTeamSelectedEventArgs> ScanTeamSelected = new();

    /// <summary>
    /// Gets called when SCP-079 selects/deselects a zone for breach scanner.
    /// </summary>
    public static LabEvent<Scp079ScanZoneSelectedEventArgs> ScanZoneSelected = new();
}
