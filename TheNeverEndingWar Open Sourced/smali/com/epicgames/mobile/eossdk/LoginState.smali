###### Class com.epicgames.mobile.eossdk.LoginState (com.epicgames.mobile.eossdk.LoginState)
.class final enum Lcom/epicgames/mobile/eossdk/LoginState;
.super Ljava/lang/Enum;
.source "LoginState.java"


# annotations
.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/LoginState;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/LoginState;

.field public static final enum CANCELED:Lcom/epicgames/mobile/eossdk/LoginState;

.field public static final enum COMPLETED:Lcom/epicgames/mobile/eossdk/LoginState;

.field public static final enum IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

.field public static final enum NONE:Lcom/epicgames/mobile/eossdk/LoginState;


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/LoginState;
    .registers 4

    .line 3
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->NONE:Lcom/epicgames/mobile/eossdk/LoginState;

    sget-object v1, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    sget-object v2, Lcom/epicgames/mobile/eossdk/LoginState;->COMPLETED:Lcom/epicgames/mobile/eossdk/LoginState;

    sget-object v3, Lcom/epicgames/mobile/eossdk/LoginState;->CANCELED:Lcom/epicgames/mobile/eossdk/LoginState;

    filled-new-array {v0, v1, v2, v3}, [Lcom/epicgames/mobile/eossdk/LoginState;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 4
    new-instance v0, Lcom/epicgames/mobile/eossdk/LoginState;

    const-string v1, "NONE"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/LoginState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->NONE:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 5
    new-instance v0, Lcom/epicgames/mobile/eossdk/LoginState;

    const-string v1, "IN_PROGRESS"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/LoginState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 6
    new-instance v0, Lcom/epicgames/mobile/eossdk/LoginState;

    const-string v1, "COMPLETED"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/LoginState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->COMPLETED:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 7
    new-instance v0, Lcom/epicgames/mobile/eossdk/LoginState;

    const-string v1, "CANCELED"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/LoginState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->CANCELED:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 3
    invoke-static {}, Lcom/epicgames/mobile/eossdk/LoginState;->$values()[Lcom/epicgames/mobile/eossdk/LoginState;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->$VALUES:[Lcom/epicgames/mobile/eossdk/LoginState;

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

    .line 3
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/LoginState;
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
    const-class v0, Lcom/epicgames/mobile/eossdk/LoginState;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/LoginState;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/LoginState;
    .registers 1

    .line 3
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->$VALUES:[Lcom/epicgames/mobile/eossdk/LoginState;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/LoginState;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/LoginState;

    return-object v0
.end method
