###### Class com.epicgames.mobile.eossdk.EOSOverlayWebView (com.epicgames.mobile.eossdk.EOSOverlayWebView)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;
.super Landroid/webkit/WebView;
.source "EOSOverlayWebView.java"


# instance fields
.field private final Density:F

.field private DisplaySettings:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

.field final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;


# direct methods
.method public constructor <init>(Landroid/content/Context;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V
    .registers 3

    .line 43
    invoke-direct {p0, p1}, Landroid/webkit/WebView;-><init>(Landroid/content/Context;)V

    .line 44
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    .line 45
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    invoke-virtual {p1}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p1

    iget p1, p1, Landroid/util/DisplayMetrics;->density:F

    iput p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->Density:F

    return-void
.end method

.method private isWithinDisplaySettingsHitBox(FF)Z
    .registers 6

    .line 73
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->DisplaySettings:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    const/4 v1, 0x0

    if-nez v0, :cond_6

    return v1

    .line 78
    :cond_6
    iget-boolean v0, v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHitBox:Z

    const/4 v2, 0x1

    if-nez v0, :cond_c

    return v2

    .line 83
    :cond_c
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->DisplaySettings:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    iget-object v0, v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    .line 87
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->DisplaySettings:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    if-nez v0, :cond_1b

    .line 85
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    invoke-static {p1, p2, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isWithinDisplaySettingsHitBox(FFLandroid/graphics/Rect;)Z

    move-result p0

    return p0

    .line 87
    :cond_1b
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p0

    :cond_21
    invoke-interface {p0}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_34

    invoke-interface {p0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/graphics/Rect;

    .line 88
    invoke-static {p1, p2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isWithinDisplaySettingsHitBox(FFLandroid/graphics/Rect;)Z

    move-result v0

    if-eqz v0, :cond_21

    return v2

    :cond_34
    return v1
.end method

.method private static isWithinDisplaySettingsHitBox(FFLandroid/graphics/Rect;)Z
    .registers 5

    .line 97
    iget v0, p2, Landroid/graphics/Rect;->left:I

    int-to-float v0, v0

    cmpl-float v0, p0, v0

    if-ltz v0, :cond_24

    iget v0, p2, Landroid/graphics/Rect;->left:I

    iget v1, p2, Landroid/graphics/Rect;->right:I

    add-int/2addr v0, v1

    int-to-float v0, v0

    cmpg-float p0, p0, v0

    if-gtz p0, :cond_24

    iget p0, p2, Landroid/graphics/Rect;->top:I

    int-to-float p0, p0

    cmpl-float p0, p1, p0

    if-ltz p0, :cond_24

    iget p0, p2, Landroid/graphics/Rect;->top:I

    iget p2, p2, Landroid/graphics/Rect;->bottom:I

    add-int/2addr p0, p2

    int-to-float p0, p0

    cmpg-float p0, p1, p0

    if-gtz p0, :cond_24

    const/4 p0, 0x1

    return p0

    :cond_24
    const/4 p0, 0x0

    return p0
.end method


# virtual methods
.method public GetDensity()F
    .registers 1

    .line 40
    iget p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->Density:F

    return p0
.end method

.method public SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z
    .registers 2

    .line 57
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->DisplaySettings:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    const/4 p0, 0x1

    return p0
.end method

.method public destroy()V
    .registers 2

    .line 156
    invoke-super {p0}, Landroid/webkit/WebView;->destroy()V

    .line 158
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    if-eqz v0, :cond_12

    .line 159
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    invoke-virtual {v0, p0}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_12
    return-void
.end method

.method public onTouchEvent(Landroid/view/MotionEvent;)Z
    .registers 8

    .line 113
    invoke-virtual {p1}, Landroid/view/MotionEvent;->getX()F

    move-result v0

    iget v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->Density:F

    div-float/2addr v0, v1

    const/high16 v1, 0x3f000000    # 0.5f

    add-float/2addr v0, v1

    float-to-int v0, v0

    int-to-float v0, v0

    .line 114
    invoke-virtual {p1}, Landroid/view/MotionEvent;->getY()F

    move-result v2

    iget v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->Density:F

    div-float/2addr v2, v3

    add-float/2addr v2, v1

    float-to-int v1, v2

    int-to-float v1, v1

    .line 115
    invoke-direct {p0, v0, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isWithinDisplaySettingsHitBox(FF)Z

    move-result v2

    .line 117
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v3

    invoke-virtual {v3}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v3

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v5, " onTouchEvent, isWithinHitBox: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v5, ", isEnabled: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 119
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isEnabled()Z

    move-result v5

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v5, ", isClickable: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 120
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isClickable()Z

    move-result v5

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v5, ", X: "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    const-string v0, ", Y: "

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v1}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    const-string v0, ", Density: "

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->Density:F

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(F)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 117
    invoke-virtual {v3, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    if-eqz v2, :cond_80

    .line 126
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isEnabled()Z

    move-result v0

    if-eqz v0, :cond_80

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isClickable()Z

    move-result v0

    if-eqz v0, :cond_80

    .line 127
    invoke-super {p0, p1}, Landroid/webkit/WebView;->onTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    return p0

    :cond_80
    const/4 p0, 0x0

    return p0
.end method

.method public performClick()Z
    .registers 4

    .line 143
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " performClick, isEnabled: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 144
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isEnabled()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v2, ", isClickable: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 145
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isClickable()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 143
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 147
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isEnabled()Z

    move-result v0

    if-eqz v0, :cond_42

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->isClickable()Z

    move-result v0

    if-eqz v0, :cond_42

    .line 148
    invoke-super {p0}, Landroid/webkit/WebView;->performClick()Z

    move-result p0

    return p0

    :cond_42
    const/4 p0, 0x0

    return p0
.end method
