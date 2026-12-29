###### Class com.epicgames.mobile.eossdk.EOSOverlayClosedButton (com.epicgames.mobile.eossdk.EOSOverlayClosedButton)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;
.super Landroid/view/View;
.source "EOSOverlayClosedButton.java"

# interfaces
.implements Landroid/view/View$OnTouchListener;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;
    }
.end annotation


# static fields
.field private static final CLICK_DRAG_TOLERANCE:F = 10.0f


# instance fields
.field private final Area:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;

.field private final CrossOutlinePaint:Landroid/graphics/Paint;

.field private final CrossPaint:Landroid/graphics/Paint;

.field final HalfSize:F

.field final LargeMargin:F

.field final OutlineSize:F

.field private OverlayBrowser:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

.field RectWidth:F

.field SafeSpaceHeight:F

.field SafeSpaceWidth:F

.field final ShortMargin:F

.field private StartedTouchInside:Z

.field private final ViewRect:Landroid/graphics/RectF;

.field private downDisplacementX:F

.field private downDisplacementY:F

.field private downRawX:F

.field private downRawY:F

.field private xDisplacement:F

.field private yDisplacement:F


# direct methods
.method public constructor <init>(Landroid/content/Context;Landroid/view/ViewGroup;Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)V
    .registers 5

    .line 104
    invoke-direct {p0, p1}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    const/high16 p1, 0x41700000    # 15.0f

    .line 26
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->HalfSize:F

    const/high16 p1, 0x40000000    # 2.0f

    .line 27
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->OutlineSize:F

    const/high16 p1, 0x41d80000    # 27.0f

    .line 28
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->ShortMargin:F

    const/high16 p1, 0x42400000    # 48.0f

    .line 29
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->LargeMargin:F

    .line 30
    new-instance p1, Landroid/graphics/RectF;

    invoke-direct {p1}, Landroid/graphics/RectF;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->ViewRect:Landroid/graphics/RectF;

    const/4 p1, 0x0

    .line 33
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->RectWidth:F

    .line 34
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceWidth:F

    .line 35
    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceHeight:F

    const/4 p1, 0x0

    .line 36
    iput-boolean p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->StartedTouchInside:Z

    .line 106
    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->OverlayBrowser:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    .line 107
    new-instance p1, Landroid/graphics/Paint;

    invoke-direct {p1}, Landroid/graphics/Paint;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossPaint:Landroid/graphics/Paint;

    const/4 p3, -0x1

    .line 108
    invoke-virtual {p1, p3}, Landroid/graphics/Paint;->setColor(I)V

    const/high16 v0, 0x40a00000    # 5.0f

    .line 109
    invoke-virtual {p1, v0}, Landroid/graphics/Paint;->setStrokeWidth(F)V

    .line 110
    new-instance p1, Landroid/graphics/Paint;

    invoke-direct {p1}, Landroid/graphics/Paint;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossOutlinePaint:Landroid/graphics/Paint;

    const/high16 v0, -0x1000000

    .line 111
    invoke-virtual {p1, v0}, Landroid/graphics/Paint;->setColor(I)V

    const/high16 v0, 0x41200000    # 10.0f

    .line 112
    invoke-virtual {p1, v0}, Landroid/graphics/Paint;->setStrokeWidth(F)V

    .line 114
    new-instance p1, Landroid/widget/FrameLayout$LayoutParams;

    invoke-direct {p1, p3, p3}, Landroid/widget/FrameLayout$LayoutParams;-><init>(II)V

    invoke-virtual {p2, p0, p1}, Landroid/view/ViewGroup;->addView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    .line 116
    new-instance p1, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;

    invoke-direct {p1, p0, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;)V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->Area:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;

    .line 118
    invoke-virtual {p0, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    .line 119
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->hideCloseButton()V

    const/4 p1, 0x0

    .line 121
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setOutlineProvider(Landroid/view/ViewOutlineProvider;)V

    .line 122
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->invalidate()V

    return-void
.end method

.method private setLandscapeMode()V
    .registers 2

    const/high16 v0, 0x42400000    # 48.0f

    .line 140
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->pixelsFromDp(F)F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceWidth:F

    const/high16 v0, 0x41d80000    # 27.0f

    .line 141
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->pixelsFromDp(F)F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceHeight:F

    return-void
.end method

.method private setPortraitMode()V
    .registers 2

    const/high16 v0, 0x41d80000    # 27.0f

    .line 145
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->pixelsFromDp(F)F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceWidth:F

    const/high16 v0, 0x42400000    # 48.0f

    .line 146
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->pixelsFromDp(F)F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceHeight:F

    return-void
.end method


# virtual methods
.method public GetOriginX()F
    .registers 3

    .line 172
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->RectWidth:F

    iget v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceWidth:F

    sub-float/2addr v0, v1

    const/high16 v1, 0x41f00000    # 30.0f

    add-float/2addr v0, v1

    iget p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->xDisplacement:F

    add-float/2addr v0, p0

    return v0
.end method

.method public GetOriginY()F
    .registers 3

    .line 177
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->SafeSpaceHeight:F

    const/high16 v1, 0x41f00000    # 30.0f

    sub-float/2addr v0, v1

    iget p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->yDisplacement:F

    add-float/2addr v0, p0

    return v0
.end method

.method public IsTouchInside(FF)Z
    .registers 8

    .line 228
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginX()F

    move-result v0

    .line 229
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginY()F

    move-result p0

    .line 231
    new-instance v1, Landroid/graphics/RectF;

    const/high16 v2, 0x41700000    # 15.0f

    sub-float v3, v0, v2

    sub-float v2, p0, v2

    const/high16 v4, 0x42340000    # 45.0f

    add-float/2addr v0, v4

    add-float/2addr p0, v4

    invoke-direct {v1, v3, v2, v0, p0}, Landroid/graphics/RectF;-><init>(FFFF)V

    .line 238
    invoke-virtual {v1, p1, p2}, Landroid/graphics/RectF;->contains(FF)Z

    move-result p0

    return p0
.end method

.method public destroy()V
    .registers 2

    .line 127
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->Area:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->disable()V

    const/4 v0, 0x0

    .line 128
    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->OverlayBrowser:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    .line 129
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    .line 130
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    if-eqz v0, :cond_1a

    .line 131
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_1a
    return-void
.end method

.method public draw(Landroid/graphics/Canvas;)V
    .registers 13

    .line 181
    invoke-super {p0, p1}, Landroid/view/View;->draw(Landroid/graphics/Canvas;)V

    .line 184
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginX()F

    move-result v1

    .line 185
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginY()F

    move-result v2

    const/high16 v0, 0x40000000    # 2.0f

    sub-float v4, v1, v0

    sub-float v5, v2, v0

    add-float v3, v1, v0

    const/high16 v9, 0x41f00000    # 30.0f

    add-float v6, v3, v9

    add-float/2addr v0, v2

    add-float v7, v0, v9

    .line 187
    iget-object v8, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossOutlinePaint:Landroid/graphics/Paint;

    move-object v3, p1

    invoke-virtual/range {v3 .. v8}, Landroid/graphics/Canvas;->drawLine(FFFFLandroid/graphics/Paint;)V

    move-object v0, v3

    .line 193
    iget-object v8, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossOutlinePaint:Landroid/graphics/Paint;

    move v3, v7

    move v7, v5

    move v5, v3

    move-object v3, v0

    invoke-virtual/range {v3 .. v8}, Landroid/graphics/Canvas;->drawLine(FFFFLandroid/graphics/Paint;)V

    add-float v3, v1, v9

    add-float v4, v2, v9

    .line 199
    iget-object v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossPaint:Landroid/graphics/Paint;

    invoke-virtual/range {v0 .. v5}, Landroid/graphics/Canvas;->drawLine(FFFFLandroid/graphics/Paint;)V

    .line 205
    iget-object v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->CrossPaint:Landroid/graphics/Paint;

    move v10, v4

    move v4, v2

    move v2, v10

    invoke-virtual/range {v0 .. v5}, Landroid/graphics/Canvas;->drawLine(FFFFLandroid/graphics/Paint;)V

    .line 212
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->invalidate()V

    return-void
.end method

.method public hideCloseButton()V
    .registers 2

    const/16 v0, 0x8

    .line 224
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setVisibility(I)V

    return-void
.end method

.method public onSizeChanged(IIII)V
    .registers 9

    const/4 v0, 0x0

    .line 151
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->xDisplacement:F

    .line 152
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->yDisplacement:F

    .line 153
    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->ViewRect:Landroid/graphics/RectF;

    int-to-float v2, p1

    int-to-float v3, p2

    invoke-virtual {v1, v0, v0, v2, v3}, Landroid/graphics/RectF;->set(FFFF)V

    .line 154
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->ViewRect:Landroid/graphics/RectF;

    invoke-virtual {v0}, Landroid/graphics/RectF;->width()F

    move-result v0

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->RectWidth:F

    if-nez p3, :cond_22

    if-nez p4, :cond_22

    if-le p1, p2, :cond_1e

    .line 159
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setLandscapeMode()V

    return-void

    .line 161
    :cond_1e
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setPortraitMode()V

    return-void

    :cond_22
    if-ge p1, p3, :cond_2a

    if-le p2, p4, :cond_2a

    .line 164
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setPortraitMode()V

    return-void

    :cond_2a
    if-ne p1, p4, :cond_31

    if-ne p2, p3, :cond_31

    .line 166
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setLandscapeMode()V

    :cond_31
    return-void
.end method

.method public onTouch(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .registers 10

    .line 243
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getAction()I

    move-result v0

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-eqz v0, :cond_85

    if-eq v0, v2, :cond_5d

    const/4 v3, 0x2

    if-eq v0, v3, :cond_e

    return v1

    .line 262
    :cond_e
    invoke-virtual {p1}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup$MarginLayoutParams;

    .line 264
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginX()F

    move-result v1

    iget v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->xDisplacement:F

    sub-float/2addr v1, v3

    .line 265
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->GetOriginY()F

    move-result v3

    iget v4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->yDisplacement:F

    sub-float/2addr v3, v4

    .line 266
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawX()F

    move-result v4

    iget v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downDisplacementX:F

    sub-float/2addr v4, v5

    .line 267
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawY()F

    move-result p2

    iget v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downDisplacementY:F

    sub-float/2addr p2, v5

    add-float/2addr v1, v4

    add-float/2addr v3, p2

    .line 271
    invoke-virtual {p1}, Landroid/view/View;->getWidth()I

    move-result v5

    .line 272
    invoke-virtual {p1}, Landroid/view/View;->getHeight()I

    move-result p1

    .line 274
    iget v6, v0, Landroid/view/ViewGroup$MarginLayoutParams;->leftMargin:I

    int-to-float v6, v6

    cmpl-float v6, v1, v6

    if-lez v6, :cond_5c

    iget v6, v0, Landroid/view/ViewGroup$MarginLayoutParams;->rightMargin:I

    sub-int/2addr v5, v6

    int-to-float v5, v5

    cmpg-float v1, v1, v5

    if-gez v1, :cond_5c

    iget v1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->topMargin:I

    int-to-float v1, v1

    cmpl-float v1, v3, v1

    if-lez v1, :cond_5c

    iget v0, v0, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    sub-int/2addr p1, v0

    int-to-float p1, p1

    cmpg-float p1, v3, p1

    if-gez p1, :cond_5c

    .line 280
    iput v4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->xDisplacement:F

    .line 281
    iput p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->yDisplacement:F

    :cond_5c
    return v2

    .line 287
    :cond_5d
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawX()F

    move-result p1

    .line 288
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawY()F

    move-result p2

    .line 290
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downRawX:F

    sub-float/2addr p1, v0

    .line 291
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downRawY:F

    sub-float/2addr p2, v0

    .line 293
    iput-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->StartedTouchInside:Z

    .line 295
    invoke-static {p1}, Ljava/lang/Math;->abs(F)F

    move-result p1

    const/high16 v0, 0x41200000    # 10.0f

    cmpg-float p1, p1, v0

    if-gez p1, :cond_84

    invoke-static {p2}, Ljava/lang/Math;->abs(F)F

    move-result p1

    cmpg-float p1, p1, v0

    if-gez p1, :cond_84

    .line 296
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->performClick()Z

    move-result p0

    return p0

    :cond_84
    return v2

    .line 246
    :cond_85
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawX()F

    move-result p1

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downRawX:F

    .line 247
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getRawY()F

    move-result p1

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downRawY:F

    .line 249
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downRawX:F

    iget v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->xDisplacement:F

    sub-float/2addr v0, v3

    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downDisplacementX:F

    .line 250
    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->yDisplacement:F

    sub-float/2addr p1, v0

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->downDisplacementY:F

    .line 253
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getX()F

    move-result p1

    invoke-virtual {p2}, Landroid/view/MotionEvent;->getY()F

    move-result p2

    invoke-virtual {p0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->IsTouchInside(FF)Z

    move-result p1

    if-eqz p1, :cond_ae

    .line 256
    iput-boolean v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->StartedTouchInside:Z

    return v2

    :cond_ae
    return v1
.end method

.method public performClick()Z
    .registers 2

    .line 307
    invoke-super {p0}, Landroid/view/View;->performClick()Z

    .line 309
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->OverlayBrowser:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    if-eqz p0, :cond_b

    const/4 v0, 0x0

    .line 311
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EndWebview(Z)Z

    :cond_b
    const/4 p0, 0x1

    return p0
.end method

.method public pixelsFromDp(F)F
    .registers 2

    .line 136
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getContext()Landroid/content/Context;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p0

    iget p0, p0, Landroid/util/DisplayMetrics;->density:F

    mul-float/2addr p1, p0

    return p1
.end method

.method public showCloseButton()V
    .registers 2

    const/4 v0, 0x0

    .line 218
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setVisibility(I)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayClosedButton.SafeArea (com.epicgames.mobile.eossdk.EOSOverlayClosedButton$SafeArea)
.class Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;
.super Landroid/view/OrientationEventListener;
.source "EOSOverlayClosedButton.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = "SafeArea"
.end annotation


# instance fields
.field final mButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

.field final synthetic this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;


# direct methods
.method public constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;)V
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8010,
            0x10
        }
        names = {
            null,
            null
        }
    .end annotation

    .line 49
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    .line 50
    invoke-virtual {p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-direct {p0, p1}, Landroid/view/OrientationEventListener;-><init>(Landroid/content/Context;)V

    .line 51
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->mButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    const/4 p1, 0x0

    .line 52
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->onOrientationChanged(I)V

    .line 53
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->enable()V

    return-void
.end method

.method private GetNavigationBarHeight(I)I
    .registers 3

    const/4 v0, 0x1

    if-ne p1, v0, :cond_6

    .line 84
    const-string p1, "navigation_bar_height"

    goto :goto_8

    :cond_6
    const-string p1, "navigation_bar_height_landscape"

    .line 85
    :goto_8
    invoke-direct {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetResource(Ljava/lang/String;)I

    move-result p0

    div-int/lit8 p0, p0, 0x2

    return p0
.end method

.method private GetResource(Ljava/lang/String;)I
    .registers 4

    .line 92
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->mButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    .line 93
    const-string v0, "dimen"

    const-string v1, "android"

    invoke-virtual {p0, p1, v0, v1}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result p1

    if-lez p1, :cond_15

    .line 95
    invoke-virtual {p0, p1}, Landroid/content/res/Resources;->getDimensionPixelSize(I)I

    move-result p0

    return p0

    :cond_15
    const/4 p0, 0x0

    return p0
.end method

.method private GetStatusBarHeight()I
    .registers 2

    .line 88
    const-string v0, "status_bar_height"

    invoke-direct {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetResource(Ljava/lang/String;)I

    move-result p0

    div-int/lit8 p0, p0, 0x2

    return p0
.end method


# virtual methods
.method public onOrientationChanged(I)V
    .registers 6

    .line 58
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getContext()Landroid/content/Context;

    move-result-object p1

    const-string v0, "window"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/view/WindowManager;

    invoke-interface {p1}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object p1

    .line 59
    invoke-virtual {p1}, Landroid/view/Display;->getRotation()I

    move-result p1

    .line 61
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->mButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup$MarginLayoutParams;

    const/4 v1, 0x1

    const/16 v2, 0x1e

    if-eqz p1, :cond_46

    const/4 v3, 0x2

    if-ne p1, v3, :cond_27

    goto :goto_46

    :cond_27
    if-ne p1, v1, :cond_32

    .line 70
    iput v2, v0, Landroid/view/ViewGroup$MarginLayoutParams;->leftMargin:I

    .line 71
    invoke-direct {p0, v3}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetNavigationBarHeight(I)I

    move-result p1

    iput p1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->rightMargin:I

    goto :goto_3d

    :cond_32
    const/4 v1, 0x3

    if-ne p1, v1, :cond_3d

    .line 73
    invoke-direct {p0, v3}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetNavigationBarHeight(I)I

    move-result p1

    iput p1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->leftMargin:I

    .line 74
    iput v2, v0, Landroid/view/ViewGroup$MarginLayoutParams;->rightMargin:I

    .line 76
    :cond_3d
    :goto_3d
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetStatusBarHeight()I

    move-result p1

    iput p1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->topMargin:I

    .line 77
    iput v2, v0, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    goto :goto_56

    .line 64
    :cond_46
    :goto_46
    iput v2, v0, Landroid/view/ViewGroup$MarginLayoutParams;->leftMargin:I

    .line 65
    iput v2, v0, Landroid/view/ViewGroup$MarginLayoutParams;->rightMargin:I

    .line 66
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetStatusBarHeight()I

    move-result p1

    iput p1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->topMargin:I

    .line 67
    invoke-direct {p0, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->GetNavigationBarHeight(I)I

    move-result p1

    iput p1, v0, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    .line 80
    :goto_56
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton$SafeArea;->mButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->setLayoutParams(Landroid/view/ViewGroup$LayoutParams;)V

    return-void
.end method
