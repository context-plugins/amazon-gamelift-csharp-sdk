using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of the fleet deployment. For per-location status, see LocationalDeployment. PENDING -- Amazon GameLift Servers has accepted the deployment and hasn't started it yet. IN_PROGRESS -- The deployment is in progress. This status covers validation as well as the replacement of the fleet's containers. IMPAIRED -- The deployment failed validation, and the fleet kept the containers that failed validation so that you can inspect them. A deployment reaches this status when its impairment strategy is MAINTAIN. COMPLETE -- The deployment has completed successfully in every fleet location. ROLLBA
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentStatus>))]
public sealed class DeploymentStatus : OpenStringEnum<DeploymentStatus>
{
    private DeploymentStatus(string value) : base(value)
    {
    }

    public static readonly DeploymentStatus InProgress = new("IN_PROGRESS");

    public static readonly DeploymentStatus Impaired = new("IMPAIRED");

    public static readonly DeploymentStatus Complete = new("COMPLETE");

    public static readonly DeploymentStatus RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly DeploymentStatus RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly DeploymentStatus Cancelled = new("CANCELLED");

    public static readonly DeploymentStatus Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onImpaired,
        Func<TResult> onComplete,
        Func<TResult> onRollbackInProgress,
        Func<TResult> onRollbackComplete,
        Func<TResult> onCancelled,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Impaired => onImpaired(),
            _ when this == Complete => onComplete(),
            _ when this == RollbackInProgress => onRollbackInProgress(),
            _ when this == RollbackComplete => onRollbackComplete(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onImpaired,
        Action onComplete,
        Action onRollbackInProgress,
        Action onRollbackComplete,
        Action onCancelled,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Impaired) onImpaired();
        else if (this == Complete) onComplete();
        else if (this == RollbackInProgress) onRollbackInProgress();
        else if (this == RollbackComplete) onRollbackComplete();
        else if (this == Cancelled) onCancelled();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
