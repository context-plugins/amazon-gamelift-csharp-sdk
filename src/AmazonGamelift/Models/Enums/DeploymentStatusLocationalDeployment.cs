using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

/// <summary>
/// The status of fleet deployment activity in the location. IN_PROGRESS -- The deployment is in progress in the location. This status covers validation as well as the replacement of the location's containers. IMPAIRED -- The deployment failed validation in the location, and the location kept the containers that failed validation so that you can inspect them. A location reaches this status when the deployment's impairment strategy is MAINTAIN. COMPLETE -- The deployment has completed successfully in the location. ROLLBACK_IN_PROGRESS -- The deployment failed and rollback has been initiated in the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeploymentStatusLocationalDeployment>))]
public sealed class DeploymentStatusLocationalDeployment : OpenStringEnum<DeploymentStatusLocationalDeployment>
{
    private DeploymentStatusLocationalDeployment(string value) : base(value)
    {
    }

    public static readonly DeploymentStatusLocationalDeployment InProgress = new("IN_PROGRESS");

    public static readonly DeploymentStatusLocationalDeployment Impaired = new("IMPAIRED");

    public static readonly DeploymentStatusLocationalDeployment Complete = new("COMPLETE");

    public static readonly DeploymentStatusLocationalDeployment RollbackInProgress = new("ROLLBACK_IN_PROGRESS");

    public static readonly DeploymentStatusLocationalDeployment RollbackComplete = new("ROLLBACK_COMPLETE");

    public static readonly DeploymentStatusLocationalDeployment Cancelled = new("CANCELLED");

    public static readonly DeploymentStatusLocationalDeployment Pending = new("PENDING");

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
