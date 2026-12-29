###### Class com.epicgames.mobile.eossdk.EOSOverlayLoadingBar (com.epicgames.mobile.eossdk.EOSOverlayLoadingBar)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;
.super Landroid/view/View;
.source "EOSOverlayLoadingBar.java"


# static fields
.field private static final GLoadingBarAnimationRate:F = 612.0f

.field private static final GLoadingBarLeftCatchupRate:F = 1.5f


# instance fields
.field private BarLeft:F

.field private final BarPaint:Landroid/graphics/Paint;

.field private BarRight:F

.field private LastRenderMs:J

.field private final ViewRect:Landroid/graphics/RectF;


# direct methods
.method public constructor <init>(Landroid/content/Context;Landroid/view/ViewGroup;)V
    .registers 7

    .line 42
    invoke-direct {p0, p1}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    const-wide/16 v0, 0x0

    .line 30
    iput-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->LastRenderMs:J

    .line 36
    new-instance v0, Landroid/graphics/RectF;

    invoke-direct {v0}, Landroid/graphics/RectF;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    const/4 v0, 0x0

    .line 43
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    .line 44
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    .line 45
    new-instance v0, Landroid/graphics/Paint;

    invoke-direct {v0}, Landroid/graphics/Paint;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarPaint:Landroid/graphics/Paint;

    const/4 v1, 0x0

    const/16 v2, 0x8c

    const/16 v3, 0xff

    .line 46
    invoke-virtual {v0, v3, v1, v2, v3}, Landroid/graphics/Paint;->setARGB(IIII)V

    .line 48
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    invoke-virtual {p1}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p1

    .line 49
    iget p1, p1, Landroid/util/DisplayMetrics;->density:F

    .line 50
    new-instance v0, Landroid/widget/FrameLayout$LayoutParams;

    const/high16 v1, 0x40800000    # 4.0f

    mul-float/2addr p1, v1

    float-to-double v1, p1

    invoke-static {v1, v2}, Ljava/lang/Math;->ceil(D)D

    move-result-wide v1

    double-to-int p1, v1

    const/4 v1, -0x1

    invoke-direct {v0, v1, p1}, Landroid/widget/FrameLayout$LayoutParams;-><init>(II)V

    invoke-virtual {p2, p0, v0}, Landroid/view/ViewGroup;->addView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    .line 52
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->hideLoadingBar()V

    .line 53
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->invalidate()V

    return-void
.end method

.method private resetProgress()V
    .registers 3

    .line 94
    invoke-static {}, Landroid/os/SystemClock;->uptimeMillis()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->LastRenderMs:J

    const/4 v0, 0x0

    .line 95
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    .line 96
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    return-void
.end method

.method private updateProgress(F)V
    .registers 8

    .line 101
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v1}, Landroid/graphics/RectF;->width()F

    move-result v1

    const/high16 v2, 0x40000000    # 2.0f

    div-float/2addr v1, v2

    cmpg-float v0, v0, v1

    const/high16 v1, 0x3fc00000    # 1.5f

    const/high16 v3, 0x44190000    # 612.0f

    if-gez v0, :cond_35

    .line 102
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    mul-float/2addr p1, v3

    add-float/2addr v0, p1

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    .line 103
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {p1}, Landroid/graphics/RectF;->width()F

    move-result p1

    div-float/2addr p1, v2

    cmpl-float p1, v0, p1

    if-lez p1, :cond_69

    .line 104
    iget p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    iget-object v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v3}, Landroid/graphics/RectF;->width()F

    move-result v3

    div-float/2addr v3, v2

    sub-float/2addr v0, v3

    mul-float/2addr v0, v1

    add-float/2addr p1, v0

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    return-void

    .line 107
    :cond_35
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v0}, Landroid/graphics/RectF;->width()F

    move-result v0

    iget v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    mul-float/2addr p1, v3

    add-float/2addr v2, p1

    invoke-static {v0, v2}, Ljava/lang/Float;->min(FF)F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    .line 108
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v0}, Landroid/graphics/RectF;->width()F

    move-result v0

    iget v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    mul-float/2addr p1, v1

    add-float/2addr v2, p1

    invoke-static {v0, v2}, Ljava/lang/Float;->min(FF)F

    move-result p1

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    float-to-double v0, p1

    .line 109
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {p1}, Landroid/graphics/RectF;->width()F

    move-result p1

    float-to-double v2, p1

    const-wide/high16 v4, 0x3fe0000000000000L    # 0.5

    sub-double/2addr v2, v4

    cmpl-double p1, v0, v2

    if-ltz p1, :cond_69

    const/4 p1, 0x0

    .line 110
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    .line 111
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    :cond_69
    return-void
.end method


# virtual methods
.method public destroy()V
    .registers 2

    .line 58
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    if-eqz v0, :cond_f

    .line 59
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_f
    return-void
.end method

.method public draw(Landroid/graphics/Canvas;)V
    .registers 9

    .line 71
    invoke-super {p0, p1}, Landroid/view/View;->draw(Landroid/graphics/Canvas;)V

    .line 73
    invoke-static {}, Landroid/os/SystemClock;->uptimeMillis()J

    move-result-wide v0

    .line 74
    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->LastRenderMs:J

    sub-long v2, v0, v2

    .line 75
    iput-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->LastRenderMs:J

    long-to-float v0, v2

    const/high16 v1, 0x447a0000    # 1000.0f

    div-float/2addr v0, v1

    .line 76
    invoke-direct {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->updateProgress(F)V

    .line 78
    iget v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarLeft:F

    iget v4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarRight:F

    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v0}, Landroid/graphics/RectF;->height()F

    move-result v5

    iget-object v6, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->BarPaint:Landroid/graphics/Paint;

    const/4 v3, 0x0

    move-object v1, p1

    invoke-virtual/range {v1 .. v6}, Landroid/graphics/Canvas;->drawRect(FFFFLandroid/graphics/Paint;)V

    .line 79
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->invalidate()V

    return-void
.end method

.method public hideLoadingBar()V
    .registers 2

    const/16 v0, 0x8

    .line 90
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->setVisibility(I)V

    return-void
.end method

.method public onSizeChanged(IIII)V
    .registers 5

    .line 65
    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->ViewRect:Landroid/graphics/RectF;

    int-to-float p1, p1

    int-to-float p2, p2

    const/4 p4, 0x0

    invoke-virtual {p3, p4, p4, p1, p2}, Landroid/graphics/RectF;->set(FFFF)V

    .line 66
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->resetProgress()V

    return-void
.end method

.method public showLoadingBar()V
    .registers 2

    .line 84
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->resetProgress()V

    const/4 v0, 0x0

    .line 85
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->setVisibility(I)V

    return-void
.end method
