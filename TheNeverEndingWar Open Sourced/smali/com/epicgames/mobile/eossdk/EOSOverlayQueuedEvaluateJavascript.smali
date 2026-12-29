###### Class com.epicgames.mobile.eossdk.EOSOverlayQueuedEvaluateJavascript (com.epicgames.mobile.eossdk.EOSOverlayQueuedEvaluateJavascript)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;
.super Ljava/lang/Object;
.source "EOSOverlayQueuedEvaluateJavascript.java"


# instance fields
.field final RequestId:J

.field final Source:Ljava/lang/String;

.field final bWantsResult:Z


# direct methods
.method public constructor <init>(JZLjava/lang/String;)V
    .registers 5

    .line 20
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 21
    iput-wide p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->RequestId:J

    .line 22
    iput-boolean p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->bWantsResult:Z

    .line 23
    iput-object p4, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayQueuedEvaluateJavascript;->Source:Ljava/lang/String;

    return-void
.end method
