###### Class com.epicgames.mobile.eossdk.EOSOverlayWebViewClient (com.epicgames.mobile.eossdk.EOSOverlayWebViewClient)
.class Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;
.super Landroid/webkit/WebViewClient;
.source "EOSOverlayWebViewClient.java"


# instance fields
.field private final Delegate:Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;

.field public final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;


# direct methods
.method public constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;)V
    .registers 3

    .line 34
    invoke-direct {p0}, Landroid/webkit/WebViewClient;-><init>()V

    .line 35
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    .line 36
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->Delegate:Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;

    return-void
.end method


# virtual methods
.method public onLoadResource(Landroid/webkit/WebView;Ljava/lang/String;)V
    .registers 6

    .line 70
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onLoadResource, URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 71
    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 70
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 72
    invoke-super {p0, p1, p2}, Landroid/webkit/WebViewClient;->onLoadResource(Landroid/webkit/WebView;Ljava/lang/String;)V

    return-void
.end method

.method public onPageFinished(Landroid/webkit/WebView;Ljava/lang/String;)V
    .registers 6

    .line 58
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onPageFinished, URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 59
    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 58
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 60
    invoke-super {p0, p1, p2}, Landroid/webkit/WebViewClient;->onPageFinished(Landroid/webkit/WebView;Ljava/lang/String;)V

    .line 61
    invoke-virtual {p1}, Landroid/webkit/WebView;->getProgress()I

    move-result p1

    const/16 p2, 0x64

    if-lt p1, p2, :cond_42

    .line 62
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, v0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->END_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-static {p1, p2, v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V

    .line 63
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->Delegate:Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;

    invoke-interface {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;->onPageFinished()V

    :cond_42
    return-void
.end method

.method public onPageStarted(Landroid/webkit/WebView;Ljava/lang/String;Landroid/graphics/Bitmap;)V
    .registers 7

    .line 47
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onPageStarted, URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 48
    invoke-static {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 47
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 49
    invoke-super {p0, p1, p2, p3}, Landroid/webkit/WebViewClient;->onPageStarted(Landroid/webkit/WebView;Ljava/lang/String;Landroid/graphics/Bitmap;)V

    .line 51
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->Delegate:Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;

    invoke-interface {p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;->onPageStarted(Ljava/lang/String;)V

    .line 52
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->BEGIN_LOAD:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-static {p1, p2, v0, v1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V

    return-void
.end method

.method public onReceivedError(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;Landroid/webkit/WebResourceError;)V
    .registers 8

    .line 78
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onReceivedError, IsMainFrame: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 79
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->isForMainFrame()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v2, ", Request URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 80
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->getUrl()Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v2}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", Error Code: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 81
    invoke-virtual {p3}, Landroid/webkit/WebResourceError;->getErrorCode()I

    move-result v2

    int-to-long v2, v2

    invoke-static {v2, v3}, Lcom/epicgames/mobile/eossdk/EOSLog;->RedactInt(J)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", Error: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 82
    invoke-virtual {p3}, Landroid/webkit/WebResourceError;->getDescription()Ljava/lang/CharSequence;

    move-result-object v2

    invoke-interface {v2}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 78
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 87
    invoke-super {p0, p1, p2, p3}, Landroid/webkit/WebViewClient;->onReceivedError(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;Landroid/webkit/WebResourceError;)V

    .line 88
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->isForMainFrame()Z

    move-result p1

    if-eqz p1, :cond_74

    .line 89
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->LOAD_ERROR:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-static {p1, p2, v0, v1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V

    :cond_74
    return-void
.end method

.method public onReceivedHttpError(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;Landroid/webkit/WebResourceResponse;)V
    .registers 8

    .line 96
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onReceivedHttpError, IsMainFrame: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 97
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->isForMainFrame()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v2, ", Request URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 98
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->getUrl()Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v2}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", Error Status Code: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 99
    invoke-virtual {p3}, Landroid/webkit/WebResourceResponse;->getStatusCode()I

    move-result v2

    int-to-long v2, v2

    invoke-static {v2, v3}, Lcom/epicgames/mobile/eossdk/EOSLog;->RedactInt(J)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", Error: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 100
    invoke-virtual {p3}, Landroid/webkit/WebResourceResponse;->getReasonPhrase()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 96
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 105
    invoke-super {p0, p1, p2, p3}, Landroid/webkit/WebViewClient;->onReceivedHttpError(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;Landroid/webkit/WebResourceResponse;)V

    .line 106
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->isForMainFrame()Z

    move-result p1

    if-eqz p1, :cond_70

    .line 107
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->LOAD_ERROR:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    invoke-static {p1, p2, v0, v1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V

    :cond_70
    return-void
.end method

.method public onReceivedSslError(Landroid/webkit/WebView;Landroid/webkit/SslErrorHandler;Landroid/net/http/SslError;)V
    .registers 7

    .line 113
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayWebViewClient.onReceivedSslError, URL: "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 114
    invoke-virtual {p3}, Landroid/net/http/SslError;->getUrl()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, ", Primary Error: "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 115
    invoke-virtual {p3}, Landroid/net/http/SslError;->getPrimaryError()I

    move-result p0

    int-to-long v1, p0

    invoke-static {v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->RedactInt(J)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, ", Error: "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 116
    invoke-virtual {p3}, Landroid/net/http/SslError;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    .line 113
    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 121
    invoke-virtual {p2}, Landroid/webkit/SslErrorHandler;->cancel()V

    return-void
.end method

.method public onRenderProcessGone(Landroid/webkit/WebView;Landroid/webkit/RenderProcessGoneDetail;)Z
    .registers 6

    .line 128
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayWebViewClient.onRenderProcessGone, Browser termination unexpected. Sending crashed status, Detail: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 130
    invoke-virtual {p2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 131
    invoke-virtual {p2}, Landroid/webkit/RenderProcessGoneDetail;->didCrash()Z

    move-result v2

    if-eqz v2, :cond_30

    const-string v2, "Unexpected crash"

    goto :goto_32

    :cond_30
    const-string v2, "OOM"

    :goto_32
    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 128
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 133
    invoke-super {p0, p1, p2}, Landroid/webkit/WebViewClient;->onRenderProcessGone(Landroid/webkit/WebView;Landroid/webkit/RenderProcessGoneDetail;)Z

    .line 135
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;->Delegate:Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;

    invoke-interface {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;->onRenderProcessGone()V

    const/4 p0, 0x1

    return p0
.end method

.method public shouldOverrideUrlLoading(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;)Z
    .registers 3

    const/4 p0, 0x0

    return p0
.end method
