###### Class com.epicgames.mobile.eossdk.EOSOverlayWebviewDisplaySettings (com.epicgames.mobile.eossdk.EOSOverlayWebviewDisplaySettings)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;
.super Ljava/lang/Object;
.source "EOSOverlayWebviewDisplaySettings.java"


# instance fields
.field public AdditionalHitBoxes:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Landroid/graphics/Rect;",
            ">;"
        }
    .end annotation
.end field

.field public HitBox:Landroid/graphics/Rect;

.field public ZIndex:I

.field public bEnableExclusiveInputMode:Z

.field public bHasCloseButton:Z

.field public bHasDarkenedBackground:Z

.field public bHitBox:Z

.field public bIsVisible:Z

.field public bUseSafeArea:Z


# direct methods
.method public constructor <init>()V
    .registers 3

    .line 16
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    .line 22
    iput v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->ZIndex:I

    const/4 v1, 0x1

    .line 29
    iput-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasCloseButton:Z

    .line 36
    iput-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasDarkenedBackground:Z

    .line 41
    iput-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bIsVisible:Z

    .line 48
    iput-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bEnableExclusiveInputMode:Z

    .line 50
    iput-boolean v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHitBox:Z

    const/4 v1, 0x0

    .line 51
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    .line 52
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    .line 57
    iput-boolean v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bUseSafeArea:Z

    return-void
.end method

.method private additionalHitBoxes()Ljava/lang/String;
    .registers 4

    .line 88
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    .line 89
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p0

    :goto_b
    invoke-interface {p0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_45

    invoke-interface {p0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/graphics/Rect;

    .line 90
    const-string v2, "AdditionalHitBox {HitBoxX="

    .line 91
    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 92
    iget v2, v1, Landroid/graphics/Rect;->left:I

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v2, ", HitBoxY="

    .line 93
    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v2, v1, Landroid/graphics/Rect;->top:I

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v2, ", HitBoxWidth="

    .line 94
    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v2, v1, Landroid/graphics/Rect;->right:I

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v2, ", HitBoxHeight="

    .line 95
    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v1, v1, Landroid/graphics/Rect;->bottom:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, "}"

    .line 96
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    goto :goto_b

    .line 98
    :cond_45
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method


# virtual methods
.method public addAdditionalHitBoxes(IIII)V
    .registers 6

    .line 109
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    if-nez v0, :cond_b

    .line 110
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    .line 112
    :cond_b
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    new-instance v0, Landroid/graphics/Rect;

    invoke-direct {v0, p1, p2, p3, p4}, Landroid/graphics/Rect;-><init>(IIII)V

    invoke-interface {p0, v0}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    return-void
.end method

.method public setHitBox(IIII)V
    .registers 6

    .line 102
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    if-nez v0, :cond_b

    .line 103
    new-instance v0, Landroid/graphics/Rect;

    invoke-direct {v0}, Landroid/graphics/Rect;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    .line 105
    :cond_b
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    invoke-virtual {p0, p1, p2, p3, p4}, Landroid/graphics/Rect;->set(IIII)V

    return-void
.end method

.method public toString()Ljava/lang/String;
    .registers 3

    .line 62
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "EOSOverlayWebviewDisplaySettings{ZIndex="

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    .line 64
    iget v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->ZIndex:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", bHasCloseButton="

    .line 65
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasCloseButton:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v1, ", bHasDarkenedBackground="

    .line 66
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasDarkenedBackground:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v1, ", bIsVisible="

    .line 67
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bIsVisible:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v1, ", bEnableExclusiveInputMode="

    .line 68
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bEnableExclusiveInputMode:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v1, ", bHitBox="

    .line 69
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHitBox:Z

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    .line 71
    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    if-eqz v1, :cond_72

    .line 72
    const-string v1, ", HitBoxX="

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    iget v1, v1, Landroid/graphics/Rect;->left:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", HitBoxY="

    .line 73
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    iget v1, v1, Landroid/graphics/Rect;->top:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", HitBoxWidth="

    .line 74
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    iget v1, v1, Landroid/graphics/Rect;->right:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", HitBoxHeight="

    .line 75
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->HitBox:Landroid/graphics/Rect;

    iget v1, v1, Landroid/graphics/Rect;->bottom:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 77
    :cond_72
    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->AdditionalHitBoxes:Ljava/util/List;

    if-eqz v1, :cond_7d

    .line 78
    invoke-direct {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->additionalHitBoxes()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 81
    :cond_7d
    const-string v1, ", bUseSafeArea="

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-boolean p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bUseSafeArea:Z

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const/16 p0, 0x7d

    .line 82
    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    .line 84
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method
