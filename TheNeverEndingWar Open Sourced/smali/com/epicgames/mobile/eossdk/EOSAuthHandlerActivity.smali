###### Class com.epicgames.mobile.eossdk.EOSAuthHandlerActivity (com.epicgames.mobile.eossdk.EOSAuthHandlerActivity)
.class public Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;
.super Landroid/app/Activity;
.source "EOSAuthHandlerActivity.java"


# static fields
.field public static volatile ClientId:Ljava/lang/String; = ""

.field public static volatile LaunchActivity:Ljava/lang/String; = null

.field public static volatile LoginData:Ljava/lang/String; = ""

.field public static volatile LoginDataTimestamp:J


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 21
    invoke-direct {p0}, Landroid/app/Activity;-><init>()V

    return-void
.end method

.method public static ResetData()V
    .registers 2

    .line 82
    const-string v0, ""

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginData:Ljava/lang/String;

    const-wide/16 v0, 0x0

    .line 83
    sput-wide v0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginDataTimestamp:J

    return-void
.end method


# virtual methods
.method protected onCreate(Landroid/os/Bundle;)V
    .registers 6

    .line 29
    invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V

    .line 31
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p1

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->getPackageName()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Landroid/content/pm/PackageManager;->getLaunchIntentForPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object p1

    if-nez p1, :cond_1f

    .line 33
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Failed to get application intent"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void

    .line 37
    :cond_1f
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->getIntent()Landroid/content/Intent;

    move-result-object v0

    .line 38
    invoke-virtual {v0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object v0

    if-eqz v0, :cond_fe

    .line 41
    invoke-virtual {v0}, Landroid/net/Uri;->getScheme()Ljava/lang/String;

    move-result-object v1

    if-eqz v1, :cond_7c

    .line 43
    const-string v2, "https"

    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_7c

    const-string v2, "http"

    invoke-virtual {v1, v2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_7c

    .line 44
    const-string v2, "."

    invoke-virtual {v1, v2}, Ljava/lang/String;->indexOf(Ljava/lang/String;)I

    move-result v2

    add-int/lit8 v2, v2, 0x1

    invoke-virtual {v1, v2}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v2

    .line 45
    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->ClientId:Ljava/lang/String;

    invoke-virtual {v3}, Ljava/lang/String;->toLowerCase()Ljava/lang/String;

    move-result-object v3

    .line 46
    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_7c

    .line 47
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p1

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p1

    new-instance v0, Ljava/lang/StringBuilder;

    const-string v2, "Data scheme does not match client id. Scheme: "

    invoke-direct {v0, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " - ClientId: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 48
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->finishAndRemoveTask()V

    return-void

    .line 53
    :cond_7c
    new-instance v1, Ljava/util/Date;

    invoke-direct {v1}, Ljava/util/Date;-><init>()V

    invoke-virtual {v1}, Ljava/util/Date;->getTime()J

    move-result-wide v1

    sput-wide v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginDataTimestamp:J

    .line 54
    invoke-virtual {v0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginData:Ljava/lang/String;

    .line 61
    invoke-virtual {p1}, Landroid/content/Intent;->getPackage()Ljava/lang/String;

    move-result-object v0

    if-nez v0, :cond_a1

    .line 63
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Failed to get application package name"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void

    .line 67
    :cond_a1
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    if-eqz v1, :cond_d6

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_d6

    .line 68
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Launching Activity: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " - from package: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Verbose(Ljava/lang/String;)V

    .line 69
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Landroid/content/Intent;->setClassName(Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;

    goto :goto_ef

    .line 71
    :cond_d6
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Unable to determine launch activity. Launching package: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    :goto_ef
    const/high16 v0, 0x24080000

    .line 74
    invoke-virtual {p1, v0}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    .line 75
    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->startActivity(Landroid/content/Intent;)V

    const/4 p1, 0x0

    .line 77
    sput-object p1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    .line 78
    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->finishAndRemoveTask()V

    return-void

    .line 57
    :cond_fe
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Incoming intent without data"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void
.end method
