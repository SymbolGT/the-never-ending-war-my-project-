###### Class com.epicgames.mobile.eossdk.EOSCookies (com.epicgames.mobile.eossdk.EOSCookies)
.class public Lcom/epicgames/mobile/eossdk/EOSCookies;
.super Ljava/lang/Object;
.source "EOSCookies.java"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 13
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static RemoveAllCookies(Landroid/webkit/ValueCallback;)V
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/webkit/ValueCallback<",
            "Ljava/lang/Boolean;",
            ">;)V"
        }
    .end annotation

    .line 28
    invoke-static {}, Landroid/webkit/CookieManager;->getInstance()Landroid/webkit/CookieManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/webkit/CookieManager;->hasCookies()Z

    move-result v0

    if-eqz v0, :cond_12

    .line 29
    invoke-static {}, Landroid/webkit/CookieManager;->getInstance()Landroid/webkit/CookieManager;

    move-result-object v0

    invoke-virtual {v0, p0}, Landroid/webkit/CookieManager;->removeAllCookies(Landroid/webkit/ValueCallback;)V

    return-void

    :cond_12
    const/4 v0, 0x1

    .line 31
    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    invoke-interface {p0, v0}, Landroid/webkit/ValueCallback;->onReceiveValue(Ljava/lang/Object;)V

    return-void
.end method

.method public static SetCookies(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;)V
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;",
            "Landroid/webkit/ValueCallback<",
            "Ljava/lang/Boolean;",
            ">;)V"
        }
    .end annotation

    .line 54
    invoke-interface {p1}, Ljava/util/List;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_1a

    const/4 v0, 0x0

    .line 55
    invoke-interface {p1, v0}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    .line 56
    invoke-static {}, Landroid/webkit/CookieManager;->getInstance()Landroid/webkit/CookieManager;

    move-result-object v1

    new-instance v2, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;

    invoke-direct {v2, p0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;-><init>(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;)V

    invoke-virtual {v1, p0, v0, v2}, Landroid/webkit/CookieManager;->setCookie(Ljava/lang/String;Ljava/lang/String;Landroid/webkit/ValueCallback;)V

    return-void

    :cond_1a
    const/4 p0, 0x1

    .line 64
    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    invoke-interface {p2, p0}, Landroid/webkit/ValueCallback;->onReceiveValue(Ljava/lang/Object;)V

    return-void
.end method

.method static synthetic lambda$SetCookies$0(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;Ljava/lang/Boolean;)V
    .registers 5

    .line 57
    invoke-virtual {p3}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p3

    if-eqz p3, :cond_13

    const/4 p3, 0x1

    .line 58
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0

    invoke-interface {p1, p3, v0}, Ljava/util/List;->subList(II)Ljava/util/List;

    move-result-object p1

    invoke-static {p0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSCookies;->SetCookies(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;)V

    return-void

    :cond_13
    const/4 p0, 0x0

    .line 60
    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    invoke-interface {p2, p0}, Landroid/webkit/ValueCallback;->onReceiveValue(Ljava/lang/Object;)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSCookies$$ExternalSyntheticLambda0 (com.epicgames.mobile.eossdk.EOSCookies$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroid/webkit/ValueCallback;


# instance fields
.field public final synthetic f$0:Ljava/lang/String;

.field public final synthetic f$1:Ljava/util/List;

.field public final synthetic f$2:Landroid/webkit/ValueCallback;


# direct methods
.method public synthetic constructor <init>(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;)V
    .registers 4

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$0:Ljava/lang/String;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$1:Ljava/util/List;

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$2:Landroid/webkit/ValueCallback;

    return-void
.end method


# virtual methods
.method public final onReceiveValue(Ljava/lang/Object;)V
    .registers 4

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$0:Ljava/lang/String;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$1:Ljava/util/List;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSCookies$$ExternalSyntheticLambda0;->f$2:Landroid/webkit/ValueCallback;

    check-cast p1, Ljava/lang/Boolean;

    invoke-static {v0, v1, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSCookies;->lambda$SetCookies$0(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;Ljava/lang/Boolean;)V

    return-void
.end method
