###### Class com.unity3d.player.w (com.unity3d.player.w)
.class public final Lcom/unity3d/player/w;
.super Landroid/widget/EditText;
.source "SourceFile"


# instance fields
.field public final synthetic a:Lcom/unity3d/player/u;


# direct methods
.method public constructor <init>(Landroid/content/Context;Lcom/unity3d/player/u;)V
    .registers 3

    .line 84
    iput-object p2, p0, Lcom/unity3d/player/w;->a:Lcom/unity3d/player/u;

    invoke-direct {p0, p1}, Landroid/widget/EditText;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public final onEditorAction(I)V
    .registers 3

    const/4 v0, 0x6

    if-ne p1, v0, :cond_d

    .line 115
    iget-object p0, p0, Lcom/unity3d/player/w;->a:Lcom/unity3d/player/u;

    const/4 p1, 0x0

    .line 219
    invoke-virtual {p0}, Lcom/unity3d/player/u;->b()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0, p1}, Lcom/unity3d/player/u;->a(Ljava/lang/String;Z)V

    :cond_d
    return-void
.end method

.method public final onKeyPreIme(ILandroid/view/KeyEvent;)Z
    .registers 7

    const/4 v0, 0x4

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-ne p1, v0, :cond_15

    .line 92
    invoke-virtual {p2}, Landroid/view/KeyEvent;->getAction()I

    move-result p1

    if-ne p1, v2, :cond_14

    .line 93
    iget-object p0, p0, Lcom/unity3d/player/w;->a:Lcom/unity3d/player/u;

    .line 219
    invoke-virtual {p0}, Lcom/unity3d/player/u;->b()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1, v1}, Lcom/unity3d/player/u;->a(Ljava/lang/String;Z)V

    :cond_14
    return v2

    :cond_15
    const/16 v0, 0x54

    if-ne p1, v0, :cond_1a

    return v2

    :cond_1a
    const/16 v0, 0x42

    if-ne p1, v0, :cond_37

    .line 100
    invoke-virtual {p2}, Landroid/view/KeyEvent;->getAction()I

    move-result v0

    if-nez v0, :cond_37

    .line 101
    invoke-virtual {p0}, Landroid/widget/EditText;->getInputType()I

    move-result v0

    const/high16 v3, 0x20000

    and-int/2addr v0, v3

    if-nez v0, :cond_37

    .line 103
    iget-object p0, p0, Lcom/unity3d/player/w;->a:Lcom/unity3d/player/u;

    .line 219
    invoke-virtual {p0}, Lcom/unity3d/player/u;->b()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1, v1}, Lcom/unity3d/player/u;->a(Ljava/lang/String;Z)V

    return v2

    .line 107
    :cond_37
    invoke-super {p0, p1, p2}, Landroid/widget/EditText;->onKeyPreIme(ILandroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method public onSelectionChanged(II)V
    .registers 3

    .line 122
    invoke-super {p0, p1, p2}, Landroid/widget/EditText;->onSelectionChanged(II)V

    .line 123
    iget-object p0, p0, Lcom/unity3d/player/w;->a:Lcom/unity3d/player/u;

    sub-int/2addr p2, p1

    .line 239
    iget-object p0, p0, Lcom/unity3d/player/u;->b:Lcom/unity3d/player/UnityPlayerForActivityOrService;

    invoke-virtual {p0, p1, p2}, Lcom/unity3d/player/UnityPlayerForActivityOrService;->reportSoftInputSelection(II)V

    return-void
.end method
