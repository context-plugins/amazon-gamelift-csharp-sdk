using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The type of event being logged. Fleet state transition events: FLEET_CREATED -- A fleet resource was successfully created with a status of NEW. Event messaging includes the fleet ID. FLEET_STATE_DOWNLOADING -- Fleet status changed from NEW to DOWNLOADING. Amazon GameLift Servers is downloading the compressed build and running install scripts. FLEET_STATE_VALIDATING -- Fleet status changed from DOWNLOADING to VALIDATING. Amazon GameLift Servers has successfully installed build and is now validating the build files. FLEET_STATE_BUILDING -- Fleet status changed from VALIDATING to BUILDING. Amazon
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventCode>))]
public sealed class EventCode : OpenStringEnum<EventCode>
{
    private EventCode(string value) : base(value)
    {
    }

    public static readonly EventCode GenericEvent = new("GENERIC_EVENT");

    public static readonly EventCode FleetCreated = new("FLEET_CREATED");

    public static readonly EventCode FleetDeleted = new("FLEET_DELETED");

    public static readonly EventCode FleetExpired = new("FLEET_EXPIRED");

    public static readonly EventCode FleetScalingEvent = new("FLEET_SCALING_EVENT");

    public static readonly EventCode FleetStateDownloading = new("FLEET_STATE_DOWNLOADING");

    public static readonly EventCode FleetStateValidating = new("FLEET_STATE_VALIDATING");

    public static readonly EventCode FleetStateBuilding = new("FLEET_STATE_BUILDING");

    public static readonly EventCode FleetStateActivating = new("FLEET_STATE_ACTIVATING");

    public static readonly EventCode FleetStateActive = new("FLEET_STATE_ACTIVE");

    public static readonly EventCode FleetStateError = new("FLEET_STATE_ERROR");

    public static readonly EventCode FleetStatePending = new("FLEET_STATE_PENDING");

    public static readonly EventCode FleetStateCreating = new("FLEET_STATE_CREATING");

    public static readonly EventCode FleetStateCreated = new("FLEET_STATE_CREATED");

    public static readonly EventCode FleetStateUpdating = new("FLEET_STATE_UPDATING");

    public static readonly EventCode FleetInitializationFailed = new("FLEET_INITIALIZATION_FAILED");

    public static readonly EventCode FleetBinaryDownloadFailed = new("FLEET_BINARY_DOWNLOAD_FAILED");

    public static readonly EventCode FleetValidationLaunchPathNotFound = new("FLEET_VALIDATION_LAUNCH_PATH_NOT_FOUND");

    public static readonly EventCode FleetValidationExecutableRuntimeFailure = new(
        "FLEET_VALIDATION_EXECUTABLE_RUNTIME_FAILURE");

    public static readonly EventCode FleetValidationTimedOut = new("FLEET_VALIDATION_TIMED_OUT");

    public static readonly EventCode FleetActivationFailed = new("FLEET_ACTIVATION_FAILED");

    public static readonly EventCode FleetActivationFailedNoInstances = new("FLEET_ACTIVATION_FAILED_NO_INSTANCES");

    public static readonly EventCode FleetNewGameSessionProtectionPolicyUpdated = new(
        "FLEET_NEW_GAME_SESSION_PROTECTION_POLICY_UPDATED");

    public static readonly EventCode ServerProcessInvalidPath = new("SERVER_PROCESS_INVALID_PATH");

    public static readonly EventCode ServerProcessSdkInitializationTimeout = new(
        "SERVER_PROCESS_SDK_INITIALIZATION_TIMEOUT");

    public static readonly EventCode ServerProcessProcessReadyTimeout = new("SERVER_PROCESS_PROCESS_READY_TIMEOUT");

    public static readonly EventCode ServerProcessCrashed = new("SERVER_PROCESS_CRASHED");

    public static readonly EventCode ServerProcessTerminatedUnhealthy = new("SERVER_PROCESS_TERMINATED_UNHEALTHY");

    public static readonly EventCode ServerProcessForceTerminated = new("SERVER_PROCESS_FORCE_TERMINATED");

    public static readonly EventCode ServerProcessProcessExitTimeout = new("SERVER_PROCESS_PROCESS_EXIT_TIMEOUT");

    public static readonly EventCode ServerProcessSdkInitializationFailed = new(
        "SERVER_PROCESS_SDK_INITIALIZATION_FAILED");

    public static readonly EventCode ServerProcessMisconfiguredContainerPort = new(
        "SERVER_PROCESS_MISCONFIGURED_CONTAINER_PORT");

    public static readonly EventCode GameSessionActivationTimeout = new("GAME_SESSION_ACTIVATION_TIMEOUT");

    public static readonly EventCode FleetCreationExtractingBuild = new("FLEET_CREATION_EXTRACTING_BUILD");

    public static readonly EventCode FleetCreationRunningInstaller = new("FLEET_CREATION_RUNNING_INSTALLER");

    public static readonly EventCode FleetCreationValidatingRuntimeConfig = new(
        "FLEET_CREATION_VALIDATING_RUNTIME_CONFIG");

    public static readonly EventCode FleetVpcPeeringSucceeded = new("FLEET_VPC_PEERING_SUCCEEDED");

    public static readonly EventCode FleetVpcPeeringFailed = new("FLEET_VPC_PEERING_FAILED");

    public static readonly EventCode FleetVpcPeeringDeleted = new("FLEET_VPC_PEERING_DELETED");

    public static readonly EventCode InstanceInterrupted = new("INSTANCE_INTERRUPTED");

    public static readonly EventCode InstanceRecycled = new("INSTANCE_RECYCLED");

    public static readonly EventCode InstanceReplacedUnhealthy = new("INSTANCE_REPLACED_UNHEALTHY");

    public static readonly EventCode FleetCreationCompletedInstaller = new("FLEET_CREATION_COMPLETED_INSTALLER");

    public static readonly EventCode FleetCreationFailedInstaller = new("FLEET_CREATION_FAILED_INSTALLER");

    public static readonly EventCode ComputeLogUploadFailed = new("COMPUTE_LOG_UPLOAD_FAILED");

    public static readonly EventCode GameServerContainerGroupCrashed = new("GAME_SERVER_CONTAINER_GROUP_CRASHED");

    public static readonly EventCode PerInstanceContainerGroupCrashed = new("PER_INSTANCE_CONTAINER_GROUP_CRASHED");

    public static readonly EventCode GameServerContainerGroupReplacedUnhealthy = new(
        "GAME_SERVER_CONTAINER_GROUP_REPLACED_UNHEALTHY");

    public static readonly EventCode LocationStatePending = new("LOCATION_STATE_PENDING");

    public static readonly EventCode LocationStateCreating = new("LOCATION_STATE_CREATING");

    public static readonly EventCode LocationStateCreated = new("LOCATION_STATE_CREATED");

    public static readonly EventCode LocationStateActivating = new("LOCATION_STATE_ACTIVATING");

    public static readonly EventCode LocationStateActive = new("LOCATION_STATE_ACTIVE");

    public static readonly EventCode LocationStateUpdating = new("LOCATION_STATE_UPDATING");

    public static readonly EventCode LocationStateError = new("LOCATION_STATE_ERROR");

    public static readonly EventCode LocationStateDeleting = new("LOCATION_STATE_DELETING");

    public static readonly EventCode LocationStateDeleted = new("LOCATION_STATE_DELETED");

    public TResult Match<TResult>(Func<TResult> onGenericEvent,
        Func<TResult> onFleetCreated,
        Func<TResult> onFleetDeleted,
        Func<TResult> onFleetExpired,
        Func<TResult> onFleetScalingEvent,
        Func<TResult> onFleetStateDownloading,
        Func<TResult> onFleetStateValidating,
        Func<TResult> onFleetStateBuilding,
        Func<TResult> onFleetStateActivating,
        Func<TResult> onFleetStateActive,
        Func<TResult> onFleetStateError,
        Func<TResult> onFleetStatePending,
        Func<TResult> onFleetStateCreating,
        Func<TResult> onFleetStateCreated,
        Func<TResult> onFleetStateUpdating,
        Func<TResult> onFleetInitializationFailed,
        Func<TResult> onFleetBinaryDownloadFailed,
        Func<TResult> onFleetValidationLaunchPathNotFound,
        Func<TResult> onFleetValidationExecutableRuntimeFailure,
        Func<TResult> onFleetValidationTimedOut,
        Func<TResult> onFleetActivationFailed,
        Func<TResult> onFleetActivationFailedNoInstances,
        Func<TResult> onFleetNewGameSessionProtectionPolicyUpdated,
        Func<TResult> onServerProcessInvalidPath,
        Func<TResult> onServerProcessSdkInitializationTimeout,
        Func<TResult> onServerProcessProcessReadyTimeout,
        Func<TResult> onServerProcessCrashed,
        Func<TResult> onServerProcessTerminatedUnhealthy,
        Func<TResult> onServerProcessForceTerminated,
        Func<TResult> onServerProcessProcessExitTimeout,
        Func<TResult> onServerProcessSdkInitializationFailed,
        Func<TResult> onServerProcessMisconfiguredContainerPort,
        Func<TResult> onGameSessionActivationTimeout,
        Func<TResult> onFleetCreationExtractingBuild,
        Func<TResult> onFleetCreationRunningInstaller,
        Func<TResult> onFleetCreationValidatingRuntimeConfig,
        Func<TResult> onFleetVpcPeeringSucceeded,
        Func<TResult> onFleetVpcPeeringFailed,
        Func<TResult> onFleetVpcPeeringDeleted,
        Func<TResult> onInstanceInterrupted,
        Func<TResult> onInstanceRecycled,
        Func<TResult> onInstanceReplacedUnhealthy,
        Func<TResult> onFleetCreationCompletedInstaller,
        Func<TResult> onFleetCreationFailedInstaller,
        Func<TResult> onComputeLogUploadFailed,
        Func<TResult> onGameServerContainerGroupCrashed,
        Func<TResult> onPerInstanceContainerGroupCrashed,
        Func<TResult> onGameServerContainerGroupReplacedUnhealthy,
        Func<TResult> onLocationStatePending,
        Func<TResult> onLocationStateCreating,
        Func<TResult> onLocationStateCreated,
        Func<TResult> onLocationStateActivating,
        Func<TResult> onLocationStateActive,
        Func<TResult> onLocationStateUpdating,
        Func<TResult> onLocationStateError,
        Func<TResult> onLocationStateDeleting,
        Func<TResult> onLocationStateDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GenericEvent => onGenericEvent(),
            _ when this == FleetCreated => onFleetCreated(),
            _ when this == FleetDeleted => onFleetDeleted(),
            _ when this == FleetExpired => onFleetExpired(),
            _ when this == FleetScalingEvent => onFleetScalingEvent(),
            _ when this == FleetStateDownloading => onFleetStateDownloading(),
            _ when this == FleetStateValidating => onFleetStateValidating(),
            _ when this == FleetStateBuilding => onFleetStateBuilding(),
            _ when this == FleetStateActivating => onFleetStateActivating(),
            _ when this == FleetStateActive => onFleetStateActive(),
            _ when this == FleetStateError => onFleetStateError(),
            _ when this == FleetStatePending => onFleetStatePending(),
            _ when this == FleetStateCreating => onFleetStateCreating(),
            _ when this == FleetStateCreated => onFleetStateCreated(),
            _ when this == FleetStateUpdating => onFleetStateUpdating(),
            _ when this == FleetInitializationFailed => onFleetInitializationFailed(),
            _ when this == FleetBinaryDownloadFailed => onFleetBinaryDownloadFailed(),
            _ when this == FleetValidationLaunchPathNotFound => onFleetValidationLaunchPathNotFound(),
            _ when this == FleetValidationExecutableRuntimeFailure => onFleetValidationExecutableRuntimeFailure(),
            _ when this == FleetValidationTimedOut => onFleetValidationTimedOut(),
            _ when this == FleetActivationFailed => onFleetActivationFailed(),
            _ when this == FleetActivationFailedNoInstances => onFleetActivationFailedNoInstances(),
            _ when this == FleetNewGameSessionProtectionPolicyUpdated => onFleetNewGameSessionProtectionPolicyUpdated(),
            _ when this == ServerProcessInvalidPath => onServerProcessInvalidPath(),
            _ when this == ServerProcessSdkInitializationTimeout => onServerProcessSdkInitializationTimeout(),
            _ when this == ServerProcessProcessReadyTimeout => onServerProcessProcessReadyTimeout(),
            _ when this == ServerProcessCrashed => onServerProcessCrashed(),
            _ when this == ServerProcessTerminatedUnhealthy => onServerProcessTerminatedUnhealthy(),
            _ when this == ServerProcessForceTerminated => onServerProcessForceTerminated(),
            _ when this == ServerProcessProcessExitTimeout => onServerProcessProcessExitTimeout(),
            _ when this == ServerProcessSdkInitializationFailed => onServerProcessSdkInitializationFailed(),
            _ when this == ServerProcessMisconfiguredContainerPort => onServerProcessMisconfiguredContainerPort(),
            _ when this == GameSessionActivationTimeout => onGameSessionActivationTimeout(),
            _ when this == FleetCreationExtractingBuild => onFleetCreationExtractingBuild(),
            _ when this == FleetCreationRunningInstaller => onFleetCreationRunningInstaller(),
            _ when this == FleetCreationValidatingRuntimeConfig => onFleetCreationValidatingRuntimeConfig(),
            _ when this == FleetVpcPeeringSucceeded => onFleetVpcPeeringSucceeded(),
            _ when this == FleetVpcPeeringFailed => onFleetVpcPeeringFailed(),
            _ when this == FleetVpcPeeringDeleted => onFleetVpcPeeringDeleted(),
            _ when this == InstanceInterrupted => onInstanceInterrupted(),
            _ when this == InstanceRecycled => onInstanceRecycled(),
            _ when this == InstanceReplacedUnhealthy => onInstanceReplacedUnhealthy(),
            _ when this == FleetCreationCompletedInstaller => onFleetCreationCompletedInstaller(),
            _ when this == FleetCreationFailedInstaller => onFleetCreationFailedInstaller(),
            _ when this == ComputeLogUploadFailed => onComputeLogUploadFailed(),
            _ when this == GameServerContainerGroupCrashed => onGameServerContainerGroupCrashed(),
            _ when this == PerInstanceContainerGroupCrashed => onPerInstanceContainerGroupCrashed(),
            _ when this == GameServerContainerGroupReplacedUnhealthy => onGameServerContainerGroupReplacedUnhealthy(),
            _ when this == LocationStatePending => onLocationStatePending(),
            _ when this == LocationStateCreating => onLocationStateCreating(),
            _ when this == LocationStateCreated => onLocationStateCreated(),
            _ when this == LocationStateActivating => onLocationStateActivating(),
            _ when this == LocationStateActive => onLocationStateActive(),
            _ when this == LocationStateUpdating => onLocationStateUpdating(),
            _ when this == LocationStateError => onLocationStateError(),
            _ when this == LocationStateDeleting => onLocationStateDeleting(),
            _ when this == LocationStateDeleted => onLocationStateDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onGenericEvent,
        Action onFleetCreated,
        Action onFleetDeleted,
        Action onFleetExpired,
        Action onFleetScalingEvent,
        Action onFleetStateDownloading,
        Action onFleetStateValidating,
        Action onFleetStateBuilding,
        Action onFleetStateActivating,
        Action onFleetStateActive,
        Action onFleetStateError,
        Action onFleetStatePending,
        Action onFleetStateCreating,
        Action onFleetStateCreated,
        Action onFleetStateUpdating,
        Action onFleetInitializationFailed,
        Action onFleetBinaryDownloadFailed,
        Action onFleetValidationLaunchPathNotFound,
        Action onFleetValidationExecutableRuntimeFailure,
        Action onFleetValidationTimedOut,
        Action onFleetActivationFailed,
        Action onFleetActivationFailedNoInstances,
        Action onFleetNewGameSessionProtectionPolicyUpdated,
        Action onServerProcessInvalidPath,
        Action onServerProcessSdkInitializationTimeout,
        Action onServerProcessProcessReadyTimeout,
        Action onServerProcessCrashed,
        Action onServerProcessTerminatedUnhealthy,
        Action onServerProcessForceTerminated,
        Action onServerProcessProcessExitTimeout,
        Action onServerProcessSdkInitializationFailed,
        Action onServerProcessMisconfiguredContainerPort,
        Action onGameSessionActivationTimeout,
        Action onFleetCreationExtractingBuild,
        Action onFleetCreationRunningInstaller,
        Action onFleetCreationValidatingRuntimeConfig,
        Action onFleetVpcPeeringSucceeded,
        Action onFleetVpcPeeringFailed,
        Action onFleetVpcPeeringDeleted,
        Action onInstanceInterrupted,
        Action onInstanceRecycled,
        Action onInstanceReplacedUnhealthy,
        Action onFleetCreationCompletedInstaller,
        Action onFleetCreationFailedInstaller,
        Action onComputeLogUploadFailed,
        Action onGameServerContainerGroupCrashed,
        Action onPerInstanceContainerGroupCrashed,
        Action onGameServerContainerGroupReplacedUnhealthy,
        Action onLocationStatePending,
        Action onLocationStateCreating,
        Action onLocationStateCreated,
        Action onLocationStateActivating,
        Action onLocationStateActive,
        Action onLocationStateUpdating,
        Action onLocationStateError,
        Action onLocationStateDeleting,
        Action onLocationStateDeleted,
        Action<string> otherwise)
    {
        if (this == GenericEvent) onGenericEvent();
        else if (this == FleetCreated) onFleetCreated();
        else if (this == FleetDeleted) onFleetDeleted();
        else if (this == FleetExpired) onFleetExpired();
        else if (this == FleetScalingEvent) onFleetScalingEvent();
        else if (this == FleetStateDownloading) onFleetStateDownloading();
        else if (this == FleetStateValidating) onFleetStateValidating();
        else if (this == FleetStateBuilding) onFleetStateBuilding();
        else if (this == FleetStateActivating) onFleetStateActivating();
        else if (this == FleetStateActive) onFleetStateActive();
        else if (this == FleetStateError) onFleetStateError();
        else if (this == FleetStatePending) onFleetStatePending();
        else if (this == FleetStateCreating) onFleetStateCreating();
        else if (this == FleetStateCreated) onFleetStateCreated();
        else if (this == FleetStateUpdating) onFleetStateUpdating();
        else if (this == FleetInitializationFailed) onFleetInitializationFailed();
        else if (this == FleetBinaryDownloadFailed) onFleetBinaryDownloadFailed();
        else if (this == FleetValidationLaunchPathNotFound) onFleetValidationLaunchPathNotFound();
        else if (this == FleetValidationExecutableRuntimeFailure) onFleetValidationExecutableRuntimeFailure();
        else if (this == FleetValidationTimedOut) onFleetValidationTimedOut();
        else if (this == FleetActivationFailed) onFleetActivationFailed();
        else if (this == FleetActivationFailedNoInstances) onFleetActivationFailedNoInstances();
        else if (this == FleetNewGameSessionProtectionPolicyUpdated) onFleetNewGameSessionProtectionPolicyUpdated();
        else if (this == ServerProcessInvalidPath) onServerProcessInvalidPath();
        else if (this == ServerProcessSdkInitializationTimeout) onServerProcessSdkInitializationTimeout();
        else if (this == ServerProcessProcessReadyTimeout) onServerProcessProcessReadyTimeout();
        else if (this == ServerProcessCrashed) onServerProcessCrashed();
        else if (this == ServerProcessTerminatedUnhealthy) onServerProcessTerminatedUnhealthy();
        else if (this == ServerProcessForceTerminated) onServerProcessForceTerminated();
        else if (this == ServerProcessProcessExitTimeout) onServerProcessProcessExitTimeout();
        else if (this == ServerProcessSdkInitializationFailed) onServerProcessSdkInitializationFailed();
        else if (this == ServerProcessMisconfiguredContainerPort) onServerProcessMisconfiguredContainerPort();
        else if (this == GameSessionActivationTimeout) onGameSessionActivationTimeout();
        else if (this == FleetCreationExtractingBuild) onFleetCreationExtractingBuild();
        else if (this == FleetCreationRunningInstaller) onFleetCreationRunningInstaller();
        else if (this == FleetCreationValidatingRuntimeConfig) onFleetCreationValidatingRuntimeConfig();
        else if (this == FleetVpcPeeringSucceeded) onFleetVpcPeeringSucceeded();
        else if (this == FleetVpcPeeringFailed) onFleetVpcPeeringFailed();
        else if (this == FleetVpcPeeringDeleted) onFleetVpcPeeringDeleted();
        else if (this == InstanceInterrupted) onInstanceInterrupted();
        else if (this == InstanceRecycled) onInstanceRecycled();
        else if (this == InstanceReplacedUnhealthy) onInstanceReplacedUnhealthy();
        else if (this == FleetCreationCompletedInstaller) onFleetCreationCompletedInstaller();
        else if (this == FleetCreationFailedInstaller) onFleetCreationFailedInstaller();
        else if (this == ComputeLogUploadFailed) onComputeLogUploadFailed();
        else if (this == GameServerContainerGroupCrashed) onGameServerContainerGroupCrashed();
        else if (this == PerInstanceContainerGroupCrashed) onPerInstanceContainerGroupCrashed();
        else if (this == GameServerContainerGroupReplacedUnhealthy) onGameServerContainerGroupReplacedUnhealthy();
        else if (this == LocationStatePending) onLocationStatePending();
        else if (this == LocationStateCreating) onLocationStateCreating();
        else if (this == LocationStateCreated) onLocationStateCreated();
        else if (this == LocationStateActivating) onLocationStateActivating();
        else if (this == LocationStateActive) onLocationStateActive();
        else if (this == LocationStateUpdating) onLocationStateUpdating();
        else if (this == LocationStateError) onLocationStateError();
        else if (this == LocationStateDeleting) onLocationStateDeleting();
        else if (this == LocationStateDeleted) onLocationStateDeleted();
        else otherwise(Value);
    }
}
