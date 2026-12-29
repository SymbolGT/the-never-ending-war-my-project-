###### Class com.epicgames.mobile.eossdk.EOSPreferences (com.epicgames.mobile.eossdk.EOSPreferences)
.class public Lcom/epicgames/mobile/eossdk/EOSPreferences;
.super Ljava/lang/Object;
.source "EOSPreferences.java"


# static fields
.field private static final OVERLAY_ENABLED_FOR_NEXT_LAUNCH_KEY:Ljava/lang/String; = "EOSSDK.OverlayEnabledForNextLaunch"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 14
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static GetEnabledForNextLaunch()Z
    .registers 3

    .line 40
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSPreferences;->GetSharedPreferences()Landroid/content/SharedPreferences;

    move-result-object v0

    const/4 v1, 0x1

    if-nez v0, :cond_8

    return v1

    .line 44
    :cond_8
    const-string v2, "EOSSDK.OverlayEnabledForNextLaunch"

    invoke-interface {v0, v2, v1}, Landroid/content/SharedPreferences;->getBoolean(Ljava/lang/String;Z)Z

    move-result v0

    return v0
.end method

.method private static GetSharedPreferences()Landroid/content/SharedPreferences;
    .registers 3

    .line 21
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetApplicationContext()Landroid/content/Context;

    move-result-object v0

    if-nez v0, :cond_15

    .line 23
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "EOSPreferences.GetSharedPreferences: no application context available"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 v0, 0x0

    return-object v0

    .line 26
    :cond_15
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "_eos"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v0

    return-object v0
.end method

.method public static SetEnabledForNextLaunch(Z)V
    .registers 3

    .line 58
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSPreferences;->GetSharedPreferences()Landroid/content/SharedPreferences;

    move-result-object v0

    if-nez v0, :cond_7

    return-void

    .line 62
    :cond_7
    invoke-interface {v0}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    .line 63
    const-string v1, "EOSSDK.OverlayEnabledForNextLaunch"

    invoke-interface {v0, v1, p0}, Landroid/content/SharedPreferences$Editor;->putBoolean(Ljava/lang/String;Z)Landroid/content/SharedPreferences$Editor;

    .line 64
    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->apply()V

    return-void
.end method
