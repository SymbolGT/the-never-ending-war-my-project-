###### Class com.google.androidgamesdk.GameActivity (com.google.androidgamesdk.GameActivity)
.class public Lcom/google/androidgamesdk/GameActivity;
.super Landroidx/appcompat/app/AppCompatActivity;
.source "GameActivity.java"

# interfaces
.implements Landroid/view/SurfaceHolder$Callback2;
.implements Lcom/google/androidgamesdk/gametextinput/Listener;
.implements Landroidx/core/view/OnApplyWindowInsetsListener;
.implements Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;
    }
.end annotation


# static fields
.field private static final DEFAULT_NATIVE_LIB_NAME:Ljava/lang/String; = "main"

.field private static final KEY_NATIVE_SAVED_STATE:Ljava/lang/String; = "android:native_state"

.field private static final LOG_TAG:Ljava/lang/String; = "GameActivity"

.field public static final META_DATA_LIB_NAME:Ljava/lang/String; = "android.app.lib_name"

.field private static nativeHandle:J

.field private static nativeHandleOwner:Lcom/google/androidgamesdk/GameActivity;


# instance fields
.field protected contentViewId:I

.field private imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

.field private mCurSurfaceHolder:Landroid/view/SurfaceHolder;

.field protected mLastContentHeight:I

.field protected mLastContentWidth:I

.field protected mLastContentX:I

.field protected mLastContentY:I

.field protected final mLocation:[I

.field protected mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

.field private softwareKeyboardVisible:Z


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 2

    .line 57
    invoke-direct {p0}, Landroidx/appcompat/app/AppCompatActivity;-><init>()V

    const/4 v0, 0x0

    .line 77
    iput-boolean v0, p0, Lcom/google/androidgamesdk/GameActivity;->softwareKeyboardVisible:Z

    const/4 v0, 0x2

    .line 183
    new-array v0, v0, [I

    iput-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mLocation:[I

    return-void
.end method

.method private static getAbsolutePath(Ljava/io/File;)Ljava/lang/String;
    .registers 1

    if-eqz p0, :cond_7

    .line 421
    invoke-virtual {p0}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :cond_7
    const/4 p0, 0x0

    return-object p0
.end method

.method private isNativeDestroyed()Z
    .registers 2

    .line 718
    sget-object v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandleOwner:Lcom/google/androidgamesdk/GameActivity;

    if-eq v0, p0, :cond_6

    const/4 p0, 0x1

    return p0

    :cond_6
    const/4 p0, 0x0

    return p0
.end method

.method private isSoftwareKeyboardVisible(Landroidx/core/view/WindowInsetsCompat;)Z
    .registers 2

    if-nez p1, :cond_4

    const/4 p0, 0x0

    return p0

    .line 714
    :cond_4
    invoke-static {}, Landroidx/core/view/WindowInsetsCompat$Type;->ime()I

    move-result p0

    invoke-virtual {p1, p0}, Landroidx/core/view/WindowInsetsCompat;->isVisible(I)Z

    move-result p0

    return p0
.end method


# virtual methods
.method protected createSurfaceView()Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;
    .registers 2

    .line 265
    new-instance v0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-direct {v0, p0, p0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;-><init>(Lcom/google/androidgamesdk/GameActivity;Lcom/google/androidgamesdk/GameActivity;)V

    return-object v0
.end method

.method protected native getDlError()Ljava/lang/String;
.end method

.method public getGameActivityNativeHandle()J
    .registers 3

    .line 250
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result p0

    if-eqz p0, :cond_9

    .line 251
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    return-wide v0

    :cond_9
    const-wide/16 v0, 0x0

    return-wide v0
.end method

.method public getImeEditorInfo()Landroid/view/inputmethod/EditorInfo;
    .registers 3

    .line 640
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    if-nez v0, :cond_1a

    .line 641
    new-instance v0, Landroid/view/inputmethod/EditorInfo;

    invoke-direct {v0}, Landroid/view/inputmethod/EditorInfo;-><init>()V

    iput-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    const/4 v1, 0x1

    .line 643
    iput v1, v0, Landroid/view/inputmethod/EditorInfo;->inputType:I

    .line 644
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    const/4 v1, 0x6

    iput v1, v0, Landroid/view/inputmethod/EditorInfo;->actionId:I

    .line 645
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    const v1, 0x2000006

    iput v1, v0, Landroid/view/inputmethod/EditorInfo;->imeOptions:I

    .line 647
    :cond_1a
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    return-object p0
.end method

.method public getWaterfallInsets()Landroidx/core/graphics/Insets;
    .registers 2

    .line 597
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-static {p0}, Landroidx/core/view/ViewCompat;->getRootWindowInsets(Landroid/view/View;)Landroidx/core/view/WindowInsetsCompat;

    move-result-object p0

    const/4 v0, 0x0

    if-nez p0, :cond_a

    return-object v0

    .line 600
    :cond_a
    invoke-virtual {p0}, Landroidx/core/view/WindowInsetsCompat;->getDisplayCutout()Landroidx/core/view/DisplayCutoutCompat;

    move-result-object p0

    if-eqz p0, :cond_15

    .line 602
    invoke-virtual {p0}, Landroidx/core/view/DisplayCutoutCompat;->getWaterfallInsets()Landroidx/core/graphics/Insets;

    move-result-object p0

    return-object p0

    :cond_15
    return-object v0
.end method

.method public getWindowInsets(I)Landroidx/core/graphics/Insets;
    .registers 3

    .line 585
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-static {p0}, Landroidx/core/view/ViewCompat;->getRootWindowInsets(Landroid/view/View;)Landroidx/core/view/WindowInsetsCompat;

    move-result-object p0

    const/4 v0, 0x0

    if-nez p0, :cond_a

    return-object v0

    .line 588
    :cond_a
    invoke-virtual {p0, p1}, Landroidx/core/view/WindowInsetsCompat;->getInsets(I)Landroidx/core/graphics/Insets;

    move-result-object p0

    .line 589
    sget-object p1, Landroidx/core/graphics/Insets;->NONE:Landroidx/core/graphics/Insets;

    if-ne p0, p1, :cond_13

    return-object v0

    :cond_13
    return-object p0
.end method

.method protected native initializeNativeCode(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Landroid/content/res/AssetManager;[BLandroid/content/res/Configuration;)J
.end method

.method public onApplyWindowInsets(Landroid/view/View;Landroidx/core/view/WindowInsetsCompat;)Landroidx/core/view/WindowInsetsCompat;
    .registers 5

    .line 566
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-object p2

    .line 569
    :cond_7
    invoke-static {}, Landroidx/core/view/WindowInsetsCompat$Type;->ime()I

    move-result v0

    invoke-virtual {p2, v0}, Landroidx/core/view/WindowInsetsCompat;->getInsets(I)Landroidx/core/graphics/Insets;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity;->onImeInsetsChanged(Landroidx/core/graphics/Insets;)V

    .line 570
    invoke-direct {p0, p2}, Lcom/google/androidgamesdk/GameActivity;->isSoftwareKeyboardVisible(Landroidx/core/view/WindowInsetsCompat;)Z

    move-result v0

    .line 571
    iget-boolean v1, p0, Lcom/google/androidgamesdk/GameActivity;->softwareKeyboardVisible:Z

    if-eq v0, v1, :cond_1f

    .line 572
    iput-boolean v0, p0, Lcom/google/androidgamesdk/GameActivity;->softwareKeyboardVisible:Z

    .line 573
    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity;->onSoftwareKeyboardVisibilityChanged(Z)V

    .line 575
    :cond_1f
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onWindowInsetsChangedNative(J)V

    .line 578
    invoke-virtual {p2}, Landroidx/core/view/WindowInsetsCompat;->toWindowInsets()Landroid/view/WindowInsets;

    move-result-object p0

    invoke-virtual {p1, p0}, Landroid/view/View;->onApplyWindowInsets(Landroid/view/WindowInsets;)Landroid/view/WindowInsets;

    return-object p2
.end method

.method public onConfigurationChanged(Landroid/content/res/Configuration;)V
    .registers 4

    .line 490
    invoke-super {p0, p1}, Landroidx/appcompat/app/AppCompatActivity;->onConfigurationChanged(Landroid/content/res/Configuration;)V

    .line 491
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 494
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onConfigurationChangedNative(JLandroid/content/res/Configuration;)V

    return-void
.end method

.method protected native onConfigurationChangedNative(JLandroid/content/res/Configuration;)V
.end method

.method protected native onContentRectChangedNative(JIIII)V
.end method

.method protected onCreate(Landroid/os/Bundle;)V
    .registers 15

    .line 313
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->onCreateSurfaceView()V

    .line 315
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    if-eqz v0, :cond_e

    .line 316
    invoke-virtual {v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->getViewTreeObserver()Landroid/view/ViewTreeObserver;

    move-result-object v0

    invoke-virtual {v0, p0}, Landroid/view/ViewTreeObserver;->addOnGlobalLayoutListener(Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;)V

    .line 319
    :cond_e
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->onSetUpWindow()V

    .line 321
    new-instance v0, Ljava/lang/String;

    const-string v1, "main"

    invoke-direct {v0, v1}, Ljava/lang/String;-><init>(Ljava/lang/String;)V

    .line 324
    :try_start_18
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v2

    .line 325
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getIntent()Landroid/content/Intent;

    move-result-object v3

    invoke-virtual {v3}, Landroid/content/Intent;->getComponent()Landroid/content/ComponentName;

    move-result-object v3

    const/16 v4, 0x80

    .line 324
    invoke-virtual {v2, v3, v4}, Landroid/content/pm/PackageManager;->getActivityInfo(Landroid/content/ComponentName;I)Landroid/content/pm/ActivityInfo;

    move-result-object v2

    .line 326
    iget-object v3, v2, Landroid/content/pm/ActivityInfo;->metaData:Landroid/os/Bundle;

    if-eqz v3, :cond_39

    .line 327
    iget-object v2, v2, Landroid/content/pm/ActivityInfo;->metaData:Landroid/os/Bundle;

    const-string v3, "android.app.lib_name"

    invoke-virtual {v2, v3}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2
    :try_end_36
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_18 .. :try_end_36} :catch_15c

    if-eqz v2, :cond_39

    move-object v0, v2

    .line 335
    :cond_39
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "lib"

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, ".so"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    .line 336
    new-instance v3, Ljava/lang/StringBuilder;

    const-string v4, "Looking for library "

    invoke-direct {v3, v4}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const-string v4, "GameActivity"

    invoke-static {v4, v3}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 338
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v3

    check-cast v3, Ldalvik/system/BaseDexClassLoader;

    .line 339
    invoke-virtual {v3, v0}, Ldalvik/system/BaseDexClassLoader;->findLibrary(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v5

    if-eqz v5, :cond_85

    .line 342
    new-instance v1, Ljava/lang/StringBuilder;

    const-string v3, "Found library "

    invoke-direct {v1, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ". Loading..."

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v4, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    .line 346
    invoke-static {v0}, Ljava/lang/System;->loadLibrary(Ljava/lang/String;)V

    goto :goto_a1

    .line 347
    :cond_85
    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_13c

    .line 352
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "Application should have loaded the native library "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " explicitly by now. "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v4, v0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    :goto_a1
    const/4 v0, 0x0

    if-eqz p1, :cond_ac

    .line 358
    const-string v1, "android:native_state"

    invoke-virtual {p1, v1}, Landroid/os/Bundle;->getByteArray(Ljava/lang/String;)[B

    move-result-object v1

    move-object v11, v1

    goto :goto_ad

    :cond_ac
    move-object v11, v0

    .line 361
    :goto_ad
    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity;->getExternalFilesDirs(Ljava/lang/String;)[Ljava/io/File;

    move-result-object v1

    if-eqz v1, :cond_b9

    .line 362
    array-length v2, v1

    if-lez v2, :cond_b9

    const/4 v0, 0x0

    .line 363
    aget-object v0, v1, v0

    .line 366
    :cond_b9
    sget-wide v1, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    const-wide/16 v3, 0x0

    cmp-long v6, v1, v3

    if-eqz v6, :cond_c4

    .line 368
    invoke-virtual {p0, v1, v2}, Lcom/google/androidgamesdk/GameActivity;->terminateNativeCode(J)V

    .line 370
    :cond_c4
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getFilesDir()Ljava/io/File;

    move-result-object v1

    invoke-static {v1}, Lcom/google/androidgamesdk/GameActivity;->getAbsolutePath(Ljava/io/File;)Ljava/lang/String;

    move-result-object v7

    .line 371
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getObbDir()Ljava/io/File;

    move-result-object v1

    invoke-static {v1}, Lcom/google/androidgamesdk/GameActivity;->getAbsolutePath(Ljava/io/File;)Ljava/lang/String;

    move-result-object v8

    invoke-static {v0}, Lcom/google/androidgamesdk/GameActivity;->getAbsolutePath(Ljava/io/File;)Ljava/lang/String;

    move-result-object v9

    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v10

    .line 372
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v12

    move-object v6, p0

    .line 370
    invoke-virtual/range {v6 .. v12}, Lcom/google/androidgamesdk/GameActivity;->initializeNativeCode(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Landroid/content/res/AssetManager;[BLandroid/content/res/Configuration;)J

    move-result-wide v0

    sput-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    .line 373
    sput-object v6, Lcom/google/androidgamesdk/GameActivity;->nativeHandleOwner:Lcom/google/androidgamesdk/GameActivity;

    cmp-long p0, v0, v3

    if-eqz p0, :cond_11c

    .line 380
    iget-object p0, v6, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    if-eqz p0, :cond_118

    .line 382
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {v6, v0, v1, p0}, Lcom/google/androidgamesdk/GameActivity;->setInputConnectionNative(JLcom/google/androidgamesdk/gametextinput/InputConnection;)V

    .line 385
    iget-object p0, v6, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    new-instance v0, Lcom/google/androidgamesdk/GameActivity$1;

    invoke-direct {v0, v6}, Lcom/google/androidgamesdk/GameActivity$1;-><init>(Lcom/google/androidgamesdk/GameActivity;)V

    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->setOnCapturedPointerListener(Landroid/view/View$OnCapturedPointerListener;)V

    .line 396
    iget-object p0, v6, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    new-instance v0, Lcom/google/androidgamesdk/GameActivity$2;

    invoke-direct {v0, v6}, Lcom/google/androidgamesdk/GameActivity$2;-><init>(Lcom/google/androidgamesdk/GameActivity;)V

    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->setOnGenericMotionListener(Landroid/view/View$OnGenericMotionListener;)V

    .line 406
    iget-object p0, v6, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    new-instance v0, Lcom/google/androidgamesdk/GameActivity$3;

    invoke-direct {v0, v6}, Lcom/google/androidgamesdk/GameActivity$3;-><init>(Lcom/google/androidgamesdk/GameActivity;)V

    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    .line 417
    :cond_118
    invoke-super {v6, p1}, Landroidx/appcompat/app/AppCompatActivity;->onCreate(Landroid/os/Bundle;)V

    return-void

    .line 376
    :cond_11c
    new-instance p0, Ljava/lang/UnsatisfiedLinkError;

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "Unable to initialize native code \""

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, "\": "

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 377
    invoke-virtual {v6}, Lcom/google/androidgamesdk/GameActivity;->getDlError()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-direct {p0, p1}, Ljava/lang/UnsatisfiedLinkError;-><init>(Ljava/lang/String;)V

    throw p0

    .line 348
    :cond_13c
    new-instance p0, Ljava/lang/IllegalArgumentException;

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "unable to find native library "

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, " using classloader: "

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 349
    invoke-virtual {v3}, Ldalvik/system/BaseDexClassLoader;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-direct {p0, p1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw p0

    :catch_15c
    move-exception v0

    move-object p0, v0

    .line 332
    new-instance p1, Ljava/lang/RuntimeException;

    const-string v0, "Error getting activity info"

    invoke-direct {p1, v0, p0}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/String;Ljava/lang/Throwable;)V

    throw p1
.end method

.method protected onCreateSurfaceView()V
    .registers 3

    .line 274
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->createSurfaceView()Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    move-result-object v0

    iput-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    if-nez v0, :cond_9

    return-void

    .line 280
    :cond_9
    new-instance v0, Landroid/widget/FrameLayout;

    invoke-direct {v0, p0}, Landroid/widget/FrameLayout;-><init>(Landroid/content/Context;)V

    .line 281
    invoke-static {}, Landroidx/core/view/ViewCompat;->generateViewId()I

    move-result v1

    iput v1, p0, Lcom/google/androidgamesdk/GameActivity;->contentViewId:I

    .line 282
    invoke-virtual {v0, v1}, Landroid/widget/FrameLayout;->setId(I)V

    .line 283
    iget-object v1, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-virtual {v0, v1}, Landroid/widget/FrameLayout;->addView(Landroid/view/View;)V

    .line 285
    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/GameActivity;->setContentView(Landroid/view/View;)V

    .line 287
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-virtual {v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object v0

    invoke-interface {v0, p0}, Landroid/view/SurfaceHolder;->addCallback(Landroid/view/SurfaceHolder$Callback;)V

    .line 296
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-static {v0, p0}, Landroidx/core/view/ViewCompat;->setOnApplyWindowInsetsListener(Landroid/view/View;Landroidx/core/view/OnApplyWindowInsetsListener;)V

    return-void
.end method

.method protected onDestroy()V
    .registers 4

    .line 426
    invoke-super {p0}, Landroidx/appcompat/app/AppCompatActivity;->onDestroy()V

    .line 427
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    :cond_a
    const/4 v0, 0x0

    .line 430
    sput-object v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandleOwner:Lcom/google/androidgamesdk/GameActivity;

    .line 431
    iget-object v1, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    if-eqz v1, :cond_18

    .line 432
    sget-wide v1, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v1, v2}, Lcom/google/androidgamesdk/GameActivity;->onSurfaceDestroyedNative(J)V

    .line 433
    iput-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    .line 436
    :cond_18
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->terminateNativeCode(J)V

    const-wide/16 v0, 0x0

    .line 437
    sput-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    return-void
.end method

.method public onEditorAction(I)V
    .registers 4

    .line 627
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 630
    :cond_7
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onEditorActionNative(JI)V

    return-void
.end method

.method protected native onEditorActionNative(JI)V
.end method

.method public onGlobalLayout()V
    .registers 9

    .line 136
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    goto :goto_33

    .line 139
    :cond_7
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    iget-object v1, p0, Lcom/google/androidgamesdk/GameActivity;->mLocation:[I

    invoke-virtual {v0, v1}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->getLocationInWindow([I)V

    .line 140
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-virtual {v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->getWidth()I

    move-result v6

    .line 141
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-virtual {v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->getHeight()I

    move-result v7

    .line 143
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mLocation:[I

    const/4 v1, 0x0

    aget v4, v0, v1

    iget v1, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentX:I

    const/4 v2, 0x1

    if-ne v4, v1, :cond_34

    aget v1, v0, v2

    iget v3, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentY:I

    if-ne v1, v3, :cond_34

    iget v1, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentWidth:I

    if-ne v6, v1, :cond_34

    iget v1, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentHeight:I

    if-eq v7, v1, :cond_33

    goto :goto_34

    :cond_33
    :goto_33
    return-void

    .line 145
    :cond_34
    :goto_34
    iput v4, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentX:I

    .line 146
    aget v5, v0, v2

    iput v5, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentY:I

    .line 147
    iput v6, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentWidth:I

    .line 148
    iput v7, p0, Lcom/google/androidgamesdk/GameActivity;->mLastContentHeight:I

    .line 150
    sget-wide v2, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    move-object v1, p0

    invoke-virtual/range {v1 .. v7}, Lcom/google/androidgamesdk/GameActivity;->onContentRectChangedNative(JIIII)V

    return-void
.end method

.method public onImeInsetsChanged(Landroidx/core/graphics/Insets;)V
    .registers 2

    .line 611
    const-string p0, "GameActivity"

    const-string p1, "onImeInsetsChanged from Text Listener"

    invoke-static {p0, p1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

.method public onKeyDown(ILandroid/view/KeyEvent;)Z
    .registers 5

    .line 115
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_8

    const/4 p0, 0x0

    return p0

    .line 118
    :cond_8
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p2}, Lcom/google/androidgamesdk/GameActivity;->onKeyDownNative(JLandroid/view/KeyEvent;)Z

    move-result v0

    if-eqz v0, :cond_12

    const/4 p0, 0x1

    return p0

    .line 121
    :cond_12
    invoke-super {p0, p1, p2}, Landroidx/appcompat/app/AppCompatActivity;->onKeyDown(ILandroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method protected native onKeyDownNative(JLandroid/view/KeyEvent;)Z
.end method

.method public onKeyUp(ILandroid/view/KeyEvent;)Z
    .registers 5

    .line 103
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_8

    const/4 p0, 0x0

    return p0

    .line 106
    :cond_8
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p2}, Lcom/google/androidgamesdk/GameActivity;->onKeyUpNative(JLandroid/view/KeyEvent;)Z

    move-result v0

    if-eqz v0, :cond_12

    const/4 p0, 0x1

    return p0

    .line 109
    :cond_12
    invoke-super {p0, p1, p2}, Landroidx/appcompat/app/AppCompatActivity;->onKeyUp(ILandroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method protected native onKeyUpNative(JLandroid/view/KeyEvent;)Z
.end method

.method protected onPause()V
    .registers 3

    .line 442
    invoke-super {p0}, Landroidx/appcompat/app/AppCompatActivity;->onPause()V

    .line 443
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 446
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onPauseNative(J)V

    return-void
.end method

.method protected native onPauseNative(J)V
.end method

.method protected onResume()V
    .registers 3

    .line 451
    invoke-super {p0}, Landroidx/appcompat/app/AppCompatActivity;->onResume()V

    .line 452
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 455
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onResumeNative(J)V

    return-void
.end method

.method protected native onResumeNative(J)V
.end method

.method protected onSaveInstanceState(Landroid/os/Bundle;)V
    .registers 4

    .line 460
    invoke-super {p0, p1}, Landroidx/appcompat/app/AppCompatActivity;->onSaveInstanceState(Landroid/os/Bundle;)V

    .line 461
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    goto :goto_17

    .line 464
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onSaveInstanceStateNative(J)[B

    move-result-object p0

    if-eqz p0, :cond_17

    .line 466
    const-string v0, "android:native_state"

    invoke-virtual {p1, v0, p0}, Landroid/os/Bundle;->putByteArray(Ljava/lang/String;[B)V

    :cond_17
    :goto_17
    return-void
.end method

.method protected native onSaveInstanceStateNative(J)[B
.end method

.method protected onSetUpWindow()V
    .registers 3

    .line 306
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getWindow()Landroid/view/Window;

    move-result-object v0

    const/4 v1, 0x4

    invoke-virtual {v0, v1}, Landroid/view/Window;->setFormat(I)V

    .line 307
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getWindow()Landroid/view/Window;

    move-result-object p0

    const/16 v0, 0x10

    invoke-virtual {p0, v0}, Landroid/view/Window;->setSoftInputMode(I)V

    return-void
.end method

.method public onSoftwareKeyboardVisibilityChanged(Z)V
    .registers 4

    .line 617
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 620
    :cond_7
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onSoftwareKeyboardVisibilityChangedNative(JZ)V

    return-void
.end method

.method protected native onSoftwareKeyboardVisibilityChangedNative(JZ)V
.end method

.method protected onStart()V
    .registers 3

    .line 472
    invoke-super {p0}, Landroidx/appcompat/app/AppCompatActivity;->onStart()V

    .line 473
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 476
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onStartNative(J)V

    return-void
.end method

.method protected native onStartNative(J)V
.end method

.method protected onStop()V
    .registers 3

    .line 481
    invoke-super {p0}, Landroidx/appcompat/app/AppCompatActivity;->onStop()V

    .line 482
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 485
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onStopNative(J)V

    return-void
.end method

.method protected native onStopNative(J)V
.end method

.method protected native onSurfaceChangedNative(JLandroid/view/Surface;III)V
.end method

.method protected native onSurfaceCreatedNative(JLandroid/view/Surface;)V
.end method

.method protected native onSurfaceDestroyedNative(J)V
.end method

.method protected native onSurfaceRedrawNeededNative(JLandroid/view/Surface;)V
.end method

.method protected native onTextInputEventNative(JLcom/google/androidgamesdk/gametextinput/State;)V
.end method

.method protected native onTouchEventNative(JLandroid/view/MotionEvent;IIIIIJJIIIIIIFF)Z
.end method

.method public onTrimMemory(I)V
    .registers 4

    .line 499
    invoke-super {p0, p1}, Landroidx/appcompat/app/AppCompatActivity;->onTrimMemory(I)V

    .line 500
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    return-void

    .line 503
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onTrimMemoryNative(JI)V

    return-void
.end method

.method protected native onTrimMemoryNative(JI)V
.end method

.method public onWindowFocusChanged(Z)V
    .registers 4

    .line 508
    invoke-super {p0, p1}, Landroidx/appcompat/app/AppCompatActivity;->onWindowFocusChanged(Z)V

    .line 509
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_a

    goto :goto_1e

    .line 512
    :cond_a
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onWindowFocusChangedNative(JZ)V

    if-eqz p1, :cond_1e

    .line 513
    iget-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    if-eqz p1, :cond_1e

    const/4 v0, 0x1

    .line 514
    invoke-virtual {p1, v0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->setFocusableInTouchMode(Z)V

    .line 515
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->requestFocus()Z

    :cond_1e
    :goto_1e
    return-void
.end method

.method protected native onWindowFocusChangedNative(JZ)V
.end method

.method protected native onWindowInsetsChangedNative(J)V
.end method

.method protected processMotionEvent(Landroid/view/MotionEvent;)Z
    .registers 24

    .line 88
    invoke-direct/range {p0 .. p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_8

    const/4 v0, 0x0

    return v0

    .line 91
    :cond_8
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getActionButton()I

    move-result v16

    .line 92
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getClassification()I

    move-result v18

    .line 94
    sget-wide v2, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getPointerCount()I

    move-result v5

    .line 95
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getHistorySize()I

    move-result v6

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getDeviceId()I

    move-result v7

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getSource()I

    move-result v8

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getAction()I

    move-result v9

    .line 96
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getEventTime()J

    move-result-wide v10

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getDownTime()J

    move-result-wide v12

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getFlags()I

    move-result v14

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getMetaState()I

    move-result v15

    .line 97
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getButtonState()I

    move-result v17

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getEdgeFlags()I

    move-result v19

    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getXPrecision()F

    move-result v20

    .line 98
    invoke-virtual/range {p1 .. p1}, Landroid/view/MotionEvent;->getYPrecision()F

    move-result v21

    move-object/from16 v1, p0

    move-object/from16 v4, p1

    .line 94
    invoke-virtual/range {v1 .. v21}, Lcom/google/androidgamesdk/GameActivity;->onTouchEventNative(JLandroid/view/MotionEvent;IIIIIJJIIIIIIFF)Z

    move-result v0

    return v0
.end method

.method public setImeEditorInfo(Landroid/view/inputmethod/EditorInfo;)V
    .registers 2

    .line 657
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->imeEditorInfo:Landroid/view/inputmethod/EditorInfo;

    .line 658
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V

    return-void
.end method

.method public setImeEditorInfoFields(III)V
    .registers 5

    .line 669
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getImeEditorInfo()Landroid/view/inputmethod/EditorInfo;

    move-result-object v0

    .line 670
    iput p1, v0, Landroid/view/inputmethod/EditorInfo;->inputType:I

    .line 671
    iput p2, v0, Landroid/view/inputmethod/EditorInfo;->actionId:I

    .line 672
    iput p3, v0, Landroid/view/inputmethod/EditorInfo;->imeOptions:I

    .line 673
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {p0, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V

    return-void
.end method

.method protected native setInputConnectionNative(JLcom/google/androidgamesdk/gametextinput/InputConnection;)V
.end method

.method public setTextInputState(Lcom/google/androidgamesdk/gametextinput/State;)V
    .registers 3

    .line 157
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    if-nez v0, :cond_5

    return-void

    .line 160
    :cond_5
    iget-object v0, v0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    if-nez v0, :cond_11

    .line 161
    const-string p0, "GameActivity"

    const-string p1, "No input connection has been set yet"

    invoke-static {p0, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 163
    :cond_11
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity;->mSurfaceView:Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;

    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setState(Lcom/google/androidgamesdk/gametextinput/State;)V

    return-void
.end method

.method setWindowFlags(II)V
    .registers 3

    .line 557
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getWindow()Landroid/view/Window;

    move-result-object p0

    invoke-virtual {p0, p1, p2}, Landroid/view/Window;->setFlags(II)V

    return-void
.end method

.method setWindowFormat(I)V
    .registers 2

    .line 561
    invoke-virtual {p0}, Lcom/google/androidgamesdk/GameActivity;->getWindow()Landroid/view/Window;

    move-result-object p0

    invoke-virtual {p0, p1}, Landroid/view/Window;->setFormat(I)V

    return-void
.end method

.method public stateChanged(Lcom/google/androidgamesdk/gametextinput/State;Z)V
    .registers 5

    .line 128
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result p2

    if-eqz p2, :cond_7

    return-void

    .line 131
    :cond_7
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onTextInputEventNative(JLcom/google/androidgamesdk/gametextinput/State;)V

    return-void
.end method

.method public surfaceChanged(Landroid/view/SurfaceHolder;III)V
    .registers 13

    .line 530
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 533
    :cond_7
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    .line 534
    sget-wide v2, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-interface {p1}, Landroid/view/SurfaceHolder;->getSurface()Landroid/view/Surface;

    move-result-object v4

    move-object v1, p0

    move v5, p2

    move v6, p3

    move v7, p4

    invoke-virtual/range {v1 .. v7}, Lcom/google/androidgamesdk/GameActivity;->onSurfaceChangedNative(JLandroid/view/Surface;III)V

    return-void
.end method

.method public surfaceCreated(Landroid/view/SurfaceHolder;)V
    .registers 4

    .line 521
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 524
    :cond_7
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    .line 525
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-interface {p1}, Landroid/view/SurfaceHolder;->getSurface()Landroid/view/Surface;

    move-result-object p1

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onSurfaceCreatedNative(JLandroid/view/Surface;)V

    return-void
.end method

.method public surfaceDestroyed(Landroid/view/SurfaceHolder;)V
    .registers 4

    .line 548
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result p1

    if-eqz p1, :cond_7

    return-void

    :cond_7
    const/4 p1, 0x0

    .line 551
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    .line 552
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/GameActivity;->onSurfaceDestroyedNative(J)V

    return-void
.end method

.method public surfaceRedrawNeeded(Landroid/view/SurfaceHolder;)V
    .registers 4

    .line 539
    invoke-direct {p0}, Lcom/google/androidgamesdk/GameActivity;->isNativeDestroyed()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 542
    :cond_7
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity;->mCurSurfaceHolder:Landroid/view/SurfaceHolder;

    .line 543
    sget-wide v0, Lcom/google/androidgamesdk/GameActivity;->nativeHandle:J

    invoke-interface {p1}, Landroid/view/SurfaceHolder;->getSurface()Landroid/view/Surface;

    move-result-object p1

    invoke-virtual {p0, v0, v1, p1}, Lcom/google/androidgamesdk/GameActivity;->onSurfaceRedrawNeededNative(JLandroid/view/Surface;)V

    return-void
.end method

.method protected native terminateNativeCode(J)V
.end method

###### Class com.google.androidgamesdk.GameActivity.AnonymousClass1 (com.google.androidgamesdk.GameActivity$1)
.class Lcom/google/androidgamesdk/GameActivity$1;
.super Ljava/lang/Object;
.source "GameActivity.java"

# interfaces
.implements Landroid/view/View$OnCapturedPointerListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/androidgamesdk/GameActivity;->onCreate(Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/androidgamesdk/GameActivity;


# direct methods
.method constructor <init>(Lcom/google/androidgamesdk/GameActivity;)V
    .registers 2

    .line 385
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity$1;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onCapturedPointer(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .registers 3

    .line 388
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$1;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-virtual {p0, p2}, Lcom/google/androidgamesdk/GameActivity;->processMotionEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    if-eqz p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

###### Class com.google.androidgamesdk.GameActivity.AnonymousClass2 (com.google.androidgamesdk.GameActivity$2)
.class Lcom/google/androidgamesdk/GameActivity$2;
.super Ljava/lang/Object;
.source "GameActivity.java"

# interfaces
.implements Landroid/view/View$OnGenericMotionListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/androidgamesdk/GameActivity;->onCreate(Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/androidgamesdk/GameActivity;


# direct methods
.method constructor <init>(Lcom/google/androidgamesdk/GameActivity;)V
    .registers 2

    .line 396
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity$2;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onGenericMotion(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .registers 3

    .line 399
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$2;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-virtual {p0, p2}, Lcom/google/androidgamesdk/GameActivity;->processMotionEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    if-eqz p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

###### Class com.google.androidgamesdk.GameActivity.AnonymousClass3 (com.google.androidgamesdk.GameActivity$3)
.class Lcom/google/androidgamesdk/GameActivity$3;
.super Ljava/lang/Object;
.source "GameActivity.java"

# interfaces
.implements Landroid/view/View$OnTouchListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/google/androidgamesdk/GameActivity;->onCreate(Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/androidgamesdk/GameActivity;


# direct methods
.method constructor <init>(Lcom/google/androidgamesdk/GameActivity;)V
    .registers 2

    .line 406
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity$3;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onTouch(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .registers 3

    .line 409
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$3;->this$0:Lcom/google/androidgamesdk/GameActivity;

    invoke-virtual {p0, p2}, Lcom/google/androidgamesdk/GameActivity;->processMotionEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    if-eqz p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

###### Class com.google.androidgamesdk.GameActivity.InputEnabledSurfaceView (com.google.androidgamesdk.GameActivity$InputEnabledSurfaceView)
.class public Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;
.super Landroid/view/SurfaceView;
.source "GameActivity.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/androidgamesdk/GameActivity;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4
    name = "InputEnabledSurfaceView"
.end annotation


# instance fields
.field mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

.field final synthetic this$0:Lcom/google/androidgamesdk/GameActivity;


# direct methods
.method public constructor <init>(Lcom/google/androidgamesdk/GameActivity;Lcom/google/androidgamesdk/GameActivity;)V
    .registers 6

    .line 677
    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->this$0:Lcom/google/androidgamesdk/GameActivity;

    .line 678
    invoke-direct {p0, p2}, Landroid/view/SurfaceView;-><init>(Landroid/content/Context;)V

    .line 679
    invoke-virtual {p2}, Lcom/google/androidgamesdk/GameActivity;->getImeEditorInfo()Landroid/view/inputmethod/EditorInfo;

    move-result-object p1

    .line 680
    new-instance v0, Lcom/google/androidgamesdk/gametextinput/InputConnection;

    new-instance v1, Lcom/google/androidgamesdk/gametextinput/Settings;

    iget v2, p1, Landroid/view/inputmethod/EditorInfo;->inputType:I

    if-nez v2, :cond_13

    const/4 v2, 0x1

    goto :goto_14

    :cond_13
    const/4 v2, 0x0

    :goto_14
    invoke-direct {v1, p1, v2}, Lcom/google/androidgamesdk/gametextinput/Settings;-><init>(Landroid/view/inputmethod/EditorInfo;Z)V

    invoke-direct {v0, p2, p0, v1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;-><init>(Landroid/content/Context;Landroid/view/View;Lcom/google/androidgamesdk/gametextinput/Settings;)V

    .line 684
    invoke-virtual {v0, p2}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setListener(Lcom/google/androidgamesdk/gametextinput/Listener;)Lcom/google/androidgamesdk/gametextinput/InputConnection;

    move-result-object p1

    iput-object p1, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    return-void
.end method


# virtual methods
.method public getEditorInfo()Landroid/view/inputmethod/EditorInfo;
    .registers 1

    .line 701
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getEditorInfo()Landroid/view/inputmethod/EditorInfo;

    move-result-object p0

    return-object p0
.end method

.method public bridge synthetic onCreateInputConnection(Landroid/view/inputmethod/EditorInfo;)Landroid/view/inputmethod/InputConnection;
    .registers 2

    .line 676
    invoke-virtual {p0, p1}, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->onCreateInputConnection(Landroid/view/inputmethod/EditorInfo;)Lcom/google/androidgamesdk/gametextinput/InputConnection;

    move-result-object p0

    return-object p0
.end method

.method public onCreateInputConnection(Landroid/view/inputmethod/EditorInfo;)Lcom/google/androidgamesdk/gametextinput/InputConnection;
    .registers 3

    .line 691
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSoftKeyboardActive()Z

    move-result v0

    if-nez v0, :cond_a

    const/4 p0, 0x0

    return-object p0

    :cond_a
    if-eqz p1, :cond_15

    .line 695
    iget-object v0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getEditorInfo()Landroid/view/inputmethod/EditorInfo;

    move-result-object v0

    invoke-static {v0, p1}, Lcom/google/androidgamesdk/gametextinput/GameTextInput;->copyEditorInfo(Landroid/view/inputmethod/EditorInfo;Landroid/view/inputmethod/EditorInfo;)V

    .line 697
    :cond_15
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    return-object p0
.end method

.method public setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V
    .registers 2

    .line 705
    iget-object p0, p0, Lcom/google/androidgamesdk/GameActivity$InputEnabledSurfaceView;->mInputConnection:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-virtual {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V

    return-void
.end method
