using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Enum;

namespace AmazonGamelift.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Include>))]
public sealed class Include : OpenStringEnum<Include>
{
    private Include(string value) : base(value)
    {
    }

    public static readonly Include AuditControl = new("AUDIT_CONTROL");

    public static readonly Include AuditWrite = new("AUDIT_WRITE");

    public static readonly Include BlockSuspend = new("BLOCK_SUSPEND");

    public static readonly Include Chown = new("CHOWN");

    public static readonly Include DacOverride = new("DAC_OVERRIDE");

    public static readonly Include DacReadSearch = new("DAC_READ_SEARCH");

    public static readonly Include Fowner = new("FOWNER");

    public static readonly Include Fsetid = new("FSETID");

    public static readonly Include IpcLock = new("IPC_LOCK");

    public static readonly Include IpcOwner = new("IPC_OWNER");

    public static readonly Include Kill = new("KILL");

    public static readonly Include Lease = new("LEASE");

    public static readonly Include LinuxImmutable = new("LINUX_IMMUTABLE");

    public static readonly Include MacAdmin = new("MAC_ADMIN");

    public static readonly Include MacOverride = new("MAC_OVERRIDE");

    public static readonly Include Mknod = new("MKNOD");

    public static readonly Include NetAdmin = new("NET_ADMIN");

    public static readonly Include NetBindService = new("NET_BIND_SERVICE");

    public static readonly Include NetBroadcast = new("NET_BROADCAST");

    public static readonly Include NetRaw = new("NET_RAW");

    public static readonly Include Setfcap = new("SETFCAP");

    public static readonly Include Setgid = new("SETGID");

    public static readonly Include Setpcap = new("SETPCAP");

    public static readonly Include Setuid = new("SETUID");

    public static readonly Include SysAdmin = new("SYS_ADMIN");

    public static readonly Include SysBoot = new("SYS_BOOT");

    public static readonly Include SysChroot = new("SYS_CHROOT");

    public static readonly Include SysModule = new("SYS_MODULE");

    public static readonly Include SysNice = new("SYS_NICE");

    public static readonly Include SysPacct = new("SYS_PACCT");

    public static readonly Include SysPtrace = new("SYS_PTRACE");

    public static readonly Include SysRawio = new("SYS_RAWIO");

    public static readonly Include SysResource = new("SYS_RESOURCE");

    public static readonly Include SysTime = new("SYS_TIME");

    public static readonly Include SysTtyConfig = new("SYS_TTY_CONFIG");

    public static readonly Include Syslog = new("SYSLOG");

    public static readonly Include WakeAlarm = new("WAKE_ALARM");

    public TResult Match<TResult>(Func<TResult> onAuditControl,
        Func<TResult> onAuditWrite,
        Func<TResult> onBlockSuspend,
        Func<TResult> onChown,
        Func<TResult> onDacOverride,
        Func<TResult> onDacReadSearch,
        Func<TResult> onFowner,
        Func<TResult> onFsetid,
        Func<TResult> onIpcLock,
        Func<TResult> onIpcOwner,
        Func<TResult> onKill,
        Func<TResult> onLease,
        Func<TResult> onLinuxImmutable,
        Func<TResult> onMacAdmin,
        Func<TResult> onMacOverride,
        Func<TResult> onMknod,
        Func<TResult> onNetAdmin,
        Func<TResult> onNetBindService,
        Func<TResult> onNetBroadcast,
        Func<TResult> onNetRaw,
        Func<TResult> onSetfcap,
        Func<TResult> onSetgid,
        Func<TResult> onSetpcap,
        Func<TResult> onSetuid,
        Func<TResult> onSysAdmin,
        Func<TResult> onSysBoot,
        Func<TResult> onSysChroot,
        Func<TResult> onSysModule,
        Func<TResult> onSysNice,
        Func<TResult> onSysPacct,
        Func<TResult> onSysPtrace,
        Func<TResult> onSysRawio,
        Func<TResult> onSysResource,
        Func<TResult> onSysTime,
        Func<TResult> onSysTtyConfig,
        Func<TResult> onSyslog,
        Func<TResult> onWakeAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AuditControl => onAuditControl(),
            _ when this == AuditWrite => onAuditWrite(),
            _ when this == BlockSuspend => onBlockSuspend(),
            _ when this == Chown => onChown(),
            _ when this == DacOverride => onDacOverride(),
            _ when this == DacReadSearch => onDacReadSearch(),
            _ when this == Fowner => onFowner(),
            _ when this == Fsetid => onFsetid(),
            _ when this == IpcLock => onIpcLock(),
            _ when this == IpcOwner => onIpcOwner(),
            _ when this == Kill => onKill(),
            _ when this == Lease => onLease(),
            _ when this == LinuxImmutable => onLinuxImmutable(),
            _ when this == MacAdmin => onMacAdmin(),
            _ when this == MacOverride => onMacOverride(),
            _ when this == Mknod => onMknod(),
            _ when this == NetAdmin => onNetAdmin(),
            _ when this == NetBindService => onNetBindService(),
            _ when this == NetBroadcast => onNetBroadcast(),
            _ when this == NetRaw => onNetRaw(),
            _ when this == Setfcap => onSetfcap(),
            _ when this == Setgid => onSetgid(),
            _ when this == Setpcap => onSetpcap(),
            _ when this == Setuid => onSetuid(),
            _ when this == SysAdmin => onSysAdmin(),
            _ when this == SysBoot => onSysBoot(),
            _ when this == SysChroot => onSysChroot(),
            _ when this == SysModule => onSysModule(),
            _ when this == SysNice => onSysNice(),
            _ when this == SysPacct => onSysPacct(),
            _ when this == SysPtrace => onSysPtrace(),
            _ when this == SysRawio => onSysRawio(),
            _ when this == SysResource => onSysResource(),
            _ when this == SysTime => onSysTime(),
            _ when this == SysTtyConfig => onSysTtyConfig(),
            _ when this == Syslog => onSyslog(),
            _ when this == WakeAlarm => onWakeAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuditControl,
        Action onAuditWrite,
        Action onBlockSuspend,
        Action onChown,
        Action onDacOverride,
        Action onDacReadSearch,
        Action onFowner,
        Action onFsetid,
        Action onIpcLock,
        Action onIpcOwner,
        Action onKill,
        Action onLease,
        Action onLinuxImmutable,
        Action onMacAdmin,
        Action onMacOverride,
        Action onMknod,
        Action onNetAdmin,
        Action onNetBindService,
        Action onNetBroadcast,
        Action onNetRaw,
        Action onSetfcap,
        Action onSetgid,
        Action onSetpcap,
        Action onSetuid,
        Action onSysAdmin,
        Action onSysBoot,
        Action onSysChroot,
        Action onSysModule,
        Action onSysNice,
        Action onSysPacct,
        Action onSysPtrace,
        Action onSysRawio,
        Action onSysResource,
        Action onSysTime,
        Action onSysTtyConfig,
        Action onSyslog,
        Action onWakeAlarm,
        Action<string> otherwise)
    {
        if (this == AuditControl) onAuditControl();
        else if (this == AuditWrite) onAuditWrite();
        else if (this == BlockSuspend) onBlockSuspend();
        else if (this == Chown) onChown();
        else if (this == DacOverride) onDacOverride();
        else if (this == DacReadSearch) onDacReadSearch();
        else if (this == Fowner) onFowner();
        else if (this == Fsetid) onFsetid();
        else if (this == IpcLock) onIpcLock();
        else if (this == IpcOwner) onIpcOwner();
        else if (this == Kill) onKill();
        else if (this == Lease) onLease();
        else if (this == LinuxImmutable) onLinuxImmutable();
        else if (this == MacAdmin) onMacAdmin();
        else if (this == MacOverride) onMacOverride();
        else if (this == Mknod) onMknod();
        else if (this == NetAdmin) onNetAdmin();
        else if (this == NetBindService) onNetBindService();
        else if (this == NetBroadcast) onNetBroadcast();
        else if (this == NetRaw) onNetRaw();
        else if (this == Setfcap) onSetfcap();
        else if (this == Setgid) onSetgid();
        else if (this == Setpcap) onSetpcap();
        else if (this == Setuid) onSetuid();
        else if (this == SysAdmin) onSysAdmin();
        else if (this == SysBoot) onSysBoot();
        else if (this == SysChroot) onSysChroot();
        else if (this == SysModule) onSysModule();
        else if (this == SysNice) onSysNice();
        else if (this == SysPacct) onSysPacct();
        else if (this == SysPtrace) onSysPtrace();
        else if (this == SysRawio) onSysRawio();
        else if (this == SysResource) onSysResource();
        else if (this == SysTime) onSysTime();
        else if (this == SysTtyConfig) onSysTtyConfig();
        else if (this == Syslog) onSyslog();
        else if (this == WakeAlarm) onWakeAlarm();
        else otherwise(Value);
    }
}
