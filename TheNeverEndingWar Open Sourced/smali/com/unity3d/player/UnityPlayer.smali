###### Class com.unity3d.player.UnityPlayer (com.unity3d.player.UnityPlayer)
.class public abstract Lcom/unity3d/player/UnityPlayer;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Lcom/unity3d/player/IUnityPlayerLifecycleEvents;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/UnityPlayer$a;
    }
.end annotation


# static fields
.field private static final ARCORE_ENABLE_METADATA_NAME:Ljava/lang/String; = "unity.arcore-enable"

.field private static final AUTO_REPORT_FULLY_DRAWN_ENABLE_METADATA_NAME:Ljava/lang/String; = "unity.auto-report-fully-drawn"

.field private static final AUTO_SET_GAME_STATE_ENABLE_METADATA_NAME:Ljava/lang/String; = "unity.auto-set-game-state"

.field private static final RUN_WITHOUT_FOCUS:Ljava/lang/String; = "unity.run-without-focus"

.field private static final SPLASH_ENABLE_METADATA_NAME:Ljava/lang/String; = "unity.splash-enable"

.field private static final SPLASH_MODE_METADATA_NAME:Ljava/lang/String; = "unity.splash-mode"

.field public static currentActivity:Landroid/app/Activity;

.field public static currentContext:Landroid/content/Context;


# instance fields
.field mActivity:Landroid/app/Activity;

.field mContext:Landroid/content/Context;

.field private mContextType:Lcom/unity3d/player/a/l;

.field mHandler:Landroid/os/Handler;

.field private mInitialScreenOrientation:I

.field private mIsFullscreen:Z

.field mNaturalOrientation:I

.field private mOrientationListener:Landroid/view/OrientationEventListener;

.field mQuitting:Z

.field mState:Lcom/unity3d/player/a/I;

.field private mVideoPlayerProxy:Lcom/unity3d/player/O;

.field private m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

.field private m_AccessibilityDelegate:Lcom/unity3d/player/UnityAccessibilityDelegateBase;

.field m_AddPhoneCallListener:Z

.field private m_AudioDeviceObserver:Lcom/unity3d/player/AudioDeviceObserver;

.field private m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

.field private m_Camera2Wrapper:Lcom/unity3d/player/Camera2Wrapper;

.field private m_ClipboardManager:Landroid/content/ClipboardManager;

.field private m_Cursor:Lcom/unity3d/player/A;

.field private m_DeferredPauseForRunWithoutFocus:Z

.field private m_FakeListener:Lcom/unity3d/player/H;

.field private m_FmodAndroidAudioManager:Lorg/fmod/FmodAndroidAudioManager;

.field private m_FrameLayout:Landroid/widget/FrameLayout;

.field private m_HFPStatus:Lcom/unity3d/player/HFPStatus;

.field private m_LastScreenBrightness:F

.field private final m_MainThreadJobs:Ljava/util/concurrent/ConcurrentLinkedQueue;

.field private m_NetworkConnectivity:Lcom/unity3d/player/a/s;

.field private m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

.field private m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

.field private m_PermissionRequests:Ljava/util/HashMap;

.field m_PhoneCallListener:Lcom/unity3d/player/UnityPlayer$a;

.field volatile m_RunWithoutFocus:Z

.field private m_SplashScreen:Lcom/unity3d/player/a/E;

.field m_TelephonyManager:Landroid/telephony/TelephonyManager;

.field private m_UIThread:Ljava/lang/Thread;

.field protected m_UnityPlayerLifecycleEvents:Lcom/unity3d/player/IUnityPlayerLifecycleEvents;

.field m_Window:Landroid/view/Window;

.field private m_WindowSupport:Lcom/unity3d/player/S;

.field private prevConfig:Landroid/content/res/Configuration;


# direct methods
.method public static synthetic $r8$lambda$4OYD2E1GzKFcIaX4rPyHSOvVf3Y(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$restoreInsetsIfNeeded$15()V

    return-void
.end method

.method public static synthetic $r8$lambda$4TwNpGsT-gdawdb6GVDf-Jpj-JI(Lcom/unity3d/player/UnityPlayer;Z)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$onMultiWindowModeChanged$4(Z)V

    return-void
.end method

.method public static synthetic $r8$lambda$DYbk02x2m2DOpvaIOR-IHuBU3Ws(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$hideInsets$14(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$JOVmZ9B98tqyCGpxlYVlFevYVxw(Lcom/unity3d/player/UnityPlayer;F)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$setScreenBrightness$10(F)V

    return-void
.end method

.method public static synthetic $r8$lambda$OqdB31406TkGxZSIR4faBWAOfyY(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$startActivityIndicator$17(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$R5yoCyVFg-FaJ954WMxVvvBcuBE(Lcom/unity3d/player/UnityPlayer;Ljava/lang/Runnable;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$invokeOnMainThreadIfRunning$9(Ljava/lang/Runnable;)V

    return-void
.end method

.method public static synthetic $r8$lambda$TZpFv3hJZECw3i4WwkFwWsiMHfA(Lcom/unity3d/player/UnityPlayer;Landroid/content/DialogInterface;I)V
    .registers 3

    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayer;->lambda$initialize$0(Landroid/content/DialogInterface;I)V

    return-void
.end method

.method public static synthetic $r8$lambda$Wbvb1WQPWd0oeiD808rTch91YCQ(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$disableStaticSplashScreen$2()V

    return-void
.end method

.method public static synthetic $r8$lambda$X3CQe5Umm2RNxrYZxuFv4jNMs9Q(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$showInsets$13(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$ZPnqIUJjual7mf694CohAHOOiPc(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$setSystemBarsBehavior$16(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$f5qZUSGehWLxA2jEjT_-ZSn8VKM(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$pauseJavaAndCallUnloadCallback$11()V

    return-void
.end method

.method public static synthetic $r8$lambda$gMbTjrEKS2Xa6_ZRBOGbXy0q7G8(Lcom/unity3d/player/UnityPlayer;Z)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$setRunWithoutFocus$5(Z)V

    return-void
.end method

.method public static synthetic $r8$lambda$iwR7vBiQ-QoVDNssTRGEUqzc47Q(Lcom/unity3d/player/UnityPlayer;Landroid/view/WindowInsets;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->lambda$dispatchOnApplyWindowInsets$12(Landroid/view/WindowInsets;)V

    return-void
.end method

.method public static synthetic $r8$lambda$kA2j2UpxJkR_8qsFB-nezpzthAI(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$initialize$1()V

    return-void
.end method

.method public static synthetic $r8$lambda$oPvAdEjbTS1qBzDkhBGLHq_Go9o(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$showVideoPlayer$8()V

    return-void
.end method

.method public static synthetic $r8$lambda$z8ub_Hg3y0f56A1WPuTJYqZoUDo(Lcom/unity3d/player/UnityPlayer;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$showVideoPlayer$7()V

    return-void
.end method

.method static constructor <clinit>()V
    .registers 2

    .line 963
    new-instance v0, Lcom/unity3d/player/a/H;

    invoke-direct {v0}, Lcom/unity3d/player/a/H;-><init>()V

    monitor-enter v0

    .line 19
    :try_start_6
    invoke-static {}, Ljava/lang/Thread;->getDefaultUncaughtExceptionHandler()Ljava/lang/Thread$UncaughtExceptionHandler;

    move-result-object v1
    :try_end_a
    .catchall {:try_start_6 .. :try_end_a} :catchall_19

    if-ne v1, v0, :cond_e

    .line 20
    monitor-exit v0

    return-void

    .line 23
    :cond_e
    :try_start_e
    iput-object v1, v0, Lcom/unity3d/player/a/H;->a:Ljava/lang/Thread$UncaughtExceptionHandler;

    .line 24
    const-string v1, "Unknown"

    iput-object v1, v0, Lcom/unity3d/player/a/H;->b:Ljava/lang/String;

    .line 26
    invoke-static {v0}, Ljava/lang/Thread;->setDefaultUncaughtExceptionHandler(Ljava/lang/Thread$UncaughtExceptionHandler;)V
    :try_end_17
    .catchall {:try_start_e .. :try_end_17} :catchall_19

    .line 27
    monitor-exit v0

    return-void

    :catchall_19
    move-exception v1

    .line 964
    monitor-exit v0

    throw v1
.end method

.method protected constructor <init>(Landroid/content/Context;Lcom/unity3d/player/a/l;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;)V
    .registers 10

    .line 153
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 64
    new-instance v0, Landroid/os/Handler;

    invoke-direct {v0}, Landroid/os/Handler;-><init>()V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mHandler:Landroid/os/Handler;

    const/4 v0, -0x1

    .line 75
    iput v0, p0, Lcom/unity3d/player/UnityPlayer;->mInitialScreenOrientation:I

    const/4 v1, 0x1

    .line 76
    iput-boolean v1, p0, Lcom/unity3d/player/UnityPlayer;->mIsFullscreen:Z

    .line 77
    new-instance v2, Lcom/unity3d/player/a/I;

    invoke-direct {v2}, Lcom/unity3d/player/a/I;-><init>()V

    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v2, 0x0

    .line 78
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    .line 79
    iput v0, p0, Lcom/unity3d/player/UnityPlayer;->mNaturalOrientation:I

    const/4 v3, 0x0

    .line 98
    iput-boolean v3, p0, Lcom/unity3d/player/UnityPlayer;->m_AddPhoneCallListener:Z

    .line 99
    new-instance v4, Lcom/unity3d/player/UnityPlayer$a;

    invoke-direct {v4, p0}, Lcom/unity3d/player/UnityPlayer$a;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    iput-object v4, p0, Lcom/unity3d/player/UnityPlayer;->m_PhoneCallListener:Lcom/unity3d/player/UnityPlayer$a;

    .line 105
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    .line 106
    new-instance v4, Lcom/unity3d/player/H;

    invoke-direct {v4}, Lcom/unity3d/player/H;-><init>()V

    iput-object v4, p0, Lcom/unity3d/player/UnityPlayer;->m_FakeListener:Lcom/unity3d/player/H;

    .line 108
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_Camera2Wrapper:Lcom/unity3d/player/Camera2Wrapper;

    .line 109
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_HFPStatus:Lcom/unity3d/player/HFPStatus;

    .line 110
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    .line 111
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    .line 112
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_FmodAndroidAudioManager:Lorg/fmod/FmodAndroidAudioManager;

    .line 113
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioDeviceObserver:Lcom/unity3d/player/AudioDeviceObserver;

    .line 115
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_NetworkConnectivity:Lcom/unity3d/player/a/s;

    .line 116
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    .line 119
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_Cursor:Lcom/unity3d/player/A;

    .line 122
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_UnityPlayerLifecycleEvents:Lcom/unity3d/player/IUnityPlayerLifecycleEvents;

    const/high16 v4, 0x7fc00000    # Float.NaN

    .line 125
    iput v4, p0, Lcom/unity3d/player/UnityPlayer;->m_LastScreenBrightness:F

    .line 127
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_AccessibilityDelegate:Lcom/unity3d/player/UnityAccessibilityDelegateBase;

    .line 129
    iput-boolean v3, p0, Lcom/unity3d/player/UnityPlayer;->m_DeferredPauseForRunWithoutFocus:Z

    .line 132
    new-instance v2, Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-direct {v2}, Ljava/util/concurrent/ConcurrentLinkedQueue;-><init>()V

    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_MainThreadJobs:Ljava/util/concurrent/ConcurrentLinkedQueue;

    .line 154
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v2

    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_UIThread:Ljava/lang/Thread;

    .line 155
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    .line 156
    iput-object p2, p0, Lcom/unity3d/player/UnityPlayer;->mContextType:Lcom/unity3d/player/a/l;

    .line 157
    sget-object p2, Ljava/lang/Boolean;->FALSE:Ljava/lang/Boolean;

    const-string v2, "unity.run-without-focus"

    invoke-virtual {p0, v2, p2}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p2

    check-cast p2, Ljava/lang/Boolean;

    invoke-virtual {p2}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p2

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayer;->m_RunWithoutFocus:Z

    if-eqz p3, :cond_6f

    goto :goto_70

    :cond_6f
    move-object p3, p0

    .line 158
    :goto_70
    iput-object p3, p0, Lcom/unity3d/player/UnityPlayer;->m_UnityPlayerLifecycleEvents:Lcom/unity3d/player/IUnityPlayerLifecycleEvents;

    .line 159
    invoke-static {p1}, Lcom/unity3d/player/UnityPlayer;->getUnityNativeLibraryPath(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p2

    .line 84
    invoke-static {}, Ljava/lang/Thread;->getDefaultUncaughtExceptionHandler()Ljava/lang/Thread$UncaughtExceptionHandler;

    move-result-object p3

    .line 85
    instance-of v2, p3, Lcom/unity3d/player/a/H;

    if-eqz v2, :cond_9c

    .line 87
    check-cast p3, Lcom/unity3d/player/a/H;

    move v2, v0

    move v3, v2

    :goto_82
    add-int/lit8 v4, v2, 0x1

    const/16 v5, 0x2f

    .line 102
    invoke-virtual {p2, v5, v4}, Ljava/lang/String;->indexOf(II)I

    move-result v4

    if-ne v4, v0, :cond_99

    if-gez v3, :cond_91

    .line 106
    const-string p2, "Unknown"

    goto :goto_96

    :cond_91
    add-int/2addr v3, v1

    .line 107
    invoke-virtual {p2, v3}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object p2

    .line 87
    :goto_96
    iput-object p2, p3, Lcom/unity3d/player/a/H;->b:Ljava/lang/String;

    goto :goto_9c

    :cond_99
    move v3, v2

    move v2, v4

    goto :goto_82

    .line 161
    :cond_9c
    :goto_9c
    sput-object p1, Lcom/unity3d/player/UnityPlayer;->currentContext:Landroid/content/Context;

    .line 162
    instance-of p2, p1, Landroid/app/Activity;

    if-eqz p2, :cond_b8

    .line 164
    check-cast p1, Landroid/app/Activity;

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz p1, :cond_ae

    .line 166
    invoke-virtual {p1}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    .line 167
    :cond_ae
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    sput-object p1, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    .line 168
    invoke-virtual {p1}, Landroid/app/Activity;->getRequestedOrientation()I

    move-result p1

    iput p1, p0, Lcom/unity3d/player/UnityPlayer;->mInitialScreenOrientation:I

    :cond_b8
    return-void
.end method

.method private GetGlViewContentDescription(Landroid/content/Context;)Ljava/lang/String;
    .registers 5

    .line 320
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p1

    const-string v1, "game_view_content_description"

    const-string v2, "string"

    invoke-virtual {v0, v1, v2, p1}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result p1

    invoke-virtual {p0, p1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method public static UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 4

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_1f

    .line 363
    new-instance p2, Ljava/lang/StringBuilder;

    const-string v0, "Native libraries not loaded - dropping message for "

    invoke-direct {p2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, "."

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x5

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void

    :cond_1f
    if-nez p2, :cond_23

    const/4 p2, 0x0

    goto :goto_29

    .line 369
    :cond_23
    :try_start_23
    const-string v0, "UTF-8"

    invoke-virtual {p2, v0}, Ljava/lang/String;->getBytes(Ljava/lang/String;)[B

    move-result-object p2

    :goto_29
    invoke-static {p0, p1, p2}, Lcom/unity3d/player/UnityPlayer;->nativeUnitySendMessage(Ljava/lang/String;Ljava/lang/String;[B)V
    :try_end_2c
    .catch Ljava/io/UnsupportedEncodingException; {:try_start_23 .. :try_end_2c} :catch_2c

    :catch_2c
    return-void
.end method

.method static clamp(FFF)F
    .registers 3

    .line 1567
    invoke-static {p2, p0}, Ljava/lang/Math;->min(FF)F

    move-result p0

    invoke-static {p1, p0}, Ljava/lang/Math;->max(FF)F

    move-result p0

    return p0
.end method

.method static native clearMicrophonePermissionCache()V
.end method

.method private developmentPlayerInitialize()V
    .registers 1

    return-void
.end method

.method private getARCoreEnabled()Z
    .registers 4

    .line 1226
    sget-object v0, Ljava/lang/Boolean;->FALSE:Ljava/lang/Boolean;

    const-string v1, "unity.arcore-enable"

    const/4 v2, 0x0

    invoke-virtual {p0, v1, v0, v2}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;Z)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Boolean;

    invoke-virtual {p0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p0

    return p0
.end method

.method private getActivityInfo()Landroid/content/pm/ActivityInfo;
    .registers 3

    .line 1178
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->getComponentName()Landroid/content/ComponentName;

    move-result-object p0

    const/16 v1, 0x80

    invoke-virtual {v0, p0, v1}, Landroid/content/pm/PackageManager;->getActivityInfo(Landroid/content/ComponentName;I)Landroid/content/pm/ActivityInfo;

    move-result-object p0

    return-object p0
.end method

.method private getNaturalOrientation(I)I
    .registers 4

    .line 275
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v0, "window"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/view/WindowManager;

    invoke-interface {p0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object p0

    invoke-virtual {p0}, Landroid/view/Display;->getRotation()I

    move-result p0

    const/4 v0, 0x2

    if-eqz p0, :cond_17

    if-ne p0, v0, :cond_19

    :cond_17
    if-eq p1, v0, :cond_23

    :cond_19
    const/4 v0, 0x1

    if-eq p0, v0, :cond_1f

    const/4 v1, 0x3

    if-ne p0, v1, :cond_22

    :cond_1f
    if-ne p1, v0, :cond_22

    goto :goto_23

    :cond_22
    return v0

    :cond_23
    :goto_23
    const/4 p0, 0x0

    return p0
.end method

.method private getProcessName()Ljava/lang/String;
    .registers 5

    .line 1151
    invoke-static {}, Landroid/os/Process;->myPid()I

    move-result v0

    .line 1152
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v1, "activity"

    invoke-virtual {p0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/app/ActivityManager;

    .line 1153
    invoke-virtual {p0}, Landroid/app/ActivityManager;->getRunningAppProcesses()Ljava/util/List;

    move-result-object p0

    const/4 v1, 0x0

    if-nez p0, :cond_16

    return-object v1

    .line 1160
    :cond_16
    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p0

    :cond_1a
    invoke-interface {p0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_2d

    invoke-interface {p0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Landroid/app/ActivityManager$RunningAppProcessInfo;

    .line 1162
    iget v3, v2, Landroid/app/ActivityManager$RunningAppProcessInfo;->pid:I

    if-ne v3, v0, :cond_1a

    .line 1164
    iget-object p0, v2, Landroid/app/ActivityManager$RunningAppProcessInfo;->processName:Ljava/lang/String;

    return-object p0

    :cond_2d
    return-object v1
.end method

.method private getScreenBrightness()F
    .registers 5

    .line 1595
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    if-nez v0, :cond_7

    const/high16 p0, 0x3f800000    # 1.0f

    return p0

    .line 1597
    :cond_7
    invoke-virtual {v0}, Landroid/view/Window;->getAttributes()Landroid/view/WindowManager$LayoutParams;

    move-result-object v0

    iget v0, v0, Landroid/view/WindowManager$LayoutParams;->screenBrightness:F

    const/4 v1, 0x0

    cmpg-float v1, v0, v1

    if-gez v1, :cond_4d

    .line 1603
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getContext()Landroid/content/Context;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object p0

    .line 1602
    const-string v0, "screen_brightness"

    const/16 v1, 0xff

    invoke-static {p0, v0, v1}, Landroid/provider/Settings$System;->getInt(Landroid/content/ContentResolver;Ljava/lang/String;I)I

    move-result p0

    .line 1607
    sget-boolean v0, Lcom/unity3d/player/PlatformSupport;->PIE_SUPPORT:Z

    if-eqz v0, :cond_48

    int-to-double v0, p0

    .line 1611
    invoke-static {v0, v1}, Ljava/lang/Math;->log(D)D

    move-result-wide v0

    const-wide v2, 0x4033cf9db22d0e56L    # 19.811

    mul-double/2addr v0, v2

    const-wide v2, 0x4022d26e978d4fdfL    # 9.411

    sub-double/2addr v0, v2

    const-wide/high16 v2, 0x4059000000000000L    # 100.0

    div-double/2addr v0, v2

    const-wide/high16 v2, 0x3ff0000000000000L    # 1.0

    .line 1612
    invoke-static {v2, v3, v0, v1}, Ljava/lang/Math;->min(DD)D

    move-result-wide v0

    const-wide/16 v2, 0x0

    invoke-static {v2, v3, v0, v1}, Ljava/lang/Math;->max(DD)D

    move-result-wide v0

    double-to-float p0, v0

    return p0

    :cond_48
    int-to-float p0, p0

    const/high16 v0, 0x437f0000    # 255.0f

    div-float/2addr p0, v0

    return p0

    :cond_4d
    return v0
.end method

.method private getSystemBarsBehavior()I
    .registers 1

    .line 1697
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-nez p0, :cond_6

    const/4 p0, -0x1

    return p0

    .line 1699
    :cond_6
    invoke-virtual {p0}, Lcom/unity3d/player/S;->b()I

    move-result p0

    return p0
.end method

.method private static getUnityNativeLibraryPath(Landroid/content/Context;)Ljava/lang/String;
    .registers 1

    .line 1054
    invoke-virtual {p0}, Landroid/content/Context;->getApplicationInfo()Landroid/content/pm/ApplicationInfo;

    move-result-object p0

    iget-object p0, p0, Landroid/content/pm/ApplicationInfo;->nativeLibraryDir:Ljava/lang/String;

    return-object p0
.end method

.method private hideInsets(I)V
    .registers 3

    if-eqz p1, :cond_f

    .line 1668
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-nez v0, :cond_7

    goto :goto_f

    .line 1670
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;-><init>(Lcom/unity3d/player/UnityPlayer;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_f
    :goto_f
    return-void
.end method

.method private final native initJni(Landroid/content/Context;ILjava/lang/String;)V
.end method

.method private isWindowTranslucent()Z
    .registers 3

    .line 338
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    const/4 v0, 0x0

    if-nez p0, :cond_6

    return v0

    .line 340
    :cond_6
    invoke-virtual {p0}, Landroid/content/Context;->getTheme()Landroid/content/res/Resources$Theme;

    move-result-object p0

    const v1, 0x1010058

    filled-new-array {v1}, [I

    move-result-object v1

    invoke-virtual {p0, v1}, Landroid/content/res/Resources$Theme;->obtainStyledAttributes([I)Landroid/content/res/TypedArray;

    move-result-object p0

    .line 341
    invoke-virtual {p0, v0, v0}, Landroid/content/res/TypedArray;->getBoolean(IZ)Z

    move-result v0

    .line 342
    invoke-virtual {p0}, Landroid/content/res/TypedArray;->recycle()V

    return v0
.end method

.method private synthetic lambda$disableStaticSplashScreen$2()V
    .registers 3

    .line 331
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_SplashScreen:Lcom/unity3d/player/a/E;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    const/4 v0, 0x0

    .line 332
    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_SplashScreen:Lcom/unity3d/player/a/E;

    return-void
.end method

.method private synthetic lambda$dispatchOnApplyWindowInsets$12(Landroid/view/WindowInsets;)V
    .registers 2

    .line 1653
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->nativeOnApplyWindowInsets(Landroid/view/WindowInsets;)V

    return-void
.end method

.method private synthetic lambda$hideInsets$14(I)V
    .registers 2

    .line 1670
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    invoke-virtual {p0, p1}, Lcom/unity3d/player/S;->a(I)V

    return-void
.end method

.method private synthetic lambda$initialize$0(Landroid/content/DialogInterface;I)V
    .registers 3

    .line 205
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->finish()V

    return-void
.end method

.method private synthetic lambda$initialize$1()V
    .registers 15

    .line 238
    invoke-static {}, Landroid/os/SystemClock;->uptimeMillis()J

    move-result-wide v1

    .line 239
    new-instance v0, Landroid/view/KeyEvent;

    const/4 v11, 0x0

    const/16 v12, 0x101

    const/4 v5, 0x0

    const/4 v6, 0x4

    const/4 v7, 0x1

    const/4 v8, 0x0

    const/4 v9, -0x1

    const/4 v10, 0x0

    move-wide v3, v1

    invoke-direct/range {v0 .. v12}, Landroid/view/KeyEvent;-><init>(JJIIIIIIII)V

    move-object v13, v0

    .line 240
    new-instance v0, Landroid/view/KeyEvent;

    const-wide/16 v3, 0x1

    add-long/2addr v3, v1

    const/4 v5, 0x1

    invoke-direct/range {v0 .. v12}, Landroid/view/KeyEvent;-><init>(JJIIIIIIII)V

    .line 242
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getActivity()Landroid/app/Activity;

    move-result-object v1

    invoke-virtual {v1, v13}, Landroid/app/Activity;->dispatchKeyEvent(Landroid/view/KeyEvent;)Z

    .line 243
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getActivity()Landroid/app/Activity;

    move-result-object p0

    invoke-virtual {p0, v0}, Landroid/app/Activity;->dispatchKeyEvent(Landroid/view/KeyEvent;)Z

    return-void
.end method

.method private synthetic lambda$invokeOnMainThreadIfRunning$9(Ljava/lang/Runnable;)V
    .registers 2

    .line 1489
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isFinishing()Z

    move-result p0

    if-nez p0, :cond_9

    .line 1490
    invoke-interface {p1}, Ljava/lang/Runnable;->run()V

    :cond_9
    return-void
.end method

.method private synthetic lambda$onMultiWindowModeChanged$4(Z)V
    .registers 2

    .line 882
    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayer;->nativeOnMultiWindowModeChanged(Z)V

    return-void
.end method

.method private synthetic lambda$pauseJavaAndCallUnloadCallback$11()V
    .registers 2

    .line 1624
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    const/4 v0, 0x0

    .line 1625
    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->windowFocusChanged(Z)V

    .line 1626
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_UnityPlayerLifecycleEvents:Lcom/unity3d/player/IUnityPlayerLifecycleEvents;

    invoke-interface {p0}, Lcom/unity3d/player/IUnityPlayerLifecycleEvents;->onUnityPlayerUnloaded()V

    return-void
.end method

.method static synthetic lambda$permissionResponse$3(Lcom/unity3d/player/PermissionRequest;[Ljava/lang/String;[I)V
    .registers 3

    .line 841
    invoke-virtual {p0, p1, p2}, Lcom/unity3d/player/PermissionRequest;->permissionResponse([Ljava/lang/String;[I)V

    return-void
.end method

.method private lambda$restoreInsetsIfNeeded$15()V
    .registers 3

    .line 1681
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    .line 192
    iget v0, p0, Lcom/unity3d/player/S;->c:I

    .line 193
    invoke-virtual {p0, v0}, Lcom/unity3d/player/S;->c(I)V

    .line 35
    invoke-virtual {p0}, Lcom/unity3d/player/S;->f()I

    move-result v0

    invoke-virtual {p0}, Lcom/unity3d/player/S;->e()I

    move-result v1

    or-int/2addr v0, v1

    invoke-virtual {p0}, Lcom/unity3d/player/S;->a()I

    move-result v1

    or-int/2addr v0, v1

    .line 194
    iget v1, p0, Lcom/unity3d/player/S;->c:I

    not-int v1, v1

    and-int/2addr v0, v1

    invoke-virtual {p0, v0}, Lcom/unity3d/player/S;->a(I)V

    return-void
.end method

.method static synthetic lambda$setLaunchURL$6(Ljava/lang/String;)V
    .registers 1

    .line 1082
    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->nativeSetLaunchURL(Ljava/lang/String;)V

    return-void
.end method

.method private lambda$setRunWithoutFocus$5(Z)V
    .registers 3

    .line 911
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_RunWithoutFocus:Z

    if-ne v0, p1, :cond_5

    goto :goto_1a

    .line 913
    :cond_5
    iput-boolean p1, p0, Lcom/unity3d/player/UnityPlayer;->m_RunWithoutFocus:Z

    .line 915
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->shouldRunWithoutFocus()Z

    move-result p1

    if-nez p1, :cond_1a

    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 37
    iget-boolean v0, p1, Lcom/unity3d/player/a/I;->a:Z

    if-nez v0, :cond_1a

    .line 47
    iget-boolean p1, p1, Lcom/unity3d/player/a/I;->c:Z

    if-nez p1, :cond_1a

    .line 916
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    :cond_1a
    :goto_1a
    return-void
.end method

.method private synthetic lambda$setScreenBrightness$10(F)V
    .registers 3

    .line 1586
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    invoke-virtual {v0}, Landroid/view/Window;->getAttributes()Landroid/view/WindowManager$LayoutParams;

    move-result-object v0

    .line 1587
    iput p1, v0, Landroid/view/WindowManager$LayoutParams;->screenBrightness:F

    .line 1588
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    invoke-virtual {p0, v0}, Landroid/view/Window;->setAttributes(Landroid/view/WindowManager$LayoutParams;)V

    return-void
.end method

.method private synthetic lambda$setSystemBarsBehavior$16(I)V
    .registers 2

    .line 1691
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    invoke-virtual {p0, p1}, Lcom/unity3d/player/S;->b(I)V

    return-void
.end method

.method private synthetic lambda$showInsets$13(I)V
    .registers 2

    .line 1662
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    invoke-virtual {p0, p1}, Lcom/unity3d/player/S;->c(I)V

    return-void
.end method

.method private synthetic lambda$showVideoPlayer$7()V
    .registers 2

    const/4 v0, 0x0

    .line 1112
    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    return-void
.end method

.method private synthetic lambda$showVideoPlayer$8()V
    .registers 2

    .line 1117
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->nativeIsAutorotationOn()Z

    move-result v0

    if-eqz v0, :cond_f

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz v0, :cond_f

    .line 1119
    iget p0, p0, Lcom/unity3d/player/UnityPlayer;->mInitialScreenOrientation:I

    invoke-virtual {v0, p0}, Landroid/app/Activity;->setRequestedOrientation(I)V

    :cond_f
    return-void
.end method

.method private synthetic lambda$startActivityIndicator$17(I)V
    .registers 3

    .line 1707
    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object p0

    invoke-static {v0, p0, p1}, Lcom/unity3d/player/a/a;->a(Landroid/app/Activity;Landroid/widget/FrameLayout;I)V
    :try_end_9
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_9} :catch_a

    return-void

    :catch_a
    move-exception p0

    .line 1710
    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "Exception when opening Activity Indicator "

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method static lambda$stopActivityIndicator$18()V
    .registers 3

    .line 27
    :try_start_0
    sget-object v0, Lcom/unity3d/player/a/a;->b:Landroid/widget/ProgressBar;

    if-eqz v0, :cond_22

    .line 35
    sget-object v1, Lcom/unity3d/player/a/a;->c:Landroid/view/View;

    if-eqz v1, :cond_1f

    .line 36
    invoke-virtual {v0}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    if-eqz v0, :cond_1a

    .line 38
    sget-object v1, Lcom/unity3d/player/a/a;->b:Landroid/widget/ProgressBar;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    .line 39
    sget-object v1, Lcom/unity3d/player/a/a;->c:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_1a
    const/4 v0, 0x0

    .line 41
    sput-object v0, Lcom/unity3d/player/a/a;->b:Landroid/widget/ProgressBar;

    .line 42
    sput-object v0, Lcom/unity3d/player/a/a;->c:Landroid/view/View;

    :cond_1f
    const/4 v0, -0x1

    .line 44
    sput v0, Lcom/unity3d/player/a/a;->d:I
    :try_end_22
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_22} :catch_23

    :cond_22
    return-void

    :catch_23
    move-exception v0

    .line 1722
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Exception when hiding Activity Indicator "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x6

    invoke-static {v1, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method private static loadNative(Ljava/lang/String;)Ljava/lang/String;
    .registers 3

    .line 996
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "/libmain.so"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 1002
    :try_start_11
    invoke-static {v0}, Ljava/lang/System;->load(Ljava/lang/String;)V
    :try_end_14
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_11 .. :try_end_14} :catch_17
    .catch Ljava/lang/SecurityException; {:try_start_11 .. :try_end_14} :catch_15

    goto :goto_1c

    :catch_15
    move-exception p0

    goto :goto_2f

    .line 1008
    :catch_17
    :try_start_17
    const-string v1, "main"

    invoke-static {v1}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V
    :try_end_1c
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_17 .. :try_end_1c} :catch_38
    .catch Ljava/lang/SecurityException; {:try_start_17 .. :try_end_1c} :catch_15

    .line 1020
    :goto_1c
    invoke-static {p0}, Lcom/unity3d/player/NativeLoader;->load(Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_28

    const/4 p0, 0x1

    .line 9
    sput-boolean p0, Lcom/unity3d/player/a/I;->f:Z

    .line 1029
    const-string p0, ""

    return-object p0

    :cond_28
    const/4 p0, 0x6

    .line 1026
    const-string v0, "NativeLoader.load failure, Unity libraries were not loaded."

    invoke-static {p0, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-object v0

    .line 1017
    :goto_2f
    invoke-virtual {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->logLoadLibMainError(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :catch_38
    move-exception p0

    .line 1013
    invoke-virtual {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->logLoadLibMainError(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static logLoadLibMainError(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;
    .registers 3

    .line 968
    new-instance p0, Ljava/lang/StringBuilder;

    const-string v0, "Failed to load \'libmain.so\'\n\n"

    invoke-direct {p0, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    .line 970
    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-object p0
.end method

.method private final native nativeApplicationUnload()V
.end method

.method private final native nativeHidePreservedContent()V
.end method

.method private final native nativeInjectEvent(Landroid/view/InputEvent;I)Z
.end method

.method private final native nativeIsAutorotationOn()Z
.end method

.method private final native nativeOnApplyWindowInsets(Landroid/view/WindowInsets;)V
.end method

.method private static native nativeSetLaunchURL(Ljava/lang/String;)V
.end method

.method private static native nativeUnitySendMessage(Ljava/lang/String;Ljava/lang/String;[B)V
.end method

.method private final native nativeViewPaddingChanged(IIIII)V
.end method

.method private pauseJavaAndCallUnloadCallback()V
    .registers 2

    .line 1622
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda17;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda17;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method static native permissionResponseToNative(JZ)V
.end method

.method private static preloadJavaPlugins()V
    .registers 3

    .line 978
    :try_start_0
    const-string v0, "com.unity3d.JavaPluginPreloader"

    invoke-static {v0}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;
    :try_end_5
    .catch Ljava/lang/ClassNotFoundException; {:try_start_0 .. :try_end_5} :catch_1d
    .catch Ljava/lang/LinkageError; {:try_start_0 .. :try_end_5} :catch_6

    return-void

    :catch_6
    move-exception v0

    .line 986
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Java class preloading failed: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/lang/Throwable;->getMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x6

    invoke-static {v1, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :catch_1d
    return-void
.end method

.method private releasePointerCapture()V
    .registers 1

    .line 1556
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_Cursor:Lcom/unity3d/player/A;

    invoke-virtual {p0}, Lcom/unity3d/player/A;->c()V

    return-void
.end method

.method private requestPointerCapture()V
    .registers 1

    .line 1550
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_Cursor:Lcom/unity3d/player/A;

    invoke-virtual {p0}, Lcom/unity3d/player/A;->d()V

    return-void
.end method

.method private requestUserAuthorization(Ljava/lang/String;J)V
    .registers 7

    if-eqz p1, :cond_20

    .line 697
    invoke-virtual {p1}, Ljava/lang/String;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_20

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    if-eqz v0, :cond_20

    const-wide/16 v1, 0x0

    cmp-long v1, p2, v1

    if-eqz v1, :cond_18

    .line 701
    new-instance v1, Lcom/unity3d/player/I;

    invoke-direct {v1, p2, p3, p0}, Lcom/unity3d/player/I;-><init>(JLcom/unity3d/player/UnityPlayer;)V

    goto :goto_19

    :cond_18
    const/4 v1, 0x0

    .line 702
    :goto_19
    filled-new-array {p1}, [Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, p0, v1}, Lcom/unity3d/player/UnityPermissions;->requestUserPermissions(Landroid/content/Context;[Ljava/lang/String;Lcom/unity3d/player/IPermissionRequestCallbacks;)V

    :cond_20
    return-void
.end method

.method private restoreInsetsIfNeeded()V
    .registers 2

    .line 1679
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-eqz v0, :cond_11

    .line 19
    sget-boolean v0, Lcom/unity3d/player/PlatformSupport;->RED_VELVET_CAKE_SUPPORT:Z

    if-eqz v0, :cond_9

    goto :goto_11

    .line 1681
    :cond_9
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda2;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda2;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_11
    :goto_11
    return-void
.end method

.method private runningOnUIThread()Z
    .registers 2

    .line 1525
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_UIThread:Ljava/lang/Thread;

    if-ne v0, p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

.method private setBackButtonLeavesApp(Z)V
    .registers 2

    .line 1562
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    if-eqz p0, :cond_d

    if-nez p1, :cond_a

    .line 41
    invoke-virtual {p0}, Lcom/unity3d/player/a/u;->registerOnBackPressedCallback()V

    return-void

    .line 43
    :cond_a
    invoke-virtual {p0}, Lcom/unity3d/player/a/u;->unregisterOnBackPressedCallback()V

    :cond_d
    return-void
.end method

.method private setScreenBrightness(F)V
    .registers 4

    const/4 v0, 0x0

    cmpl-float v0, p1, v0

    if-ltz v0, :cond_c

    const v0, 0x3d23d70a    # 0.04f

    .line 1578
    invoke-static {v0, p1}, Ljava/lang/Math;->max(FF)F

    move-result p1

    :cond_c
    const/high16 v0, -0x40800000    # -1.0f

    const/high16 v1, 0x3f800000    # 1.0f

    invoke-static {p1, v0, v1}, Lcom/unity3d/player/UnityPlayer;->clamp(FFF)F

    move-result p1

    .line 1581
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    if-eqz v0, :cond_29

    iget v0, p0, Lcom/unity3d/player/UnityPlayer;->m_LastScreenBrightness:F

    cmpl-float v0, v0, p1

    if-nez v0, :cond_1f

    goto :goto_29

    .line 1583
    :cond_1f
    iput p1, p0, Lcom/unity3d/player/UnityPlayer;->m_LastScreenBrightness:F

    .line 1584
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;-><init>(Lcom/unity3d/player/UnityPlayer;F)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_29
    :goto_29
    return-void
.end method

.method private setSystemBarsBehavior(I)V
    .registers 3

    .line 1688
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-nez v0, :cond_5

    return-void

    .line 1691
    :cond_5
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;-><init>(Lcom/unity3d/player/UnityPlayer;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method private shouldRunWithoutFocus()Z
    .registers 2

    .line 489
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-static {v0}, Lcom/unity3d/player/MultiWindowSupport;->isInMultiWindowMode(Landroid/app/Activity;)Z

    move-result v0

    if-nez v0, :cond_f

    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayer;->m_RunWithoutFocus:Z

    if-eqz p0, :cond_d

    goto :goto_f

    :cond_d
    const/4 p0, 0x0

    return p0

    :cond_f
    :goto_f
    const/4 p0, 0x1

    return p0
.end method

.method private showInsets(I)V
    .registers 3

    if-eqz p1, :cond_f

    .line 1659
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-nez v0, :cond_7

    goto :goto_f

    .line 1662
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;-><init>(Lcom/unity3d/player/UnityPlayer;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_f
    :goto_f
    return-void
.end method

.method private startActivityIndicator(I)V
    .registers 3

    .line 1705
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;-><init>(Lcom/unity3d/player/UnityPlayer;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->postOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method private stopActivityIndicator()V
    .registers 2

    .line 1717
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda13;

    invoke-direct {v0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda13;-><init>()V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->postOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method private supportsWindowInsetController()Z
    .registers 1

    .line 19
    sget-boolean p0, Lcom/unity3d/player/PlatformSupport;->RED_VELVET_CAKE_SUPPORT:Z

    return p0
.end method

.method private swapViews(Landroid/view/View;Landroid/view/View;)V
    .registers 8

    .line 1299
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    const/4 v1, 0x0

    if-nez v0, :cond_c

    .line 1301
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    const/4 v0, 0x1

    goto :goto_d

    :cond_c
    move v0, v1

    .line 1305
    :goto_d
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v2

    if-eqz v2, :cond_3d

    if-eqz p1, :cond_2d

    .line 1308
    invoke-virtual {p1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v3

    if-eq v3, v2, :cond_2d

    .line 1310
    instance-of v4, v3, Landroid/view/ViewGroup;

    if-eqz v4, :cond_24

    .line 1311
    check-cast v3, Landroid/view/ViewGroup;

    invoke-virtual {v3, p1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    .line 1312
    :cond_24
    invoke-virtual {v2, p1}, Landroid/view/ViewGroup;->addView(Landroid/view/View;)V

    .line 1313
    invoke-virtual {v2, p1}, Landroid/view/ViewGroup;->bringChildToFront(Landroid/view/View;)V

    .line 1314
    invoke-virtual {p1, v1}, Landroid/view/View;->setVisibility(I)V

    :cond_2d
    if-eqz p2, :cond_3d

    .line 1319
    invoke-virtual {p2}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object p1

    if-ne p1, v2, :cond_3d

    const/16 p1, 0x8

    .line 1321
    invoke-virtual {p2, p1}, Landroid/view/View;->setVisibility(I)V

    .line 1322
    invoke-virtual {v2, p2}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_3d
    if-eqz v0, :cond_42

    .line 1329
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBeResumed()V

    :cond_42
    return-void
.end method

.method private static unloadNative()V
    .registers 2

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_5

    return-void

    .line 1035
    :cond_5
    invoke-static {}, Lcom/unity3d/player/NativeLoader;->unload()Z

    move-result v0

    if-eqz v0, :cond_f

    const/4 v0, 0x0

    .line 14
    sput-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    return-void

    .line 1036
    :cond_f
    new-instance v0, Ljava/lang/UnsatisfiedLinkError;

    const-string v1, "Unable to unload libraries from libmain.so"

    invoke-direct {v0, v1}, Ljava/lang/UnsatisfiedLinkError;-><init>(Ljava/lang/String;)V

    throw v0
.end method


# virtual methods
.method public declared-synchronized addPermissionRequest(Lcom/unity3d/player/PermissionRequest;)V
    .registers 6

    monitor-enter p0

    .line 752
    :try_start_1
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    if-nez v0, :cond_c

    .line 753
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    :cond_c
    const/4 v0, 0x1

    move v1, v0

    .line 757
    :goto_e
    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    .line 758
    iget-object v3, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    invoke-virtual {v3, v2}, Ljava/util/HashMap;->containsKey(Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_32

    .line 760
    iget-object v3, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    invoke-virtual {v3, v2, p1}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 762
    iget-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    invoke-virtual {v2}, Ljava/util/HashMap;->size()I

    move-result v2

    if-ne v2, v0, :cond_30

    .line 763
    invoke-virtual {p1}, Lcom/unity3d/player/PermissionRequest;->getPermissionNames()[Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1, v1}, Lcom/unity3d/player/UnityPlayer;->requestPermissionsFromActivity([Ljava/lang/String;I)V
    :try_end_2e
    .catchall {:try_start_1 .. :try_end_2e} :catchall_35

    monitor-exit p0

    return-void

    :cond_30
    monitor-exit p0

    return-void

    :cond_32
    add-int/lit8 v1, v1, 0x1

    goto :goto_e

    :catchall_35
    move-exception p1

    :try_start_36
    monitor-exit p0
    :try_end_37
    .catchall {:try_start_36 .. :try_end_37} :catchall_35

    throw p1
.end method

.method protected addPhoneCallListener()V
    .registers 3

    const/4 v0, 0x1

    .line 945
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_AddPhoneCallListener:Z

    .line 946
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_TelephonyManager:Landroid/telephony/TelephonyManager;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_PhoneCallListener:Lcom/unity3d/player/UnityPlayer$a;

    const/16 v1, 0x20

    invoke-virtual {v0, p0, v1}, Landroid/telephony/TelephonyManager;->listen(Landroid/telephony/PhoneStateListener;I)V

    return-void
.end method

.method public addViewToPlayer(Landroid/view/View;Z)Z
    .registers 7

    .line 1337
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    const/4 v1, 0x0

    if-nez v0, :cond_8

    return v1

    .line 1341
    :cond_8
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getView()Landroid/view/View;

    move-result-object v2

    if-eqz p2, :cond_10

    move-object v3, v2

    goto :goto_11

    :cond_10
    const/4 v3, 0x0

    .line 1342
    :goto_11
    invoke-direct {p0, p1, v3}, Lcom/unity3d/player/UnityPlayer;->swapViews(Landroid/view/View;Landroid/view/View;)V

    .line 1344
    invoke-virtual {p1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object p0

    const/4 p1, 0x1

    if-ne p0, v0, :cond_1d

    move p0, p1

    goto :goto_1e

    :cond_1d
    move p0, v1

    :goto_1e
    if-eqz p2, :cond_28

    .line 1345
    invoke-virtual {v2}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object p2

    if-nez p2, :cond_28

    move p2, p1

    goto :goto_29

    :cond_28
    move p2, v1

    .line 1346
    :goto_29
    invoke-virtual {v2}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v2

    if-ne v2, v0, :cond_31

    move v0, p1

    goto :goto_32

    :cond_31
    move v0, v1

    :goto_32
    if-eqz p0, :cond_39

    if-nez p2, :cond_38

    if-eqz v0, :cond_39

    :cond_38
    move v1, p1

    :cond_39
    if-nez v1, :cond_4c

    const/4 p1, 0x6

    if-nez p0, :cond_43

    .line 1352
    const-string p0, "addViewToPlayer: Failure adding view to hierarchy"

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_43
    if-nez p2, :cond_4c

    if-nez v0, :cond_4c

    .line 1357
    const-string p0, "addViewToPlayer: Failure removing old view from hierarchy"

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_4c
    return v1
.end method

.method protected applySurfaceViewSettings(Landroid/view/SurfaceView;)V
    .registers 3

    .line 348
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->isWindowTranslucent()Z

    move-result p0

    if-eqz p0, :cond_13

    .line 350
    invoke-virtual {p1}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object p0

    const/4 v0, -0x3

    invoke-interface {p0, v0}, Landroid/view/SurfaceHolder;->setFormat(I)V

    const/4 p0, 0x1

    .line 351
    invoke-virtual {p1, p0}, Landroid/view/SurfaceView;->setZOrderOnTop(Z)V

    return-void

    .line 355
    :cond_13
    invoke-virtual {p1}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object p0

    const/4 p1, -0x1

    invoke-interface {p0, p1}, Landroid/view/SurfaceHolder;->setFormat(I)V

    return-void
.end method

.method protected canPauseUnity()Z
    .registers 2

    .line 597
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 84
    iget-boolean v0, p0, Lcom/unity3d/player/a/I;->b:Z

    if-nez v0, :cond_d

    .line 47
    iget-boolean p0, p0, Lcom/unity3d/player/a/I;->c:Z

    if-nez p0, :cond_b

    goto :goto_d

    :cond_b
    const/4 p0, 0x0

    return p0

    :cond_d
    :goto_d
    const/4 p0, 0x1

    return p0
.end method

.method protected canResumeUnity()Z
    .registers 5

    .line 612
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    const/4 v1, 0x0

    if-eqz v0, :cond_a

    .line 613
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->shouldRunWithoutFocus()Z

    move-result v0

    goto :goto_b

    :cond_a
    move v0, v1

    .line 616
    :goto_b
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 72
    iget-boolean v2, p0, Lcom/unity3d/player/a/I;->e:Z

    const/4 v3, 0x1

    if-nez v2, :cond_13

    move v0, v3

    .line 79
    :cond_13
    sget-boolean v2, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v2, :cond_27

    if-eqz v0, :cond_1a

    goto :goto_1e

    :cond_1a
    iget-boolean v0, p0, Lcom/unity3d/player/a/I;->a:Z

    if-eqz v0, :cond_27

    :goto_1e
    iget-boolean v0, p0, Lcom/unity3d/player/a/I;->c:Z

    if-nez v0, :cond_27

    iget-boolean p0, p0, Lcom/unity3d/player/a/I;->b:Z

    if-nez p0, :cond_27

    return v3

    :cond_27
    return v1
.end method

.method abstract cleanupResourcesForDestroy()V
.end method

.method public configurationChanged(Landroid/content/res/Configuration;)V
    .registers 4

    .line 863
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->prevConfig:Landroid/content/res/Configuration;

    invoke-virtual {v0, p1}, Landroid/content/res/Configuration;->diff(Landroid/content/res/Configuration;)I

    move-result v0

    and-int/lit16 v1, v0, 0x100

    if-nez v1, :cond_16

    and-int/lit16 v1, v0, 0x400

    if-nez v1, :cond_16

    and-int/lit16 v1, v0, 0x800

    if-nez v1, :cond_16

    and-int/lit16 v0, v0, 0x80

    if-eqz v0, :cond_19

    .line 868
    :cond_16
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->nativeHidePreservedContent()V

    .line 870
    :cond_19
    new-instance v0, Landroid/content/res/Configuration;

    invoke-direct {v0, p1}, Landroid/content/res/Configuration;-><init>(Landroid/content/res/Configuration;)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->prevConfig:Landroid/content/res/Configuration;

    .line 873
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    if-eqz v0, :cond_35

    .line 168
    iget-object v1, v0, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v1}, Ljava/util/concurrent/locks/ReentrantLock;->lock()V

    .line 169
    iget-object v1, v0, Lcom/unity3d/player/O;->f:Lcom/unity3d/player/VideoPlayer;

    if-eqz v1, :cond_30

    .line 170
    invoke-virtual {v1}, Lcom/unity3d/player/VideoPlayer;->updateVideoLayout()V

    .line 171
    :cond_30
    iget-object v0, v0, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v0}, Ljava/util/concurrent/locks/ReentrantLock;->unlock()V

    .line 876
    :cond_35
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_AccessibilityDelegate:Lcom/unity3d/player/UnityAccessibilityDelegateBase;

    if-eqz p0, :cond_3c

    .line 877
    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityAccessibilityDelegateBase;->onConfigurationChanged(Landroid/content/res/Configuration;)V

    :cond_3c
    return-void
.end method

.method public destroy()V
    .registers 3

    .line 441
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_Camera2Wrapper:Lcom/unity3d/player/Camera2Wrapper;

    const/4 v1, 0x0

    if-eqz v0, :cond_a

    .line 443
    invoke-virtual {v0}, Lcom/unity3d/player/Camera2Wrapper;->b()V

    .line 444
    iput-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_Camera2Wrapper:Lcom/unity3d/player/Camera2Wrapper;

    .line 447
    :cond_a
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_HFPStatus:Lcom/unity3d/player/HFPStatus;

    if-eqz v0, :cond_13

    .line 449
    invoke-virtual {v0}, Lcom/unity3d/player/HFPStatus;->b()V

    .line 450
    iput-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_HFPStatus:Lcom/unity3d/player/HFPStatus;

    .line 453
    :cond_13
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_FmodAndroidAudioManager:Lorg/fmod/FmodAndroidAudioManager;

    if-eqz v0, :cond_1a

    .line 454
    invoke-virtual {v0, v1}, Lorg/fmod/FmodAndroidAudioManager;->setActivity(Landroid/app/Activity;)V

    .line 456
    :cond_1a
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioDeviceObserver:Lcom/unity3d/player/AudioDeviceObserver;

    if-eqz v0, :cond_21

    .line 457
    invoke-virtual {v0}, Lcom/unity3d/player/AudioDeviceObserver;->b()V

    .line 459
    :cond_21
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_NetworkConnectivity:Lcom/unity3d/player/a/s;

    if-eqz v0, :cond_2a

    .line 461
    invoke-virtual {v0}, Lcom/unity3d/player/a/s;->a()V

    .line 462
    iput-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_NetworkConnectivity:Lcom/unity3d/player/a/s;

    .line 465
    :cond_2a
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    if-eqz v0, :cond_33

    .line 65
    invoke-virtual {v0}, Lcom/unity3d/player/a/u;->unregisterOnBackPressedCallback()V

    .line 468
    iput-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    :cond_33
    const/4 v0, 0x1

    .line 471
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    .line 472
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    if-nez v0, :cond_3f

    .line 473
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    .line 475
    :cond_3f
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->cleanupResourcesForDestroy()V

    .line 477
    invoke-static {}, Lcom/unity3d/player/UnityPlayer;->unloadNative()V

    return-void
.end method

.method protected disableLogger()V
    .registers 1

    const/4 p0, 0x1

    .line 1268
    sput-boolean p0, Lcom/unity3d/player/a/q;->a:Z

    return-void
.end method

.method disableStaticSplashScreen()V
    .registers 2

    .line 325
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-nez v0, :cond_7

    return-void

    .line 329
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda16;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda16;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method dispatchFrameLayoutPadding()V
    .registers 9

    .line 1638
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getViewForPadding()Landroid/view/View;

    move-result-object v0

    .line 19
    sget-boolean v1, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v1, :cond_20

    if-nez v0, :cond_b

    goto :goto_20

    .line 1641
    :cond_b
    invoke-virtual {v0}, Landroid/view/View;->getPaddingLeft()I

    move-result v4

    invoke-virtual {v0}, Landroid/view/View;->getPaddingTop()I

    move-result v5

    invoke-virtual {v0}, Landroid/view/View;->getPaddingRight()I

    move-result v6

    invoke-virtual {v0}, Landroid/view/View;->getPaddingBottom()I

    move-result v7

    const/4 v3, 0x0

    move-object v2, p0

    invoke-direct/range {v2 .. v7}, Lcom/unity3d/player/UnityPlayer;->nativeViewPaddingChanged(IIIII)V

    :cond_20
    :goto_20
    return-void
.end method

.method protected dispatchOnApplyWindowInsets(Landroid/view/WindowInsets;)V
    .registers 4

    .line 1648
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getContextType()Lcom/unity3d/player/a/l;

    move-result-object v0

    sget-object v1, Lcom/unity3d/player/a/l;->b:Lcom/unity3d/player/a/l;

    if-eq v0, v1, :cond_9

    goto :goto_d

    .line 19
    :cond_9
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_e

    :goto_d
    return-void

    .line 1653
    :cond_e
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;-><init>(Lcom/unity3d/player/UnityPlayer;Landroid/view/WindowInsets;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected executeMainThreadJobs()V
    .registers 2

    .line 1497
    :goto_0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_MainThreadJobs:Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->poll()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Runnable;

    if-eqz v0, :cond_e

    .line 1498
    invoke-interface {v0}, Ljava/lang/Runnable;->run()V

    goto :goto_0

    :cond_e
    return-void
.end method

.method finish()V
    .registers 2

    .line 382
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz v0, :cond_f

    .line 384
    invoke-virtual {v0}, Landroid/app/Activity;->isFinishing()Z

    move-result v0

    if-nez v0, :cond_f

    .line 385
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->finish()V

    :cond_f
    return-void
.end method

.method getActivity()Landroid/app/Activity;
    .registers 1

    .line 141
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    return-object p0
.end method

.method getApplicationInfo()Landroid/content/pm/ApplicationInfo;
    .registers 3

    .line 1173
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    const/16 v1, 0x80

    invoke-virtual {v0, p0, v1}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object p0

    return-object p0
.end method

.method getAutoReportFullyDrawnEnabled()Z
    .registers 4

    .line 1249
    sget-object v0, Ljava/lang/Boolean;->FALSE:Ljava/lang/Boolean;

    const-string v1, "unity.auto-report-fully-drawn"

    const/4 v2, 0x0

    invoke-virtual {p0, v1, v0, v2}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;Z)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Boolean;

    invoke-virtual {p0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p0

    return p0
.end method

.method getAutoSetGameStateEnabled()Z
    .registers 4

    .line 1235
    sget-object v0, Ljava/lang/Boolean;->FALSE:Ljava/lang/Boolean;

    const-string v1, "unity.auto-set-game-state"

    const/4 v2, 0x0

    invoke-virtual {p0, v1, v0, v2}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;Z)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Boolean;

    invoke-virtual {p0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p0

    return p0
.end method

.method protected getClipboardText()Ljava/lang/String;
    .registers 3

    .line 1065
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_ClipboardManager:Landroid/content/ClipboardManager;

    invoke-virtual {v0}, Landroid/content/ClipboardManager;->getPrimaryClip()Landroid/content/ClipData;

    move-result-object v0

    if-eqz v0, :cond_18

    const/4 v1, 0x0

    .line 1067
    invoke-virtual {v0, v1}, Landroid/content/ClipData;->getItemAt(I)Landroid/content/ClipData$Item;

    move-result-object v0

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {v0, p0}, Landroid/content/ClipData$Item;->coerceToText(Landroid/content/Context;)Ljava/lang/CharSequence;

    move-result-object p0

    invoke-interface {p0}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :cond_18
    const-string p0, ""

    return-object p0
.end method

.method public getContext()Landroid/content/Context;
    .registers 1

    .line 136
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    return-object p0
.end method

.method getContextType()Lcom/unity3d/player/a/l;
    .registers 1

    .line 146
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContextType:Lcom/unity3d/player/a/l;

    return-object p0
.end method

.method public getFrameLayout()Landroid/widget/FrameLayout;
    .registers 1

    .line 1534
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_FrameLayout:Landroid/widget/FrameLayout;

    return-object p0
.end method

.method protected getKeyboardLayout()Ljava/lang/String;
    .registers 3

    .line 1503
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v0, "input_method"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/view/inputmethod/InputMethodManager;

    .line 1504
    invoke-virtual {p0}, Landroid/view/inputmethod/InputMethodManager;->getCurrentInputMethodSubtype()Landroid/view/inputmethod/InputMethodSubtype;

    move-result-object p0

    if-nez p0, :cond_12

    const/4 p0, 0x0

    return-object p0

    .line 1508
    :cond_12
    invoke-static {p0}, Lcom/unity3d/player/a/p;->a(Landroid/view/inputmethod/InputMethodSubtype;)Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_21

    .line 1509
    const-string v1, ""

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-nez v1, :cond_21

    return-object v0

    .line 1513
    :cond_21
    invoke-virtual {p0}, Landroid/view/inputmethod/InputMethodSubtype;->getMode()Ljava/lang/String;

    move-result-object v0

    .line 1514
    invoke-virtual {p0}, Landroid/view/inputmethod/InputMethodSubtype;->getExtraValue()Ljava/lang/String;

    move-result-object p0

    .line 1515
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, " "

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method protected getLaunchURL()Ljava/lang/String;
    .registers 2

    .line 1073
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    const/4 v0, 0x0

    if-nez p0, :cond_6

    return-object v0

    .line 1075
    :cond_6
    invoke-virtual {p0}, Landroid/app/Activity;->getIntent()Landroid/content/Intent;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object p0

    if-eqz p0, :cond_15

    .line 1076
    invoke-virtual {p0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :cond_15
    return-object v0
.end method

.method getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;)Ljava/lang/Object;
    .registers 4

    const/4 v0, 0x1

    .line 1182
    invoke-virtual {p0, p1, p2, v0}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;Z)Ljava/lang/Object;

    move-result-object p0

    return-object p0
.end method

.method getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;Z)Ljava/lang/Object;
    .registers 7

    .line 1198
    const-string v0, "Mismatched type for metadata key \'"

    :try_start_2
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getApplicationInfo()Landroid/content/pm/ApplicationInfo;

    move-result-object p0

    iget-object p0, p0, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    if-eqz p0, :cond_f

    .line 1199
    invoke-virtual {p0, p1}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    goto :goto_10

    :cond_f
    const/4 p0, 0x0

    :goto_10
    if-eqz p0, :cond_5c

    if-eqz p2, :cond_53

    .line 1202
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v1

    invoke-virtual {p2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v2

    if-eq v1, v2, :cond_53

    .line 1204
    invoke-virtual {p2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object p0

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, "\'. Expected "

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, ", got "

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, "."

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/unity3d/player/a/q;->logWarning(Ljava/lang/String;)V
    :try_end_52
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_52} :catch_54

    return-object p2

    :cond_53
    return-object p0

    :catch_54
    move-exception p0

    .line 1211
    invoke-virtual {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/unity3d/player/a/q;->logWarning(Ljava/lang/String;)V

    :cond_5c
    if-eqz p3, :cond_85

    if-eqz p2, :cond_65

    .line 1217
    invoke-virtual {p2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    goto :goto_67

    :cond_65
    const-string p0, "<null>"

    .line 1215
    :goto_67
    new-instance p3, Ljava/lang/StringBuilder;

    const-string v0, "Metadata with key \'"

    invoke-direct {p3, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, "\' could not be retrieved, returning default value \'"

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, "\'."

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/unity3d/player/a/q;->logWarning(Ljava/lang/String;)V

    :cond_85
    return-object p2
.end method

.method protected getNetworkConnectivity()I
    .registers 3

    .line 848
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_NetworkConnectivity:Lcom/unity3d/player/a/s;

    if-eqz v0, :cond_7

    .line 84
    iget p0, v0, Lcom/unity3d/player/a/s;->b:I

    return p0

    .line 852
    :cond_7
    new-instance v0, Lcom/unity3d/player/a/s;

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {v0, v1}, Lcom/unity3d/player/a/s;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_NetworkConnectivity:Lcom/unity3d/player/a/s;

    .line 84
    iget p0, v0, Lcom/unity3d/player/a/s;->b:I

    return p0
.end method

.method public getNetworkProxySettings(Ljava/lang/String;)Ljava/lang/String;
    .registers 5

    .line 1406
    const-string p0, "http:"

    invoke-virtual {p1, p0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result p0

    const/4 v0, 0x0

    if-eqz p0, :cond_e

    .line 1409
    const-string p0, "http.proxyHost"

    const-string p1, "http.proxyPort"

    goto :goto_1a

    .line 1412
    :cond_e
    const-string p0, "https:"

    invoke-virtual {p1, p0}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_69

    .line 1415
    const-string p0, "https.proxyHost"

    const-string p1, "https.proxyPort"

    .line 1420
    :goto_1a
    invoke-static {}, Ljava/lang/System;->getProperties()Ljava/util/Properties;

    move-result-object v1

    invoke-virtual {v1, p0}, Ljava/util/Properties;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_69

    .line 1421
    const-string v1, ""

    invoke-virtual {v1, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_2d

    goto :goto_69

    .line 1423
    :cond_2d
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0, p0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    .line 1424
    invoke-static {}, Ljava/lang/System;->getProperties()Ljava/util/Properties;

    move-result-object p0

    invoke-virtual {p0, p1}, Ljava/util/Properties;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_4a

    .line 1425
    invoke-virtual {v1, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-nez p1, :cond_4a

    .line 1426
    const-string p1, ":"

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1427
    :cond_4a
    invoke-static {}, Ljava/lang/System;->getProperties()Ljava/util/Properties;

    move-result-object p0

    const-string p1, "http.nonProxyHosts"

    invoke-virtual {p0, p1}, Ljava/util/Properties;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_64

    .line 1428
    invoke-virtual {v1, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-nez p1, :cond_64

    const/16 p1, 0xa

    .line 1429
    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1430
    :cond_64
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :cond_69
    :goto_69
    return-object v0
.end method

.method getSplashEnabled()Z
    .registers 3

    .line 1222
    sget-object v0, Ljava/lang/Boolean;->FALSE:Ljava/lang/Boolean;

    const-string v1, "unity.splash-enable"

    invoke-virtual {p0, v1, v0}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Boolean;

    invoke-virtual {p0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p0

    return p0
.end method

.method protected getSplashMode()I
    .registers 3

    const/4 v0, 0x0

    .line 1231
    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    const-string v1, "unity.splash-mode"

    invoke-virtual {p0, v1, v0}, Lcom/unity3d/player/UnityPlayer;->getMetaDataValue(Ljava/lang/String;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Integer;

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0

    return p0
.end method

.method getState()Ljava/lang/String;
    .registers 5

    .line 1540
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    .line 1541
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "\n"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1542
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    filled-new-array {v1}, [Ljava/lang/Object;

    move-result-object v1

    const-string v3, "m_AudioVolumeHandler = %b"

    invoke-static {v3, v1}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1, v2}, Ljava/lang/String;->concat(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1543
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    filled-new-array {p0}, [Ljava/lang/Object;

    move-result-object p0

    const-string v1, "m_OrientationLockListener = %b"

    invoke-static {v1, p0}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p0, v2}, Ljava/lang/String;->concat(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1544
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method public abstract getSurfaceView()Landroid/view/SurfaceView;
.end method

.method protected getUaaLLaunchProcessType()I
    .registers 2

    .line 1138
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->getProcessName()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_14

    .line 1139
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-nez p0, :cond_14

    const/4 p0, 0x1

    return p0

    :cond_14
    const/4 p0, 0x0

    return p0
.end method

.method public abstract getView()Landroid/view/View;
.end method

.method abstract getViewForPadding()Landroid/view/View;
.end method

.method getWindow()Landroid/view/Window;
    .registers 1

    .line 149
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_Window:Landroid/view/Window;

    return-object p0
.end method

.method getWindowSupport()Lcom/unity3d/player/S;
    .registers 1

    .line 150
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    return-object p0
.end method

.method handleDeferredPauseOnSurfaceDestroyed()V
    .registers 2

    .line 542
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_DeferredPauseForRunWithoutFocus:Z

    if-eqz v0, :cond_e

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    if-eqz v0, :cond_b

    goto :goto_e

    .line 546
    :cond_b
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    :cond_e
    :goto_e
    return-void
.end method

.method abstract handleFocus(Z)Z
.end method

.method abstract hidePreservedContent()V
.end method

.method protected initialize(Landroid/widget/FrameLayout;)V
    .registers 3

    .line 174
    const-string v0, ""

    invoke-virtual {p0, p1, v0}, Lcom/unity3d/player/UnityPlayer;->initialize(Landroid/widget/FrameLayout;Ljava/lang/String;)V

    return-void
.end method

.method protected initialize(Landroid/widget/FrameLayout;Ljava/lang/String;)V
    .registers 6

    .line 179
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_FrameLayout:Landroid/widget/FrameLayout;

    .line 240
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object p1

    if-eqz p1, :cond_22

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getWindow()Landroid/view/Window;

    move-result-object p1

    if-nez p1, :cond_f

    goto :goto_22

    .line 19
    :cond_f
    sget-boolean p1, Lcom/unity3d/player/PlatformSupport;->RED_VELVET_CAKE_SUPPORT:Z

    if-eqz p1, :cond_19

    .line 243
    new-instance p1, Lcom/unity3d/player/Q;

    invoke-direct {p1, p0}, Lcom/unity3d/player/Q;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    goto :goto_1e

    .line 244
    :cond_19
    new-instance p1, Lcom/unity3d/player/a/J;

    invoke-direct {p1, p0}, Lcom/unity3d/player/a/J;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    .line 245
    :goto_1e
    invoke-virtual {p1}, Lcom/unity3d/player/S;->d()V

    goto :goto_23

    :cond_22
    :goto_22
    const/4 p1, 0x0

    .line 180
    :goto_23
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    .line 181
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    invoke-virtual {p1}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->prevConfig:Landroid/content/res/Configuration;

    .line 182
    iget p1, p1, Landroid/content/res/Configuration;->orientation:I

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayer;->getNaturalOrientation(I)I

    move-result p1

    iput p1, p0, Lcom/unity3d/player/UnityPlayer;->mNaturalOrientation:I

    .line 184
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz p1, :cond_63

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getSplashEnabled()Z

    move-result p1

    if-eqz p1, :cond_63

    .line 186
    new-instance p1, Lcom/unity3d/player/a/E;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const/4 v1, 0x3

    .line 16
    invoke-static {v1}, Lcom/unity3d/player/a/h;->b(I)[I

    move-result-object v1

    .line 186
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getSplashMode()I

    move-result v2

    aget v1, v1, v2

    invoke-direct {p1, v0, v1}, Lcom/unity3d/player/a/E;-><init>(Landroid/content/Context;I)V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_SplashScreen:Lcom/unity3d/player/a/E;

    .line 187
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_FrameLayout:Landroid/widget/FrameLayout;

    invoke-virtual {v0, p1}, Landroid/view/ViewGroup;->addView(Landroid/view/View;)V

    .line 188
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_FrameLayout:Landroid/widget/FrameLayout;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_SplashScreen:Lcom/unity3d/player/a/E;

    invoke-virtual {p1, v0}, Landroid/view/ViewGroup;->bringChildToFront(Landroid/view/View;)V

    .line 191
    :cond_63
    invoke-static {p0}, Lcom/unity3d/player/UnityFoldingFeaturesWrapper;->init(Lcom/unity3d/player/UnityPlayer;)Lcom/unity3d/player/UnityFoldingFeaturesWrapper;

    .line 193
    invoke-static {}, Lcom/unity3d/player/UnityPlayer;->preloadJavaPlugins()V

    .line 194
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-static {p1}, Lcom/unity3d/player/UnityPlayer;->getUnityNativeLibraryPath(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/UnityPlayer;->loadNative(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    const/4 v1, 0x0

    if-nez v0, :cond_b8

    const/4 p2, 0x6

    .line 201
    const-string v0, "Your hardware does not support this application."

    invoke-static {p2, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    .line 203
    new-instance p2, Landroid/app/AlertDialog$Builder;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {p2, v0}, Landroid/app/AlertDialog$Builder;-><init>(Landroid/content/Context;)V

    .line 204
    const-string v0, "Failure to initialize!"

    invoke-virtual {p2, v0}, Landroid/app/AlertDialog$Builder;->setTitle(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    move-result-object p2

    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda3;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda3;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    .line 205
    const-string p0, "OK"

    invoke-virtual {p2, p0, v0}, Landroid/app/AlertDialog$Builder;->setPositiveButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    move-result-object p0

    new-instance p2, Ljava/lang/StringBuilder;

    const-string v0, "Your hardware does not support this application.\n\n"

    invoke-direct {p2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, "\n\n Press OK to quit."

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    .line 206
    invoke-virtual {p0, p1}, Landroid/app/AlertDialog$Builder;->setMessage(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    move-result-object p0

    .line 207
    invoke-virtual {p0}, Landroid/app/AlertDialog$Builder;->create()Landroid/app/AlertDialog;

    move-result-object p0

    .line 208
    invoke-virtual {p0, v1}, Landroid/app/Dialog;->setCancelable(Z)V

    .line 209
    invoke-virtual {p0}, Landroid/app/Dialog;->show()V

    return-void

    .line 213
    :cond_b8
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContextType:Lcom/unity3d/player/a/l;

    iget v0, v0, Lcom/unity3d/player/a/l;->a:I

    invoke-direct {p0, p1, v0, p2}, Lcom/unity3d/player/UnityPlayer;->initJni(Landroid/content/Context;ILjava/lang/String;)V

    .line 214
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 p2, 0x1

    .line 52
    iput-boolean p2, p1, Lcom/unity3d/player/a/I;->d:Z

    .line 216
    iput-boolean v1, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    .line 217
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->developmentPlayerInitialize()V

    .line 219
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v0, "phone"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/telephony/TelephonyManager;

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_TelephonyManager:Landroid/telephony/TelephonyManager;

    .line 221
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v0, "clipboard"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/content/ClipboardManager;

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_ClipboardManager:Landroid/content/ClipboardManager;

    .line 223
    new-instance p1, Lcom/unity3d/player/Camera2Wrapper;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {p1, v0}, Lcom/unity3d/player/Camera2Wrapper;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_Camera2Wrapper:Lcom/unity3d/player/Camera2Wrapper;

    .line 225
    new-instance p1, Lcom/unity3d/player/HFPStatus;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {p1, v0}, Lcom/unity3d/player/HFPStatus;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_HFPStatus:Lcom/unity3d/player/HFPStatus;

    .line 227
    new-instance p1, Lcom/unity3d/player/A;

    invoke-direct {p1, p0}, Lcom/unity3d/player/A;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_Cursor:Lcom/unity3d/player/A;

    .line 229
    invoke-static {}, Lorg/fmod/FmodAndroidAudioManager;->getInstance()Lorg/fmod/FmodAndroidAudioManager;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_FmodAndroidAudioManager:Lorg/fmod/FmodAndroidAudioManager;

    .line 230
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p1, v0}, Lorg/fmod/FmodAndroidAudioManager;->setActivity(Landroid/app/Activity;)V

    .line 232
    new-instance p1, Lcom/unity3d/player/AudioDeviceObserver;

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {p1, v0}, Lcom/unity3d/player/AudioDeviceObserver;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioDeviceObserver:Lcom/unity3d/player/AudioDeviceObserver;

    .line 233
    invoke-virtual {p1}, Lcom/unity3d/player/AudioDeviceObserver;->a()V

    .line 235
    new-instance p1, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda4;

    invoke-direct {p1, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda4;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    .line 247
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getContext()Landroid/content/Context;

    move-result-object v0

    .line 246
    invoke-static {v0, p2, p1}, Lcom/unity3d/player/p;->a(Ljava/lang/Object;ILjava/lang/Runnable;)Lcom/unity3d/player/a/u;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    return-void
.end method

.method protected initializeGoogleAr()Z
    .registers 3

    .line 1090
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    if-nez v0, :cond_25

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz v0, :cond_25

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->getARCoreEnabled()Z

    move-result v0

    if-eqz v0, :cond_25

    .line 1092
    new-instance v0, Lcom/unity3d/player/GoogleARCoreApi;

    invoke-direct {v0}, Lcom/unity3d/player/GoogleARCoreApi;-><init>()V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    .line 1094
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {v0, v1}, Lcom/unity3d/player/GoogleARCoreApi;->initializeARCore(Landroid/app/Activity;)V

    .line 1096
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    if-nez v0, :cond_25

    .line 1098
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    invoke-virtual {p0}, Lcom/unity3d/player/GoogleARCoreApi;->resumeARCore()V

    :cond_25
    const/4 p0, 0x0

    return p0
.end method

.method public injectEvent(Landroid/view/InputEvent;)Z
    .registers 3

    const/4 v0, 0x0

    .line 1284
    invoke-virtual {p0, p1, v0}, Lcom/unity3d/player/UnityPlayer;->injectEvent(Landroid/view/InputEvent;I)Z

    move-result p0

    return p0
.end method

.method public injectEvent(Landroid/view/InputEvent;I)Z
    .registers 4

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_6

    const/4 p0, 0x0

    return p0

    .line 1291
    :cond_6
    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayer;->nativeInjectEvent(Landroid/view/InputEvent;I)Z

    move-result p0

    return p0
.end method

.method public invokeOnMainThread(Ljava/lang/Runnable;)V
    .registers 3

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_5

    return-void

    .line 1479
    :cond_5
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->runningOnUIThread()Z

    move-result v0

    if-nez v0, :cond_16

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->runningOnMainThread()Z

    move-result v0

    if-nez v0, :cond_12

    goto :goto_16

    .line 1482
    :cond_12
    invoke-interface {p1}, Ljava/lang/Runnable;->run()V

    return-void

    .line 1480
    :cond_16
    :goto_16
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_MainThreadJobs:Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-virtual {p0, p1}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    return-void
.end method

.method protected invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V
    .registers 3

    .line 1488
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;-><init>(Lcom/unity3d/player/UnityPlayer;Ljava/lang/Runnable;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected isFinishing()Z
    .registers 2

    .line 1273
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    if-eqz v0, :cond_6

    const/4 p0, 0x1

    return p0

    .line 1276
    :cond_6
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz v0, :cond_10

    .line 1277
    invoke-virtual {v0}, Landroid/app/Activity;->isFinishing()Z

    move-result v0

    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    .line 1279
    :cond_10
    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    return p0
.end method

.method isNativeInitialized()Z
    .registers 2

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v0, :cond_c

    .line 270
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 57
    iget-boolean p0, p0, Lcom/unity3d/player/a/I;->d:Z

    if-eqz p0, :cond_c

    const/4 p0, 0x1

    return p0

    :cond_c
    const/4 p0, 0x0

    return p0
.end method

.method protected isUaaLUseCase()Z
    .registers 3

    .line 1128
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    const/4 v1, 0x0

    if-eqz v0, :cond_19

    .line 1130
    invoke-virtual {v0}, Landroid/app/Activity;->getCallingPackage()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_19

    .line 1131
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_19

    const/4 p0, 0x1

    return p0

    :cond_19
    return v1
.end method

.method protected kill()V
    .registers 2

    const/4 p0, 0x4

    .line 483
    const-string v0, "Quitting process"

    invoke-static {p0, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    .line 484
    invoke-static {}, Landroid/os/Process;->myPid()I

    move-result p0

    invoke-static {p0}, Landroid/os/Process;->killProcess(I)V

    return-void
.end method

.method protected loadLibrary(Ljava/lang/String;)Z
    .registers 2

    const/4 p0, 0x0

    .line 929
    :try_start_1
    invoke-static {p1}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V
    :try_end_4
    .catch Ljava/lang/UnsatisfiedLinkError; {:try_start_1 .. :try_end_4} :catch_5
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_4} :catch_5

    const/4 p0, 0x1

    :catch_5
    return p0
.end method

.method public final native nativeCrashNow()V
.end method

.method protected final native nativeGetMainWindowIndex()I
.end method

.method protected final native nativeMuteMasterAudio(Z)V
.end method

.method protected final native nativeOnMultiWindowModeChanged(Z)V
.end method

.method public newIntent(Landroid/content/Intent;)V
    .registers 2

    .line 434
    invoke-virtual {p1}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayer;->setLaunchURL(Landroid/net/Uri;)V

    return-void
.end method

.method public onMultiWindowModeChanged(ZLandroid/content/res/Configuration;)V
    .registers 3

    .line 882
    new-instance p2, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;

    invoke-direct {p2, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;-><init>(Lcom/unity3d/player/UnityPlayer;Z)V

    invoke-virtual {p0, p2}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method abstract onOrientationChanged(II)V
.end method

.method public onPause()V
    .registers 2

    .line 518
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-static {v0}, Lcom/unity3d/player/MultiWindowSupport;->saveMultiWindowMode(Landroid/app/Activity;)V

    .line 519
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->shouldRunWithoutFocus()Z

    move-result v0

    if-eqz v0, :cond_f

    const/4 v0, 0x1

    .line 521
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_DeferredPauseForRunWithoutFocus:Z

    return-void

    .line 525
    :cond_f
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    return-void
.end method

.method public onResume()V
    .registers 3

    const/4 v0, 0x0

    .line 532
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_DeferredPauseForRunWithoutFocus:Z

    .line 534
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 84
    iget-boolean v1, v0, Lcom/unity3d/player/a/I;->b:Z

    if-eqz v1, :cond_e

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    if-nez v0, :cond_e

    return-void

    .line 537
    :cond_e
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBeResumed()V

    return-void
.end method

.method public onStart()V
    .registers 3

    .line 506
    invoke-static {}, Lcom/unity3d/player/UnityFoldingFeaturesWrapper;->getInstance()Lcom/unity3d/player/UnityFoldingFeaturesWrapper;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {v0, v1}, Lcom/unity3d/player/UnityFoldingFeaturesWrapper;->onStart(Landroid/app/Activity;)V

    .line 508
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->shouldRunWithoutFocus()Z

    move-result v0

    if-nez v0, :cond_10

    return-void

    .line 511
    :cond_10
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBeResumed()V

    return-void
.end method

.method public onStop()V
    .registers 3

    .line 495
    invoke-static {}, Lcom/unity3d/player/UnityFoldingFeaturesWrapper;->getInstance()Lcom/unity3d/player/UnityFoldingFeaturesWrapper;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {v0, v1}, Lcom/unity3d/player/UnityFoldingFeaturesWrapper;->onStop(Landroid/app/Activity;)V

    .line 498
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->shouldRunWithoutFocus()Z

    move-result v0

    if-eqz v0, :cond_19

    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 47
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->c:Z

    if-eqz v0, :cond_16

    goto :goto_19

    .line 501
    :cond_16
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    :cond_19
    :goto_19
    return-void
.end method

.method public onUnityPlayerQuitted()V
    .registers 1

    return-void
.end method

.method public onUnityPlayerUnloaded()V
    .registers 1

    return-void
.end method

.method public pause()V
    .registers 1

    .line 556
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBePaused()V

    return-void
.end method

.method pauseUnity()V
    .registers 2

    .line 603
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v0, 0x0

    .line 62
    iput-boolean v0, p0, Lcom/unity3d/player/a/I;->b:Z

    const/4 v0, 0x1

    .line 42
    iput-boolean v0, p0, Lcom/unity3d/player/a/I;->c:Z

    return-void
.end method

.method public declared-synchronized permissionResponse(Landroid/app/Activity;I[Ljava/lang/String;[I)V
    .registers 11

    monitor-enter p0

    .line 790
    :try_start_1
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    if-nez p1, :cond_6

    goto :goto_14

    .line 792
    :cond_6
    invoke-static {p2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    .line 793
    iget-object p2, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    invoke-virtual {p2, p1}, Ljava/util/HashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p2

    check-cast p2, Lcom/unity3d/player/PermissionRequest;
    :try_end_12
    .catchall {:try_start_1 .. :try_end_12} :catchall_7c

    if-nez p2, :cond_16

    :goto_14
    monitor-exit p0

    return-void

    .line 796
    :cond_16
    :try_start_16
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    invoke-virtual {v0, p1}, Ljava/util/HashMap;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    .line 799
    invoke-virtual {p2}, Lcom/unity3d/player/PermissionRequest;->getPermissionNames()[Ljava/lang/String;

    move-result-object p1

    .line 800
    array-length v0, p1

    new-array v0, v0, [I

    const/4 v1, 0x0

    move v2, v1

    .line 801
    :goto_24
    array-length v3, p3

    if-ge v2, v3, :cond_5b

    .line 803
    aget-object v3, p3, v2

    move v4, v1

    .line 805
    :goto_2a
    array-length v5, p1

    if-ge v4, v5, :cond_39

    .line 806
    aget-object v5, p1, v4

    invoke-virtual {v3, v5}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v5

    if-eqz v5, :cond_36

    goto :goto_3a

    :cond_36
    add-int/lit8 v4, v4, 0x1

    goto :goto_2a

    :cond_39
    const/4 v4, -0x1

    :goto_3a
    if-gez v4, :cond_4f

    .line 814
    new-instance v4, Ljava/lang/StringBuilder;

    const-string v5, "Permission not found in request: "

    invoke-direct {v4, v5}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x6

    invoke-static {v4, v3}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    goto :goto_58

    .line 819
    :cond_4f
    aget v3, p4, v2

    if-nez v3, :cond_55

    const/4 v3, 0x1

    goto :goto_56

    :cond_55
    const/4 v3, 0x2

    .line 828
    :goto_56
    aput v3, v0, v4

    :goto_58
    add-int/lit8 v2, v2, 0x1

    goto :goto_24

    .line 832
    :cond_5b
    array-length p3, p1

    :goto_5c
    if-ge v1, p3, :cond_6f

    aget-object p4, p1, v1

    .line 834
    const-string v2, "android.permission.RECORD_AUDIO"

    invoke-virtual {v2, p4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p4

    if-eqz p4, :cond_6c

    .line 836
    invoke-static {}, Lcom/unity3d/player/UnityPlayer;->clearMicrophonePermissionCache()V

    goto :goto_6f

    :cond_6c
    add-int/lit8 v1, v1, 0x1

    goto :goto_5c

    .line 841
    :cond_6f
    :goto_6f
    new-instance p3, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;

    invoke-direct {p3, p2, p1, v0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;-><init>(Lcom/unity3d/player/PermissionRequest;[Ljava/lang/String;[I)V

    invoke-virtual {p0, p3}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThread(Ljava/lang/Runnable;)V

    .line 843
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->triggerNextPermissionRequest()V
    :try_end_7a
    .catchall {:try_start_16 .. :try_end_7a} :catchall_7c

    monitor-exit p0

    return-void

    :catchall_7c
    move-exception p1

    :try_start_7d
    monitor-exit p0
    :try_end_7e
    .catchall {:try_start_7d .. :try_end_7e} :catchall_7c

    throw p1
.end method

.method postOnUiThread(Ljava/lang/Runnable;)V
    .registers 3

    .line 419
    new-instance p0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-direct {p0, v0}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    invoke-virtual {p0, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

.method public removeViewFromPlayer(Landroid/view/View;)V
    .registers 5

    .line 1366
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-nez v0, :cond_7

    goto :goto_35

    .line 1370
    :cond_7
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getView()Landroid/view/View;

    move-result-object v1

    .line 1371
    invoke-direct {p0, v1, p1}, Lcom/unity3d/player/UnityPlayer;->swapViews(Landroid/view/View;Landroid/view/View;)V

    .line 1372
    invoke-virtual {p1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object p0

    const/4 p1, 0x1

    const/4 v2, 0x0

    if-nez p0, :cond_18

    move p0, p1

    goto :goto_19

    :cond_18
    move p0, v2

    .line 1373
    :goto_19
    invoke-virtual {v1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v1

    if-ne v1, v0, :cond_20

    goto :goto_21

    :cond_20
    move p1, v2

    :goto_21
    if-eqz p0, :cond_26

    if-eqz p1, :cond_26

    goto :goto_35

    :cond_26
    const/4 v0, 0x6

    if-nez p0, :cond_2e

    .line 1379
    const-string p0, "removeViewFromPlayer: Failure removing view from hierarchy"

    invoke-static {v0, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_2e
    if-nez p1, :cond_35

    .line 1384
    const-string p0, "removeViewFromPlayer: Failure adding old view to hierarchy"

    invoke-static {v0, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_35
    :goto_35
    return-void
.end method

.method public reportError(Ljava/lang/String;Ljava/lang/String;)V
    .registers 3

    .line 1393
    new-instance p0, Ljava/lang/StringBuilder;

    invoke-direct {p0}, Ljava/lang/StringBuilder;-><init>()V

    .line 1394
    invoke-virtual {p0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1395
    const-string p1, ": "

    invoke-virtual {p0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1396
    invoke-virtual {p0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 1397
    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method reportFullyDrawn()V
    .registers 1

    .line 1263
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->reportFullyDrawn()V

    return-void
.end method

.method public requestPermissionsFromActivity([Ljava/lang/String;I)V
    .registers 3

    .line 772
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0, p1, p2}, Landroid/app/Activity;->requestPermissions([Ljava/lang/String;I)V

    return-void
.end method

.method public resume()V
    .registers 1

    .line 638
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->setupUnityToBeResumed()V

    return-void
.end method

.method resumeUnity()V
    .registers 2

    .line 627
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v0, 0x1

    .line 67
    iput-boolean v0, p0, Lcom/unity3d/player/a/I;->e:Z

    .line 62
    iput-boolean v0, p0, Lcom/unity3d/player/a/I;->b:Z

    return-void
.end method

.method runOnAnonymousThread(Ljava/lang/Runnable;)V
    .registers 2

    .line 395
    new-instance p0, Ljava/lang/Thread;

    invoke-direct {p0, p1}, Ljava/lang/Thread;-><init>(Ljava/lang/Runnable;)V

    invoke-virtual {p0}, Ljava/lang/Thread;->start()V

    return-void
.end method

.method runOnUiThread(Ljava/lang/Runnable;)V
    .registers 4

    .line 400
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz v0, :cond_8

    .line 402
    invoke-virtual {v0, p1}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void

    .line 406
    :cond_8
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-virtual {v1}, Landroid/os/Looper;->getThread()Ljava/lang/Thread;

    move-result-object v1

    if-eq v0, v1, :cond_1c

    .line 408
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mHandler:Landroid/os/Handler;

    invoke-virtual {p0, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void

    .line 412
    :cond_1c
    invoke-interface {p1}, Ljava/lang/Runnable;->run()V

    return-void
.end method

.method public abstract runningOnMainThread()Z
.end method

.method protected saveFocusState(Z)V
    .registers 2

    .line 904
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 32
    iput-boolean p1, p0, Lcom/unity3d/player/a/I;->a:Z

    return-void
.end method

.method protected setAccessibilityDelegate(Lcom/unity3d/player/UnityAccessibilityDelegateBase;)V
    .registers 2

    .line 858
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer;->m_AccessibilityDelegate:Lcom/unity3d/player/UnityAccessibilityDelegateBase;

    return-void
.end method

.method protected setClipboardText(Ljava/lang/String;)V
    .registers 3

    .line 1059
    const-string v0, "Text"

    invoke-static {v0, p1}, Landroid/content/ClipData;->newPlainText(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Landroid/content/ClipData;

    move-result-object p1

    .line 1060
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_ClipboardManager:Landroid/content/ClipboardManager;

    invoke-virtual {p0, p1}, Landroid/content/ClipboardManager;->setPrimaryClip(Landroid/content/ClipData;)V

    return-void
.end method

.method setLaunchURL(Landroid/net/Uri;)V
    .registers 3

    if-eqz p1, :cond_7

    .line 1081
    invoke-virtual {p1}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object p1

    goto :goto_8

    :cond_7
    const/4 p1, 0x0

    .line 1082
    :goto_8
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda12;

    invoke-direct {v0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda12;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public abstract setMainSurfaceViewAspectRatio(F)V
.end method

.method public setRunWithoutFocus(Z)V
    .registers 3

    .line 910
    new-instance v0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;-><init>(Lcom/unity3d/player/UnityPlayer;Z)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected setupUnityToBePaused()V
    .registers 7

    const/4 v0, 0x0

    .line 561
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_DeferredPauseForRunWithoutFocus:Z

    .line 563
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    if-eqz v1, :cond_a

    .line 565
    invoke-virtual {v1}, Lcom/unity3d/player/GoogleARCoreApi;->pauseARCore()V

    .line 568
    :cond_a
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    if-eqz v1, :cond_35

    .line 136
    iget-object v2, v1, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v2}, Ljava/util/concurrent/locks/ReentrantLock;->lock()V

    .line 137
    iget-object v2, v1, Lcom/unity3d/player/O;->f:Lcom/unity3d/player/VideoPlayer;

    if-eqz v2, :cond_30

    .line 140
    iget v3, v1, Lcom/unity3d/player/O;->g:I

    if-nez v3, :cond_1f

    .line 142
    invoke-virtual {v2}, Lcom/unity3d/player/VideoPlayer;->cancelOnPrepare()V

    goto :goto_30

    .line 145
    :cond_1f
    iget-boolean v3, v1, Lcom/unity3d/player/O;->i:Z

    if-eqz v3, :cond_30

    .line 147
    invoke-virtual {v2}, Lcom/unity3d/player/VideoPlayer;->isPaused()Z

    move-result v2

    iput-boolean v2, v1, Lcom/unity3d/player/O;->h:Z

    if-nez v2, :cond_30

    .line 149
    iget-object v2, v1, Lcom/unity3d/player/O;->f:Lcom/unity3d/player/VideoPlayer;

    invoke-virtual {v2}, Lcom/unity3d/player/VideoPlayer;->pause()V

    .line 152
    :cond_30
    :goto_30
    iget-object v1, v1, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v1}, Ljava/util/concurrent/locks/ReentrantLock;->unlock()V

    .line 571
    :cond_35
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    const/4 v2, 0x0

    if-eqz v1, :cond_51

    .line 20
    iget-object v3, v1, Lcom/unity3d/player/AudioVolumeHandler;->a:Lcom/unity3d/player/a/g;

    .line 73
    iget-object v4, v3, Lcom/unity3d/player/a/g;->c:Lcom/unity3d/player/a/e;

    if-eqz v4, :cond_4d

    .line 75
    iget-object v4, v3, Lcom/unity3d/player/a/g;->a:Landroid/content/Context;

    invoke-virtual {v4}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v4

    iget-object v5, v3, Lcom/unity3d/player/a/g;->c:Lcom/unity3d/player/a/e;

    invoke-virtual {v4, v5}, Landroid/content/ContentResolver;->unregisterContentObserver(Landroid/database/ContentObserver;)V

    .line 76
    iput-object v2, v3, Lcom/unity3d/player/a/g;->c:Lcom/unity3d/player/a/e;

    .line 21
    :cond_4d
    iput-object v2, v1, Lcom/unity3d/player/AudioVolumeHandler;->a:Lcom/unity3d/player/a/g;

    .line 574
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    .line 577
    :cond_51
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    if-eqz v1, :cond_81

    .line 28
    iget-object v3, v1, Lcom/unity3d/player/OrientationLockListener;->a:Lcom/unity3d/player/a/G;

    .line 56
    iget-object v4, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    if-eqz v4, :cond_68

    .line 58
    iget-object v4, v3, Lcom/unity3d/player/a/G;->a:Landroid/content/Context;

    invoke-virtual {v4}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v4

    iget-object v5, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    invoke-virtual {v4, v5}, Landroid/content/ContentResolver;->unregisterContentObserver(Landroid/database/ContentObserver;)V

    .line 59
    iput-object v2, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    .line 29
    :cond_68
    iput-object v2, v1, Lcom/unity3d/player/OrientationLockListener;->a:Lcom/unity3d/player/a/G;

    .line 30
    iget-object v3, v1, Lcom/unity3d/player/OrientationLockListener;->b:Lcom/unity3d/player/a/G;

    .line 56
    iget-object v4, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    if-eqz v4, :cond_7d

    .line 58
    iget-object v4, v3, Lcom/unity3d/player/a/G;->a:Landroid/content/Context;

    invoke-virtual {v4}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v4

    iget-object v5, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    invoke-virtual {v4, v5}, Landroid/content/ContentResolver;->unregisterContentObserver(Landroid/database/ContentObserver;)V

    .line 59
    iput-object v2, v3, Lcom/unity3d/player/a/G;->b:Lcom/unity3d/player/a/F;

    .line 31
    :cond_7d
    iput-object v2, v1, Lcom/unity3d/player/OrientationLockListener;->b:Lcom/unity3d/player/a/G;

    .line 580
    iput-object v2, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    .line 583
    :cond_81
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    if-eqz v1, :cond_8f

    .line 48
    iget-object v2, v1, Lcom/unity3d/player/a/u;->a:Lcom/unity3d/player/a/t;

    if-eqz v2, :cond_8a

    const/4 v0, 0x1

    .line 53
    :cond_8a
    iput-boolean v0, v1, Lcom/unity3d/player/a/u;->c:Z

    .line 54
    invoke-virtual {v1}, Lcom/unity3d/player/a/u;->unregisterOnBackPressedCallback()V

    .line 588
    :cond_8f
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->canPauseUnity()Z

    move-result v0

    if-eqz v0, :cond_98

    .line 590
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->pauseUnity()V

    :cond_98
    return-void
.end method

.method protected setupUnityToBeResumed()V
    .registers 4

    .line 643
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_ARCoreApi:Lcom/unity3d/player/GoogleARCoreApi;

    if-eqz v0, :cond_7

    .line 645
    invoke-virtual {v0}, Lcom/unity3d/player/GoogleARCoreApi;->resumeARCore()V

    .line 648
    :cond_7
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v1, 0x0

    .line 42
    iput-boolean v1, v0, Lcom/unity3d/player/a/I;->c:Z

    .line 650
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    if-eqz v0, :cond_29

    .line 157
    iget-object v1, v0, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v1}, Ljava/util/concurrent/locks/ReentrantLock;->lock()V

    .line 158
    iget-object v1, v0, Lcom/unity3d/player/O;->f:Lcom/unity3d/player/VideoPlayer;

    if-eqz v1, :cond_24

    iget-boolean v2, v0, Lcom/unity3d/player/O;->i:Z

    if-eqz v2, :cond_24

    .line 160
    iget-boolean v2, v0, Lcom/unity3d/player/O;->h:Z

    if-nez v2, :cond_24

    .line 161
    invoke-virtual {v1}, Lcom/unity3d/player/VideoPlayer;->start()V

    .line 163
    :cond_24
    iget-object v0, v0, Lcom/unity3d/player/O;->e:Ljava/util/concurrent/locks/ReentrantLock;

    invoke-virtual {v0}, Ljava/util/concurrent/locks/ReentrantLock;->unlock()V

    .line 653
    :cond_29
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->canResumeUnity()Z

    move-result v0

    if-eqz v0, :cond_32

    .line 654
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->resumeUnity()V

    .line 656
    :cond_32
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    if-nez v0, :cond_3f

    .line 658
    new-instance v0, Lcom/unity3d/player/AudioVolumeHandler;

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {v0, v1}, Lcom/unity3d/player/AudioVolumeHandler;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_AudioVolumeHandler:Lcom/unity3d/player/AudioVolumeHandler;

    .line 661
    :cond_3f
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    if-nez v0, :cond_50

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v0, :cond_50

    .line 664
    new-instance v0, Lcom/unity3d/player/OrientationLockListener;

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {v0, v1}, Lcom/unity3d/player/OrientationLockListener;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_OrientationLockListener:Lcom/unity3d/player/OrientationLockListener;

    .line 667
    :cond_50
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_OnBackPressedDispatcher:Lcom/unity3d/player/a/u;

    if-eqz p0, :cond_5b

    .line 59
    iget-boolean v0, p0, Lcom/unity3d/player/a/u;->c:Z

    if-eqz v0, :cond_5b

    .line 60
    invoke-virtual {p0}, Lcom/unity3d/player/a/u;->registerOnBackPressedCallback()V

    :cond_5b
    return-void
.end method

.method shouldReportFullyDrawn()Z
    .registers 2

    .line 1255
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_6

    const/4 p0, 0x0

    return p0

    .line 1257
    :cond_6
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getAutoReportFullyDrawnEnabled()Z

    move-result p0

    return p0
.end method

.method shouldSetGameState()Z
    .registers 3

    .line 1241
    sget-boolean v0, Lcom/unity3d/player/PlatformSupport;->TIRAMISU_SUPPORT:Z

    const/4 v1, 0x0

    if-nez v0, :cond_6

    return v1

    .line 1243
    :cond_6
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_b

    return v1

    .line 1245
    :cond_b
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isUaaLUseCase()Z

    move-result v0

    if-nez v0, :cond_21

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getAutoSetGameStateEnabled()Z

    move-result p0

    if-eqz p0, :cond_21

    sget-object p0, Lcom/unity3d/player/UnityPlayer;->currentContext:Landroid/content/Context;

    invoke-static {p0}, Lcom/unity3d/player/UnityGameManager;->getGameManager(Landroid/content/Context;)Ljava/lang/Object;

    move-result-object p0

    if-eqz p0, :cond_21

    const/4 p0, 0x1

    return p0

    :cond_21
    return v1
.end method

.method protected showVideoPlayer(Ljava/lang/String;IIIZII)Z
    .registers 21

    .line 1109
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    if-nez v0, :cond_b

    .line 1110
    new-instance v0, Lcom/unity3d/player/O;

    invoke-direct {v0, p0}, Lcom/unity3d/player/O;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    .line 1111
    :cond_b
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mVideoPlayerProxy:Lcom/unity3d/player/O;

    iget-object v2, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    move/from16 v0, p6

    int-to-long v8, v0

    move/from16 v0, p7

    int-to-long v10, v0

    new-instance v12, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda6;

    invoke-direct {v12, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda6;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    move-object v3, p1

    move v4, p2

    move/from16 v5, p3

    move/from16 v6, p4

    move/from16 v7, p5

    invoke-virtual/range {v1 .. v12}, Lcom/unity3d/player/O;->a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/N;)Z

    move-result p1

    if-eqz p1, :cond_30

    .line 1115
    new-instance p2, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda7;

    invoke-direct {p2, p0}, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda7;-><init>(Lcom/unity3d/player/UnityPlayer;)V

    invoke-virtual {p0, p2}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_30
    return p1
.end method

.method shutdown()V
    .registers 2

    .line 675
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v0, 0x0

    .line 52
    iput-boolean v0, p0, Lcom/unity3d/player/a/I;->d:Z

    return-void
.end method

.method protected skipPermissionsDialog()Z
    .registers 1

    .line 686
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mActivity:Landroid/app/Activity;

    if-eqz p0, :cond_9

    .line 688
    invoke-static {p0}, Lcom/unity3d/player/UnityPermissions;->skipPermissionsDialog(Landroid/app/Activity;)Z

    move-result p0

    return p0

    :cond_9
    const/4 p0, 0x0

    return p0
.end method

.method public startOrientationListener(I)Z
    .registers 6

    .line 1435
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    const/4 v1, 0x0

    const/4 v2, 0x5

    if-eqz v0, :cond_c

    .line 1437
    const-string p0, "Orientation Listener already started."

    invoke-static {v2, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return v1

    .line 1440
    :cond_c
    new-instance v0, Lcom/unity3d/player/G;

    iget-object v3, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-direct {v0, p0, v3, p1}, Lcom/unity3d/player/G;-><init>(Lcom/unity3d/player/UnityPlayer;Landroid/content/Context;I)V

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    .line 1449
    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->canDetectOrientation()Z

    move-result p1

    if-eqz p1, :cond_22

    .line 1451
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    invoke-virtual {p0}, Landroid/view/OrientationEventListener;->enable()V

    const/4 p0, 0x1

    return p0

    .line 1456
    :cond_22
    const-string p0, "Orientation Listener cannot detect orientation."

    invoke-static {v2, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return v1
.end method

.method public stopOrientationListener()Z
    .registers 2

    .line 1463
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    if-nez v0, :cond_c

    const/4 p0, 0x5

    .line 1465
    const-string v0, "Orientation Listener was not started."

    invoke-static {p0, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    const/4 p0, 0x0

    return p0

    .line 1469
    :cond_c
    invoke-virtual {v0}, Landroid/view/OrientationEventListener;->disable()V

    const/4 v0, 0x0

    .line 1470
    iput-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mOrientationListener:Landroid/view/OrientationEventListener;

    const/4 p0, 0x1

    return p0
.end method

.method protected toggleGyroscopeSensor(Z)V
    .registers 4

    .line 309
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    const-string v1, "sensor"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/hardware/SensorManager;

    const/16 v1, 0xb

    .line 310
    invoke-virtual {v0, v1}, Landroid/hardware/SensorManager;->getDefaultSensor(I)Landroid/hardware/Sensor;

    move-result-object v1

    .line 314
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_FakeListener:Lcom/unity3d/player/H;

    if-eqz p1, :cond_19

    const/4 p1, 0x1

    .line 312
    invoke-virtual {v0, p0, v1, p1}, Landroid/hardware/SensorManager;->registerListener(Landroid/hardware/SensorEventListener;Landroid/hardware/Sensor;I)Z

    return-void

    .line 314
    :cond_19
    invoke-virtual {v0, p0}, Landroid/hardware/SensorManager;->unregisterListener(Landroid/hardware/SensorEventListener;)V

    return-void
.end method

.method public declared-synchronized triggerNextPermissionRequest()V
    .registers 3

    monitor-enter p0

    .line 777
    :try_start_1
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_PermissionRequests:Ljava/util/HashMap;

    if-eqz v0, :cond_34

    .line 779
    invoke-virtual {v0}, Ljava/util/HashMap;->entrySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v0

    if-eqz v0, :cond_34

    .line 780
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_34

    .line 782
    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/Map$Entry;

    .line 783
    invoke-interface {v0}, Ljava/util/Map$Entry;->getValue()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/unity3d/player/PermissionRequest;

    invoke-virtual {v1}, Lcom/unity3d/player/PermissionRequest;->getPermissionNames()[Ljava/lang/String;

    move-result-object v1

    invoke-interface {v0}, Ljava/util/Map$Entry;->getKey()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    invoke-virtual {p0, v1, v0}, Lcom/unity3d/player/UnityPlayer;->requestPermissionsFromActivity([Ljava/lang/String;I)V
    :try_end_32
    .catchall {:try_start_1 .. :try_end_32} :catchall_36

    monitor-exit p0

    return-void

    :cond_34
    monitor-exit p0

    return-void

    :catchall_36
    move-exception v0

    :try_start_37
    monitor-exit p0
    :try_end_38
    .catchall {:try_start_37 .. :try_end_38} :catchall_36

    throw v0
.end method

.method public unload()V
    .registers 1

    .line 681
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->nativeApplicationUnload()V

    return-void
.end method

.method public windowFocusChanged(Z)V
    .registers 3

    .line 889
    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayer;->saveFocusState(Z)V

    if-eqz p1, :cond_c

    .line 891
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_WindowSupport:Lcom/unity3d/player/S;

    if-eqz v0, :cond_c

    .line 892
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayer;->restoreInsetsIfNeeded()V

    .line 895
    :cond_c
    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayer;->handleFocus(Z)Z

    move-result p1

    if-nez p1, :cond_13

    goto :goto_1c

    .line 898
    :cond_13
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->canResumeUnity()Z

    move-result p1

    if-eqz p1, :cond_1c

    .line 899
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->resumeUnity()V

    :cond_1c
    :goto_1c
    return-void
.end method

###### Class com.unity3d.player.UnityPlayer.a (com.unity3d.player.UnityPlayer$a)
.class public Lcom/unity3d/player/UnityPlayer$a;
.super Landroid/telephony/PhoneStateListener;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/UnityPlayer;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1
    name = "a"
.end annotation


# instance fields
.field public a:I

.field public final synthetic b:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 82
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$a;->b:Lcom/unity3d/player/UnityPlayer;

    invoke-direct {p0}, Landroid/telephony/PhoneStateListener;-><init>()V

    const/4 p1, 0x0

    .line 84
    iput p1, p0, Lcom/unity3d/player/UnityPlayer$a;->a:I

    return-void
.end method


# virtual methods
.method public final onCallStateChanged(ILjava/lang/String;)V
    .registers 3

    .line 93
    iput p1, p0, Lcom/unity3d/player/UnityPlayer$a;->a:I

    .line 94
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$a;->b:Lcom/unity3d/player/UnityPlayer;

    const/4 p2, 0x1

    if-ne p1, p2, :cond_8

    goto :goto_9

    :cond_8
    const/4 p2, 0x0

    :goto_9
    invoke-virtual {p0, p2}, Lcom/unity3d/player/UnityPlayer;->nativeMuteMasterAudio(Z)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda0 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:Z


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;Z)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;->f$1:Z

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda0;->f$1:Z

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$4TwNpGsT-gdawdb6GVDf-Jpj-JI(Lcom/unity3d/player/UnityPlayer;Z)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda1 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda1)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda1;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$X3CQe5Umm2RNxrYZxuFv4jNMs9Q(Lcom/unity3d/player/UnityPlayer;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda10 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda10)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:Ljava/lang/Runnable;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;Ljava/lang/Runnable;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;->f$1:Ljava/lang/Runnable;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda10;->f$1:Ljava/lang/Runnable;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$R5yoCyVFg-FaJ954WMxVvvBcuBE(Lcom/unity3d/player/UnityPlayer;Ljava/lang/Runnable;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda11 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda11)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:F


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;F)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;->f$1:F

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda11;->f$1:F

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$JOVmZ9B98tqyCGpxlYVlFevYVxw(Lcom/unity3d/player/UnityPlayer;F)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda12 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda12)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda12;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Ljava/lang/String;


# direct methods
.method public synthetic constructor <init>(Ljava/lang/String;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda12;->f$0:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda12;->f$0:Ljava/lang/String;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->lambda$setLaunchURL$6(Ljava/lang/String;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda13 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda13)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda13;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# direct methods
.method public synthetic constructor <init>()V
    .registers 1

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    invoke-static {}, Lcom/unity3d/player/UnityPlayer;->lambda$stopActivityIndicator$18()V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda14 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda14)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:Z


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;Z)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;->f$1:Z

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda14;->f$1:Z

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$gMbTjrEKS2Xa6_ZRBOGbXy0q7G8(Lcom/unity3d/player/UnityPlayer;Z)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda15 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda15)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/PermissionRequest;

.field public final synthetic f$1:[Ljava/lang/String;

.field public final synthetic f$2:[I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/PermissionRequest;[Ljava/lang/String;[I)V
    .registers 4

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$0:Lcom/unity3d/player/PermissionRequest;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$1:[Ljava/lang/String;

    iput-object p3, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$2:[I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 3

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$0:Lcom/unity3d/player/PermissionRequest;

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$1:[Ljava/lang/String;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda15;->f$2:[I

    invoke-static {v0, v1, p0}, Lcom/unity3d/player/UnityPlayer;->lambda$permissionResponse$3(Lcom/unity3d/player/PermissionRequest;[Ljava/lang/String;[I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda16 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda16)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda16;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda16;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda16;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$Wbvb1WQPWd0oeiD808rTch91YCQ(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda17 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda17)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda17;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda17;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda17;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$f5qZUSGehWLxA2jEjT_-ZSn8VKM(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda18 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda18)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda18;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$DYbk02x2m2DOpvaIOR-IHuBU3Ws(Lcom/unity3d/player/UnityPlayer;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda2 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda2)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda2;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda2;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda2;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$4OYD2E1GzKFcIaX4rPyHSOvVf3Y(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda3 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda3)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda3;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda3;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final onClick(Landroid/content/DialogInterface;I)V
    .registers 3

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda3;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0, p1, p2}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$TZpFv3hJZECw3i4WwkFwWsiMHfA(Lcom/unity3d/player/UnityPlayer;Landroid/content/DialogInterface;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda4 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda4)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda4;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda4;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda4;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$kA2j2UpxJkR_8qsFB-nezpzthAI(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda5 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda5)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:Landroid/view/WindowInsets;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;Landroid/view/WindowInsets;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;->f$1:Landroid/view/WindowInsets;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda5;->f$1:Landroid/view/WindowInsets;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$iwR7vBiQ-QoVDNssTRGEUqzc47Q(Lcom/unity3d/player/UnityPlayer;Landroid/view/WindowInsets;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda6 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda6)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda6;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Lcom/unity3d/player/N;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda6;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final a()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda6;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$z8ub_Hg3y0f56A1WPuTJYqZoUDo(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda7 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda7)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda7;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda7;->f$0:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda7;->f$0:Lcom/unity3d/player/UnityPlayer;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$oPvAdEjbTS1qBzDkhBGLHq_Go9o(Lcom/unity3d/player/UnityPlayer;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda8 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda8)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda8;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$OqdB31406TkGxZSIR4faBWAOfyY(Lcom/unity3d/player/UnityPlayer;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda9 (com.unity3d.player.UnityPlayer$$ExternalSyntheticLambda9)
.class public final synthetic Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayer;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayer;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;->f$0:Lcom/unity3d/player/UnityPlayer;

    iput p2, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;->f$0:Lcom/unity3d/player/UnityPlayer;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer$$ExternalSyntheticLambda9;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayer;->$r8$lambda$ZPnqIUJjual7mf694CohAHOOiPc(Lcom/unity3d/player/UnityPlayer;I)V

    return-void
.end method
