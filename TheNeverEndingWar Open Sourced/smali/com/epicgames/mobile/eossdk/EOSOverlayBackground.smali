###### Class com.epicgames.mobile.eossdk.EOSOverlayBackground (com.epicgames.mobile.eossdk.EOSOverlayBackground)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;
.super Landroid/view/View;
.source "EOSOverlayBackground.java"


# direct methods
.method public constructor <init>(Landroid/content/Context;Landroid/view/ViewGroup;)V
    .registers 4

    .line 17
    invoke-direct {p0, p1}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    const/16 p1, 0xcc

    const/16 v0, 0x12

    .line 18
    invoke-static {p1, v0, v0, v0}, Landroid/graphics/Color;->argb(IIII)I

    move-result p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->setBackgroundColor(I)V

    .line 20
    new-instance p1, Landroid/widget/FrameLayout$LayoutParams;

    const/4 v0, -0x1

    invoke-direct {p1, v0, v0}, Landroid/widget/FrameLayout$LayoutParams;-><init>(II)V

    invoke-virtual {p2, p0, p1}, Landroid/view/ViewGroup;->addView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    .line 22
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->hideBackground()V

    .line 23
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->invalidate()V

    return-void
.end method


# virtual methods
.method public destroy()V
    .registers 2

    const/4 v0, 0x0

    .line 28
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    .line 29
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    if-eqz v0, :cond_13

    .line 30
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_13
    return-void
.end method

.method public hideBackground()V
    .registers 2

    const/16 v0, 0x8

    .line 36
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->setVisibility(I)V

    return-void
.end method

.method public showBackground()V
    .registers 2

    const/4 v0, 0x0

    .line 41
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->setVisibility(I)V

    return-void
.end method
