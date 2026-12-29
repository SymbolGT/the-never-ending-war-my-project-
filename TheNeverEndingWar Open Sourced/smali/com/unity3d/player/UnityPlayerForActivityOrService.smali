###### Class com.unity3d.player.UnityPlayerForActivityOrService (com.unity3d.player.UnityPlayerForActivityOrService)
.class public Lcom/unity3d/player/UnityPlayerForActivityOrService;
.super Lcom/unity3d/player/UnityPlayer;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;,
        Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;
    }
.end annotation


# instance fields
.field private mMainDisplayOverride:Z

.field private mOnHandleFocusListener:Lcom/unity3d/player/a/v;

.field private mProcessKillRequested:Z

.field private mSoftInput:Lcom/unity3d/player/a/o;

.field private mSoftInputTimeoutMilliSeconds:J

.field private m_IsNoWindowMode:I

.field private m_MainThread:Lcom/unity3d/player/F;


# direct methods
.method public static synthetic $r8$lambda$0UKY2QtERNYHwKEPP774qziVnVU(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$setHideInputField$11(Z)V

    return-void
.end method

.method public static synthetic $r8$lambda$EQ3ZsvgZoKl_CBQoKH67XaevU2I(Lcom/unity3d/player/UnityPlayerForActivityOrService;Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V
    .registers 13

    invoke-direct/range {p0 .. p12}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$showSoftInput$8(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V

    return-void
.end method

.method public static synthetic $r8$lambda$FFgAxEXMcxlmIl-GahXzA7R_RdY(Lcom/unity3d/player/UnityPlayerForActivityOrService;F)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$setMainSurfaceViewAspectRatio$6(F)V

    return-void
.end method

.method public static synthetic $r8$lambda$FfTOm9rb9_Nlh2kTYol7j1M413Q(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$showSoftInput$7()V

    return-void
.end method

.method public static synthetic $r8$lambda$GHlSZWsOimyg3u4Qd9yYof1NszA(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$sendSurfaceChangedEvent$1()V

    return-void
.end method

.method public static synthetic $r8$lambda$Gza7vEtfgQfbNhGp9O4G0qjtQMo(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$reportSoftInputIsVisible$16(Z)V

    return-void
.end method

.method public static synthetic $r8$lambda$JnYq6eL9uNHiC6myzp3WJRIk-CU(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$setSoftInputStr$9(Ljava/lang/String;)V

    return-void
.end method

.method public static synthetic $r8$lambda$N28N7AyjJ-T2o_txawCZeLAGyeY(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$hidePreservedContent$5()V

    return-void
.end method

.method public static synthetic $r8$lambda$NK7VBOKntLpZqsbinezlzoLwXY8(Lcom/unity3d/player/UnityPlayerForActivityOrService;ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V
    .registers 4

    invoke-direct {p0, p1, p2, p3}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$updateDisplayInternal$2(ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

.method public static synthetic $r8$lambda$TwW-VQPxsgmgyjuhA6BamYReC9o(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$displayChanged$3()V

    return-void
.end method

.method public static synthetic $r8$lambda$WtiYII_B2cUm8KjX4AUZPvQKFXo(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$setCharacterLimit$10(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$XdSv0qjmNVHqXO025hScnOiyrv8(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$pauseUnity$18(Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

.method public static synthetic $r8$lambda$Y6rsWXpWQT3_HJLaFp0BT4YEnhE(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$resumeUnity$4()V

    return-void
.end method

.method public static synthetic $r8$lambda$YiVr2a36WZuVKJkJ6gWHzG2ztIs(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V
    .registers 3

    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$setSelection$12(II)V

    return-void
.end method

.method public static synthetic $r8$lambda$_RlZ7jdRa1bJhpSkaVAUglMuKyY(Lcom/unity3d/player/UnityPlayerForActivityOrService;Landroid/content/res/Configuration;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$configurationChanged$0(Landroid/content/res/Configuration;)V

    return-void
.end method

.method public static synthetic $r8$lambda$afjy9U8HzBhi47RZrlHsAvewSH0(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$queueDestroy$17()V

    return-void
.end method

.method public static synthetic $r8$lambda$byhMEf4dfsBVTvteOkXthGCOZkI(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V
    .registers 3

    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$reportSoftInputSelection$14(II)V

    return-void
.end method

.method public static synthetic $r8$lambda$fGc9OpYrEpHHj3DQQhWr8m2y3VY(Lcom/unity3d/player/UnityPlayerForActivityOrService;ZLjava/lang/String;I)V
    .registers 4

    invoke-direct {p0, p1, p2, p3}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$reportSoftInputStr$13(ZLjava/lang/String;I)V

    return-void
.end method

.method public static synthetic $r8$lambda$sNy8BSZcg1QkIkKPCZyiT9fT_0w(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$reportSoftInputFieldHeight$15(I)V

    return-void
.end method

.method public static synthetic $r8$lambda$vG1tk1EK8UpQUuiPZjAje_MqLH4(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V
    .registers 2

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->lambda$pauseUnity$19(Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

.method static bridge synthetic -$$Nest$fgetmSoftInput(Lcom/unity3d/player/UnityPlayerForActivityOrService;)Lcom/unity3d/player/a/o;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$mdismissSoftInput(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->dismissSoftInput()V

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .registers 5

    .line 112
    new-instance v0, Lcom/unity3d/player/a/b;

    invoke-direct {v0}, Lcom/unity3d/player/a/b;-><init>()V

    const/4 v1, 0x0

    const-string v2, ""

    invoke-direct {p0, p1, v1, v2, v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;-><init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;Ljava/lang/String;Lcom/unity3d/player/a/b;)V

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;)V
    .registers 5

    .line 117
    new-instance v0, Lcom/unity3d/player/a/b;

    invoke-direct {v0}, Lcom/unity3d/player/a/b;-><init>()V

    const-string v1, ""

    invoke-direct {p0, p1, p2, v1, v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;-><init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;Ljava/lang/String;Lcom/unity3d/player/a/b;)V

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;Ljava/lang/String;)V
    .registers 5

    .line 122
    new-instance v0, Lcom/unity3d/player/a/b;

    invoke-direct {v0}, Lcom/unity3d/player/a/b;-><init>()V

    invoke-direct {p0, p1, p2, p3, v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;-><init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;Ljava/lang/String;Lcom/unity3d/player/a/b;)V

    return-void
.end method

.method constructor <init>(Landroid/content/Context;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;Ljava/lang/String;Lcom/unity3d/player/a/b;)V
    .registers 8

    .line 127
    sget-object v0, Lcom/unity3d/player/a/l;->b:Lcom/unity3d/player/a/l;

    invoke-direct {p0, p1, v0, p2}, Lcom/unity3d/player/UnityPlayer;-><init>(Landroid/content/Context;Lcom/unity3d/player/a/l;Lcom/unity3d/player/IUnityPlayerLifecycleEvents;)V

    .line 102
    new-instance p2, Lcom/unity3d/player/F;

    invoke-direct {p2, p0}, Lcom/unity3d/player/F;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    const/4 v0, 0x0

    .line 103
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mMainDisplayOverride:Z

    const/4 v0, 0x0

    .line 104
    iput-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    const/4 v1, -0x1

    .line 105
    iput v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_IsNoWindowMode:I

    const/4 v1, 0x1

    .line 106
    iput-boolean v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mProcessKillRequested:Z

    const-wide/16 v1, 0x3e8

    .line 107
    iput-wide v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInputTimeoutMilliSeconds:J

    .line 128
    invoke-virtual {p2}, Ljava/lang/Thread;->start()V

    .line 131
    iget-boolean p2, p4, Lcom/unity3d/player/a/b;->a:Z

    if-eqz p2, :cond_28

    .line 132
    new-instance v0, Lcom/unity3d/player/a/m;

    invoke-direct {v0, p1, p0}, Lcom/unity3d/player/a/m;-><init>(Landroid/content/Context;Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    .line 135
    :cond_28
    invoke-virtual {p0, v0, p3}, Lcom/unity3d/player/UnityPlayer;->initialize(Landroid/widget/FrameLayout;Ljava/lang/String;)V

    .line 137
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    .line 153
    :try_start_30
    iget-object p0, p0, Lcom/unity3d/player/F;->b:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {p0}, Ljava/util/concurrent/CountDownLatch;->await()V
    :try_end_35
    .catch Ljava/lang/InterruptedException; {:try_start_30 .. :try_end_35} :catch_36

    return-void

    :catch_36
    move-exception p0

    .line 155
    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "UnityMainThread was interrupted:"

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const/4 p1, 0x6

    invoke-static {p1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method private dismissSoftInput()V
    .registers 2

    .line 377
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz v0, :cond_a

    .line 379
    invoke-interface {v0}, Lcom/unity3d/player/a/o;->hide()V

    .line 380
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeReportKeyboardConfigChanged()V

    :cond_a
    return-void
.end method

.method private getSoftInputTimeout()J
    .registers 5

    .line 369
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v0

    const-string v1, "animator_duration_scale"

    const/4 v2, 0x0

    invoke-static {v0, v1, v2}, Landroid/provider/Settings$System;->getFloat(Landroid/content/ContentResolver;Ljava/lang/String;F)F

    move-result v0

    const/high16 v1, 0x3f800000    # 1.0f

    invoke-static {v1, v0}, Ljava/lang/Math;->max(FF)F

    move-result v0

    float-to-double v0, v0

    .line 370
    iget-wide v2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInputTimeoutMilliSeconds:J

    long-to-double v2, v2

    mul-double/2addr v2, v0

    invoke-static {v2, v3}, Ljava/lang/Math;->round(D)J

    move-result-wide v0

    return-wide v0
.end method

.method private isMainWindow(I)Z
    .registers 2

    .line 220
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->nativeGetMainWindowIndex()I

    move-result p0

    if-ne p1, p0, :cond_8

    const/4 p0, 0x1

    return p0

    :cond_8
    const/4 p0, 0x0

    return p0
.end method

.method private synthetic lambda$configurationChanged$0(Landroid/content/res/Configuration;)V
    .registers 2

    .line 154
    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeConfigurationChanged(Landroid/content/res/Configuration;)V

    return-void
.end method

.method private synthetic lambda$displayChanged$3()V
    .registers 2

    .line 229
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mMainDisplayOverride:Z

    if-eqz v0, :cond_10

    .line 231
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    return-void

    .line 236
    :cond_10
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    if-nez v0, :cond_26

    .line 237
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->addView(Landroid/view/View;)V

    return-void

    :cond_26
    const/4 p0, 0x5

    .line 239
    const-string v0, "Couldn\'t add view, because it\'s already assigned to another parent"

    invoke-static {p0, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method private lambda$hidePreservedContent$5()V
    .registers 4

    .line 290
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    if-eqz p0, :cond_22

    .line 135
    iget-object v0, p0, Lcom/unity3d/player/C;->c:Lcom/unity3d/player/a/z;

    iget-object v1, p0, Lcom/unity3d/player/C;->b:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-virtual {v1}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v1

    .line 121
    iget-object v2, v0, Lcom/unity3d/player/a/z;->b:Lcom/unity3d/player/a/y;

    if-eqz v2, :cond_1d

    .line 123
    invoke-virtual {v2}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v2

    if-eqz v2, :cond_1d

    .line 125
    iget-object v0, v0, Lcom/unity3d/player/a/z;->b:Lcom/unity3d/player/a/y;

    invoke-virtual {v1, v0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    .line 136
    :cond_1d
    iget-object p0, p0, Lcom/unity3d/player/C;->c:Lcom/unity3d/player/a/z;

    const/4 v0, 0x0

    .line 104
    iput-object v0, p0, Lcom/unity3d/player/a/z;->b:Lcom/unity3d/player/a/y;

    :cond_22
    return-void
.end method

.method private synthetic lambda$pauseUnity$18(Ljava/util/concurrent/Semaphore;)V
    .registers 2

    .line 570
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->shutdown()V

    invoke-virtual {p1}, Ljava/util/concurrent/Semaphore;->release()V

    return-void
.end method

.method private synthetic lambda$pauseUnity$19(Ljava/util/concurrent/Semaphore;)V
    .registers 3

    .line 573
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativePause()Z

    move-result v0

    if-eqz v0, :cond_f

    const/4 v0, 0x1

    .line 575
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->mQuitting:Z

    .line 576
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->shutdown()V

    .line 577
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->queueDestroy()V

    .line 579
    :cond_f
    invoke-virtual {p1}, Ljava/util/concurrent/Semaphore;->release()V

    return-void
.end method

.method private synthetic lambda$queueDestroy$17()V
    .registers 1

    .line 551
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->destroy()V

    return-void
.end method

.method private synthetic lambda$reportSoftInputFieldHeight$15(I)V
    .registers 2

    .line 507
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSetInputFieldHeight(I)V

    return-void
.end method

.method private synthetic lambda$reportSoftInputIsVisible$16(Z)V
    .registers 2

    .line 512
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSetKeyboardIsVisible(Z)V

    return-void
.end method

.method private synthetic lambda$reportSoftInputSelection$14(II)V
    .registers 3

    .line 502
    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSetInputSelection(II)V

    return-void
.end method

.method private synthetic lambda$reportSoftInputStr$13(ZLjava/lang/String;I)V
    .registers 4

    if-eqz p1, :cond_6

    .line 488
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSoftInputCanceled()V

    goto :goto_b

    :cond_6
    if-eqz p2, :cond_b

    .line 492
    invoke-direct {p0, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSetInputString(Ljava/lang/String;)V

    :cond_b
    :goto_b
    const/4 p1, 0x1

    if-ne p3, p1, :cond_11

    .line 496
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSoftInputClosed()V

    :cond_11
    return-void
.end method

.method private synthetic lambda$resumeUnity$4()V
    .registers 1

    .line 276
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeResume()V

    return-void
.end method

.method private synthetic lambda$sendSurfaceChangedEvent$1()V
    .registers 1

    .line 162
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSendSurfaceChangedEvent()V

    return-void
.end method

.method private synthetic lambda$setCharacterLimit$10(I)V
    .registers 2

    .line 459
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz p0, :cond_7

    .line 460
    invoke-interface {p0, p1}, Lcom/unity3d/player/a/o;->setCharacterLimit(I)V

    :cond_7
    return-void
.end method

.method private synthetic lambda$setHideInputField$11(Z)V
    .registers 2

    .line 467
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz p0, :cond_7

    .line 468
    invoke-interface {p0, p1}, Lcom/unity3d/player/a/o;->setHideInputField(Z)V

    :cond_7
    return-void
.end method

.method private lambda$setMainSurfaceViewAspectRatio$6(F)V
    .registers 4

    .line 305
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    if-eqz p0, :cond_21

    .line 125
    iget-object p0, p0, Lcom/unity3d/player/C;->a:Lcom/unity3d/player/a/d;

    .line 23
    iput p1, p0, Lcom/unity3d/player/a/d;->a:F

    .line 24
    invoke-virtual {p0}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    const/4 v1, 0x0

    cmpg-float p1, p1, v1

    if-gtz p1, :cond_19

    const/4 p1, -0x1

    .line 27
    iput p1, v0, Landroid/view/ViewGroup$LayoutParams;->width:I

    .line 28
    iput p1, v0, Landroid/view/ViewGroup$LayoutParams;->height:I

    goto :goto_1e

    :cond_19
    const/4 p1, -0x2

    .line 32
    iput p1, v0, Landroid/view/ViewGroup$LayoutParams;->width:I

    .line 33
    iput p1, v0, Landroid/view/ViewGroup$LayoutParams;->height:I

    .line 35
    :goto_1e
    invoke-virtual {p0, v0}, Landroid/view/View;->setLayoutParams(Landroid/view/ViewGroup$LayoutParams;)V

    :cond_21
    return-void
.end method

.method private synthetic lambda$setSelection$12(II)V
    .registers 3

    .line 475
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz p0, :cond_7

    .line 476
    invoke-interface {p0, p1, p2}, Lcom/unity3d/player/a/o;->setSelection(II)V

    :cond_7
    return-void
.end method

.method private synthetic lambda$setSoftInputStr$9(Ljava/lang/String;)V
    .registers 2

    .line 451
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz p0, :cond_9

    if-eqz p1, :cond_9

    .line 452
    invoke-interface {p0, p1}, Lcom/unity3d/player/a/o;->setText(Ljava/lang/String;)V

    :cond_9
    return-void
.end method

.method private synthetic lambda$showSoftInput$7()V
    .registers 4

    .line 339
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeSoftInputLostFocus()V

    const/4 v0, 0x1

    const/4 v1, 0x0

    const/4 v2, 0x0

    .line 340
    invoke-virtual {p0, v2, v0, v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->reportSoftInputStr(Ljava/lang/String;IZ)V

    return-void
.end method

.method private lambda$showSoftInput$8(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V
    .registers 30

    move-object/from16 v0, p0

    move-object/from16 v1, p1

    .line 332
    const-string v2, "Exception when opening Softinput "

    const/4 v3, 0x6

    :try_start_7
    iget-object v4, v0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz v4, :cond_e

    .line 334
    invoke-direct {v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->dismissSoftInput()V

    .line 336
    :cond_e
    invoke-static {}, Lcom/unity3d/player/SoftInputProvider;->a()I

    move-result v4

    iget-object v5, v0, Lcom/unity3d/player/UnityPlayer;->mContext:Landroid/content/Context;

    .line 42
    invoke-static {v4}, Lcom/unity3d/player/a/h;->a(I)I

    move-result v4

    const/4 v6, 0x2

    if-eq v4, v6, :cond_2b

    const/4 v6, 0x3

    if-eq v4, v6, :cond_24

    .line 51
    new-instance v4, Lcom/unity3d/player/z;

    invoke-direct {v4, v5, v1}, Lcom/unity3d/player/z;-><init>(Landroid/content/Context;Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    goto :goto_30

    .line 48
    :cond_24
    const-string v1, "When using URS, all soft input events are forwarded to the client. This code path should not be used."

    invoke-static {v3, v1}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    const/4 v4, 0x0

    goto :goto_30

    .line 45
    :cond_2b
    new-instance v4, Lcom/unity3d/player/x;

    invoke-direct {v4, v5, v1}, Lcom/unity3d/player/x;-><init>(Landroid/content/Context;Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    :goto_30
    move-object v6, v4

    .line 336
    iput-object v6, v0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    move-object/from16 v7, p2

    move/from16 v8, p3

    move/from16 v9, p4

    move/from16 v10, p5

    move/from16 v11, p6

    move/from16 v12, p7

    move-object/from16 v13, p8

    move/from16 v14, p9

    move/from16 v15, p10

    move/from16 v16, p11

    .line 337
    invoke-interface/range {v6 .. v16}, Lcom/unity3d/player/a/o;->a(Ljava/lang/String;IZZZZLjava/lang/String;IZZ)V

    .line 338
    iget-object v1, v0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    new-instance v4, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda7;

    invoke-direct {v4, v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda7;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-interface {v1, v4}, Lcom/unity3d/player/a/o;->a(Lcom/unity3d/player/a/w;)V

    .line 342
    iget-object v1, v0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    invoke-interface {v1}, Lcom/unity3d/player/a/o;->a()V

    .line 343
    invoke-direct {v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeReportKeyboardConfigChanged()V
    :try_end_5c
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_5c} :catch_62
    .catchall {:try_start_7 .. :try_end_5c} :catchall_60

    .line 351
    invoke-virtual/range {p12 .. p12}, Ljava/util/concurrent/Semaphore;->release()V

    return-void

    :catchall_60
    move-exception v0

    goto :goto_76

    :catch_62
    move-exception v0

    .line 347
    :try_start_63
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v3, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_72
    .catchall {:try_start_63 .. :try_end_72} :catchall_60

    .line 351
    invoke-virtual/range {p12 .. p12}, Ljava/util/concurrent/Semaphore;->release()V

    return-void

    :goto_76
    invoke-virtual/range {p12 .. p12}, Ljava/util/concurrent/Semaphore;->release()V

    .line 352
    throw v0
.end method

.method private synthetic lambda$updateDisplayInternal$2(ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V
    .registers 4

    .line 182
    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeRecreateGfxState(ILandroid/view/Surface;)V

    .line 183
    invoke-virtual {p3}, Ljava/util/concurrent/Semaphore;->release()V

    return-void
.end method

.method private final native nativeDone()Z
.end method

.method private final native nativeGetNoWindowMode()Z
.end method

.method private final native nativeMemoryUsageChanged(I)V
.end method

.method private final native nativePause()Z
.end method

.method private final native nativeRecreateGfxState(ILandroid/view/Surface;)V
.end method

.method private final native nativeReportKeyboardConfigChanged()V
.end method

.method private final native nativeResume()V
.end method

.method private final native nativeSendSurfaceChangedEvent()V
.end method

.method private final native nativeSetInputFieldHeight(I)V
.end method

.method private final native nativeSetInputSelection(II)V
.end method

.method private final native nativeSetInputString(Ljava/lang/String;)V
.end method

.method private final native nativeSetKeyboardIsVisible(Z)V
.end method

.method private final native nativeSoftInputCanceled()V
.end method

.method private final native nativeSoftInputClosed()V
.end method

.method private final native nativeSoftInputLostFocus()V
.end method

.method private queueDestroy()V
    .registers 3

    const/4 v0, 0x4

    .line 549
    const-string v1, "Queue Destroy"

    invoke-static {v0, v1}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    .line 551
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda19;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda19;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method private raiseFocusListener(Z)V
    .registers 2

    .line 248
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mOnHandleFocusListener:Lcom/unity3d/player/a/v;

    if-eqz p0, :cond_7

    .line 249
    invoke-interface {p0, p1}, Lcom/unity3d/player/a/v;->a(Z)V

    :cond_7
    return-void
.end method

.method private updateDisplayInternal(ILandroid/view/Surface;)Z
    .registers 9

    .line 176
    const-string v0, "Timeout ("

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isNativeInitialized()Z

    move-result v1

    const/4 v2, 0x0

    if-nez v1, :cond_a

    return v2

    .line 179
    :cond_a
    new-instance v1, Ljava/util/concurrent/Semaphore;

    invoke-direct {v1, v2}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    .line 181
    new-instance v2, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;

    invoke-direct {v2, p0, p1, p2, v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V

    .line 188
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->isMainWindow(I)Z

    move-result p1

    if-eqz p1, :cond_4a

    .line 193
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    const/16 v3, 0x8dd

    if-nez p2, :cond_35

    .line 188
    sget-object v4, Lcom/unity3d/player/E;->d:Lcom/unity3d/player/E;

    .line 205
    iget-object v5, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {v5, v3, v4}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object v3

    invoke-virtual {v3}, Landroid/os/Message;->sendToTarget()V

    .line 189
    iget-object p0, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {p0, v2}, Landroid/os/Message;->obtain(Landroid/os/Handler;Ljava/lang/Runnable;)Landroid/os/Message;

    move-result-object p0

    invoke-virtual {p0}, Landroid/os/Message;->sendToTarget()V

    goto :goto_4d

    .line 194
    :cond_35
    iget-object v4, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {v4, v2}, Landroid/os/Message;->obtain(Landroid/os/Handler;Ljava/lang/Runnable;)Landroid/os/Message;

    move-result-object v2

    invoke-virtual {v2}, Landroid/os/Message;->sendToTarget()V

    .line 195
    sget-object v2, Lcom/unity3d/player/E;->e:Lcom/unity3d/player/E;

    .line 205
    iget-object p0, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {p0, v3, v2}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object p0

    invoke-virtual {p0}, Landroid/os/Message;->sendToTarget()V

    goto :goto_4d

    .line 197
    :cond_4a
    invoke-interface {v2}, Ljava/lang/Runnable;->run()V

    :goto_4d
    if-eqz p1, :cond_7f

    if-nez p2, :cond_7f

    const/4 p0, 0x5

    .line 205
    :try_start_52
    sget-object p1, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->SurfaceDetach:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-virtual {p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->getTimeout()I

    move-result p2

    int-to-long v2, p2

    sget-object p2, Ljava/util/concurrent/TimeUnit;->MILLISECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v1, v2, v3, p2}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result p2

    if-nez p2, :cond_7f

    .line 207
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->getTimeout()I

    move-result p1

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p1, " ms) while trying detaching primary window."

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p0, p1}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_79
    .catch Ljava/lang/InterruptedException; {:try_start_52 .. :try_end_79} :catch_7a

    goto :goto_7f

    .line 212
    :catch_7a
    const-string p1, "UI thread got interrupted while trying to detach the primary window from the Unity Engine."

    invoke-static {p0, p1}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_7f
    :goto_7f
    const/4 p0, 0x1

    return p0
.end method


# virtual methods
.method cleanupResourcesForDestroy()V
    .registers 4

    .line 526
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    .line 161
    sget-object v1, Lcom/unity3d/player/E;->c:Lcom/unity3d/player/E;

    .line 205
    iget-object v0, v0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    const/16 v2, 0x8dd

    invoke-static {v0, v2, v1}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object v0

    invoke-virtual {v0}, Landroid/os/Message;->sendToTarget()V

    .line 530
    :try_start_f
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    sget-object v1, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Destroy:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-virtual {v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->getTimeout()I

    move-result v1

    int-to-long v1, v1

    invoke-virtual {v0, v1, v2}, Ljava/lang/Thread;->join(J)V
    :try_end_1b
    .catch Ljava/lang/InterruptedException; {:try_start_f .. :try_end_1b} :catch_1c

    goto :goto_21

    .line 534
    :catch_1c
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    invoke-virtual {v0}, Ljava/lang/Thread;->interrupt()V

    .line 19
    :goto_21
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v0, :cond_32

    .line 537
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-eqz v0, :cond_32

    .line 538
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/ViewGroup;->removeAllViews()V

    .line 540
    :cond_32
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mProcessKillRequested:Z

    if-eqz v0, :cond_3e

    .line 542
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_UnityPlayerLifecycleEvents:Lcom/unity3d/player/IUnityPlayerLifecycleEvents;

    invoke-interface {v0}, Lcom/unity3d/player/IUnityPlayerLifecycleEvents;->onUnityPlayerQuitted()V

    .line 543
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->kill()V

    :cond_3e
    return-void
.end method

.method public configurationChanged(Landroid/content/res/Configuration;)V
    .registers 3

    .line 148
    invoke-super {p0, p1}, Lcom/unity3d/player/UnityPlayer;->configurationChanged(Landroid/content/res/Configuration;)V

    .line 150
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isNativeInitialized()Z

    move-result v0

    if-nez v0, :cond_a

    return-void

    .line 153
    :cond_a
    new-instance v0, Landroid/content/res/Configuration;

    invoke-direct {v0, p1}, Landroid/content/res/Configuration;-><init>(Landroid/content/res/Configuration;)V

    .line 154
    new-instance p1, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;

    invoke-direct {p1, p0, v0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Landroid/content/res/Configuration;)V

    invoke-virtual {p0, p1}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public displayChanged(ILandroid/view/Surface;)Z
    .registers 4

    .line 225
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->isMainWindow(I)Z

    move-result v0

    if-eqz v0, :cond_1b

    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-eqz v0, :cond_1b

    if-eqz p2, :cond_10

    const/4 v0, 0x1

    goto :goto_11

    :cond_10
    const/4 v0, 0x0

    .line 227
    :goto_11
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mMainDisplayOverride:Z

    .line 228
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda6;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda6;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    .line 243
    :cond_1b
    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->updateDisplayInternal(ILandroid/view/Surface;)Z

    move-result p0

    return p0
.end method

.method getHaveAndroidWindowSupport()Z
    .registers 3

    .line 517
    iget v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_IsNoWindowMode:I

    const/4 v1, -0x1

    if-ne v0, v1, :cond_b

    .line 518
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeGetNoWindowMode()Z

    move-result v0

    iput v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_IsNoWindowMode:I

    .line 520
    :cond_b
    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_IsNoWindowMode:I

    const/4 v0, 0x1

    if-ne p0, v0, :cond_11

    return v0

    :cond_11
    const/4 p0, 0x0

    return p0
.end method

.method public bridge synthetic getSurfaceView()Landroid/view/SurfaceView;
    .registers 1

    .line 29
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getSurfaceView()Lcom/unity3d/player/a/d;

    move-result-object p0

    return-object p0
.end method

.method public getSurfaceView()Lcom/unity3d/player/a/d;
    .registers 1

    .line 632
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    if-nez p0, :cond_8

    const/4 p0, 0x0

    return-object p0

    .line 141
    :cond_8
    iget-object p0, p0, Lcom/unity3d/player/C;->a:Lcom/unity3d/player/a/d;

    return-object p0
.end method

.method public bridge synthetic getView()Landroid/view/View;
    .registers 1

    .line 29
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object p0

    return-object p0
.end method

.method public getView()Lcom/unity3d/player/C;
    .registers 1

    .line 624
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object p0

    if-nez p0, :cond_8

    const/4 p0, 0x0

    return-object p0

    .line 627
    :cond_8
    check-cast p0, Lcom/unity3d/player/a/m;

    .line 23
    iget-object p0, p0, Lcom/unity3d/player/a/m;->b:Lcom/unity3d/player/C;

    return-object p0
.end method

.method getViewForPadding()Landroid/view/View;
    .registers 4

    .line 640
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getView()Lcom/unity3d/player/C;

    move-result-object v0

    .line 130
    iget-object v1, v0, Lcom/unity3d/player/C;->a:Lcom/unity3d/player/a/d;

    if-eqz v1, :cond_10

    .line 67
    iget v1, v1, Lcom/unity3d/player/a/d;->a:F

    const/4 v2, 0x0

    cmpl-float v1, v1, v2

    if-lez v1, :cond_10

    return-object v0

    .line 641
    :cond_10
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object p0

    return-object p0
.end method

.method handleFocus(Z)Z
    .registers 5

    .line 256
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    .line 57
    iget-boolean v0, v0, Lcom/unity3d/player/a/I;->d:Z

    if-eqz v0, :cond_2a

    .line 256
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-eqz v0, :cond_11

    invoke-interface {v0}, Lcom/unity3d/player/a/o;->isConsumeOutsideTouchesEnabled()Z

    move-result v0

    if-nez v0, :cond_11

    goto :goto_2a

    .line 265
    :cond_11
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    const/16 v1, 0x8dd

    if-eqz p1, :cond_1a

    .line 177
    sget-object v2, Lcom/unity3d/player/E;->g:Lcom/unity3d/player/E;

    goto :goto_1c

    .line 182
    :cond_1a
    sget-object v2, Lcom/unity3d/player/E;->f:Lcom/unity3d/player/E;

    .line 205
    :goto_1c
    iget-object v0, v0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {v0, v1, v2}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object v0

    invoke-virtual {v0}, Landroid/os/Message;->sendToTarget()V

    .line 267
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->raiseFocusListener(Z)V

    const/4 p0, 0x1

    return p0

    .line 258
    :cond_2a
    :goto_2a
    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->raiseFocusListener(Z)V

    const/4 p0, 0x0

    return p0
.end method

.method hidePreservedContent()V
    .registers 2

    .line 286
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-nez v0, :cond_7

    return-void

    .line 288
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda11;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda11;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected hideSoftInput()V
    .registers 8

    .line 391
    const-string v0, "Timeout ("

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    if-nez v1, :cond_7

    return-void

    :cond_7
    const/4 v1, 0x0

    .line 393
    invoke-virtual {p0, v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->reportSoftInputIsVisible(Z)V

    .line 395
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v2

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v3

    invoke-virtual {v3}, Landroid/os/Looper;->getThread()Ljava/lang/Thread;

    move-result-object v3

    if-ne v2, v3, :cond_20

    .line 397
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->dismissSoftInput()V

    .line 398
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->resetSoftInput()V

    return-void

    .line 401
    :cond_20
    new-instance v2, Ljava/util/concurrent/Semaphore;

    invoke-direct {v2, v1}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    .line 403
    new-instance v1, Lcom/unity3d/player/J;

    invoke-direct {v1, p0, v2, p0}, Lcom/unity3d/player/J;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-virtual {p0, v1}, Lcom/unity3d/player/UnityPlayer;->postOnUiThread(Ljava/lang/Runnable;)V

    const/4 v1, 0x6

    const/4 v3, 0x0

    .line 433
    :try_start_2f
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getSoftInputTimeout()J

    move-result-wide v4

    sget-object v6, Ljava/util/concurrent/TimeUnit;->MILLISECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v2, v4, v5, v6}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v2

    if-nez v2, :cond_53

    .line 435
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getSoftInputTimeout()J

    move-result-wide v4

    invoke-virtual {v2, v4, v5}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string v0, " ms) while waiting softinput hiding operation."

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_53
    .catch Ljava/lang/InterruptedException; {:try_start_2f .. :try_end_53} :catch_58
    .catchall {:try_start_2f .. :try_end_53} :catchall_56

    .line 444
    :cond_53
    iput-object v3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    return-void

    :catchall_56
    move-exception v0

    goto :goto_60

    .line 440
    :catch_58
    :try_start_58
    const-string v0, "UI thread got interrupted while waiting softinput hiding operation."

    invoke-static {v1, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_5d
    .catchall {:try_start_58 .. :try_end_5d} :catchall_56

    .line 444
    iput-object v3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    return-void

    :goto_60
    iput-object v3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    .line 445
    throw v0
.end method

.method final native nativeConfigurationChanged(Landroid/content/res/Configuration;)V
.end method

.method final native nativeFocusChanged(Z)V
.end method

.method final native nativeOrientationChanged(II)V
.end method

.method final native nativeRender()Z
.end method

.method onOrientationChanged(II)V
    .registers 3

    .line 618
    iget-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    iget p0, p0, Lcom/unity3d/player/UnityPlayer;->mNaturalOrientation:I

    .line 210
    iput p0, p1, Lcom/unity3d/player/F;->h:I

    .line 211
    iput p2, p1, Lcom/unity3d/player/F;->i:I

    .line 212
    sget-object p0, Lcom/unity3d/player/E;->i:Lcom/unity3d/player/E;

    .line 205
    iget-object p1, p1, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    const/16 p2, 0x8dd

    invoke-static {p1, p2, p0}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object p0

    invoke-virtual {p0}, Landroid/os/Message;->sendToTarget()V

    return-void
.end method

.method public onTrimMemory(Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;)V
    .registers 3

    .line 19
    sget-boolean v0, Lcom/unity3d/player/a/I;->f:Z

    if-nez v0, :cond_5

    return-void

    .line 605
    :cond_5
    iget p1, p1, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->value:I

    invoke-direct {p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeMemoryUsageChanged(I)V

    return-void
.end method

.method pauseUnity()V
    .registers 9

    .line 557
    const-string v0, "Timeout ("

    invoke-super {p0}, Lcom/unity3d/player/UnityPlayer;->pauseUnity()V

    const/4 v1, 0x0

    const/4 v2, 0x1

    .line 559
    invoke-virtual {p0, v1, v2, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->reportSoftInputStr(Ljava/lang/String;IZ)V

    .line 561
    iget-object v1, p0, Lcom/unity3d/player/UnityPlayer;->mState:Lcom/unity3d/player/a/I;

    const/4 v3, 0x0

    .line 62
    iput-boolean v3, v1, Lcom/unity3d/player/a/I;->b:Z

    .line 42
    iput-boolean v2, v1, Lcom/unity3d/player/a/I;->c:Z

    .line 19
    sget-boolean v1, Lcom/unity3d/player/a/I;->f:Z

    if-eqz v1, :cond_71

    .line 566
    new-instance v1, Ljava/util/concurrent/Semaphore;

    invoke-direct {v1, v3}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    .line 569
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isFinishing()Z

    move-result v2

    if-eqz v2, :cond_26

    .line 570
    new-instance v2, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;

    invoke-direct {v2, p0, v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V

    goto :goto_2b

    .line 572
    :cond_26
    new-instance v2, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;

    invoke-direct {v2, p0, v1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V

    .line 582
    :goto_2b
    iget-object v4, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    .line 171
    sget-object v5, Lcom/unity3d/player/E;->a:Lcom/unity3d/player/E;

    .line 205
    iget-object v6, v4, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    const/16 v7, 0x8dd

    invoke-static {v6, v7, v5}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object v5

    invoke-virtual {v5}, Landroid/os/Message;->sendToTarget()V

    .line 172
    iget-object v4, v4, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {v4, v2}, Landroid/os/Message;->obtain(Landroid/os/Handler;Ljava/lang/Runnable;)Landroid/os/Message;

    move-result-object v2

    invoke-virtual {v2}, Landroid/os/Message;->sendToTarget()V

    const/4 v2, 0x5

    .line 586
    :try_start_44
    sget-object v4, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Pause:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-virtual {v4}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->getTimeout()I

    move-result v5

    int-to-long v5, v5

    sget-object v7, Ljava/util/concurrent/TimeUnit;->MILLISECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v1, v5, v6, v7}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v1

    if-nez v1, :cond_71

    .line 588
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v4}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->getTimeout()I

    move-result v0

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v0, " ms) while trying to pause the Unity Engine."

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_6b
    .catch Ljava/lang/InterruptedException; {:try_start_44 .. :try_end_6b} :catch_6c

    goto :goto_71

    .line 593
    :catch_6c
    const-string v0, "UI thread got interrupted while trying to pause the Unity Engine."

    invoke-static {v2, v0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    .line 597
    :cond_71
    :goto_71
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayer;->m_AddPhoneCallListener:Z

    if-eqz v0, :cond_7c

    .line 598
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayer;->m_TelephonyManager:Landroid/telephony/TelephonyManager;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayer;->m_PhoneCallListener:Lcom/unity3d/player/UnityPlayer$a;

    invoke-virtual {v0, p0, v3}, Landroid/telephony/TelephonyManager;->listen(Landroid/telephony/PhoneStateListener;I)V

    :cond_7c
    return-void
.end method

.method protected reportSoftInputFieldHeight(I)V
    .registers 3

    .line 507
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected reportSoftInputIsVisible(Z)V
    .registers 3

    .line 512
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected reportSoftInputSelection(II)V
    .registers 4

    .line 502
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;

    invoke-direct {v0, p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected reportSoftInputStr(Ljava/lang/String;IZ)V
    .registers 5

    const/4 v0, 0x1

    if-ne p2, v0, :cond_6

    .line 483
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->hideSoftInput()V

    .line 485
    :cond_6
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;

    invoke-direct {v0, p0, p3, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;ZLjava/lang/String;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThreadIfRunning(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected resetSoftInput()V
    .registers 2

    const/4 v0, 0x0

    .line 386
    iput-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mSoftInput:Lcom/unity3d/player/a/o;

    return-void
.end method

.method resumeUnity()V
    .registers 3

    .line 274
    invoke-super {p0}, Lcom/unity3d/player/UnityPlayer;->resumeUnity()V

    .line 276
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda18;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda18;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->invokeOnMainThread(Ljava/lang/Runnable;)V

    .line 278
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    .line 166
    sget-object v0, Lcom/unity3d/player/E;->b:Lcom/unity3d/player/E;

    .line 205
    iget-object p0, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    const/16 v1, 0x8dd

    invoke-static {p0, v1, v0}, Landroid/os/Message;->obtain(Landroid/os/Handler;ILjava/lang/Object;)Landroid/os/Message;

    move-result-object p0

    invoke-virtual {p0}, Landroid/os/Message;->sendToTarget()V

    return-void
.end method

.method public runningOnMainThread()Z
    .registers 2

    .line 316
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    if-ne v0, p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

.method sendSurfaceChangedEvent()V
    .registers 2

    .line 159
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->isNativeInitialized()Z

    move-result v0

    if-nez v0, :cond_7

    return-void

    .line 162
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda2;

    invoke-direct {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda2;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    .line 164
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->m_MainThread:Lcom/unity3d/player/F;

    .line 200
    iget-object p0, p0, Lcom/unity3d/player/F;->c:Landroid/os/Handler;

    invoke-static {p0, v0}, Landroid/os/Message;->obtain(Landroid/os/Handler;Ljava/lang/Runnable;)Landroid/os/Message;

    move-result-object p0

    invoke-virtual {p0}, Landroid/os/Message;->sendToTarget()V

    return-void
.end method

.method protected setCharacterLimit(I)V
    .registers 3

    .line 458
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected setHideInputField(Z)V
    .registers 3

    .line 466
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public setMainSurfaceViewAspectRatio(F)V
    .registers 3

    .line 301
    invoke-virtual {p0}, Lcom/unity3d/player/UnityPlayer;->getFrameLayout()Landroid/widget/FrameLayout;

    move-result-object v0

    if-nez v0, :cond_7

    return-void

    .line 303
    :cond_7
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;F)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public setOnHandleFocusListener(Lcom/unity3d/player/a/v;)V
    .registers 2

    .line 142
    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mOnHandleFocusListener:Lcom/unity3d/player/a/v;

    return-void
.end method

.method protected setSelection(II)V
    .registers 4

    .line 474
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;

    invoke-direct {v0, p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected setSoftInputStr(Ljava/lang/String;)V
    .registers 3

    .line 450
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;

    invoke-direct {v0, p0, p1}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/UnityPlayer;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method protected showSoftInput(Ljava/lang/String;IZZZZLjava/lang/String;IZZ)V
    .registers 26

    .line 328
    const-string v0, "Timeout ("

    new-instance v14, Ljava/util/concurrent/Semaphore;

    const/4 v1, 0x0

    invoke-direct {v14, v1}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    .line 329
    new-instance v1, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;

    move-object v3, p0

    move-object v2, p0

    move-object/from16 v4, p1

    move/from16 v5, p2

    move/from16 v6, p3

    move/from16 v7, p4

    move/from16 v8, p5

    move/from16 v9, p6

    move-object/from16 v10, p7

    move/from16 v11, p8

    move/from16 v12, p9

    move/from16 v13, p10

    invoke-direct/range {v1 .. v14}, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;-><init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V

    invoke-virtual {p0, v1}, Lcom/unity3d/player/UnityPlayer;->postOnUiThread(Ljava/lang/Runnable;)V

    const/4 v1, 0x6

    .line 356
    :try_start_27
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getSoftInputTimeout()J

    move-result-wide v3

    sget-object v5, Ljava/util/concurrent/TimeUnit;->MILLISECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v14, v3, v4, v5}, Ljava/util/concurrent/Semaphore;->tryAcquire(JLjava/util/concurrent/TimeUnit;)Z

    move-result v3

    if-nez v3, :cond_4b

    .line 358
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->getSoftInputTimeout()J

    move-result-wide v4

    invoke-virtual {v3, v4, v5}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string p0, " ms) while waiting softinput showing operation."

    invoke-virtual {v3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V
    :try_end_4b
    .catch Ljava/lang/InterruptedException; {:try_start_27 .. :try_end_4b} :catch_4c

    :cond_4b
    return-void

    .line 363
    :catch_4c
    const-string p0, "UI thread got interrupted while waiting softinput showing operation."

    invoke-static {v1, p0}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    return-void
.end method

.method shutdown()V
    .registers 2

    .line 611
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->nativeDone()Z

    move-result v0

    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mProcessKillRequested:Z

    .line 612
    invoke-super {p0}, Lcom/unity3d/player/UnityPlayer;->shutdown()V

    return-void
.end method

.method updateGLDisplay(ILandroid/view/Surface;)V
    .registers 4

    .line 169
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService;->mMainDisplayOverride:Z

    if-eqz v0, :cond_5

    return-void

    .line 171
    :cond_5
    invoke-direct {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->updateDisplayInternal(ILandroid/view/Surface;)Z

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService.MemoryUsage (com.unity3d.player.UnityPlayerForActivityOrService$MemoryUsage)
.class public final enum Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;
.super Ljava/lang/Enum;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/UnityPlayerForActivityOrService;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "MemoryUsage"
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

.field public static final enum Critical:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

.field public static final enum High:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

.field public static final enum Low:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

.field public static final enum Medium:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;


# instance fields
.field public final value:I


# direct methods
.method private static synthetic $values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;
    .registers 4

    .line 64
    sget-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Low:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    sget-object v1, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Medium:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    sget-object v2, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->High:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    sget-object v3, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Critical:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    filled-new-array {v0, v1, v2, v3}, [Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 4

    .line 66
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    const-string v1, "Low"

    const/4 v2, 0x0

    const/4 v3, 0x1

    invoke-direct {v0, v1, v2, v3}, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Low:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    .line 67
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    const-string v1, "Medium"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v3, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Medium:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    .line 68
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    const-string v1, "High"

    const/4 v3, 0x3

    invoke-direct {v0, v1, v2, v3}, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->High:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    .line 69
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    const-string v1, "Critical"

    const/4 v2, 0x4

    invoke-direct {v0, v1, v3, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->Critical:Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    .line 64
    invoke-static {}, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->$values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    move-result-object v0

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->$VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;II)V
    .registers 4

    .line 73
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 74
    iput p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->value:I

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;
    .registers 2

    .line 64
    const-class v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    return-object p0
.end method

.method public static values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;
    .registers 1

    .line 64
    sget-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->$VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    invoke-virtual {v0}, [Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/unity3d/player/UnityPlayerForActivityOrService$MemoryUsage;

    return-object v0
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService.SynchronizationTimeout (com.unity3d.player.UnityPlayerForActivityOrService$SynchronizationTimeout)
.class public final enum Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;
.super Ljava/lang/Enum;
.source "SourceFile"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/UnityPlayerForActivityOrService;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "SynchronizationTimeout"
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

.field public static final enum Destroy:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

.field public static final enum Pause:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

.field public static final enum SurfaceDetach:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;


# instance fields
.field private m_TimeoutMilliseconds:I

.field final value:I


# direct methods
.method private static synthetic $values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;
    .registers 3

    .line 31
    sget-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Pause:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    sget-object v1, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->SurfaceDetach:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    sget-object v2, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Destroy:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    filled-new-array {v0, v1, v2}, [Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 33
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    const-string v1, "Pause"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Pause:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    .line 34
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    const-string v1, "SurfaceDetach"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->SurfaceDetach:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    .line 35
    new-instance v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    const-string v1, "Destroy"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2, v2}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->Destroy:Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    .line 31
    invoke-static {}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->$values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    move-result-object v0

    sput-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->$VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;II)V
    .registers 4

    .line 41
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 42
    iput p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->value:I

    const/16 p1, 0x7d0

    .line 43
    iput p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->m_TimeoutMilliseconds:I

    return-void
.end method

.method public static setTimeoutForAll(I)V
    .registers 5

    .line 54
    const-class v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-virtual {v0}, Ljava/lang/Class;->getEnumConstants()[Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    array-length v1, v0

    const/4 v2, 0x0

    :goto_a
    if-ge v2, v1, :cond_14

    aget-object v3, v0, v2

    .line 55
    invoke-virtual {v3, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->setTimeout(I)V

    add-int/lit8 v2, v2, 0x1

    goto :goto_a

    :cond_14
    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;
    .registers 2

    .line 31
    const-class v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    return-object p0
.end method

.method public static values()[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;
    .registers 1

    .line 31
    sget-object v0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->$VALUES:[Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    invoke-virtual {v0}, [Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;

    return-object v0
.end method


# virtual methods
.method public getTimeout()I
    .registers 1

    .line 59
    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->m_TimeoutMilliseconds:I

    return p0
.end method

.method public setTimeout(I)V
    .registers 2

    .line 47
    iput p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$SynchronizationTimeout;->m_TimeoutMilliseconds:I

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda0 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Landroid/content/res/Configuration;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Landroid/content/res/Configuration;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;->f$1:Landroid/content/res/Configuration;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda0;->f$1:Landroid/content/res/Configuration;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$_RlZ7jdRa1bJhpSkaVAUglMuKyY(Lcom/unity3d/player/UnityPlayerForActivityOrService;Landroid/content/res/Configuration;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda1 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda1)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda1;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$WtiYII_B2cUm8KjX4AUZPvQKFXo(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda10 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda10)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;->f$1:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda10;->f$1:I

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$sNy8BSZcg1QkIkKPCZyiT9fT_0w(Lcom/unity3d/player/UnityPlayerForActivityOrService;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda11 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda11)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda11;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda11;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda11;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$N28N7AyjJ-T2o_txawCZeLAGyeY(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda12 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda12)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:F


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;F)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;->f$1:F

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda12;->f$1:F

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$FFgAxEXMcxlmIl-GahXzA7R_RdY(Lcom/unity3d/player/UnityPlayerForActivityOrService;F)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda13 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda13)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$10:Z

.field public final synthetic f$11:Z

.field public final synthetic f$12:Ljava/util/concurrent/Semaphore;

.field public final synthetic f$2:Ljava/lang/String;

.field public final synthetic f$3:I

.field public final synthetic f$4:Z

.field public final synthetic f$5:Z

.field public final synthetic f$6:Z

.field public final synthetic f$7:Z

.field public final synthetic f$8:Ljava/lang/String;

.field public final synthetic f$9:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V
    .registers 14

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$1:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$2:Ljava/lang/String;

    iput p4, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$3:I

    iput-boolean p5, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$4:Z

    iput-boolean p6, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$5:Z

    iput-boolean p7, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$6:Z

    iput-boolean p8, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$7:Z

    iput-object p9, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$8:Ljava/lang/String;

    iput p10, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$9:I

    iput-boolean p11, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$10:Z

    iput-boolean p12, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$11:Z

    iput-object p13, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$12:Ljava/util/concurrent/Semaphore;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 14

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$1:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object v2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$2:Ljava/lang/String;

    iget v3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$3:I

    iget-boolean v4, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$4:Z

    iget-boolean v5, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$5:Z

    iget-boolean v6, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$6:Z

    iget-boolean v7, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$7:Z

    iget-object v8, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$8:Ljava/lang/String;

    iget v9, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$9:I

    iget-boolean v10, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$10:Z

    iget-boolean v11, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$11:Z

    iget-object v12, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda13;->f$12:Ljava/util/concurrent/Semaphore;

    invoke-static/range {v0 .. v12}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$EQ3ZsvgZoKl_CBQoKH67XaevU2I(Lcom/unity3d/player/UnityPlayerForActivityOrService;Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;IZZZZLjava/lang/String;IZZLjava/util/concurrent/Semaphore;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda14 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda14)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Z


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;->f$1:Z

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda14;->f$1:Z

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$0UKY2QtERNYHwKEPP774qziVnVU(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda15 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda15)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Ljava/util/concurrent/Semaphore;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;->f$1:Ljava/util/concurrent/Semaphore;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda15;->f$1:Ljava/util/concurrent/Semaphore;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$XdSv0qjmNVHqXO025hScnOiyrv8(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda16 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda16)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Ljava/util/concurrent/Semaphore;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;->f$1:Ljava/util/concurrent/Semaphore;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda16;->f$1:Ljava/util/concurrent/Semaphore;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$vG1tk1EK8UpQUuiPZjAje_MqLH4(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda17 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda17)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:I

.field public final synthetic f$2:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V
    .registers 4

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$1:I

    iput p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$2:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 3

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$1:I

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda17;->f$2:I

    invoke-static {v0, v1, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$YiVr2a36WZuVKJkJ6gWHzG2ztIs(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda18 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda18)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda18;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda18;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda18;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$Y6rsWXpWQT3_HJLaFp0BT4YEnhE(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda19 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda19)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda19;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda19;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda19;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$afjy9U8HzBhi47RZrlHsAvewSH0(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda2 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda2)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda2;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda2;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda2;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$GHlSZWsOimyg3u4Qd9yYof1NszA(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda3 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda3)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:I

.field public final synthetic f$2:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V
    .registers 4

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$1:I

    iput p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$2:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 3

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$1:I

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda3;->f$2:I

    invoke-static {v0, v1, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$byhMEf4dfsBVTvteOkXthGCOZkI(Lcom/unity3d/player/UnityPlayerForActivityOrService;II)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda4 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda4)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Z


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;->f$1:Z

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-boolean p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda4;->f$1:Z

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$Gza7vEtfgQfbNhGp9O4G0qjtQMo(Lcom/unity3d/player/UnityPlayerForActivityOrService;Z)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda5 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda5)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:I

.field public final synthetic f$2:Landroid/view/Surface;

.field public final synthetic f$3:Ljava/util/concurrent/Semaphore;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V
    .registers 5

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$1:I

    iput-object p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$2:Landroid/view/Surface;

    iput-object p4, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$3:Ljava/util/concurrent/Semaphore;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 4

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$1:I

    iget-object v2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$2:Landroid/view/Surface;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda5;->f$3:Ljava/util/concurrent/Semaphore;

    invoke-static {v0, v1, v2, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$NK7VBOKntLpZqsbinezlzoLwXY8(Lcom/unity3d/player/UnityPlayerForActivityOrService;ILandroid/view/Surface;Ljava/util/concurrent/Semaphore;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda6 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda6)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda6;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda6;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda6;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$TwW-VQPxsgmgyjuhA6BamYReC9o(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda7 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda7)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda7;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Lcom/unity3d/player/a/w;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda7;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    return-void
.end method


# virtual methods
.method public final a()V
    .registers 1

    .line 0
    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda7;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-static {p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$FfTOm9rb9_Nlh2kTYol7j1M413Q(Lcom/unity3d/player/UnityPlayerForActivityOrService;)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda8 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda8)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Z

.field public final synthetic f$2:Ljava/lang/String;

.field public final synthetic f$3:I


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;ZLjava/lang/String;I)V
    .registers 5

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-boolean p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$1:Z

    iput-object p3, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$2:Ljava/lang/String;

    iput p4, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$3:I

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 4

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-boolean v1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$1:Z

    iget-object v2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$2:Ljava/lang/String;

    iget p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda8;->f$3:I

    invoke-static {v0, v1, v2, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$fGc9OpYrEpHHj3DQQhWr8m2y3VY(Lcom/unity3d/player/UnityPlayerForActivityOrService;ZLjava/lang/String;I)V

    return-void
.end method

###### Class com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda9 (com.unity3d.player.UnityPlayerForActivityOrService$$ExternalSyntheticLambda9)
.class public final synthetic Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/lang/Runnable;


# instance fields
.field public final synthetic f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

.field public final synthetic f$1:Ljava/lang/String;


# direct methods
.method public synthetic constructor <init>(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iput-object p2, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;->f$1:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;->f$0:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    iget-object p0, p0, Lcom/unity3d/player/UnityPlayerForActivityOrService$$ExternalSyntheticLambda9;->f$1:Ljava/lang/String;

    invoke-static {v0, p0}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->$r8$lambda$JnYq6eL9uNHiC6myzp3WJRIk-CU(Lcom/unity3d/player/UnityPlayerForActivityOrService;Ljava/lang/String;)V

    return-void
.end method
