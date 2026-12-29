###### Class com.epicgames.mobile.eossdk.EOSOverlayJavascriptInterface (com.epicgames.mobile.eossdk.EOSOverlayJavascriptInterface)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;
.super Ljava/lang/Object;
.source "EOSOverlayJavascriptInterface.java"


# instance fields
.field public final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;


# direct methods
.method public constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V
    .registers 2

    .line 24
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 25
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-void
.end method


# virtual methods
.method public GetNavHeight()Ljava/lang/String;
    .registers 1
    .annotation runtime Landroid/webkit/JavascriptInterface;
    .end annotation

    .line 82
    const-string p0, "48px"

    return-object p0
.end method

.method public GetNextJavascriptCallbackId()J
    .registers 5
    .annotation runtime Landroid/webkit/JavascriptInterface;
    .end annotation

    .line 42
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    invoke-interface {v0}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->GetNextJavascriptCallbackId()J

    move-result-wide v0

    .line 43
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v2

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v2

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSJSBridge.GetNextJavascriptCallbackId: , JavascriptCallbackId: "

    invoke-virtual {v3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    return-wide v0
.end method

.method public OnExecuteJavascriptFunction(JLjava/lang/String;)V
    .registers 7
    .annotation runtime Landroid/webkit/JavascriptInterface;
    .end annotation

    .line 72
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayJavascriptInterface.OnExecuteJavascriptFunction: , CallbackId: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string v2, ", JSONString: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 74
    invoke-static {p3}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 72
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 76
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OverlaySelector:Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-interface {v0, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;->OnExecuteJavascriptFunction(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V

    return-void
.end method
