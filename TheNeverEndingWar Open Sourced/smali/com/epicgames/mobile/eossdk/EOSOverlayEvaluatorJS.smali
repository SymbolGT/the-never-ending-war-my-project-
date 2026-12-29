###### Class com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS (com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS)
.class public Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;
.super Ljava/lang/Object;
.source "EOSOverlayEvaluatorJS.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;
    }
.end annotation


# instance fields
.field private ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

.field private final DeferredEvaluateJSSource:Ljava/util/ArrayList;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/ArrayList<",
            "Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;",
            ">;"
        }
    .end annotation
.end field

.field private final DeferredEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

.field private final ForwardedEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

.field private final OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

.field private final WebView:Landroid/webkit/WebView;


# direct methods
.method static bridge synthetic -$$Nest$fgetDeferredEvaluateJSSource(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Ljava/util/ArrayList;
    .registers 1

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->DeferredEvaluateJSSource:Ljava/util/ArrayList;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetOverlayId(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Lcom/epicgames/mobile/eossdk/EOSOverlayId;
    .registers 1

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-object p0
.end method

.method static bridge synthetic -$$Nest$fgetWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Landroid/webkit/WebView;
    .registers 1

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->WebView:Landroid/webkit/WebView;

    return-object p0
.end method

.method public constructor <init>(Landroid/webkit/WebView;Lcom/epicgames/mobile/eossdk/EOSOverlayId;)V
    .registers 5

    .line 23
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 21
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->DeferredEvaluateJSSource:Ljava/util/ArrayList;

    .line 33
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$1;

    invoke-direct {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$1;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->DeferredEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    .line 40
    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;

    invoke-direct {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)V

    iput-object v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ForwardedEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    .line 69
    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    .line 24
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->WebView:Landroid/webkit/WebView;

    .line 25
    iput-object p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->OverlayId:Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    return-void
.end method


# virtual methods
.method public Defer()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;
    .registers 2

    .line 78
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->DeferredEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    return-object v0
.end method

.method public Forward()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;
    .registers 2

    .line 84
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ForwardedEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    return-object v0
.end method

.method public Get()Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;
    .registers 1

    .line 72
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    return-object p0
.end method

.method public IsDeferred()Z
    .registers 2

    .line 73
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->DeferredEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    if-ne v0, p0, :cond_8

    const/4 p0, 0x1

    return p0

    :cond_8
    const/4 p0, 0x0

    return p0
.end method

.method public IsForwarded()Z
    .registers 2

    .line 74
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ActiveEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->ForwardedEvaluator:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;

    if-ne v0, p0, :cond_8

    const/4 p0, 0x1

    return p0

    :cond_8
    const/4 p0, 0x0

    return p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS.AnonymousClass1 (com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS$1)
.class Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$1;
.super Ljava/lang/Object;
.source "EOSOverlayEvaluatorJS.java"

# interfaces
.implements Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;


# direct methods
.method constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)V
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8010
        }
        names = {
            null
        }
    .end annotation

    .line 33
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public EvaluateJS(JZLjava/lang/String;)Z
    .registers 6

    .line 36
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$1;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetDeferredEvaluateJSSource(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Ljava/util/ArrayList;

    move-result-object p0

    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;

    invoke-direct {v0, p1, p2, p3, p4}, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;-><init>(JZLjava/lang/String;)V

    invoke-virtual {p0, v0}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    move-result p0

    return p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS.AnonymousClass2 (com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS$2)
.class Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;
.super Ljava/lang/Object;
.source "EOSOverlayEvaluatorJS.java"

# interfaces
.implements Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;


# direct methods
.method constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)V
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8010
        }
        names = {
            null
        }
    .end annotation

    .line 40
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public EvaluateJS(JZLjava/lang/String;)Z
    .registers 7

    .line 43
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetWebView(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Landroid/webkit/WebView;

    move-result-object v0

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;-><init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;JZ)V

    invoke-virtual {v0, p4, v1}, Landroid/webkit/WebView;->evaluateJavascript(Ljava/lang/String;Landroid/webkit/ValueCallback;)V

    const/4 p0, 0x1

    return p0
.end method

.method public EvaluatePending()V
    .registers 6

    .line 59
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetDeferredEvaluateJSSource(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Ljava/util/ArrayList;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/ArrayList;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_a
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_20

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;

    .line 60
    iget-wide v2, v1, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->RequestId:J

    iget-boolean v4, v1, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->bWantsResult:Z

    iget-object v1, v1, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->Source:Ljava/lang/String;

    invoke-virtual {p0, v2, v3, v4, v1}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->EvaluateJS(JZLjava/lang/String;)Z

    goto :goto_a

    .line 62
    :cond_20
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetDeferredEvaluateJSSource(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Ljava/util/ArrayList;

    move-result-object p0

    invoke-virtual {p0}, Ljava/util/ArrayList;->clear()V

    return-void
.end method

.method synthetic lambda$EvaluateJS$0$com-epicgames-mobile-eossdk-EOSOverlayEvaluatorJS$2(JZLjava/lang/String;)V
    .registers 12

    .line 44
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {v2}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetOverlayId(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v2, " EOSOverlayBrowser.EvaluateJS (Completed), RequestId: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    const-string v2, ", bWantsResult: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p3}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v2, ", EvalOutput: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 47
    invoke-static {p4}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 44
    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->VeryVerbose(Ljava/lang/String;)V

    if-eqz p3, :cond_50

    .line 51
    iget-object p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {p3}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetOverlayId(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    move-result-object p3

    iget-wide v0, p3, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->this$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;->-$$Nest$fgetOverlayId(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;)Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    move-result-object p0

    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    move-wide v4, p1

    move-object v6, p4

    invoke-static/range {v0 .. v6}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->OnEvaluateJavascriptResult(JJJLjava/lang/String;)V

    :cond_50
    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0 (com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0)
.class public final synthetic Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;
.super Ljava/lang/Object;
.source "D8$$SyntheticClass"

# interfaces
.implements Landroid/webkit/ValueCallback;


# instance fields
.field public final synthetic f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;

.field public final synthetic f$1:J

.field public final synthetic f$2:Z


# direct methods
.method public synthetic constructor <init>(Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;JZ)V
    .registers 5

    .line 0
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;

    iput-wide p2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$1:J

    iput-boolean p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$2:Z

    return-void
.end method


# virtual methods
.method public final onReceiveValue(Ljava/lang/Object;)V
    .registers 5

    .line 0
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$0:Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$1:J

    iget-boolean p0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2$$ExternalSyntheticLambda0;->f$2:Z

    check-cast p1, Ljava/lang/String;

    invoke-virtual {v0, v1, v2, p0, p1}, Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$2;->lambda$EvaluateJS$0$com-epicgames-mobile-eossdk-EOSOverlayEvaluatorJS$2(JZLjava/lang/String;)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS.IEvaluatorJS (com.epicgames.mobile.eossdk.EOSOverlayEvaluatorJS$IEvaluatorJS)
.class public interface abstract Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS$IEvaluatorJS;
.super Ljava/lang/Object;
.source "EOSOverlayEvaluatorJS.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSOverlayEvaluatorJS;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "IEvaluatorJS"
.end annotation


# virtual methods
.method public abstract EvaluateJS(JZLjava/lang/String;)Z
.end method

.method public EvaluatePending()V
    .registers 1

    return-void
.end method
