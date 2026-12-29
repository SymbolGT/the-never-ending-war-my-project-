###### Class com.epicgames.mobile.eossdk.EOSOverlayId (com.epicgames.mobile.eossdk.EOSOverlayId)
.class public final Lcom/epicgames/mobile/eossdk/EOSOverlayId;
.super Ljava/lang/Object;
.source "EOSOverlayId.java"


# instance fields
.field public final BrowserId:J

.field public final InstanceId:J


# direct methods
.method public constructor <init>(JJ)V
    .registers 5

    .line 27
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 28
    iput-wide p1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    .line 29
    iput-wide p3, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    return-void
.end method

.method public static UnknownBrowserIdString(J)Ljava/lang/String;
    .registers 4

    .line 58
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "[I:"

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-static {p0, p1}, Ljava/lang/Long;->toUnsignedString(J)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, " B:?]"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .registers 8

    const/4 v0, 0x1

    if-ne p0, p1, :cond_4

    return v0

    :cond_4
    const/4 v1, 0x0

    if-eqz p1, :cond_25

    .line 35
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v2

    invoke-virtual {p1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v3

    if-eq v2, v3, :cond_12

    goto :goto_25

    .line 36
    :cond_12
    check-cast p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;

    .line 37
    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    iget-wide v4, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    cmp-long v2, v2, v4

    if-nez v2, :cond_25

    iget-wide v2, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    iget-wide p0, p1, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    cmp-long p0, v2, p0

    if-nez p0, :cond_25

    return v0

    :cond_25
    :goto_25
    return v1
.end method

.method public hashCode()I
    .registers 4

    .line 42
    iget-wide v0, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    invoke-static {v0, v1}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v0

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    invoke-static {v1, v2}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p0

    filled-new-array {v0, p0}, [Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Ljava/util/Objects;->hash([Ljava/lang/Object;)I

    move-result p0

    return p0
.end method

.method public toString()Ljava/lang/String;
    .registers 4

    .line 48
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "[I:"

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->InstanceId:J

    invoke-static {v1, v2}, Ljava/lang/Long;->toUnsignedString(J)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " B:"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-wide v1, p0, Lcom/epicgames/mobile/eossdk/EOSOverlayId;->BrowserId:J

    invoke-static {v1, v2}, Ljava/lang/Long;->toUnsignedString(J)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, "]"

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method
