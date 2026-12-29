###### Class com.epicgames.mobile.eossdk.EOSOverlayBrowser (com.epicgames.mobile.eossdk.EOSOverlayBrowser)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;
.super Ljava/lang/Object;
.source "EOSOverlayBrowser.java"

# interfaces
.implements Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;


# static fields
.field private static final DNS_HOST:Ljava/util/regex/Pattern;


# instance fields
.field private CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

.field private final DisplaySettings:Ljava/util/concurrent/atomic/AtomicReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/atomic/AtomicReference<",
            "Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;",
            ">;"
        }
    .end annotation
.end field

.field private final Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

.field private LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

.field public final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

.field private ShouldHaveLoadingBar:Z

.field private WebChromeClient:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

.field private WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

.field private WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 547
    const-string v0, "^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?(\\.[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?)+$"

    const/4 v1, 0x2

    invoke-static {v0, v1}, Ljava/util/regex/Pattern;->compile(Ljava/lang/String;I)Ljava/util/regex/Pattern;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->DNS_HOST:Ljava/util/regex/Pattern;

    return-void
.end method

.method public constructor <init>(Landroid/app/Activity;Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 11

    .line 110
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 78
    new-instance v0, Ljava/util/concurrent/atomic/AtomicReference;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    invoke-direct {v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;-><init>()V

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->DisplaySettings:Ljava/util/concurrent/atomic/AtomicReference;

    const/4 v0, 0x0

    .line 84
    iput-boolean v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->ShouldHaveLoadingBar:Z

    .line 111
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v3, " EOSOverlayBrowser() (Data), JavaScript: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 112
    invoke-static {p3}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    .line 111
    invoke-virtual {v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 114
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    const v1, 0x1020002

    .line 116
    invoke-virtual {p1, v1}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v1

    invoke-virtual {v1}, Landroid/view/View;->getRootView()Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/view/ViewGroup;

    .line 118
    new-instance v2, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    invoke-direct {v2, p1, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;-><init>(Landroid/content/Context;Landroid/view/ViewGroup;)V

    iput-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    .line 123
    new-instance v2, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-direct {v2, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;-><init>(Landroid/content/Context;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V

    iput-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    .line 124
    new-instance v3, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;

    invoke-direct {v3, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayJavascriptInterface;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V

    const-string v4, "eosBridgeJs"

    invoke-virtual {v2, v3, v4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->addJavascriptInterface(Ljava/lang/Object;Ljava/lang/String;)V

    .line 125
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getSettings()Landroid/webkit/WebSettings;

    move-result-object v2

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-static {p1}, Landroid/webkit/WebSettings;->getDefaultUserAgent(Landroid/content/Context;)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSSDK;->EOSUserAgent:Ljava/lang/String;

    filled-new-array {v4}, [Ljava/lang/Object;

    move-result-object v4

    const-string v5, " %s"

    invoke-static {v5, v4}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Landroid/webkit/WebSettings;->setUserAgentString(Ljava/lang/String;)V

    .line 126
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getSettings()Landroid/webkit/WebSettings;

    move-result-object v2

    const/4 v3, 0x1

    invoke-virtual {v2, v3}, Landroid/webkit/WebSettings;->setJavaScriptEnabled(Z)V

    .line 127
    new-instance v2, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    invoke-direct {v2, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V

    iput-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebChromeClient:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    .line 128
    iget-object v4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v4, v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->setWebChromeClient(Landroid/webkit/WebChromeClient;)V

    .line 129
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    new-instance v4, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;

    invoke-direct {v4, p2, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClient;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlayWebViewClientDelegate;)V

    invoke-virtual {v2, v4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->setWebViewClient(Landroid/webkit/WebViewClient;)V

    .line 130
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->setBackgroundColor(I)V

    .line 131
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getSettings()Landroid/webkit/WebSettings;

    move-result-object v2

    invoke-virtual {v2, v3}, Landroid/webkit/WebSettings;->setDomStorageEnabled(Z)V

    .line 132
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->getSettings()Landroid/webkit/WebSettings;

    move-result-object v2

    invoke-virtual {v2, v3}, Landroid/webkit/WebSettings;->setSupportMultipleWindows(Z)V

    .line 133
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    const/4 v3, 0x0

    invoke-virtual {v2, v3}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->setOutlineProvider(Landroid/view/ViewOutlineProvider;)V

    .line 134
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {p0, v2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->SetVisibility(Landroid/view/View;Z)V

    .line 136
    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    new-instance v3, Landroid/widget/FrameLayout$LayoutParams;

    const/4 v4, -0x1

    invoke-direct {v3, v4, v4}, Landroid/widget/FrameLayout$LayoutParams;-><init>(II)V

    invoke-virtual {v1, v2, v3}, Landroid/view/ViewGroup;->addView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    if-eqz p4, :cond_e1

    .line 138
    iget-boolean p4, p4, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bUseSafeArea:Z

    if-eqz p4, :cond_e1

    .line 142
    iget-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    new-instance v2, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda3;

    invoke-direct {v2, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda3;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)V

    invoke-static {p4, v2}, Landroidx/core/view/ViewCompat;->setOnApplyWindowInsetsListener(Landroid/view/View;Landroidx/core/view/OnApplyWindowInsetsListener;)V

    .line 163
    :cond_e1
    iget-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->invalidate()V

    .line 165
    new-instance p4, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-direct {p4, v2, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;-><init>(Landroid/webkit/WebView;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V

    iput-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    .line 166
    invoke-virtual {p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Get()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    move-result-object p4

    const-wide/16 v2, 0x0

    invoke-interface {p4, v2, v3, v0, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;->EvaluateJS(JZLjava/lang/String;)Z

    .line 168
    new-instance p3, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    invoke-direct {p3, p1, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;-><init>(Landroid/content/Context;Landroid/view/ViewGroup;)V

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    .line 169
    invoke-virtual {p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->bringToFront()V

    .line 178
    :try_start_102
    new-instance p3, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-direct {p3, p1, v1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;-><init>(Landroid/content/Context;Landroid/view/ViewGroup;Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)V

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;
    :try_end_109
    .catch Ljava/lang/Exception; {:try_start_102 .. :try_end_109} :catch_10a

    return-void

    :catch_10a
    move-exception p0

    .line 182
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p3, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p2, " EOSOverlayBrowser close button error "

    invoke-virtual {p3, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void
.end method

.method private GetNavigationBarHeight(Landroid/content/Context;I)I
    .registers 4

    .line 217
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    const/4 p1, 0x1

    if-ne p2, p1, :cond_a

    .line 218
    const-string p1, "navigation_bar_height"

    goto :goto_c

    :cond_a
    const-string p1, "navigation_bar_height_landscape"

    .line 219
    :goto_c
    const-string p2, "dimen"

    const-string v0, "android"

    invoke-virtual {p0, p1, p2, v0}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result p1

    if-lez p1, :cond_1b

    .line 221
    invoke-virtual {p0, p1}, Landroid/content/res/Resources;->getDimensionPixelSize(I)I

    move-result p0

    return p0

    :cond_1b
    const/4 p0, 0x0

    return p0
.end method

.method private static extractRawAuthority(Ljava/lang/String;)Ljava/lang/String;
    .registers 6

    .line 645
    const-string v0, "://"

    invoke-virtual {p0, v0}, Ljava/lang/String;->indexOf(Ljava/lang/String;)I

    move-result v0

    if-gez v0, :cond_a

    const/4 p0, 0x0

    return-object p0

    :cond_a
    add-int/lit8 v0, v0, 0x3

    .line 650
    invoke-virtual {p0}, Ljava/lang/String;->length()I

    move-result v1

    move v2, v0

    :goto_11
    if-ge v2, v1, :cond_28

    .line 652
    invoke-virtual {p0, v2}, Ljava/lang/String;->charAt(I)C

    move-result v3

    const/16 v4, 0x2f

    if-eq v3, v4, :cond_27

    const/16 v4, 0x3f

    if-eq v3, v4, :cond_27

    const/16 v4, 0x23

    if-ne v3, v4, :cond_24

    goto :goto_27

    :cond_24
    add-int/lit8 v2, v2, 0x1

    goto :goto_11

    :cond_27
    :goto_27
    move v1, v2

    .line 658
    :cond_28
    invoke-virtual {p0, v0, v1}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static hasSuspiciousAuthorityChars(Ljava/lang/String;)Z
    .registers 5

    const/4 v0, 0x0

    move v1, v0

    .line 621
    :goto_2
    invoke-virtual {p0}, Ljava/lang/String;->length()I

    move-result v2

    if-ge v1, v2, :cond_28

    .line 622
    invoke-virtual {p0, v1}, Ljava/lang/String;->charAt(I)C

    move-result v2

    const/16 v3, 0x5c

    if-eq v2, v3, :cond_26

    const/16 v3, 0x40

    if-eq v2, v3, :cond_26

    const/16 v3, 0x25

    if-eq v2, v3, :cond_26

    const/16 v3, 0x20

    if-eq v2, v3, :cond_26

    .line 623
    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->isNotPrintableAscii(C)Z

    move-result v2

    if-eqz v2, :cond_23

    goto :goto_26

    :cond_23
    add-int/lit8 v1, v1, 0x1

    goto :goto_2

    :cond_26
    :goto_26
    const/4 p0, 0x1

    return p0

    :cond_28
    return v0
.end method

.method private static isNotPrintableAscii(C)Z
    .registers 2

    const/16 v0, 0x20

    if-lt p0, v0, :cond_b

    const/16 v0, 0x7e

    if-le p0, v0, :cond_9

    goto :goto_b

    :cond_9
    const/4 p0, 0x0

    return p0

    :cond_b
    :goto_b
    const/4 p0, 0x1

    return p0
.end method

.method static isUrlOnValidDomain(Ljava/lang/String;Ljava/util/List;)Z
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;)Z"
        }
    .end annotation

    const/4 v0, 0x0

    if-eqz p0, :cond_a2

    if-eqz p1, :cond_a2

    .line 554
    invoke-interface {p1}, Ljava/util/List;->isEmpty()Z

    move-result v1

    if-eqz v1, :cond_d

    goto/16 :goto_a2

    .line 560
    :cond_d
    :try_start_d
    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1
    :try_end_11
    .catch Ljava/lang/Exception; {:try_start_d .. :try_end_11} :catch_a2

    .line 566
    invoke-virtual {v1}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v2

    .line 567
    const-string v3, "https"

    invoke-virtual {v3, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_1e

    return v0

    .line 574
    :cond_1e
    invoke-virtual {v1}, Landroid/net/Uri;->getUserInfo()Ljava/lang/String;

    move-result-object v2

    if-eqz v2, :cond_25

    return v0

    .line 583
    :cond_25
    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->extractRawAuthority(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_a2

    .line 584
    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->hasSuspiciousAuthorityChars(Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_33

    goto/16 :goto_a2

    .line 591
    :cond_33
    invoke-virtual {v1}, Landroid/net/Uri;->getHost()Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_a2

    .line 592
    invoke-virtual {p0}, Ljava/lang/String;->length()I

    move-result v1

    const/16 v2, 0xfd

    if-gt v1, v2, :cond_a2

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->DNS_HOST:Ljava/util/regex/Pattern;

    invoke-virtual {v1, p0}, Ljava/util/regex/Pattern;->matcher(Ljava/lang/CharSequence;)Ljava/util/regex/Matcher;

    move-result-object v1

    invoke-virtual {v1}, Ljava/util/regex/Matcher;->matches()Z

    move-result v1

    if-nez v1, :cond_4e

    goto :goto_a2

    .line 599
    :cond_4e
    sget-object v1, Ljava/util/Locale;->ROOT:Ljava/util/Locale;

    invoke-virtual {p0, v1}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object p0

    .line 600
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :cond_58
    :goto_58
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_a2

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    if-eqz v1, :cond_58

    .line 601
    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_6d

    goto :goto_58

    .line 605
    :cond_6d
    sget-object v2, Ljava/util/Locale;->ROOT:Ljava/util/Locale;

    invoke-virtual {v1, v2}, Ljava/lang/String;->toLowerCase(Ljava/util/Locale;)Ljava/lang/String;

    move-result-object v1

    .line 606
    invoke-virtual {v1, v0}, Ljava/lang/String;->charAt(I)C

    move-result v2

    const/16 v3, 0x2e

    const/4 v4, 0x1

    if-ne v2, v3, :cond_87

    .line 607
    invoke-virtual {v1, v4}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v1

    .line 608
    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_87

    goto :goto_58

    .line 612
    :cond_87
    invoke-virtual {p0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_a1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "."

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 613
    invoke-virtual {p0, v1}, Ljava/lang/String;->endsWith(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_58

    :cond_a1
    return v4

    :catch_a2
    :cond_a2
    :goto_a2
    return v0
.end method


# virtual methods
.method public EndWebview(Z)Z
    .registers 6

    .line 313
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    if-nez v0, :cond_24

    .line 314
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.EndWebview, WebView already removed"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0

    .line 318
    :cond_24
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    const/4 v1, 0x0

    if-eqz v0, :cond_2e

    .line 319
    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->destroy()V

    .line 320
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    .line 323
    :cond_2e
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    if-eqz v0, :cond_37

    .line 325
    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->destroy()V

    .line 326
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    .line 329
    :cond_37
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    if-eqz v0, :cond_40

    .line 330
    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->destroy()V

    .line 331
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    .line 334
    :cond_40
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebChromeClient:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    if-eqz v0, :cond_49

    .line 335
    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;->destroyLinkWebView()V

    .line 336
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebChromeClient:Lcom/epicgames/mobile/eossdk/EOSOverlayWebChromeClient;

    .line 339
    :cond_49
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->destroy()V

    .line 340
    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    .line 342
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.EndWebview, bCrashed:"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 343
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, v0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    if-eqz p1, :cond_7e

    .line 345
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CRASHED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    goto :goto_80

    :cond_7e
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;->CLOSED:Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;

    .line 343
    :goto_80
    invoke-static {v0, v1, v2, v3, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnBrowserStatusChange(JJLcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V

    const/4 p0, 0x1

    return p0
.end method

.method public EvaluateJS(JZLjava/lang/String;)Z
    .registers 9

    .line 365
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.EvaluateJS, RequestId: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string v2, ", bWantsResult: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p3}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v3, ", ReadyToEvaluateJavascript: "

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    .line 368
    invoke-virtual {v3}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->IsForwarded()Z

    move-result v3

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v3, ", Javascript: "

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 369
    invoke-static {p4}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 365
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 372
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    if-nez v0, :cond_70

    .line 373
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p4

    invoke-virtual {p4}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p4

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.EvaluateJS, No Browser, RequestId: "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p3}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p4, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    return p0

    .line 380
    :cond_70
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Get()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    move-result-object p0

    invoke-interface {p0, p1, p2, p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;->EvaluateJS(JZLjava/lang/String;)Z

    move-result p0

    return p0
.end method

.method public GetDPIScale()F
    .registers 2

    .line 539
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    if-nez p0, :cond_14

    .line 541
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "Failed to get DPI scale"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    const/high16 p0, 0x7fc00000    # Float.NaN

    return p0

    .line 544
    :cond_14
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->GetDensity()F

    move-result p0

    return p0
.end method

.method public GetDisplaySettings()Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;
    .registers 1

    .line 489
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->DisplaySettings:Ljava/util/concurrent/atomic/AtomicReference;

    invoke-virtual {p0}, Ljava/util/concurrent/atomic/AtomicReference;->get()Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    return-object p0
.end method

.method public InvokeJavascriptCallback(Ljava/lang/String;JZ)Z
    .registers 8

    .line 400
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.InvokeJavascriptCallback, CallbackId: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string v2, ", IsSuccess: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p4}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v2, ", ArgumentsString: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 403
    invoke-static {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 400
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 406
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    const/4 v1, 0x0

    if-nez v0, :cond_5c

    .line 407
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p4, Ljava/lang/StringBuilder;

    invoke-direct {p4}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p4, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.InvokeJavascriptCallback (No WebView), CallbackId: "

    invoke-virtual {p4, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p4, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return v1

    .line 413
    :cond_5c
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 415
    :try_start_61
    const-string v2, "callbackId"

    invoke-virtual {v0, v2, p2, p3}, Lorg/json/JSONObject;->put(Ljava/lang/String;J)Lorg/json/JSONObject;

    .line 416
    const-string p2, "isSuccess"

    invoke-virtual {v0, p2, p4}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    .line 418
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    .line 419
    const-string p3, "window.__eos_detail__.resolveBridgePromise( "

    .line 420
    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 421
    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    .line 422
    invoke-virtual {p2}, Ljava/lang/StringBuilder;->length()I

    move-result p3

    add-int/lit8 p3, p3, -0x1

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->deleteCharAt(I)Ljava/lang/StringBuilder;

    .line 423
    const-string p3, ",\"arguments\":"

    .line 424
    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 425
    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, "}"

    .line 426
    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, ")"

    .line 427
    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 429
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Get()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    move-result-object p1

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    const-wide/16 p3, -0x1

    invoke-interface {p1, p3, p4, v1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;->EvaluateJS(JZLjava/lang/String;)Z

    move-result p0
    :try_end_a3
    .catch Lorg/json/JSONException; {:try_start_61 .. :try_end_a3} :catch_a4

    return p0

    :catch_a4
    move-exception p1

    .line 431
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p2

    invoke-virtual {p2}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p2

    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.InvokeJavascriptCallback, JSONObject error: "

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 432
    invoke-virtual {p1}, Lorg/json/JSONException;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p3, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    .line 431
    invoke-virtual {p2, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 433
    invoke-virtual {p1}, Lorg/json/JSONException;->printStackTrace()V

    return v1
.end method

.method public LoadURL(Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 7

    .line 246
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.LoadURL"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 247
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.LoadURL (Data), URL: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 248
    invoke-static {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ", Cookies: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 249
    invoke-static {p2}, Ljava/util/Arrays;->toString([Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 247
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 252
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;

    invoke-direct {v0, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSCookies;->RemoveAllCookies(Landroid/webkit/ValueCallback;)V

    return-void
.end method

.method public SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 5

    .line 446
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.SetDisplaySettings: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    .line 447
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->DisplaySettings:Ljava/util/concurrent/atomic/AtomicReference;

    invoke-virtual {v0, p1}, Ljava/util/concurrent/atomic/AtomicReference;->set(Ljava/lang/Object;)V

    .line 449
    new-instance v0, Ljava/util/concurrent/FutureTask;

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;

    invoke-direct {v1, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    invoke-direct {v0, v1}, Ljava/util/concurrent/FutureTask;-><init>(Ljava/util/concurrent/Callable;)V

    .line 473
    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->RunOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public SetVisibility(Landroid/view/View;Z)V
    .registers 5

    .line 193
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.SetVisibility:"

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    const/4 p0, 0x0

    if-eqz p2, :cond_35

    .line 195
    invoke-virtual {p1, p0}, Landroid/view/View;->setVisibility(I)V

    const/4 p0, 0x1

    .line 196
    invoke-virtual {p1, p0}, Landroid/view/View;->setClickable(Z)V

    .line 197
    invoke-virtual {p1, p0}, Landroid/view/View;->setFocusable(Z)V

    .line 198
    invoke-virtual {p1, p0}, Landroid/view/View;->setEnabled(Z)V

    .line 199
    invoke-virtual {p1, p0}, Landroid/view/View;->setFocusableInTouchMode(Z)V

    return-void

    :cond_35
    const/4 p2, 0x4

    .line 201
    invoke-virtual {p1, p2}, Landroid/view/View;->setVisibility(I)V

    .line 202
    invoke-virtual {p1, p0}, Landroid/view/View;->setClickable(Z)V

    .line 203
    invoke-virtual {p1, p0}, Landroid/view/View;->setFocusable(Z)V

    .line 204
    invoke-virtual {p1, p0}, Landroid/view/View;->setEnabled(Z)V

    .line 205
    invoke-virtual {p1, p0}, Landroid/view/View;->setFocusableInTouchMode(Z)V

    return-void
.end method

.method synthetic lambda$LoadURL$1$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/String;Ljava/lang/Boolean;)V
    .registers 8

    .line 262
    invoke-virtual {p3}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p3

    const/4 v0, 0x0

    if-nez p3, :cond_31

    .line 263
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p3, " EOSOverlayBrowser.LoadURL, SetCookies failed"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 264
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    invoke-static {p1, p2, v1, v2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    return-void

    .line 268
    :cond_31
    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    if-nez p3, :cond_5f

    .line 269
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p3, " EOSOverlayBrowser.LoadURL, WebView no longer exists"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 270
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    invoke-static {p1, p2, v1, v2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    return-void

    .line 274
    :cond_5f
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V

    .line 275
    iget-boolean p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bIsVisible:Z

    iput-boolean p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->ShouldHaveLoadingBar:Z

    .line 279
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v0, " EOSOverlayBrowser.LoadURL, OnLoadURL"

    invoke-virtual {p3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p3

    invoke-virtual {p1, p3}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 280
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide v2, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    const/4 p1, 0x1

    invoke-static {v0, v1, v2, v3, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    .line 282
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->loadUrl(Ljava/lang/String;)V

    .line 284
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    if-eqz p1, :cond_a0

    iget-boolean p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->ShouldHaveLoadingBar:Z

    if-eqz p2, :cond_a0

    .line 285
    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->showLoadingBar()V

    .line 287
    :cond_a0
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    if-eqz p1, :cond_b1

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->GetDisplaySettings()Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    move-result-object p1

    iget-boolean p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasCloseButton:Z

    if-eqz p1, :cond_b1

    .line 288
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->showCloseButton()V

    .line 290
    :cond_b1
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    if-eqz p1, :cond_c2

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->GetDisplaySettings()Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    move-result-object p1

    iget-boolean p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bHasDarkenedBackground:Z

    if-eqz p1, :cond_c2

    .line 291
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebViewBackground:Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBackground;->showBackground()V

    :cond_c2
    return-void
.end method

.method synthetic lambda$LoadURL$2$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/Boolean;)V
    .registers 5

    .line 254
    invoke-virtual {p4}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p4

    if-nez p4, :cond_31

    .line 255
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p3, " EOSOverlayBrowser.LoadURL, RemoveAllCookies failed"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 256
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    iget-wide p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    const/4 p0, 0x0

    invoke-static {p1, p2, p3, p4, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnLoadURL(JJZ)V

    return-void

    .line 260
    :cond_31
    invoke-static {p2}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object p2

    new-instance p4, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;

    invoke-direct {p4, p0, p3, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/String;)V

    invoke-static {p1, p2, p4}, Lcom/epicgames/mobile/eossdk/EOSCookies;->SetCookies(Ljava/lang/String;Ljava/util/List;Landroid/webkit/ValueCallback;)V

    return-void
.end method

.method synthetic lambda$SetDisplaySettings$3$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Ljava/lang/Boolean;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 450
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    if-nez v0, :cond_28

    .line 451
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string p0, " EOSOverlayBrowser.SetDisplaySettings (No WebView)"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {p1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 p0, 0x0

    .line 452
    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    .line 454
    :cond_28
    iget-boolean v1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bIsVisible:Z

    invoke-virtual {p0, v0, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->SetVisibility(Landroid/view/View;Z)V

    .line 455
    iget-boolean v0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->bIsVisible:Z

    if-eqz v0, :cond_3d

    .line 457
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->bringToFront()V

    .line 458
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    if-eqz v0, :cond_3d

    .line 460
    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;->bringToFront()V

    .line 465
    :cond_3d
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    iget v1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->ZIndex:I

    int-to-float v1, v1

    invoke-static {v0, v1}, Landroidx/core/view/ViewCompat;->setElevation(Landroid/view/View;F)V

    .line 466
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->CloseButton:Lcom/epicgames/mobile/eossdk/EOSOverlayClosedButton;

    if-eqz v0, :cond_53

    .line 468
    iget v1, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;->ZIndex:I

    int-to-float v1, v1

    const v2, 0x3dcccccd    # 0.1f

    add-float/2addr v1, v2

    invoke-static {v0, v1}, Landroidx/core/view/ViewCompat;->setElevation(Landroid/view/View;F)V

    .line 471
    :cond_53
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->WebView:Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayWebView;->SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

.method synthetic lambda$new$0$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Landroid/view/View;Landroidx/core/view/WindowInsetsCompat;)Landroidx/core/view/WindowInsetsCompat;
    .registers 6

    .line 144
    invoke-virtual {p2}, Landroidx/core/view/WindowInsetsCompat;->getSystemWindowInsets()Landroidx/core/graphics/Insets;

    move-result-object v0

    .line 145
    invoke-virtual {p1}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v1

    check-cast v1, Landroid/view/ViewGroup$MarginLayoutParams;

    .line 146
    iget v2, v0, Landroidx/core/graphics/Insets;->top:I

    iput v2, v1, Landroid/view/ViewGroup$MarginLayoutParams;->topMargin:I

    .line 147
    iget v2, v0, Landroidx/core/graphics/Insets;->bottom:I

    iput v2, v1, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    .line 148
    iget v2, v0, Landroidx/core/graphics/Insets;->left:I

    iput v2, v1, Landroid/view/ViewGroup$MarginLayoutParams;->leftMargin:I

    .line 149
    iget v0, v0, Landroidx/core/graphics/Insets;->right:I

    iput v0, v1, Landroid/view/ViewGroup$MarginLayoutParams;->rightMargin:I

    .line 153
    invoke-virtual {p1}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v0

    iget v0, v0, Landroid/content/res/Configuration;->orientation:I

    const/4 v2, 0x1

    if-ne v0, v2, :cond_3b

    .line 155
    invoke-virtual {p1}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object v2

    invoke-direct {p0, v2, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->GetNavigationBarHeight(Landroid/content/Context;I)I

    move-result p0

    .line 156
    iget v0, v1, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    invoke-static {v0, p0}, Ljava/lang/Math;->max(II)I

    move-result p0

    iput p0, v1, Landroid/view/ViewGroup$MarginLayoutParams;->bottomMargin:I

    .line 158
    :cond_3b
    invoke-virtual {p1, v1}, Landroid/view/View;->setLayoutParams(Landroid/view/ViewGroup$LayoutParams;)V

    return-object p2
.end method

.method public onPageFinished()V
    .registers 1

    .line 509
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->LoadingBar:Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;

    if-eqz p0, :cond_7

    .line 510
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayLoadingBar;->hideLoadingBar()V

    :cond_7
    return-void
.end method

.method public onPageStarted(Ljava/lang/String;)V
    .registers 5

    .line 495
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Defer()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    .line 497
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->GetValidDomains()Ljava/util/List;

    move-result-object v0

    invoke-static {p1, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->isUrlOnValidDomain(Ljava/lang/String;Ljava/util/List;)Z

    move-result v0

    if-eqz v0, :cond_15

    .line 498
    iget-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Forward()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    goto :goto_32

    .line 500
    :cond_15
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Skipping JS Evaluation for URL: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-static {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 503
    :goto_32
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->Evaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->Get()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    move-result-object p0

    invoke-interface {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;->EvaluatePending()V

    return-void
.end method

.method public onRenderProcessGone()V
    .registers 2

    const/4 v0, 0x1

    .line 530
    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->EndWebview(Z)Z

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda0 (com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroid/webkit/ValueCallback;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

.field public final synthetic f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

.field public final synthetic f$2:Ljava/lang/String;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/String;)V
    .registers 4

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$2:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public final onReceiveValue(Ljava/lang/Object;)V
    .registers 4

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda0;->f$2:Ljava/lang/String;

    check-cast p1, Ljava/lang/Boolean;

    invoke-virtual {v0, v1, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->lambda$LoadURL$1$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/String;Ljava/lang/Boolean;)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda1 (com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda1)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroid/webkit/ValueCallback;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

.field public final synthetic f$1:Ljava/lang/String;

.field public final synthetic f$2:[Ljava/lang/String;

.field public final synthetic f$3:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 5

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$1:Ljava/lang/String;

    iput-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$2:[Ljava/lang/String;

    iput-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$3:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    return-void
.end method


# virtual methods
.method public final onReceiveValue(Ljava/lang/Object;)V
    .registers 5

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iget-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$1:Ljava/lang/String;

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$2:[Ljava/lang/String;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda1;->f$3:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    check-cast p1, Ljava/lang/Boolean;

    invoke-virtual {v0, v1, v2, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->lambda$LoadURL$2$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Ljava/lang/String;[Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;Ljava/lang/Boolean;)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda2 (com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda2)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Ljava/util/concurrent/Callable;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

.field public final synthetic f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
    .registers 3

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    return-void
.end method


# virtual methods
.method public final call()Ljava/lang/Object;
    .registers 2

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda2;->f$1:Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->lambda$SetDisplaySettings$3$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda3 (com.epicgames.mobile.eossdk.EOSOverlayBrowser$$ExternalSyntheticLambda3)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda3;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroidx/core/view/OnApplyWindowInsetsListener;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;)V
    .registers 2

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda3;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    return-void
.end method


# virtual methods
.method public final onApplyWindowInsets(Landroid/view/View;Landroidx/core/view/WindowInsetsCompat;)Landroidx/core/view/WindowInsetsCompat;
    .registers 3

    .line 0
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser$$ExternalSyntheticLambda3;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;

    invoke-virtual {p0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSOverlayBrowser;->lambda$new$0$com-epicgames-mobile-eossdk-EOSOverlayBrowser(Landroid/view/View;Landroidx/core/view/WindowInsetsCompat;)Landroidx/core/view/WindowInsetsCompat;

    move-result-object p0

    return-object p0
.end method
