###### Class com.epicgames.mobile.eossdk.EOSLog (com.epicgames.mobile.eossdk.EOSLog)
.class public Lcom/epicgames/mobile/eossdk/EOSLog;
.super Ljava/lang/Object;
.source "EOSLog.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSLog$Category;,
        Lcom/epicgames/mobile/eossdk/EOSLog$IncludeRedactHolder;,
        Lcom/epicgames/mobile/eossdk/EOSLog$Level;
    }
.end annotation


# static fields
.field private static volatile Instance:Lcom/epicgames/mobile/eossdk/EOSLog;


# instance fields
.field private final Eos:Lcom/epicgames/mobile/eossdk/EOSLogger;

.field private final EosInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;

.field private final Overlay:Lcom/epicgames/mobile/eossdk/EOSLogger;

.field private final OverlayInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;


# direct methods
.method public constructor <init>()V
    .registers 3

    .line 8
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 27
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLogger;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-direct {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;-><init>(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->Eos:Lcom/epicgames/mobile/eossdk/EOSLogger;

    .line 28
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLogger;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-direct {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;-><init>(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->EosInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;

    .line 29
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLogger;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-direct {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;-><init>(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->Overlay:Lcom/epicgames/mobile/eossdk/EOSLogger;

    .line 30
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLogger;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-direct {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;-><init>(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)V

    iput-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->OverlayInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;

    return-void
.end method

.method public static Get()Lcom/epicgames/mobile/eossdk/EOSLog;
    .registers 2

    .line 38
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog;->Instance:Lcom/epicgames/mobile/eossdk/EOSLog;

    if-nez v0, :cond_17

    .line 40
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSLog;

    monitor-enter v0

    .line 42
    :try_start_7
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog;->Instance:Lcom/epicgames/mobile/eossdk/EOSLog;

    if-nez v1, :cond_12

    .line 44
    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSLog;

    invoke-direct {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;-><init>()V

    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSLog;->Instance:Lcom/epicgames/mobile/eossdk/EOSLog;

    .line 46
    :cond_12
    monitor-exit v0

    goto :goto_17

    :catchall_14
    move-exception v1

    monitor-exit v0
    :try_end_16
    .catchall {:try_start_7 .. :try_end_16} :catchall_14

    throw v1

    .line 48
    :cond_17
    :goto_17
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog;->Instance:Lcom/epicgames/mobile/eossdk/EOSLog;

    return-object v0
.end method

.method public static native IsIncludeRedactEnabled()Z
.end method

.method public static Redact(Ljava/lang/String;)Ljava/lang/String;
    .registers 2

    .line 100
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->ShouldRedact()Ljava/lang/Boolean;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v0

    if-eqz v0, :cond_c

    .line 101
    const-string p0, "<Redacted>"

    :cond_c
    return-object p0
.end method

.method public static RedactInt(J)Ljava/lang/String;
    .registers 2

    .line 109
    invoke-static {p0, p1}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->Redact(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method public static Set(Lcom/epicgames/mobile/eossdk/EOSLog;)V
    .registers 2

    .line 53
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSLog;

    monitor-enter v0

    .line 55
    :try_start_3
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSLog;->Instance:Lcom/epicgames/mobile/eossdk/EOSLog;

    .line 56
    monitor-exit v0

    return-void

    :catchall_7
    move-exception p0

    monitor-exit v0
    :try_end_9
    .catchall {:try_start_3 .. :try_end_9} :catchall_7

    throw p0
.end method

.method public static ShouldRedact()Ljava/lang/Boolean;
    .registers 1

    .line 95
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$IncludeRedactHolder;->bIncludeRedact:Ljava/lang/Boolean;

    invoke-virtual {v0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v0

    xor-int/lit8 v0, v0, 0x1

    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    return-object v0
.end method


# virtual methods
.method public GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;
    .registers 1

    .line 66
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->EosInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;

    return-object p0
.end method

.method public GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;
    .registers 1

    .line 61
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->Eos:Lcom/epicgames/mobile/eossdk/EOSLogger;

    return-object p0
.end method

.method public GetOverlayInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;
    .registers 1

    .line 76
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->OverlayInternal:Lcom/epicgames/mobile/eossdk/EOSLogger;

    return-object p0
.end method

.method public GetOverlayLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;
    .registers 1

    .line 71
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSLog;->Overlay:Lcom/epicgames/mobile/eossdk/EOSLogger;

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSLog.Category (com.epicgames.mobile.eossdk.EOSLog$Category)
.class public final enum Lcom/epicgames/mobile/eossdk/EOSLog$Category;
.super Ljava/lang/Enum;
.source "EOSLog.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSLog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "Category"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/EOSLog$Category;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Category;

.field public static final enum EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

.field public static final enum EOS_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

.field public static final enum OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

.field public static final enum OVERLAY_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/EOSLog$Category;
    .registers 4

    .line 20
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    filled-new-array {v0, v1, v2, v3}, [Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 21
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    const-string v1, "EOS"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    .line 22
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    const-string v1, "EOS_INTERNAL"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    .line 23
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    const-string v1, "OVERLAY"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    .line 24
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    const-string v1, "OVERLAY_INTERNAL"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    .line 20
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->$values()[Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Category;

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

    .line 20
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/EOSLog$Category;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8000
        }
        names = {
            null
        }
    .end annotation

    .line 20
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/EOSLog$Category;
    .registers 1

    .line 20
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/EOSLog$Category;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    return-object v0
.end method

###### Class com.epicgames.mobile.eossdk.EOSLog.IncludeRedactHolder (com.epicgames.mobile.eossdk.EOSLog$IncludeRedactHolder)
.class final Lcom/epicgames/mobile/eossdk/EOSLog$IncludeRedactHolder;
.super Ljava/lang/Object;
.source "EOSLog.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSLog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1a
    name = "IncludeRedactHolder"
.end annotation


# static fields
.field static final bIncludeRedact:Ljava/lang/Boolean;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 90
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->IsIncludeRedactEnabled()Z

    move-result v0

    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$IncludeRedactHolder;->bIncludeRedact:Ljava/lang/Boolean;

    return-void
.end method

.method private constructor <init>()V
    .registers 1

    .line 89
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSLog.Level (com.epicgames.mobile.eossdk.EOSLog$Level)
.class public final enum Lcom/epicgames/mobile/eossdk/EOSLog$Level;
.super Ljava/lang/Enum;
.source "EOSLog.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSLog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "Level"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/EOSLog$Level;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum DISPLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum ERROR:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum FATAL:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum LOG:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum VERY_VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

.field public static final enum WARNING:Lcom/epicgames/mobile/eossdk/EOSLog$Level;


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/EOSLog$Level;
    .registers 7

    .line 10
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->FATAL:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ERROR:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->WARNING:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->DISPLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->LOG:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v5, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    sget-object v6, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERY_VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    filled-new-array/range {v0 .. v6}, [Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 11
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "FATAL"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->FATAL:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 12
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "ERROR"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ERROR:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 13
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "WARNING"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->WARNING:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 14
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "DISPLAY"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->DISPLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 15
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "LOG"

    const/4 v2, 0x4

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->LOG:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 16
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "VERBOSE"

    const/4 v2, 0x5

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 17
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    const-string v1, "VERY_VERBOSE"

    const/4 v2, 0x6

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERY_VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    .line 10
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->$values()[Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Level;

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

    .line 10
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/EOSLog$Level;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8000
        }
        names = {
            null
        }
    .end annotation

    .line 10
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/EOSLog$Level;
    .registers 1

    .line 10
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/EOSLog$Level;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    return-object v0
.end method
