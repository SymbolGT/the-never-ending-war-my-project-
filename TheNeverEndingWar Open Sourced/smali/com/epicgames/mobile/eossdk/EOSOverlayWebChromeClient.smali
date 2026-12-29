###### Class com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient (com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;
.super Landroid/webkit/WebChromeClient;
.source "EOSOverlayWebChromeClient.java"


# instance fields
.field public final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

.field private mLinkWebView:Landroid/webkit/WebView;

.field private mToast:Landroid/widget/Toast;


# direct methods
.method static bridge synthetic -$$Nest$fgetmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)Landroid/widget/Toast;
    .registers 1

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mToast:Landroid/widget/Toast;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fputmLinkWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/webkit/WebView;)V
    .registers 2

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mLinkWebView:Landroid/webkit/WebView;

    return-void
.end method

.method static bridge synthetic -$$Nest$fputmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/widget/Toast;)V
    .registers 2

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mToast:Landroid/widget/Toast;

    return-void
.end method

.method public constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V
    .registers 3

    .line 45
    invoke-direct {p0}, Landroid/webkit/WebChromeClient;-><init>()V

    const/4 v0, 0x0

    .line 38
    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mToast:Landroid/widget/Toast;

    .line 42
    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mLinkWebView:Landroid/webkit/WebView;

    .line 46
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-void
.end method


# virtual methods
.method public destroyLinkWebView()V
    .registers 2

    .line 52
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mLinkWebView:Landroid/webkit/WebView;

    if-eqz v0, :cond_a

    .line 53
    invoke-virtual {v0}, Landroid/webkit/WebView;->destroy()V

    const/4 v0, 0x0

    .line 54
    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mLinkWebView:Landroid/webkit/WebView;

    :cond_a
    return-void
.end method

.method public onConsoleMessage(Landroid/webkit/ConsoleMessage;)Z
    .registers 4

    .line 65
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient, [console] "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 66
    invoke-virtual {p1}, Landroid/webkit/ConsoleMessage;->message()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, " at "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 67
    invoke-virtual {p1}, Landroid/webkit/ConsoleMessage;->lineNumber()I

    move-result p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p0, ": "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 68
    invoke-virtual {p1}, Landroid/webkit/ConsoleMessage;->sourceId()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    .line 69
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    invoke-virtual {p1}, Landroid/webkit/ConsoleMessage;->messageLevel()Landroid/webkit/ConsoleMessage$MessageLevel;

    move-result-object p1

    invoke-virtual {p1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result p1

    aget p1, v0, p1

    const/4 v0, 0x1

    if-eq p1, v0, :cond_76

    const/4 v1, 0x2

    if-eq p1, v1, :cond_6a

    const/4 v1, 0x3

    if-eq p1, v1, :cond_6a

    const/4 v1, 0x4

    if-eq p1, v1, :cond_5e

    const/4 v1, 0x5

    if-eq p1, v1, :cond_52

    goto :goto_81

    .line 81
    :cond_52
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    goto :goto_81

    .line 78
    :cond_5e
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    goto :goto_81

    .line 75
    :cond_6a
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    goto :goto_81

    .line 71
    :cond_76
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Verbose(Ljava/lang/String;)V

    :goto_81
    return v0
.end method

.method public onCreateWindow(Landroid/webkit/WebView;ZZLandroid/os/Message;)Z
    .registers 5

    .line 89
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->destroyLinkWebView()V

    .line 90
    new-instance p2, Landroid/webkit/WebView;

    invoke-virtual {p1}, Landroid/webkit/WebView;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-direct {p2, p1}, Landroid/webkit/WebView;-><init>(Landroid/content/Context;)V

    .line 91
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->mLinkWebView:Landroid/webkit/WebView;

    .line 92
    new-instance p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;

    invoke-direct {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)V

    invoke-virtual {p2, p1}, Landroid/webkit/WebView;->setWebViewClient(Landroid/webkit/WebViewClient;)V

    .line 148
    iget-object p0, p4, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p0, Landroid/webkit/WebView$WebViewTransport;

    .line 149
    invoke-virtual {p0, p2}, Landroid/webkit/WebView$WebViewTransport;->setWebView(Landroid/webkit/WebView;)V

    .line 150
    invoke-virtual {p4}, Landroid/os/Message;->sendToTarget()V

    const/4 p0, 0x1

    return p0
.end method

.method public onGeolocationPermissionsHidePrompt()V
    .registers 3

    .line 195
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onGeolocationPermissionsHidePrompt"

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void
.end method

.method public onGeolocationPermissionsShowPrompt(Ljava/lang/String;Landroid/webkit/GeolocationPermissions$Callback;)V
    .registers 3

    .line 189
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onGeolocationPermissionsShowPrompt"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void
.end method

.method public onJsAlert(Landroid/webkit/WebView;Ljava/lang/String;Ljava/lang/String;Landroid/webkit/JsResult;)Z
    .registers 5

    .line 157
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onJsAlert"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

.method public onJsBeforeUnload(Landroid/webkit/WebView;Ljava/lang/String;Ljava/lang/String;Landroid/webkit/JsResult;)Z
    .registers 5

    .line 178
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onJsBeforeUnload"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

.method public onJsConfirm(Landroid/webkit/WebView;Ljava/lang/String;Ljava/lang/String;Landroid/webkit/JsResult;)Z
    .registers 5

    .line 164
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onJsConfirm"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

.method public onJsPrompt(Landroid/webkit/WebView;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Landroid/webkit/JsPromptResult;)Z
    .registers 6

    .line 171
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onJsPrompt"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

.method public onPermissionRequest(Landroid/webkit/PermissionRequest;)V
    .registers 4

    .line 205
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onPermissionRequest"

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 206
    invoke-virtual {p1}, Landroid/webkit/PermissionRequest;->deny()V

    return-void
.end method

.method public onPermissionRequestCanceled(Landroid/webkit/PermissionRequest;)V
    .registers 3

    .line 214
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onPermissionRequestCanceled"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void
.end method

.method public onProgressChanged(Landroid/webkit/WebView;I)V
    .registers 4

    .line 60
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient onProgressChanged: "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p0, "%"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    return-void
.end method

.method public onShowFileChooser(Landroid/webkit/WebView;Landroid/webkit/ValueCallback;Landroid/webkit/WebChromeClient$FileChooserParams;)Z
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/webkit/WebView;",
            "Landroid/webkit/ValueCallback<",
            "[",
            "Landroid/net/Uri;",
            ">;",
            "Landroid/webkit/WebChromeClient$FileChooserParams;",
            ")Z"
        }
    .end annotation

    .line 221
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSWebChromeClient unexpected onShowFileChooser"

    invoke-virtual {p2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient.AnonymousClass1 (com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient$1)
.class Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;
.super Landroid/webkit/WebViewClient;
.source "EOSOverlayWebChromeClient.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->onCreateWindow(Landroid/webkit/WebView;ZZLandroid/os/Message;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;


# direct methods
.method constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)V
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8010
        }
        names = {
            null
        }
    .end annotation

    .line 92
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-direct {p0}, Landroid/webkit/WebViewClient;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldOverrideUrlLoading(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;)Z
    .registers 12

    const-string v0, "Unable to find activity for launching URL. "

    .line 95
    new-instance v1, Landroid/content/Intent;

    invoke-direct {v1}, Landroid/content/Intent;-><init>()V

    const-string v2, "android.intent.action.VIEW"

    .line 96
    invoke-virtual {v1, v2}, Landroid/content/Intent;->setAction(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v1

    const/high16 v2, 0x18000000

    .line 97
    invoke-virtual {v1, v2}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    move-result-object v1

    const-string v2, "android.intent.category.BROWSABLE"

    .line 98
    invoke-virtual {v1, v2}, Landroid/content/Intent;->addCategory(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v1

    .line 99
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->getUrl()Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/content/Intent;->setData(Landroid/net/Uri;)Landroid/content/Intent;

    move-result-object v1

    const/4 v2, 0x1

    const/4 v3, 0x0

    const/4 v4, 0x0

    .line 102
    :try_start_24
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetActivity()Landroid/app/Activity;

    move-result-object v5

    if-nez v5, :cond_53

    .line 104
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v6, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    iget-object v6, v6, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v6, " EOSWebChromeClient.onCreateWindow: no activity available"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v1, v5}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V
    :try_end_4a
    .catch Ljava/lang/Exception; {:try_start_24 .. :try_end_4a} :catch_62
    .catchall {:try_start_24 .. :try_end_4a} :catchall_5f

    .line 142
    :cond_4a
    :goto_4a
    invoke-virtual {p1}, Landroid/webkit/WebView;->destroy()V

    .line 143
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {p0, v4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fputmLinkWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/webkit/WebView;)V

    return v3

    .line 107
    :cond_53
    :try_start_53
    invoke-virtual {v5, v1}, Landroid/app/Activity;->startActivity(Landroid/content/Intent;)V
    :try_end_56
    .catch Ljava/lang/Exception; {:try_start_53 .. :try_end_56} :catch_62
    .catchall {:try_start_53 .. :try_end_56} :catchall_5f

    .line 142
    invoke-virtual {p1}, Landroid/webkit/WebView;->destroy()V

    .line 143
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {p0, v4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fputmLinkWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/webkit/WebView;)V

    return v2

    :catchall_5f
    move-exception p2

    goto/16 :goto_e7

    :catch_62
    move-exception v1

    .line 110
    :try_start_63
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v5

    invoke-virtual {v5}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v5

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v6, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v5, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 112
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->getUrl()Landroid/net/Uri;

    move-result-object p2

    invoke-virtual {p2}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object p2

    .line 115
    invoke-virtual {p1}, Landroid/webkit/WebView;->getContext()Landroid/content/Context;

    move-result-object v0

    const-string v1, "clipboard"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/content/ClipboardManager;

    if-eqz v0, :cond_b8

    .line 117
    const-string v1, "epic_url"

    invoke-static {v1, p2}, Landroid/content/ClipData;->newPlainText(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Landroid/content/ClipData;

    move-result-object v1

    .line 120
    new-instance v5, Landroid/os/PersistableBundle;

    invoke-direct {v5}, Landroid/os/PersistableBundle;-><init>()V

    .line 121
    sget v6, Landroid/os/Build$VERSION;->SDK_INT:I
    :try_end_a1
    .catchall {:try_start_63 .. :try_end_a1} :catchall_5f

    const/16 v7, 0x21

    const-string v8, "android.content.extra.IS_SENSITIVE"

    if-lt v6, v7, :cond_ab

    .line 122
    :try_start_a7
    invoke-virtual {v5, v8, v3}, Landroid/os/PersistableBundle;->putBoolean(Ljava/lang/String;Z)V

    goto :goto_ae

    .line 124
    :cond_ab
    invoke-virtual {v5, v8, v3}, Landroid/os/PersistableBundle;->putBoolean(Ljava/lang/String;Z)V

    .line 126
    :goto_ae
    invoke-virtual {v1}, Landroid/content/ClipData;->getDescription()Landroid/content/ClipDescription;

    move-result-object v6

    invoke-virtual {v6, v5}, Landroid/content/ClipDescription;->setExtras(Landroid/os/PersistableBundle;)V

    .line 128
    invoke-virtual {v0, v1}, Landroid/content/ClipboardManager;->setPrimaryClip(Landroid/content/ClipData;)V

    .line 132
    :cond_b8
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x20

    if-gt v0, v1, :cond_4a

    .line 133
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fgetmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)Landroid/widget/Toast;

    move-result-object v0

    if-eqz v0, :cond_cf

    .line 134
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fgetmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)Landroid/widget/Toast;

    move-result-object v0

    invoke-virtual {v0}, Landroid/widget/Toast;->cancel()V

    .line 136
    :cond_cf
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-virtual {p1}, Landroid/webkit/WebView;->getContext()Landroid/content/Context;

    move-result-object v1

    invoke-static {v1, p2, v2}, Landroid/widget/Toast;->makeText(Landroid/content/Context;Ljava/lang/CharSequence;I)Landroid/widget/Toast;

    move-result-object p2

    invoke-static {v0, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fputmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/widget/Toast;)V

    .line 137
    iget-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fgetmToast(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;)Landroid/widget/Toast;

    move-result-object p2

    invoke-virtual {p2}, Landroid/widget/Toast;->show()V
    :try_end_e5
    .catchall {:try_start_a7 .. :try_end_e5} :catchall_5f

    goto/16 :goto_4a

    .line 142
    :goto_e7
    invoke-virtual {p1}, Landroid/webkit/WebView;->destroy()V

    .line 143
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-static {p0, v4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->-$$Nest$fputmLinkWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;Landroid/webkit/WebView;)V

    .line 144
    throw p2
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient.AnonymousClass2 (com.epicgames.mobile.eossdk.EOSOverlayWebChromeClient$2)
.class synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;
.super Ljava/lang/Object;
.source "EOSOverlayWebChromeClient.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 69
    invoke-static {}, Landroid/webkit/ConsoleMessage$MessageLevel;->values()[Landroid/webkit/ConsoleMessage$MessageLevel;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    :try_start_9
    sget-object v1, Landroid/webkit/ConsoleMessage$MessageLevel;->DEBUG:Landroid/webkit/ConsoleMessage$MessageLevel;

    invoke-virtual {v1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_12
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_12} :catch_12

    :catch_12
    :try_start_12
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    sget-object v1, Landroid/webkit/ConsoleMessage$MessageLevel;->TIP:Landroid/webkit/ConsoleMessage$MessageLevel;

    invoke-virtual {v1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1d
    .catch Ljava/lang/NoSuchFieldError; {:try_start_12 .. :try_end_1d} :catch_1d

    :catch_1d
    :try_start_1d
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    sget-object v1, Landroid/webkit/ConsoleMessage$MessageLevel;->LOG:Landroid/webkit/ConsoleMessage$MessageLevel;

    invoke-virtual {v1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_28
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1d .. :try_end_28} :catch_28

    :catch_28
    :try_start_28
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    sget-object v1, Landroid/webkit/ConsoleMessage$MessageLevel;->WARNING:Landroid/webkit/ConsoleMessage$MessageLevel;

    invoke-virtual {v1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result v1

    const/4 v2, 0x4

    aput v2, v0, v1
    :try_end_33
    .catch Ljava/lang/NoSuchFieldError; {:try_start_28 .. :try_end_33} :catch_33

    :catch_33
    :try_start_33
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient$2;->$SwitchMap$android$webkit$ConsoleMessage$MessageLevel:[I

    sget-object v1, Landroid/webkit/ConsoleMessage$MessageLevel;->ERROR:Landroid/webkit/ConsoleMessage$MessageLevel;

    invoke-virtual {v1}, Landroid/webkit/ConsoleMessage$MessageLevel;->ordinal()I

    move-result v1

    const/4 v2, 0x5

    aput v2, v0, v1
    :try_end_3e
    .catch Ljava/lang/NoSuchFieldError; {:try_start_33 .. :try_end_3e} :catch_3e

    :catch_3e
    return-void
.end method
