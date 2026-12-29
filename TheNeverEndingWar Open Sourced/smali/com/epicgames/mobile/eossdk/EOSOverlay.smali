###### Class com.epicgames.mobile.eossdk.EOSOverlay (com.epicgames.mobile.eossdk.EOSOverlay)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlay;
.super Ljava/lang/Object;
.source "EOSOverlay.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;
    }
.end annotation


# static fields
.field public static final OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

.field private static volatile ValidDomains:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 41
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    invoke-direct {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;-><init>()V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    .line 48
    sget-object v0, Ljava/util/Collections;->EMPTY_LIST:Ljava/util/List;

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->ValidDomains:Ljava/util/List;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 24
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static Cleanup()V
    .registers 1

    .line 289
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    invoke-interface {v0}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->Cleanup()V

    return-void
.end method

.method public static EndWebview(JJJ)V
    .registers 8

    .line 201
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    invoke-interface {v0, v1, p4, p5}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->EndWebview(Lcom/epicgames/mobile/eossdk/EOSOverlayId;J)V

    return-void
.end method

.method public static EvaluateJS(JJJLjava/lang/String;)V
    .registers 9

    .line 222
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    invoke-interface {v0, v1, p4, p5, p6}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->EvaluateJS(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V

    return-void
.end method

.method public static GetDPIScale(JJ)F
    .registers 6

    .line 284
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    invoke-interface {v0, v1}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->GetDPIScale(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)F

    move-result p0

    return p0
.end method

.method public static GetDisplaySettings(JJ)Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;
    .registers 6

    .line 156
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    invoke-interface {v0, v1}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->GetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    move-result-object p0

    return-object p0
.end method

.method public static GetEnabledForNextLaunch()Z
    .registers 1

    .line 257
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSPreferences;->GetEnabledForNextLaunch()Z

    move-result v0

    return v0
.end method

.method public static GetValidDomains()Ljava/util/List;
    .registers 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation

    .line 49
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->ValidDomains:Ljava/util/List;

    return-object v0
.end method

.method public static InvokeJavascriptCallback(Ljava/lang/String;JJZ)V
    .registers 13

    .line 242
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    move-object v1, p0

    move-wide v2, p1

    move-wide v4, p3

    move v6, p5

    invoke-interface/range {v0 .. v6}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->InvokeJavascriptCallback(Ljava/lang/String;JJZ)V

    return-void
.end method

.method public static LoadURL(JJLjava/lang/String;[Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 10

    move-wide v0, p0

    .line 181
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {p1, v0, v1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    move-object p2, p4

    move-object p3, p5

    move-object p4, p6

    move-object p5, p7

    invoke-interface/range {p0 .. p5}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->LoadURL(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    return-void
.end method

.method public static native OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V
.end method

.method public static native OnEvaluateJavascriptResult(JJJLjava/lang/String;)V
.end method

.method public static native OnExecuteJavascriptFunction(JJLjava/lang/String;)V
.end method

.method public static native OnLoadURL(JJZ)V
.end method

.method public static native RequestReloadSocialOverlay()V
.end method

.method public static SetDisplaySettings(JJLcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z
    .registers 7

    .line 136
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;-><init>(JJ)V

    invoke-interface {v0, v1, p4}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z

    move-result p0

    return p0
.end method

.method public static SetEnabledForNextLaunch(Z)V
    .registers 1

    .line 272
    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSPreferences;->SetEnabledForNextLaunch(Z)V

    return-void
.end method

.method public static SetValidDomains([Ljava/lang/String;)V
    .registers 1

    if-eqz p0, :cond_7

    .line 299
    invoke-static {p0}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object p0

    goto :goto_9

    .line 300
    :cond_7
    sget-object p0, Ljava/util/Collections;->EMPTY_LIST:Ljava/util/List;

    :goto_9
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->ValidDomains:Ljava/util/List;

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlay.BrowserStatus (com.epicgames.mobile.eossdk.EOSOverlay$BrowserStatus)
.class public final enum Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;
.super Ljava/lang/Enum;
.source "EOSOverlay.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlay;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "BrowserStatus"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

.field public static final enum BEGIN_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

.field public static final enum CLOSED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

.field public static final enum CRASHED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

.field public static final enum END_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

.field public static final enum LOAD_ERROR:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;
    .registers 5

    .line 26
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->BEGIN_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->END_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->LOAD_ERROR:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CLOSED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CRASHED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    filled-new-array {v0, v1, v2, v3, v4}, [Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 27
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    const-string v1, "BEGIN_LOAD"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->BEGIN_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 28
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    const-string v1, "END_LOAD"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->END_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 29
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    const-string v1, "LOAD_ERROR"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->LOAD_ERROR:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 30
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    const-string v1, "CLOSED"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CLOSED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 31
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    const-string v1, "CRASHED"

    const/4 v2, 0x4

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CRASHED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 26
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->$values()[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x1000,
            0x1000
        }
        names = {
            null,
            null
        }
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 26
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8000
        }
        names = {
            null
        }
    .end annotation

    .line 26
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;
    .registers 1

    .line 26
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    return-object v0
.end method
