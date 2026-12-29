###### Class com.epicgames.mobile.eossdk.EOSOverlayWidgetManager (com.epicgames.mobile.eossdk.EOSOverlayWidgetManager)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;
.super Ljava/lang/Object;
.source "EOSOverlayWidgetManager.java"

# interfaces
.implements Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;


# instance fields
.field private final Browsers:Ljava/util/concurrent/ConcurrentHashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/ConcurrentHashMap<",
            "Lcom/epicgames/mobile/eossdk/EOSOverlayId;",
            "Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;",
            ">;"
        }
    .end annotation
.end field

.field private final CallbackBrowsers:Ljava/util/concurrent/ConcurrentHashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/ConcurrentHashMap<",
            "Ljava/lang/Long;",
            "Lcom/epicgames/mobile/eossdk/EOSOverlayId;",
            ">;"
        }
    .end annotation
.end field

.field private final NextJavascriptCallbackId:Ljava/util/concurrent/atomic/AtomicLong;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 33
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 42
    new-instance v0, Ljava/util/concurrent/ConcurrentHashMap;

    invoke-direct {v0}, Ljava/util/concurrent/ConcurrentHashMap;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    .line 49
    new-instance v0, Ljava/util/concurrent/atomic/AtomicLong;

    invoke-direct {v0}, Ljava/util/concurrent/atomic/AtomicLong;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->NextJavascriptCallbackId:Ljava/util/concurrent/atomic/AtomicLong;

    .line 61
    new-instance v0, Ljava/util/concurrent/ConcurrentHashMap;

    invoke-direct {v0}, Ljava/util/concurrent/ConcurrentHashMap;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->CallbackBrowsers:Ljava/util/concurrent/ConcurrentHashMap;

    .line 34
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "Starting embedded EOSOverlayWidgetManager"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    return-void
.end method

.method private NewBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;
    .registers 10

    .line 223
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetActivity()Landroid/app/Activity;

    move-result-object v0

    if-nez v0, :cond_24

    .line 225
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.NewBrowser: no activity available"

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    return-object p0

    .line 229
    :cond_24
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object v1

    if-eqz v1, :cond_54

    .line 231
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v2

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v2

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v4, " EOSOverlayWidgetManager.NewBrowser, Received LoadURL request with browser already open. Closing existing browser, URL: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 233
    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    .line 231
    invoke-virtual {v2, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p2, 0x0

    .line 235
    invoke-virtual {v1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EndWebview(Z)Z

    .line 236
    invoke-virtual {p0, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->UnregisterBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)Z

    .line 239
    :cond_54
    new-instance p2, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    invoke-direct {p2, v0, p1, p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;-><init>(Landroid/app/Activity;Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    .line 240
    invoke-virtual {p0, p2, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->RegisterBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Z

    move-result p0

    if-nez p0, :cond_7b

    .line 242
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.NewBrowser, Failed to create new Browser"

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    :cond_7b
    return-object p2
.end method


# virtual methods
.method public Cleanup()V
    .registers 4

    .line 420
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentHashMap;->values()Ljava/util/Collection;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Collection;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_a
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_1b

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    const/4 v2, 0x0

    .line 421
    invoke-virtual {v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EndWebview(Z)Z

    goto :goto_a

    .line 423
    :cond_1b
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentHashMap;->clear()V

    .line 424
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->CallbackBrowsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {p0}, Ljava/util/concurrent/ConcurrentHashMap;->clear()V

    return-void
.end method

.method public EndWebview(Lcom/epicgames/mobile/eossdk/EOSOverlayId;J)V
    .registers 4

    .line 263
    new-instance p2, Ljava/util/concurrent/FutureTask;

    new-instance p3, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;

    invoke-direct {p3, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V

    invoke-direct {p2, p3}, Ljava/util/concurrent/FutureTask;-><init>(Ljava/util/concurrent/Callable;)V

    .line 275
    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSSDK;->RunOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public EvaluateJS(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V
    .registers 16

    .line 349
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetActivity()Landroid/app/Activity;

    move-result-object v0

    if-nez v0, :cond_30

    .line 350
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v3, " EOSOverlayWidgetManager.EvaluateJS: no activity available, RequestId: "

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 352
    iget-wide v4, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-wide v6, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    const-string v10, "{\"isOk\":false,\"error\":\"no activity available\"}"

    move-wide v8, p2

    invoke-static/range {v4 .. v10}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnEvaluateJavascriptResult(JJJLjava/lang/String;)V

    return-void

    .line 357
    :cond_30
    new-instance v6, Ljava/util/concurrent/FutureTask;

    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;

    move-object v1, p0

    move-object v2, p1

    move-wide v3, p2

    move-object v5, p4

    invoke-direct/range {v0 .. v5}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V

    invoke-direct {v6, v0}, Ljava/util/concurrent/FutureTask;-><init>(Ljava/util/concurrent/Callable;)V

    .line 367
    invoke-static {v6}, Lcom/epicgames/mobile/eossdk/EOSSDK;->RunOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;
    .registers 2

    .line 101
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {p0, p1}, Ljava/util/concurrent/ConcurrentHashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    return-object p0
.end method

.method public GetDPIScale(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)F
    .registers 4

    .line 434
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-eqz p0, :cond_b

    .line 436
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->GetDPIScale()F

    move-result p0

    return p0

    .line 439
    :cond_b
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "Failed to get DPI scale for "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/high16 p0, 0x7fc00000    # Float.NaN

    return p0
.end method

.method public GetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;
    .registers 3

    .line 323
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-nez p0, :cond_24

    .line 325
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.GetDisplaySettings, No such browser can be found"

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    return-object p0

    .line 329
    :cond_24
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->GetDisplaySettings()Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    move-result-object p0

    return-object p0
.end method

.method public GetNextJavascriptCallbackId()J
    .registers 3

    .line 145
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->NextJavascriptCallbackId:Ljava/util/concurrent/atomic/AtomicLong;

    invoke-virtual {p0}, Ljava/util/concurrent/atomic/AtomicLong;->getAndIncrement()J

    move-result-wide v0

    return-wide v0
.end method

.method public InvokeJavascriptCallback(Ljava/lang/String;JJZ)V
    .registers 16

    .line 386
    new-instance v0, Ljava/util/concurrent/FutureTask;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;

    move-object v2, p0

    move-object v7, p1

    move-wide v5, p2

    move-wide v3, p4

    move v8, p6

    invoke-direct/range {v1 .. v8}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;JJLjava/lang/String;Z)V

    invoke-direct {v0, v1}, Ljava/util/concurrent/FutureTask;-><init>(Ljava/util/concurrent/Callable;)V

    .line 414
    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->RunOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public LoadURL(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 13

    .line 194
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetActivity()Landroid/app/Activity;

    move-result-object v0

    if-nez v0, :cond_2b

    .line 195
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p3, " EOSOverlayWidgetManager.LoadURL: no activity available"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p0, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 196
    iget-wide p2, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-wide p0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    const/4 p4, 0x0

    invoke-static {p2, p3, p0, p1, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    return-void

    :cond_2b
    if-nez p5, :cond_49

    .line 201
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWidgetManager.LoadURL: no DisplaySettings, creating default ones instead"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    :cond_49
    if-eqz p5, :cond_4c

    goto :goto_51

    .line 204
    :cond_4c
    new-instance p5, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    invoke-direct {p5}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;-><init>()V

    :goto_51
    move-object v5, p5

    .line 206
    new-instance p5, Ljava/util/concurrent/FutureTask;

    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;

    move-object v1, p0

    move-object v2, p1

    move-object v3, p2

    move-object v6, p3

    move-object v4, p4

    invoke-direct/range {v0 .. v6}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;[Ljava/lang/String;)V

    invoke-direct {p5, v0}, Ljava/util/concurrent/FutureTask;-><init>(Ljava/util/concurrent/Callable;)V

    .line 216
    invoke-static {p5}, Lcom/epicgames/mobile/eossdk/EOSSDK;->RunOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public OnExecuteJavascriptFunction(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V
    .registers 5

    .line 161
    invoke-virtual {p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->StoreOverlayIdForCallback(Lcom/epicgames/mobile/eossdk/EOSOverlayId;J)Z

    move-result p0

    if-nez p0, :cond_37

    .line 162
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p4, Ljava/lang/StringBuilder;

    invoke-direct {p4}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.OnExecuteJavascriptFunction, StoreOverlayIdForCallback failed, CallbackId: "

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p4, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string p1, ", \n"

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    new-instance p1, Ljava/lang/Exception;

    invoke-direct {p1}, Ljava/lang/Exception;-><init>()V

    .line 165
    invoke-static {p1}, Landroid/util/Log;->getStackTraceString(Ljava/lang/Throwable;)Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    .line 162
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void

    .line 169
    :cond_37
    iget-wide p2, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-wide p0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    invoke-static {p2, p3, p0, p1, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnExecuteJavascriptFunction(JJLjava/lang/String;)V

    return-void
.end method

.method public RegisterBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Z
    .registers 3

    .line 116
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {p0, p2, p1}, Ljava/util/concurrent/ConcurrentHashMap;->putIfAbsent(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    if-nez p0, :cond_a

    const/4 p0, 0x1

    return p0

    :cond_a
    const/4 p0, 0x0

    return p0
.end method

.method public RetrieveOverlayIdForCallback(J)Lcom/epicgames/mobile/eossdk/EOSOverlayId;
    .registers 3

    .line 87
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->CallbackBrowsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-static {p1, p2}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p1

    invoke-virtual {p0, p1}, Ljava/util/concurrent/ConcurrentHashMap;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-object p0
.end method

.method public SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z
    .registers 5

    if-nez p2, :cond_23

    .line 293
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p2

    invoke-virtual {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p2

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v1, " EOSOverlayWidgetManager.SetDisplaySettings: no DisplaySettings, creating default ones instead"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p2, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 294
    new-instance p2, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    invoke-direct {p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;-><init>()V

    .line 297
    :cond_23
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-nez p0, :cond_47

    .line 299
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.SetDisplaySettings, No such browser can be found"

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0

    .line 304
    :cond_47
    invoke-virtual {p0, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    const/4 p0, 0x1

    return p0
.end method

.method public StoreOverlayIdForCallback(Lcom/epicgames/mobile/eossdk/EOSOverlayId;J)Z
    .registers 4

    .line 73
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->CallbackBrowsers:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-static {p2, p3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p2

    invoke-virtual {p0, p2, p1}, Ljava/util/concurrent/ConcurrentHashMap;->putIfAbsent(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    if-nez p0, :cond_e

    const/4 p0, 0x1

    return p0

    :cond_e
    const/4 p0, 0x0

    return p0
.end method

.method public UnregisterBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)Z
    .registers 2

    .line 131
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->Browsers:Ljava/util/concurrent/ConcurrentHashMap;

    iget-object p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p0, p1}, Ljava/util/concurrent/ConcurrentHashMap;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    if-eqz p0, :cond_c

    const/4 p0, 0x1

    return p0

    :cond_c
    const/4 p0, 0x0

    return p0
.end method

.method synthetic lambda$EndWebview$1$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Ljava/lang/Void;
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 264
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object v0

    const/4 v1, 0x0

    if-nez v0, :cond_24

    .line 266
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.EndWebview, No such browser can be found"

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-object v1

    :cond_24
    const/4 p1, 0x0

    .line 271
    invoke-virtual {v0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EndWebview(Z)Z

    .line 272
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->UnregisterBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)Z

    return-object v1
.end method

.method synthetic lambda$EvaluateJS$2$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)Ljava/lang/Boolean;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 358
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-nez p0, :cond_2b

    .line 360
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p4, Ljava/lang/StringBuilder;

    invoke-direct {p4}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p1, " EOSOverlayWidgetManager.EvaluateJS, Eval JS Failed because no such browser can be found, RequestId: "

    invoke-virtual {p4, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p4, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    .line 363
    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    :cond_2b
    const/4 p1, 0x1

    .line 365
    invoke-virtual {p0, p2, p3, p1, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EvaluateJS(JZLjava/lang/String;)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

.method synthetic lambda$InvokeJavascriptCallback$3$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(JJLjava/lang/String;Z)Ljava/lang/Boolean;
    .registers 11
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 387
    invoke-virtual {p0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->RetrieveOverlayIdForCallback(J)Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    move-result-object v0

    const/4 v1, 0x0

    .line 393
    invoke-static {v1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v1

    if-nez v0, :cond_2f

    .line 389
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p5, Ljava/lang/StringBuilder;

    invoke-direct {p5}, Ljava/lang/StringBuilder;-><init>()V

    invoke-static {p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->UnknownBrowserIdString(J)Ljava/lang/String;

    move-result-object p3

    invoke-virtual {p5, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, "EOSOverlayWidgetManager.InvokeJavascriptCallback, No such callback can be found, CallbackId: "

    invoke-virtual {p5, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p5, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-object v1

    .line 396
    :cond_2f
    iget-wide v2, v0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    cmp-long v2, v2, p3

    if-eqz v2, :cond_61

    .line 397
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p5, Ljava/lang/StringBuilder;

    invoke-direct {p5}, Ljava/lang/StringBuilder;-><init>()V

    invoke-static {p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->UnknownBrowserIdString(J)Ljava/lang/String;

    move-result-object p3

    invoke-virtual {p5, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, "EOSOverlayWidgetManager.InvokeJavascriptCallback, Mismatch between stored InstanceId and calling InstanceId, Stored OverlayId: "

    invoke-virtual {p5, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p5, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p3, ", CallbackId: "

    invoke-virtual {p5, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p5, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-object v1

    .line 405
    :cond_61
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->FindBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-nez p0, :cond_84

    .line 407
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p2, " EOSOverlayWidgetManager.InvokeJavascriptCallback, No such browser can be found"

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-object v1

    .line 412
    :cond_84
    invoke-virtual {p0, p5, p1, p2, p6}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->InvokeJavascriptCallback(Ljava/lang/String;JZ)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

.method synthetic lambda$LoadURL$0$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;[Ljava/lang/String;)Ljava/lang/Void;
    .registers 6
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 207
    invoke-direct {p0, p1, p2, p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->NewBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    move-result-object p0

    if-eqz p0, :cond_a

    .line 209
    invoke-virtual {p0, p2, p5, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadURL(Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    goto :goto_12

    .line 212
    :cond_a
    iget-wide p2, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-wide p0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    const/4 p4, 0x0

    invoke-static {p2, p3, p0, p1, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    :goto_12
    const/4 p0, 0x0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda0 (com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/util/concurrent/Callable;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

.field public final synthetic f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

.field public final synthetic f$2:J

.field public final synthetic f$3:Ljava/lang/String;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V
    .registers 6

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iput-wide p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$2:J

    iput-object p5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$3:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final call()Ljava/lang/Object;
    .registers 5

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$2:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda0;->f$3:Ljava/lang/String;

    invoke-virtual {v0, v1, v2, v3, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->lambda$EvaluateJS$2$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda1 (com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda1)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/util/concurrent/Callable;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

.field public final synthetic f$1:J

.field public final synthetic f$2:J

.field public final synthetic f$3:Ljava/lang/String;

.field public final synthetic f$4:Z


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;JJLjava/lang/String;Z)V
    .registers 8

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iput-wide p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$1:J

    iput-wide p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$2:J

    iput-object p6, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$3:Ljava/lang/String;

    iput-boolean p7, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$4:Z

    return-void
.end method


# virtual methods
.method public final call()Ljava/lang/Object;
    .registers 8

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$1:J

    iget-wide v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$2:J

    iget-object v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$3:Ljava/lang/String;

    iget-boolean v6, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda1;->f$4:Z

    invoke-virtual/range {v0 .. v6}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->lambda$InvokeJavascriptCallback$3$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(JJLjava/lang/String;Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda2 (com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda2)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/util/concurrent/Callable;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

.field public final synthetic f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

.field public final synthetic f$2:Ljava/lang/String;

.field public final synthetic f$3:Ljava/lang/String;

.field public final synthetic f$4:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

.field public final synthetic f$5:[Ljava/lang/String;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;[Ljava/lang/String;)V
    .registers 7

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$2:Ljava/lang/String;

    iput-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$3:Ljava/lang/String;

    iput-object p5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$4:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    iput-object p6, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$5:[Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final call()Ljava/lang/Object;
    .registers 7

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$2:Ljava/lang/String;

    iget-object v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$3:Ljava/lang/String;

    iget-object v4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$4:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    iget-object v5, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda2;->f$5:[Ljava/lang/String;

    invoke-virtual/range {v0 .. v5}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->lambda$LoadURL$0$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;[Ljava/lang/String;)Ljava/lang/Void;

    move-result-object p0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda3 (com.epicgames.mobile.eossdk.EOSOverlayWidgetManager$$ExternalSyntheticLambda3)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/util/concurrent/Callable;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

.field public final synthetic f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-void
.end method


# virtual methods
.method public final call()Ljava/lang/Object;
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager$$ExternalSyntheticLambda3;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWidgetManager;->lambda$EndWebview$1$com-epicgames-mobile-eossdk-EOSOverlayWidgetManager(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Ljava/lang/Void;

    move-result-object p0

    return-object p0
.end method
