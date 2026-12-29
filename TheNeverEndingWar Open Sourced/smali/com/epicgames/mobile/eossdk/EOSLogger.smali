###### Class com.epicgames.mobile.eossdk.EOSLogger (com.epicgames.mobile.eossdk.EOSLogger)
.class public Lcom/epicgames/mobile/eossdk/EOSLogger;
.super Ljava/lang/Object;
.source "EOSLogger.java"


# static fields
.field private static final LOG_TAG:Ljava/lang/String; = "EOSSDK"


# instance fields
.field private final AllowOSLoggingFallback:Z

.field final Category:Lcom/epicgames/mobile/eossdk/EOSLog$Category;


# direct methods
.method public constructor <init>(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)V
    .registers 3

    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 20
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSLogger;->Category:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    .line 21
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    if-eq p1, v0, :cond_10

    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    if-ne p1, v0, :cond_e

    goto :goto_10

    :cond_e
    const/4 p1, 0x0

    goto :goto_11

    :cond_10
    :goto_10
    const/4 p1, 0x1

    :goto_11
    iput-boolean p1, p0, Lcom/epicgames/mobile/eossdk/EOSLogger;->AllowOSLoggingFallback:Z

    return-void
.end method

.method private static GetLogCategoryString(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)Ljava/lang/String;
    .registers 2

    .line 94
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->ordinal()I

    move-result p0

    aget p0, v0, p0

    const/4 v0, 0x1

    if-eq p0, v0, :cond_20

    const/4 v0, 0x2

    if-eq p0, v0, :cond_1d

    const/4 v0, 0x3

    if-eq p0, v0, :cond_1a

    const/4 v0, 0x4

    if-eq p0, v0, :cond_17

    .line 104
    const-string p0, "LogEosUnknown"

    return-object p0

    .line 102
    :cond_17
    const-string p0, "LogOverlayInternal"

    return-object p0

    .line 100
    :cond_1a
    const-string p0, "LogEosOverlay"

    return-object p0

    .line 98
    :cond_1d
    const-string p0, "LogEosInternal"

    return-object p0

    .line 96
    :cond_20
    const-string p0, "LogEos"

    return-object p0
.end method

.method private Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V
    .registers 4

    .line 68
    iget-object v0, p0, Lcom/epicgames/mobile/eossdk/EOSLogger;->Category:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-static {v0, p1, p2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Category;Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_52

    iget-boolean v0, p0, Lcom/epicgames/mobile/eossdk/EOSLogger;->AllowOSLoggingFallback:Z

    if-eqz v0, :cond_52

    .line 69
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSLogger;->Category:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->GetLogCategoryString(Lcom/epicgames/mobile/eossdk/EOSLog$Category;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, ": "

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    .line 70
    sget-object p2, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result p1

    aget p1, p2, p1

    const/4 p2, 0x1

    const-string v0, "EOSSDK"

    if-eq p1, p2, :cond_4f

    const/4 p2, 0x2

    if-eq p1, p2, :cond_4b

    const/4 p2, 0x3

    if-eq p1, p2, :cond_4b

    const/4 p2, 0x4

    if-eq p1, p2, :cond_47

    const/4 p2, 0x5

    if-eq p1, p2, :cond_43

    .line 87
    invoke-static {v0, p0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 82
    :cond_43
    invoke-static {v0, p0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 79
    :cond_47
    invoke-static {v0, p0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 76
    :cond_4b
    invoke-static {v0, p0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 72
    :cond_4f
    invoke-static {v0, p0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    :cond_52
    return-void
.end method

.method public static native Log(Lcom/epicgames/mobile/eossdk/EOSLog$Category;Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)Z
.end method


# virtual methods
.method public Display(Ljava/lang/String;)V
    .registers 3

    .line 45
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->DISPLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public Error(Ljava/lang/String;)V
    .registers 3

    .line 33
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ERROR:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public Fatal(Ljava/lang/String;)V
    .registers 3

    .line 27
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->FATAL:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public Log(Ljava/lang/String;)V
    .registers 3

    .line 51
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->LOG:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public Verbose(Ljava/lang/String;)V
    .registers 3

    .line 57
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public VeryVerbose(Ljava/lang/String;)V
    .registers 3

    .line 63
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERY_VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

.method public Warning(Ljava/lang/String;)V
    .registers 3

    .line 39
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->WARNING:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-direct {p0, v0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Lcom/epicgames/mobile/eossdk/EOSLog$Level;Ljava/lang/String;)V

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSLogger.AnonymousClass1 (com.epicgames.mobile.eossdk.EOSLogger$1)
.class synthetic Lcom/epicgames/mobile/eossdk/EOSLogger$1;
.super Ljava/lang/Object;
.source "EOSLogger.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSLogger;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

.field static final synthetic $SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I


# direct methods
.method static constructor <clinit>()V
    .registers 6

    .line 94
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->values()[Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

    const/4 v1, 0x1

    :try_start_a
    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->ordinal()I

    move-result v2

    aput v1, v0, v2
    :try_end_12
    .catch Ljava/lang/NoSuchFieldError; {:try_start_a .. :try_end_12} :catch_12

    :catch_12
    const/4 v0, 0x2

    :try_start_13
    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->EOS_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-virtual {v3}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->ordinal()I

    move-result v3

    aput v0, v2, v3
    :try_end_1d
    .catch Ljava/lang/NoSuchFieldError; {:try_start_13 .. :try_end_1d} :catch_1d

    :catch_1d
    const/4 v2, 0x3

    :try_start_1e
    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-virtual {v4}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->ordinal()I

    move-result v4

    aput v2, v3, v4
    :try_end_28
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1e .. :try_end_28} :catch_28

    :catch_28
    const/4 v3, 0x4

    :try_start_29
    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Category:[I

    sget-object v5, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->OVERLAY_INTERNAL:Lcom/epicgames/mobile/eossdk/EOSLog$Category;

    invoke-virtual {v5}, Lcom/epicgames/mobile/eossdk/EOSLog$Category;->ordinal()I

    move-result v5

    aput v3, v4, v5
    :try_end_33
    .catch Ljava/lang/NoSuchFieldError; {:try_start_29 .. :try_end_33} :catch_33

    .line 70
    :catch_33
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->values()[Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    move-result-object v4

    array-length v4, v4

    new-array v4, v4, [I

    sput-object v4, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    :try_start_3c
    sget-object v5, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->WARNING:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v5}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v5

    aput v1, v4, v5
    :try_end_44
    .catch Ljava/lang/NoSuchFieldError; {:try_start_3c .. :try_end_44} :catch_44

    :catch_44
    :try_start_44
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->DISPLAY:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v4}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v4

    aput v0, v1, v4
    :try_end_4e
    .catch Ljava/lang/NoSuchFieldError; {:try_start_44 .. :try_end_4e} :catch_4e

    :catch_4e
    :try_start_4e
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->LOG:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v1

    aput v2, v0, v1
    :try_end_58
    .catch Ljava/lang/NoSuchFieldError; {:try_start_4e .. :try_end_58} :catch_58

    :catch_58
    :try_start_58
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v1

    aput v3, v0, v1
    :try_end_62
    .catch Ljava/lang/NoSuchFieldError; {:try_start_58 .. :try_end_62} :catch_62

    :catch_62
    :try_start_62
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->VERY_VERBOSE:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v1

    const/4 v2, 0x5

    aput v2, v0, v1
    :try_end_6d
    .catch Ljava/lang/NoSuchFieldError; {:try_start_62 .. :try_end_6d} :catch_6d

    :catch_6d
    :try_start_6d
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->FATAL:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v1

    const/4 v2, 0x6

    aput v2, v0, v1
    :try_end_78
    .catch Ljava/lang/NoSuchFieldError; {:try_start_6d .. :try_end_78} :catch_78

    :catch_78
    :try_start_78
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSLogger$1;->$SwitchMap$com$epicgames$mobile$eossdk$EOSLog$Level:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ERROR:Lcom/epicgames/mobile/eossdk/EOSLog$Level;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog$Level;->ordinal()I

    move-result v1

    const/4 v2, 0x7

    aput v2, v0, v1
    :try_end_83
    .catch Ljava/lang/NoSuchFieldError; {:try_start_78 .. :try_end_83} :catch_83

    :catch_83
    return-void
.end method
