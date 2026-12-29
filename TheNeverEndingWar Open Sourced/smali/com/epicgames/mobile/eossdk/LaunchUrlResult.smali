###### Class com.epicgames.mobile.eossdk.LaunchUrlResult (com.epicgames.mobile.eossdk.LaunchUrlResult)
.class final enum Lcom/epicgames/mobile/eossdk/LaunchUrlResult;
.super Ljava/lang/Enum;
.source "LaunchUrlResult.java"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/LaunchUrlResult;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum ACTIVITY_NOT_FOUND_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum CUSTOM_TAB_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum INVALID_URL:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum PREWARM_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum RESOLVE_ACTIVITY_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

.field public static final enum SUCCESS:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;


# instance fields
.field private final _value:I


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;
    .registers 7

    .line 3
    sget-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->SUCCESS:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v1, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->INVALID_URL:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v2, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->RESOLVE_ACTIVITY_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v3, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->ACTIVITY_NOT_FOUND_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v4, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->CUSTOM_TAB_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v5, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->PREWARM_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    sget-object v6, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    filled-new-array/range {v0 .. v6}, [Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 4
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "SUCCESS"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->SUCCESS:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 5
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "INVALID_URL"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->INVALID_URL:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 6
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "RESOLVE_ACTIVITY_EXCEPTION"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->RESOLVE_ACTIVITY_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 7
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "ACTIVITY_NOT_FOUND_EXCEPTION"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->ACTIVITY_NOT_FOUND_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 8
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "CUSTOM_TAB_EXCEPTION"

    const/4 v2, 0x4

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->CUSTOM_TAB_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 9
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "PREWARM_EXCEPTION"

    const/4 v2, 0x5

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->PREWARM_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 10
    new-instance v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    const-string v1, "GENERIC_EXCEPTION"

    const/4 v2, 0x6

    invoke-direct {v0, v1, v2, v2}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    .line 3
    invoke-static {}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->$values()[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->$VALUES:[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;II)V
    .registers 4
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x1000,
            0x1000,
            0x0
        }
        names = {
            null,
            null,
            null
        }
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(I)V"
        }
    .end annotation

    .line 18
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 19
    iput p3, p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->_value:I

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/LaunchUrlResult;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8000
        }
        names = {
            null
        }
    .end annotation

    .line 3
    const-class v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;
    .registers 1

    .line 3
    sget-object v0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->$VALUES:[Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    return-object v0
.end method


# virtual methods
.method public Value()I
    .registers 1

    .line 15
    iget p0, p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->_value:I

    return p0
.end method
