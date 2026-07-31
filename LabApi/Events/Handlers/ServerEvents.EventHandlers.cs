using LabApi.Events.Arguments.ServerEvents;
using System;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to the server.
/// </summary>
public static partial class ServerEvents
{
    /// <summary>
    /// Gets called when the server is loaded and waiting for players.
    /// </summary>
    public static LabEvent WaitingForPlayers = new();

    /// <summary>
    /// Gets called when the round is restarted.
    /// </summary>
    public static LabEvent RoundRestarted = new();

    /// <summary>
    /// Gets called when the server shuts down.
    /// </summary>
    public static LabEvent Shutdown = new();

    /// <summary>
    /// Gets called when Deadman Sequence is activated.
    /// </summary>
    public static LabEvent DeadmanSequenceActivated = new();

    /// <summary>
    /// Gets called when Deadman Sequence is activating.
    /// </summary>
    public static LabEvent<DeadmanSequenceActivatingEventArgs> DeadmanSequenceActivating = new();

    /// <summary>
    /// Gets called when round end conditions are checked.
    /// </summary>
    public static LabEvent<RoundEndingConditionsCheckEventArgs> RoundEndingConditionsCheck = new();

    /// <summary>
    /// Gets called when the round is ending.
    /// </summary>
    public static LabEvent<RoundEndingEventArgs> RoundEnding = new();

    /// <summary>
    /// Gets called when the round has ended.
    /// </summary>
    public static LabEvent<RoundEndedEventArgs> RoundEnded = new();

    /// <summary>
    /// Gets called when the round is starting.
    /// </summary>
    public static LabEvent<RoundStartingEventArgs> RoundStarting = new();

    /// <summary>
    /// Gets called when the round has started.
    /// </summary>
    public static LabEvent RoundStarted = new();

    /// <summary>
    /// Gets called when the server is issuing a ban.
    /// </summary>
    public static LabEvent<BanIssuingEventArgs> BanIssuing = new();

    /// <summary>
    /// Gets called when the server has issued a ban.
    /// </summary>
    public static LabEvent<BanIssuedEventArgs> BanIssued = new();

    /// <summary>
    /// Gets called when the server is revoking a ban.
    /// </summary>
    public static LabEvent<BanRevokingEventArgs> BanRevoking = new();

    /// <summary>
    /// Gets called when the server has revoked a ban.
    /// </summary>
    public static LabEvent<BanRevokedEventArgs> BanRevoked = new();

    /// <summary>
    /// Gets called when the server is updating a ban.
    /// </summary>
    public static LabEvent<BanUpdatingEventArgs> BanUpdating = new();

    /// <summary>
    /// Gets called when the server has updated a ban.
    /// </summary>
    public static LabEvent<BanUpdatedEventArgs> BanUpdated = new();

    /// <summary>
    /// Gets called when the server is executing a command.
    /// </summary>
    public static LabEvent<CommandExecutingEventArgs> CommandExecuting = new();

    /// <summary>
    /// Gets called when the server has executed a command.
    /// </summary>
    public static LabEvent<CommandExecutedEventArgs> CommandExecuted = new();

    /// <summary>
    /// Gets called when the server is queuing a C.A.S.S.I.E SCP termination announcement.
    /// </summary>
    public static LabEvent<CassieQueuingScpTerminationEventArgs> CassieQueuingScpTermination = new();

    /// <summary>
    /// Gets called when the server has queued a C.A.S.S.I.E SCP termination announcement.
    /// </summary>
    public static LabEvent<CassieQueuedScpTerminationEventArgs> CassieQueuedScpTermination = new();

    /// <summary>
    /// Gets called when the server is respawning a wave.
    /// </summary>
    public static LabEvent<WaveRespawningEventArgs> WaveRespawning = new();

    /// <summary>
    /// Gets called when the server has respawned a wave.
    /// </summary>
    public static LabEvent<WaveRespawnedEventArgs> WaveRespawned = new();

    /// <summary>
    /// Gets called when the server is selecting a team for the wave.
    /// </summary>
    public static LabEvent<WaveTeamSelectingEventArgs> WaveTeamSelecting = new();

    /// <summary>
    /// Gets called when the server has selected a team for the wave.
    /// </summary>
    public static LabEvent<WaveTeamSelectedEventArgs> WaveTeamSelected = new();

    /// <summary>
    /// Gets called when the server announced LCZ decontamination.
    /// </summary>
    public static LabEvent<LczDecontaminationAnnouncedEventArgs> LczDecontaminationAnnounced = new();

    /// <summary>
    /// Gets called when the server starts LCZ decontamination.
    /// </summary>
    public static LabEvent<LczDecontaminationStartingEventArgs> LczDecontaminationStarting = new();

    /// <summary>
    /// Gets called when the server started LCZ decontamination.
    /// </summary>
    public static LabEvent LczDecontaminationStarted = new();

    /// <summary>
    /// Gets called when the server starts generating map.
    /// </summary>
    public static LabEvent<MapGeneratingEventArgs> MapGenerating = new();

    /// <summary>
    /// Gets called when the server generated map.
    /// </summary>
    public static LabEvent<MapGeneratedEventArgs> MapGenerated = new();

    /// <summary>
    /// Gets called when the server has created a new pickup.
    /// </summary>
    public static LabEvent<PickupCreatedEventArgs> PickupCreated = new();

    /// <summary>
    /// Gets called when the server has destroyed a pickup.
    /// </summary>
    public static LabEvent<PickupDestroyedEventArgs> PickupDestroyed = new();

    /// <summary>
    /// Gets called when the server is sending an Admin Chat message.
    /// </summary>
    public static LabEvent<SendingAdminChatEventArgs> SendingAdminChat = new();

    /// <summary>
    /// Gets called when the server sent an Admin Chat message.
    /// </summary>
    public static LabEvent<SentAdminChatEventArgs> SentAdminChat = new();

    /// <summary>
    /// Gets called when the server is spawning item on map.
    /// </summary>
    public static LabEvent<ItemSpawningEventArgs> ItemSpawning = new();

    /// <summary>
    /// Gets called when the server spawned item on map.
    /// </summary>
    public static LabEvent<ItemSpawnedEventArgs> ItemSpawned = new();

    /// <summary>
    /// Gets called when the server will explode projectile.
    /// </summary>
    public static LabEvent<ProjectileExplodingEventArgs> ProjectileExploding = new();

    /// <summary>
    /// Gets called when the server exploded projectile.
    /// </summary>
    public static LabEvent<ProjectileExplodedEventArgs> ProjectileExploded = new();

    /// <summary>
    /// Gets called when harmable explosion is spawning.
    /// </summary>
    public static LabEvent<ExplosionSpawningEventArgs> ExplosionSpawning = new();

    /// <summary>
    /// Gets called when explosion has spawned.
    /// </summary>
    public static LabEvent<ExplosionSpawnedEventArgs> ExplosionSpawned = new();

    /// <summary>
    /// Gets called when the server will activate generator.
    /// </summary>
    public static LabEvent<GeneratorActivatingEventArgs> GeneratorActivating = new();

    /// <summary>
    /// Gets called when the server activated generator.
    /// </summary>
    public static LabEvent<GeneratorActivatedEventArgs> GeneratorActivated = new();

    /// <summary>
    /// Gets called when elevator's sequence has changed.
    /// </summary>
    public static LabEvent<ElevatorSequenceChangedEventArgs> ElevatorSequenceChanged = new();

    /// <summary>
    /// Gets called when a faction's influence is changing.
    /// </summary>
    public static LabEvent<ModifyingFactionInfluenceEventArgs> ModifyingFactionInfluence = new();

    /// <summary>
    /// Gets called when a faction's influence has changed.
    /// </summary>
    public static LabEvent<ModifiedFactionInfluenceEventArgs> ModifiedFactionInfluence = new();

    /// <summary>
    /// Gets called when a faction is achieving a milestone.
    /// </summary>
    public static LabEvent<AchievingMilestoneEventArgs> AchievingMilestone = new();

    /// <summary>
    /// Gets called when a faction achieved a milestone.
    /// </summary>
    public static LabEvent<AchievedMilestoneEventArgs> AchievedMilestone = new();

    /// <summary>
    /// Gets called when a blast door changes state.
    /// </summary>
    public static LabEvent<BlastDoorChangingEventArgs> BlastDoorChanging = new();

    /// <summary>
    /// Gets called when a blast door is changed state.
    /// </summary>
    public static LabEvent<BlastDoorChangedEventArgs> BlastDoorChanged = new();

    /// <summary>
    /// Gets called when a room's light is changed.
    /// </summary>
    public static LabEvent<RoomLightChangedEventArgs> RoomLightChanged = new();

    /// <summary>
    /// Gets called when a room's color is changed.
    /// </summary>
    public static LabEvent<RoomColorChangedEventArgs> RoomColorChanged = new();

    /// <summary>
    /// Gets called when a door's lock state is changed.
    /// </summary>
    public static LabEvent<DoorLockChangedEventArgs> DoorLockChanged = new();

    /// <summary>
    /// Gets called when a door is repairing.
    /// </summary>
    public static LabEvent<DoorRepairingEventArgs> DoorRepairing = new();

    /// <summary>
    /// Gets called when a door is repaired.
    /// </summary>
    public static LabEvent<DoorRepairedEventArgs> DoorRepaired = new();

    /// <summary>
    /// Gets called when a checkpoint door sequence is changing.
    /// </summary>
    public static LabEvent<CheckpointDoorSequenceChangingEventArgs> CheckpointDoorSequenceChanging = new();

    /// <summary>
    /// Gets called when a checkpoint door sequence is changed.
    /// </summary>
    public static LabEvent<CheckpointDoorSequenceChangedEventArgs> CheckpointDoorSequenceChanged = new();

    /// <summary>
    /// Gets called when a pickup added to an admin waypoint toy.
    /// </summary>
    public static LabEvent<WaypointToyPickupAddedEventArgs> WaypointToyPickupAdded = new();

    /// <summary>
    /// Gets called when a player is added to an admin waypoint toy.
    /// </summary>
    public static LabEvent<WaypointToyPlayerAddedEventArgs> WaypointToyPlayerAdded = new();

    /// <summary>
    /// Gets called when a pickup is added to an elevator.
    /// </summary>
    public static LabEvent<ElevatorPickupAddedEventArgs> ElevatorPickupAdded = new();

    /// <summary>
    /// Gets called when a player is added to an elevator.
    /// </summary>
    public static LabEvent<ElevatorPlayerAddedEventArgs> ElevatorPlayerAdded = new();

    /// <summary>
    /// Gets called when a pickup is removed from an admin waypoint toy.
    /// </summary>
    public static LabEvent<WaypointToyPickupRemovedEventArgs> WaypointToyPickupRemoved = new();

    /// <summary>
    /// Gets called when a player is removed from an admin waypoint toy.
    /// </summary>
    public static LabEvent<WaypointToyPlayerRemovedEventArgs> WaypointToyPlayerRemoved = new();

    /// <summary>
    /// Gets called when a pickup is removed from an elevator.
    /// </summary>
    public static LabEvent<ElevatorPickupRemovedEventArgs> ElevatorPickupRemoved = new();

    /// <summary>
    /// Gets called when a player is removed from an elevator.
    /// </summary>
    public static LabEvent<ElevatorPlayerRemovedEventArgs> ElevatorPlayerRemoved = new();
    /// <summary>
    /// Gets called when all the plugins are enabled.
    /// </summary>
    public static LabEvent PluginsEnabled = new();

    /// <summary>
    /// Gets called when a keycard pickup got interacting with the door.
    /// </summary>
    public static LabEvent<ThrownKeycardInteractingDoorEventArgs> ThrownKeycardInteractingDoor = new();

    /// <summary>
    /// Gets called when a keycard pickup got interacted with the door.
    /// </summary>
    public static LabEvent<ThrownKeycardInteractedDoorEventArgs> ThrownKeycardInteractedDoor = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. is about to start add an announcement to the queue.
    /// </summary>
    /// <remarks>
    /// The <see cref="Cassie.CassieAnnouncement.Payload"/> may be incomplete at the time of invocation.
    /// The payload may get glitchified right before the announcement begins playing.
    /// SCP termination announcements' payloads are only generated when the announcement starts playing.
    /// </remarks>
    public static LabEvent<CassieQueuingAnnouncementEventArgs> CassieQueuingAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. has added an announcement to the queue.
    /// </summary>
    /// <remarks>
    /// The <see cref="Cassie.CassieAnnouncement.Payload"/> may be incomplete at the time of invocation.
    /// The payload may get glitchified right before the announcement begins playing.
    /// SCP termination announcements' payloads are only generated when the announcement starts playing.
    /// </remarks>
    public static LabEvent<CassieQueuedAnnouncementEventArgs> CassieQueuedAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. is about to start playing an announcement.
    /// </summary>
    /// <remarks>
    /// The <see cref="Cassie.CassieAnnouncement.Payload"/> may be incomplete at the time of invocation.
    /// The payload may get glitchified right after this event.
    /// SCP termination announcements' payloads are only generated right after this event.
    /// </remarks>
    public static LabEvent<CassiePlayingAnnouncementEventArgs> CassiePlayingAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. has started playing an announcement.
    /// </summary>
    public static LabEvent<CassiePlayedAnnouncementEventArgs> CassiePlayedAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. has completed playing an announcement.
    /// </summary>
    public static LabEvent<CassieFinishedAnnouncementEventArgs> CassieFinishedAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. is about to cancel a specific announcement.
    /// </summary>
    /// <remarks>This event is not invoked when all announcements are cleared.</remarks>
    /// <seealso cref="CassieClearedQueue"/>
    public static LabEvent<CassieCancellingAnnouncementEventArgs> CassieCancellingAnnouncement = new();

    /// <summary>
    /// Gets called when C.A.S.S.I.E. has canceled a specific announcement.
    /// </summary>
    /// <remarks>This event is not invoked when all announcements are cleared.</remarks>
    /// <seealso cref="CassieClearedQueue"/>
    public static LabEvent<CassieCancelledAnnouncementEventArgs> CassieCancelledAnnouncement = new();

    /// <summary>
    /// Gets called when the C.A.S.S.I.E. announcement queue has been cleared.
    /// </summary>
    public static LabEvent? CassieClearedQueue = new();
}