###### Class com.unity3d.player.Camera2Wrapper (com.unity3d.player.Camera2Wrapper)
.class public Lcom/unity3d/player/Camera2Wrapper;
.super Ljava/lang/Object;
.source "SourceFile"

# interfaces
.implements Lcom/unity3d/player/a/n;


# instance fields
.field public final a:Landroid/content/Context;

.field public b:Lcom/unity3d/player/n;

.field public c:Landroid/hardware/camera2/CameraManager;

.field public d:Lcom/unity3d/player/o;


# direct methods
.method static bridge synthetic -$$Nest$mnativeCameraAvailable(Lcom/unity3d/player/Camera2Wrapper;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/Camera2Wrapper;->nativeCameraAvailable()V

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .registers 3

    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    .line 13
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    .line 15
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->c:Landroid/hardware/camera2/CameraManager;

    .line 16
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->d:Lcom/unity3d/player/o;

    .line 20
    iput-object p1, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    .line 21
    invoke-direct {p0}, Lcom/unity3d/player/Camera2Wrapper;->initCamera2Jni()V

    return-void
.end method

.method private final native initCamera2Jni()V
.end method

.method private final native nativeCameraAvailable()V
.end method

.method private final native nativeCameraDisconnected()V
.end method

.method private final native nativeFrameReady(Ljava/lang/Object;Ljava/lang/Object;Ljava/lang/Object;III)V
.end method

.method private final native nativeSurfaceTextureReady(Ljava/lang/Object;)V
.end method


# virtual methods
.method public final a()V
    .registers 1

    .line 168
    invoke-direct {p0}, Lcom/unity3d/player/Camera2Wrapper;->nativeCameraDisconnected()V

    return-void
.end method

.method public final a(Ljava/lang/Object;)V
    .registers 2

    .line 163
    invoke-direct {p0, p1}, Lcom/unity3d/player/Camera2Wrapper;->nativeSurfaceTextureReady(Ljava/lang/Object;)V

    return-void
.end method

.method public final a(Ljava/nio/ByteBuffer;Ljava/nio/ByteBuffer;Ljava/nio/ByteBuffer;III)V
    .registers 7

    .line 158
    invoke-direct/range {p0 .. p6}, Lcom/unity3d/player/Camera2Wrapper;->nativeFrameReady(Ljava/lang/Object;Ljava/lang/Object;Ljava/lang/Object;III)V

    return-void
.end method

.method public final b()V
    .registers 3

    .line 56
    iget-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->c:Landroid/hardware/camera2/CameraManager;

    if-eqz v0, :cond_b

    iget-object v1, p0, Lcom/unity3d/player/Camera2Wrapper;->d:Lcom/unity3d/player/o;

    if-eqz v1, :cond_b

    .line 57
    invoke-virtual {v0, v1}, Landroid/hardware/camera2/CameraManager;->unregisterAvailabilityCallback(Landroid/hardware/camera2/CameraManager$AvailabilityCallback;)V

    :cond_b
    const/4 v0, 0x0

    .line 58
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->d:Lcom/unity3d/player/o;

    .line 59
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->c:Landroid/hardware/camera2/CameraManager;

    .line 27
    invoke-virtual {p0}, Lcom/unity3d/player/Camera2Wrapper;->closeCamera2()V

    return-void
.end method

.method public closeCamera2()V
    .registers 2

    .line 125
    iget-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-eqz v0, :cond_7

    .line 127
    invoke-virtual {v0}, Lcom/unity3d/player/n;->a()V

    :cond_7
    const/4 v0, 0x0

    .line 129
    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    return-void
.end method

.method public getCamera2Count()I
    .registers 1

    .line 70
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    .line 126
    invoke-static {p0}, Lcom/unity3d/player/n;->getCameraIds(Landroid/content/Context;)[Ljava/lang/String;

    move-result-object p0

    array-length p0, p0

    return p0
.end method

.method public getCamera2FocalLengthEquivalent(I)I
    .registers 2

    .line 85
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    invoke-static {p0, p1}, Lcom/unity3d/player/n;->a(Landroid/content/Context;I)I

    move-result p0

    return p0
.end method

.method public getCamera2Resolutions(I)[I
    .registers 2

    .line 90
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    invoke-static {p0, p1}, Lcom/unity3d/player/n;->b(Landroid/content/Context;I)[I

    move-result-object p0

    return-object p0
.end method

.method public getCamera2SensorOrientation(I)I
    .registers 2

    .line 75
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    invoke-static {p0, p1}, Lcom/unity3d/player/n;->c(Landroid/content/Context;I)I

    move-result p0

    return p0
.end method

.method public getFrameSizeCamera2()Landroid/graphics/Rect;
    .registers 1

    .line 120
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-eqz p0, :cond_7

    .line 414
    iget-object p0, p0, Lcom/unity3d/player/n;->e:Landroid/graphics/Rect;

    return-object p0

    .line 120
    :cond_7
    new-instance p0, Landroid/graphics/Rect;

    invoke-direct {p0}, Landroid/graphics/Rect;-><init>()V

    return-object p0
.end method

.method public initializeCamera2(IIIIILandroid/view/Surface;)Z
    .registers 16

    .line 95
    iget-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-nez v0, :cond_4c

    iget-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    if-eqz v0, :cond_4c

    .line 35
    iget-object v1, p0, Lcom/unity3d/player/Camera2Wrapper;->d:Lcom/unity3d/player/o;

    if-eqz v1, :cond_d

    goto :goto_2b

    .line 38
    :cond_d
    invoke-static {v0}, Lcom/unity3d/player/n;->getCameraManager(Landroid/content/Context;)Landroid/hardware/camera2/CameraManager;

    move-result-object v0

    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->c:Landroid/hardware/camera2/CameraManager;

    if-nez v0, :cond_16

    goto :goto_2b

    .line 42
    :cond_16
    new-instance v0, Lcom/unity3d/player/o;

    invoke-direct {v0, p0}, Lcom/unity3d/player/o;-><init>(Lcom/unity3d/player/Camera2Wrapper;)V

    iput-object v0, p0, Lcom/unity3d/player/Camera2Wrapper;->d:Lcom/unity3d/player/o;

    .line 51
    iget-object v1, p0, Lcom/unity3d/player/Camera2Wrapper;->c:Landroid/hardware/camera2/CameraManager;

    new-instance v2, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v3

    invoke-direct {v2, v3}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    invoke-virtual {v1, v0, v2}, Landroid/hardware/camera2/CameraManager;->registerAvailabilityCallback(Landroid/hardware/camera2/CameraManager$AvailabilityCallback;Landroid/os/Handler;)V

    .line 98
    :goto_2b
    sget-object v0, Lcom/unity3d/player/n;->B:Landroid/hardware/camera2/CameraManager;

    .line 74
    sget-boolean v0, Lcom/unity3d/player/PlatformSupport;->QUINCE_TART_SUPPORT:Z

    if-eqz v0, :cond_37

    .line 77
    new-instance v0, Lcom/unity3d/player/a/k;

    invoke-direct {v0, p0}, Lcom/unity3d/player/a/k;-><init>(Lcom/unity3d/player/a/n;)V

    goto :goto_3c

    .line 81
    :cond_37
    new-instance v0, Lcom/unity3d/player/n;

    invoke-direct {v0, p0}, Lcom/unity3d/player/n;-><init>(Lcom/unity3d/player/a/n;)V

    :goto_3c
    move-object v1, v0

    .line 98
    iput-object v1, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    .line 99
    iget-object v2, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    move v3, p1

    move v4, p2

    move v5, p3

    move v6, p4

    move v7, p5

    move-object v8, p6

    invoke-virtual/range {v1 .. v8}, Lcom/unity3d/player/n;->a(Landroid/content/Context;IIIIILandroid/view/Surface;)Z

    move-result p0

    return p0

    :cond_4c
    const/4 p0, 0x0

    return p0
.end method

.method public isCamera2AutoFocusPointSupported(I)Z
    .registers 2

    .line 106
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    invoke-static {p0, p1}, Lcom/unity3d/player/n;->d(Landroid/content/Context;I)Z

    move-result p0

    return p0
.end method

.method public isCamera2FrontFacing(I)Z
    .registers 2

    .line 80
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->a:Landroid/content/Context;

    invoke-static {p0, p1}, Lcom/unity3d/player/n;->e(Landroid/content/Context;I)Z

    move-result p0

    return p0
.end method

.method public pauseCamera2()V
    .registers 1

    .line 142
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-eqz p0, :cond_7

    .line 144
    invoke-virtual {p0}, Lcom/unity3d/player/n;->c()V

    :cond_7
    return-void
.end method

.method public setAutoFocusPoint(FF)Z
    .registers 5

    .line 111
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    const/4 v0, 0x0

    if-eqz p0, :cond_2c

    .line 389
    iget v1, p0, Lcom/unity3d/player/n;->h:I

    if-lez v1, :cond_2c

    .line 391
    iget-boolean v1, p0, Lcom/unity3d/player/n;->m:Z

    if-nez v1, :cond_26

    .line 393
    iput p1, p0, Lcom/unity3d/player/n;->i:F

    .line 394
    iput p2, p0, Lcom/unity3d/player/n;->j:F

    .line 395
    iget-object p1, p0, Lcom/unity3d/player/n;->t:Ljava/lang/Object;

    monitor-enter p1

    .line 397
    :try_start_14
    iget-object p2, p0, Lcom/unity3d/player/n;->r:Landroid/hardware/camera2/CameraCaptureSession;

    if-eqz p2, :cond_20

    iget p2, p0, Lcom/unity3d/player/n;->A:I

    const/4 v0, 0x2

    if-eq p2, v0, :cond_20

    .line 399
    invoke-virtual {p0}, Lcom/unity3d/player/n;->e()V

    .line 401
    :cond_20
    monitor-exit p1

    const/4 p0, 0x1

    return p0

    :catchall_23
    move-exception p0

    monitor-exit p1
    :try_end_25
    .catchall {:try_start_14 .. :try_end_25} :catchall_23

    throw p0

    :cond_26
    const/4 p0, 0x5

    .line 406
    const-string p1, "Camera2: Setting manual focus point already started."

    invoke-static {p0, p1}, Lcom/unity3d/player/a/q;->Log(ILjava/lang/String;)V

    :cond_2c
    return v0
.end method

.method public startCamera2()V
    .registers 1

    .line 134
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-eqz p0, :cond_7

    .line 136
    invoke-virtual {p0}, Lcom/unity3d/player/n;->g()V

    :cond_7
    return-void
.end method

.method public stopCamera2()V
    .registers 1

    .line 150
    iget-object p0, p0, Lcom/unity3d/player/Camera2Wrapper;->b:Lcom/unity3d/player/n;

    if-eqz p0, :cond_7

    .line 152
    invoke-virtual {p0}, Lcom/unity3d/player/n;->h()V

    :cond_7
    return-void
.end method
