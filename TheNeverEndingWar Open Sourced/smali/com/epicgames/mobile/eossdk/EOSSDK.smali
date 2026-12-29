###### Class com.epicgames.mobile.eossdk.EOSSDK (com.epicgames.mobile.eossdk.EOSSDK)
.class public Lcom/epicgames/mobile/eossdk/EOSSDK;
.super Ljava/lang/Object;
.source "EOSSDK.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSSDK$LocalWebViewClient;
    }
.end annotation


# static fields
.field public static final AuthKey:Ljava/lang/String; = "AuthKey"

.field public static final AuthKeyTime:Ljava/lang/String; = "AuthKeyTime"

.field public static volatile EOSUserAgent:Ljava/lang/String; = null

.field static final KEYCHAIN_PREFS_FILENAME:Ljava/lang/String; = "EOS_KeychainPreferences"

.field static volatile loginWebView:Landroid/webkit/WebView;

.field static volatile mActivity:Landroid/app/Activity;

.field static final mActivityLifecycleCallbacks:Landroid/app/Application$ActivityLifecycleCallbacks;

.field static final mConnection:Landroidx/browser/customtabs/CustomTabsServiceConnection;

.field static volatile mContext:Landroid/content/Context;

.field static volatile mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

.field static volatile mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

.field static volatile mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

.field static volatile mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

.field private static volatile mSharedPreferences:Landroid/content/SharedPreferences;

.field private static volatile sPackageNameToUse:Ljava/lang/String;


# direct methods
.method static bridge synthetic -$$Nest$smcleanupActivity()V
    .registers 0

    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->cleanupActivity()V

    return-void
.end method

.method static constructor <clinit>()V
    .registers 1

    .line 60
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->NONE:Lcom/epicgames/mobile/eossdk/LoginState;

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 71
    const-string v0, "Unknown"

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->EOSUserAgent:Ljava/lang/String;

    const/4 v0, 0x0

    .line 74
    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;

    .line 76
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSSDK$1;

    invoke-direct {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK$1;-><init>()V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mConnection:Landroidx/browser/customtabs/CustomTabsServiceConnection;

    .line 257
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSSDK$2;

    invoke-direct {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK$2;-><init>()V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivityLifecycleCallbacks:Landroid/app/Application$ActivityLifecycleCallbacks;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 46
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static CacheLoginData()V
    .registers 2

    .line 319
    const-string v0, "AuthKey"

    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginData:Ljava/lang/String;

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_WriteValue(Ljava/lang/String;Ljava/lang/String;)Z

    .line 320
    sget-wide v0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginDataTimestamp:J

    invoke-static {v0, v1}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object v0

    const-string v1, "AuthKeyTime"

    invoke-static {v1, v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_WriteValue(Ljava/lang/String;Ljava/lang/String;)Z

    .line 321
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->ResetData()V

    return-void
.end method

.method static CancelLogin()V
    .registers 2

    .line 358
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    sget-object v1, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    if-ne v0, v1, :cond_f

    .line 359
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->CANCELED:Lcom/epicgames/mobile/eossdk/LoginState;

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 360
    const-string v0, "auth?error=cancelled"

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->auth(Ljava/lang/String;)V

    :cond_f
    return-void
.end method

.method static CompleteLogin(Ljava/lang/String;)V
    .registers 3

    .line 351
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    sget-object v1, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    if-ne v0, v1, :cond_d

    .line 352
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->COMPLETED:Lcom/epicgames/mobile/eossdk/LoginState;

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 353
    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->auth(Ljava/lang/String;)V

    :cond_d
    return-void
.end method

.method public static GetActivity()Landroid/app/Activity;
    .registers 1

    .line 434
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    return-object v0
.end method

.method public static GetApplicationContext()Landroid/content/Context;
    .registers 1

    .line 439
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    return-object v0
.end method

.method static GetCachedLoginData()Ljava/lang/String;
    .registers 1

    .line 342
    const-string v0, "AuthKey"

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_ReadValue(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static GetInstallerInternalName()Ljava/lang/String;
    .registers 2

    .line 378
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    if-nez v0, :cond_13

    .line 380
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "GetInstallerInternalName: no application context available"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 v0, 0x0

    return-object v0

    .line 385
    :cond_13
    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetInstallerPackageNameApi30(Landroid/content/Context;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static GetInstallerPackageNameApi30(Landroid/content/Context;)Ljava/lang/String;
    .registers 5

    const/4 v0, 0x0

    .line 398
    :try_start_1
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Landroid/content/pm/PackageManager;->getInstallSourceInfo(Ljava/lang/String;)Landroid/content/pm/InstallSourceInfo;

    move-result-object p0

    .line 399
    invoke-virtual {p0}, Landroid/content/pm/InstallSourceInfo;->getInstallingPackageName()Ljava/lang/String;

    move-result-object p0
    :try_end_11
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_1 .. :try_end_11} :catch_31
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_11} :catch_12

    return-object p0

    :catch_12
    move-exception p0

    .line 408
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "GetInstallerPackageNameApi30 exception "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-object v0

    :catch_31
    move-exception p0

    .line 403
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "GetInstallerPackageNameApi30 NameNotFoundException "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Landroid/content/pm/PackageManager$NameNotFoundException;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-object v0
.end method

.method private static GetInstallerPackageNameApiBefore30(Landroid/content/Context;)Ljava/lang/String;
    .registers 2

    .line 416
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Landroid/content/pm/PackageManager;->getInstallerPackageName(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static GetInstallerSourceName()Ljava/lang/String;
    .registers 1

    .line 421
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetInstallerInternalName()Ljava/lang/String;

    move-result-object v0

    if-nez v0, :cond_8

    .line 425
    const-string v0, "Unknown"

    :cond_8
    return-object v0
.end method

.method public static GetMetaDataInt(Ljava/lang/String;)I
    .registers 5

    const/4 v0, -0x1

    .line 671
    :try_start_1
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetApplicationContext()Landroid/content/Context;

    move-result-object v1

    if-nez v1, :cond_8

    return v0

    .line 673
    :cond_8
    invoke-virtual {v1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v2

    .line 674
    invoke-virtual {v1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    const/16 v3, 0x80

    .line 673
    invoke-virtual {v2, v1, v3}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object v1

    .line 675
    iget-object v2, v1, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    if-eqz v2, :cond_3f

    .line 676
    iget-object v1, v1, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    invoke-virtual {v1, p0, v0}, Landroid/os/Bundle;->getInt(Ljava/lang/String;I)I

    move-result p0
    :try_end_20
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_20} :catch_21

    return p0

    :catch_21
    move-exception p0

    .line 679
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "GetMetaDataInt failed: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    :cond_3f
    return v0
.end method

.method public static GetMetaDataString(Ljava/lang/String;)Ljava/lang/String;
    .registers 5

    .line 686
    const-string v0, ""

    :try_start_2
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetApplicationContext()Landroid/content/Context;

    move-result-object v1

    if-nez v1, :cond_9

    return-object v0

    .line 688
    :cond_9
    invoke-virtual {v1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v2

    .line 689
    invoke-virtual {v1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    const/16 v3, 0x80

    .line 688
    invoke-virtual {v2, v1, v3}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object v1

    .line 690
    iget-object v2, v1, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    if-eqz v2, :cond_40

    .line 691
    iget-object v1, v1, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    invoke-virtual {v1, p0, v0}, Landroid/os/Bundle;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0
    :try_end_21
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_21} :catch_22

    return-object p0

    :catch_22
    move-exception p0

    .line 694
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "GetMetaDataString failed: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    :cond_40
    return-object v0
.end method

.method public static GetOSVersion()Ljava/lang/String;
    .registers 1

    .line 366
    sget-object v0, Landroid/os/Build$VERSION;->RELEASE:Ljava/lang/String;

    return-object v0
.end method

.method public static GetSalesMarketIdentifier()Ljava/lang/String;
    .registers 1

    .line 371
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetInstallerSourceName()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method static HasCachedLoginData()Z
    .registers 6

    .line 325
    const-string v0, "AuthKeyTime"

    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_ReadValue(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x0

    if-eqz v0, :cond_2b

    .line 326
    invoke-virtual {v0}, Ljava/lang/String;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_10

    goto :goto_2b

    .line 330
    :cond_10
    new-instance v2, Ljava/util/Date;

    invoke-direct {v2}, Ljava/util/Date;-><init>()V

    invoke-virtual {v2}, Ljava/util/Date;->getTime()J

    move-result-wide v2

    .line 331
    invoke-static {v0}, Ljava/lang/Long;->parseLong(Ljava/lang/String;)J

    move-result-wide v4

    sub-long/2addr v2, v4

    const-wide/32 v4, 0xea60

    cmp-long v0, v2, v4

    if-lez v0, :cond_29

    .line 334
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->ResetCachedLoginData()V

    return v1

    :cond_29
    const/4 v0, 0x1

    return v0

    :cond_2b
    :goto_2b
    return v1
.end method

.method public static Keychain_ReadValue(Ljava/lang/String;)Ljava/lang/String;
    .registers 3

    .line 458
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;

    const-string v1, ""

    if-eqz v0, :cond_d

    .line 459
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;

    invoke-interface {v0, p0, v1}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    .line 461
    :cond_d
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "Resetting EOS SDK keychain: No keychain present"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 463
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->resetKeychain()V

    return-object v1
.end method

.method public static Keychain_WriteValue(Ljava/lang/String;Ljava/lang/String;)Z
    .registers 6

    .line 469
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;

    if-eqz v0, :cond_36

    .line 470
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;

    invoke-interface {v0}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    invoke-interface {v0, p0, p1}, Landroid/content/SharedPreferences$Editor;->putString(Ljava/lang/String;Ljava/lang/String;)Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->commit()Z

    move-result v0

    if-nez v0, :cond_35

    .line 472
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Failed to write new keychain value: ["

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, "]: "

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    :cond_35
    return v0

    .line 476
    :cond_36
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Resetting EOS SDK keychain: No keychain present"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 478
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->resetKeychain()V

    const/4 p0, 0x0

    return p0
.end method

.method public static LaunchURL(Ljava/lang/String;)J
    .registers 5

    const-string v0, "No browser found in current profile "

    .line 600
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-nez v1, :cond_1b

    .line 602
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "LaunchURL: no activity available"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 603
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    :goto_19
    int-to-long v0, p0

    return-wide v0

    .line 606
    :cond_1b
    const-string v2, "https://"

    invoke-virtual {p0, v2}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_37

    .line 607
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "Invalid URL format"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 608
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->INVALID_URL:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    goto :goto_19

    .line 612
    :cond_37
    invoke-virtual {v1}, Landroid/app/Activity;->getComponentName()Landroid/content/ComponentName;

    move-result-object v2

    invoke-virtual {v2}, Landroid/content/ComponentName;->getClassName()Ljava/lang/String;

    move-result-object v2

    sput-object v2, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    .line 615
    sget-object v2, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    sput-object v2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 618
    :try_start_45
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->isOculus()Z

    .line 631
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->HasCachedLoginData()Z

    move-result v2

    if-eqz v2, :cond_5a

    .line 632
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetCachedLoginData()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->CompleteLogin(Ljava/lang/String;)V

    .line 633
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->ResetCachedLoginData()V

    goto/16 :goto_d6

    .line 634
    :cond_5a
    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    if-eqz v2, :cond_68

    .line 635
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p0

    invoke-virtual {v0, v1, p0}, Landroidx/browser/customtabs/CustomTabsIntent;->launchUrl(Landroid/content/Context;Landroid/net/Uri;)V

    goto :goto_d6

    .line 637
    :cond_68
    new-instance v2, Landroid/content/Intent;

    const-string v3, "android.intent.action.VIEW"

    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p0

    invoke-direct {v2, v3, p0}, Landroid/content/Intent;-><init>(Ljava/lang/String;Landroid/net/Uri;)V

    const/high16 p0, 0x44000000    # 512.0f

    .line 639
    invoke-virtual {v2, p0}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    const/4 p0, 0x1

    .line 640
    invoke-virtual {v2, p0}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    const/high16 p0, 0x18000000

    .line 641
    invoke-virtual {v2, p0}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    .line 643
    invoke-virtual {v1}, Landroid/app/Activity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p0

    .line 644
    invoke-virtual {v2, p0}, Landroid/content/Intent;->resolveActivity(Landroid/content/pm/PackageManager;)Landroid/content/ComponentName;

    move-result-object p0

    if-nez p0, :cond_a0

    .line 647
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "No browser found for intent"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 648
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->RESOLVE_ACTIVITY_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    int-to-long v0, p0

    return-wide v0

    .line 650
    :cond_a0
    invoke-virtual {p0}, Landroid/content/ComponentName;->getClassName()Ljava/lang/String;

    move-result-object p0

    const-string v3, "ForwardIntentToParent"

    invoke-virtual {p0, v3}, Ljava/lang/String;->endsWith(Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_d3

    .line 651
    invoke-static {}, Landroid/os/Process;->myUid()I

    move-result p0

    const v1, 0x186a0

    div-int/2addr p0, v1

    .line 652
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 653
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->ACTIVITY_NOT_FOUND_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    int-to-long v0, p0

    return-wide v0

    .line 655
    :cond_d3
    invoke-virtual {v1, v2}, Landroid/app/Activity;->startActivity(Landroid/content/Intent;)V

    .line 657
    :goto_d6
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->SUCCESS:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0
    :try_end_dc
    .catch Landroid/content/ActivityNotFoundException; {:try_start_45 .. :try_end_dc} :catch_104
    .catch Ljava/lang/Exception; {:try_start_45 .. :try_end_dc} :catch_de

    int-to-long v0, p0

    return-wide v0

    :catch_de
    move-exception p0

    .line 664
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Error launching URL. "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 665
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    goto/16 :goto_19

    :catch_104
    move-exception p0

    .line 660
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "Activity not found. "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0}, Landroid/content/ActivityNotFoundException;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 661
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->ACTIVITY_NOT_FOUND_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    goto/16 :goto_19
.end method

.method public static PrewarmURL(Ljava/lang/String;)J
    .registers 4

    .line 567
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_19

    .line 569
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "PrewarmURL: no activity available"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 570
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->GENERIC_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    :goto_17
    int-to-long v0, p0

    return-wide v0

    .line 574
    :cond_19
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

    if-nez v1, :cond_31

    .line 576
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "No Custom Tab Session available"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 577
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->CUSTOM_TAB_EXCEPTION:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    goto :goto_17

    .line 580
    :cond_31
    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p0

    const/4 v2, 0x0

    invoke-virtual {v1, p0, v2, v2}, Landroidx/browser/customtabs/CustomTabsSession;->mayLaunchUrl(Landroid/net/Uri;Landroid/os/Bundle;Ljava/util/List;)Z

    move-result p0

    .line 581
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v2

    invoke-virtual {v2}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v2

    if-eqz p0, :cond_47

    const-string p0, "Prewarming URL successful"

    goto :goto_49

    :cond_47
    const-string p0, "Failed to prewarm URL"

    :goto_49
    invoke-virtual {v2, p0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 583
    new-instance p0, Landroidx/browser/customtabs/CustomTabColorSchemeParams$Builder;

    invoke-direct {p0}, Landroidx/browser/customtabs/CustomTabColorSchemeParams$Builder;-><init>()V

    const-string v2, "#272727"

    .line 584
    invoke-static {v2}, Landroid/graphics/Color;->parseColor(Ljava/lang/String;)I

    move-result v2

    invoke-virtual {p0, v2}, Landroidx/browser/customtabs/CustomTabColorSchemeParams$Builder;->setToolbarColor(I)Landroidx/browser/customtabs/CustomTabColorSchemeParams$Builder;

    move-result-object p0

    .line 585
    invoke-virtual {p0}, Landroidx/browser/customtabs/CustomTabColorSchemeParams$Builder;->build()Landroidx/browser/customtabs/CustomTabColorSchemeParams;

    move-result-object p0

    .line 586
    new-instance v2, Landroidx/browser/customtabs/CustomTabsIntent$Builder;

    invoke-direct {v2, v1}, Landroidx/browser/customtabs/CustomTabsIntent$Builder;-><init>(Landroidx/browser/customtabs/CustomTabsSession;)V

    .line 588
    invoke-virtual {v2, p0}, Landroidx/browser/customtabs/CustomTabsIntent$Builder;->setDefaultColorSchemeParams(Landroidx/browser/customtabs/CustomTabColorSchemeParams;)Landroidx/browser/customtabs/CustomTabsIntent$Builder;

    move-result-object p0

    const/4 v1, 0x1

    .line 589
    invoke-virtual {p0, v1}, Landroidx/browser/customtabs/CustomTabsIntent$Builder;->setShowTitle(Z)Landroidx/browser/customtabs/CustomTabsIntent$Builder;

    move-result-object p0

    .line 590
    invoke-virtual {p0}, Landroidx/browser/customtabs/CustomTabsIntent$Builder;->build()Landroidx/browser/customtabs/CustomTabsIntent;

    move-result-object p0

    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    .line 592
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    iget-object p0, p0, Landroidx/browser/customtabs/CustomTabsIntent;->intent:Landroid/content/Intent;

    const v1, 0x24008000

    invoke-virtual {p0, v1}, Landroid/content/Intent;->addFlags(I)Landroid/content/Intent;

    .line 593
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    iget-object p0, p0, Landroidx/browser/customtabs/CustomTabsIntent;->intent:Landroid/content/Intent;

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "android-app://"

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Landroid/app/Activity;->getPackageName()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v0

    const-string v1, "android.intent.extra.REFERRER"

    invoke-virtual {p0, v1, v0}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Landroid/os/Parcelable;)Landroid/content/Intent;

    .line 594
    sget-object p0, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->SUCCESS:Lcom/epicgames/mobile/eossdk/LaunchUrlResult;

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/LaunchUrlResult;->Value()I

    move-result p0

    goto/16 :goto_17
.end method

.method static ResetCachedLoginData()V
    .registers 2

    .line 346
    const-string v0, "AuthKey"

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_WriteValue(Ljava/lang/String;Ljava/lang/String;)Z

    .line 347
    const-string v0, "AuthKeyTime"

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSSDK;->Keychain_WriteValue(Ljava/lang/String;Ljava/lang/String;)Z

    return-void
.end method

.method public static RunOnUiThread(Ljava/lang/Runnable;)V
    .registers 2

    .line 446
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_12

    .line 448
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "RunOnUiThread: no activity available"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-void

    .line 451
    :cond_12
    invoke-virtual {v0, p0}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public static native auth(Ljava/lang/String;)V
.end method

.method private static cleanupActivity()V
    .registers 3

    .line 177
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSOverlay;->Cleanup()V

    .line 179
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->loginWebView:Landroid/webkit/WebView;

    const/4 v1, 0x0

    if-eqz v0, :cond_14

    .line 180
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->loginWebView:Landroid/webkit/WebView;

    invoke-virtual {v0}, Landroid/webkit/WebView;->removeAllViews()V

    .line 181
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->loginWebView:Landroid/webkit/WebView;

    invoke-virtual {v0}, Landroid/webkit/WebView;->destroy()V

    .line 182
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->loginWebView:Landroid/webkit/WebView;

    .line 186
    :cond_14
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    if-eqz v0, :cond_1d

    .line 189
    :try_start_18
    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mConnection:Landroidx/browser/customtabs/CustomTabsServiceConnection;

    invoke-virtual {v0, v2}, Landroid/content/Context;->unbindService(Landroid/content/ServiceConnection;)V
    :try_end_1d
    .catch Ljava/lang/IllegalArgumentException; {:try_start_18 .. :try_end_1d} :catch_1d

    .line 195
    :catch_1d
    :cond_1d
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->resetKeyState()V

    .line 198
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LaunchActivity:Ljava/lang/String;

    .line 200
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    .line 203
    sget-object v0, Lcom/epicgames/mobile/eossdk/LoginState;->NONE:Lcom/epicgames/mobile/eossdk/LoginState;

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    .line 204
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

    .line 205
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

    .line 206
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    .line 207
    sput-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    return-void
.end method

.method public static createKeychain()V
    .registers 5

    .line 223
    :try_start_0
    const-string v0, "EOS_KeychainPreferences"

    sget-object v1, Landroidx/security/crypto/MasterKeys;->AES256_GCM_SPEC:Landroid/security/keystore/KeyGenParameterSpec;

    .line 225
    invoke-static {v1}, Landroidx/security/crypto/MasterKeys;->getOrCreate(Landroid/security/keystore/KeyGenParameterSpec;)Ljava/lang/String;

    move-result-object v1

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    sget-object v3, Landroidx/security/crypto/EncryptedSharedPreferences$PrefKeyEncryptionScheme;->AES256_SIV:Landroidx/security/crypto/EncryptedSharedPreferences$PrefKeyEncryptionScheme;

    sget-object v4, Landroidx/security/crypto/EncryptedSharedPreferences$PrefValueEncryptionScheme;->AES256_GCM:Landroidx/security/crypto/EncryptedSharedPreferences$PrefValueEncryptionScheme;

    .line 223
    invoke-static {v0, v1, v2, v3, v4}, Landroidx/security/crypto/EncryptedSharedPreferences;->create(Ljava/lang/String;Ljava/lang/String;Landroid/content/Context;Landroidx/security/crypto/EncryptedSharedPreferences$PrefKeyEncryptionScheme;Landroidx/security/crypto/EncryptedSharedPreferences$PrefValueEncryptionScheme;)Landroid/content/SharedPreferences;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mSharedPreferences:Landroid/content/SharedPreferences;
    :try_end_14
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_14} :catch_15

    return-void

    :catch_15
    move-exception v0

    .line 231
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v1

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Resetting EOS SDK keychain: Failed to create: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    .line 232
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->resetKeychain()V

    return-void
.end method

.method public static getDeviceOrientation()I
    .registers 2

    .line 249
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_13

    .line 251
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "getDeviceOrientation: no activity available"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    const/4 v0, 0x0

    return v0

    .line 254
    :cond_13
    invoke-virtual {v0}, Landroid/app/Activity;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v0

    iget v0, v0, Landroid/content/res/Configuration;->orientation:I

    return v0
.end method

.method static getPackageNameToUse(Landroid/app/Activity;)Ljava/lang/String;
    .registers 8

    .line 515
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    if-eqz v0, :cond_7

    .line 516
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    return-object p0

    .line 519
    :cond_7
    new-instance v0, Landroid/content/Intent;

    invoke-direct {v0}, Landroid/content/Intent;-><init>()V

    const-string v1, "android.intent.action.VIEW"

    .line 520
    invoke-virtual {v0, v1}, Landroid/content/Intent;->setAction(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v0

    const-string v1, "android.intent.category.BROWSABLE"

    .line 521
    invoke-virtual {v0, v1}, Landroid/content/Intent;->addCategory(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v0

    const-string v1, "http"

    const-string v2, ""

    const/4 v3, 0x0

    .line 522
    invoke-static {v1, v2, v3}, Landroid/net/Uri;->fromParts(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setData(Landroid/net/Uri;)Landroid/content/Intent;

    move-result-object v0

    const/high16 v1, 0x10000

    .line 525
    invoke-static {p0, v0, v1}, Lcom/epicgames/mobile/eossdk/EOSSDK;->getResolveInfoList(Landroid/app/Activity;Landroid/content/Intent;I)Ljava/util/List;

    move-result-object v1

    .line 526
    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v2

    const/4 v4, 0x0

    if-eqz v2, :cond_36

    .line 528
    invoke-static {p0, v0, v4}, Lcom/epicgames/mobile/eossdk/EOSSDK;->getResolveInfoList(Landroid/app/Activity;Landroid/content/Intent;I)Ljava/util/List;

    move-result-object v1

    .line 532
    :cond_36
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 533
    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_3f
    :goto_3f
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_6a

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Landroid/content/pm/ResolveInfo;

    .line 534
    new-instance v5, Landroid/content/Intent;

    invoke-direct {v5}, Landroid/content/Intent;-><init>()V

    .line 535
    const-string v6, "android.support.customtabs.action.CustomTabsService"

    invoke-virtual {v5, v6}, Landroid/content/Intent;->setAction(Ljava/lang/String;)Landroid/content/Intent;

    .line 536
    iget-object v6, v2, Landroid/content/pm/ResolveInfo;->activityInfo:Landroid/content/pm/ActivityInfo;

    iget-object v6, v6, Landroid/content/pm/ActivityInfo;->packageName:Ljava/lang/String;

    invoke-virtual {v5, v6}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    .line 537
    invoke-static {p0, v5}, Lcom/epicgames/mobile/eossdk/EOSSDK;->resolveService(Landroid/app/Activity;Landroid/content/Intent;)Z

    move-result v5

    if-eqz v5, :cond_3f

    .line 538
    iget-object v2, v2, Landroid/content/pm/ResolveInfo;->activityInfo:Landroid/content/pm/ActivityInfo;

    iget-object v2, v2, Landroid/content/pm/ActivityInfo;->packageName:Ljava/lang/String;

    invoke-interface {v0, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_3f

    .line 542
    :cond_6a
    invoke-interface {v0}, Ljava/util/List;->isEmpty()Z

    move-result p0

    if-eqz p0, :cond_73

    .line 543
    sput-object v3, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    goto :goto_7b

    .line 545
    :cond_73
    invoke-interface {v0, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/String;

    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    .line 547
    :goto_7b
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->sPackageNameToUse:Ljava/lang/String;

    return-object p0
.end method

.method static getResolveInfoList(Landroid/app/Activity;Landroid/content/Intent;I)Ljava/util/List;
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Activity;",
            "Landroid/content/Intent;",
            "I)",
            "Ljava/util/List<",
            "Landroid/content/pm/ResolveInfo;",
            ">;"
        }
    .end annotation

    .line 505
    invoke-virtual {p0}, Landroid/app/Activity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p0

    .line 506
    invoke-virtual {p0, p1, p2}, Landroid/content/pm/PackageManager;->queryIntentActivities(Landroid/content/Intent;I)Ljava/util/List;

    move-result-object p0

    return-object p0
.end method

.method public static init(Landroid/app/Activity;)V
    .registers 3

    if-nez p0, :cond_10

    .line 142
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string v0, "EOSSDK.init: applicationActivity must not be null"

    invoke-virtual {p0, v0}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void

    .line 147
    :cond_10
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->cleanupActivity()V

    .line 149
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    .line 150
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->getApplicationContext()Landroid/content/Context;

    move-result-object p0

    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    .line 152
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->createKeychain()V

    .line 153
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->initCustomTabClient()V

    .line 155
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->getApplication()Landroid/app/Application;

    move-result-object p0

    if-eqz p0, :cond_4f

    .line 157
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivityLifecycleCallbacks:Landroid/app/Application$ActivityLifecycleCallbacks;

    invoke-virtual {p0, v0}, Landroid/app/Application;->unregisterActivityLifecycleCallbacks(Landroid/app/Application$ActivityLifecycleCallbacks;)V

    .line 158
    invoke-virtual {p0, v0}, Landroid/app/Application;->registerActivityLifecycleCallbacks(Landroid/app/Application$ActivityLifecycleCallbacks;)V

    .line 161
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    invoke-virtual {p0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object p0

    invoke-virtual {p0}, Landroid/view/Window;->getCallback()Landroid/view/Window$Callback;

    move-result-object p0

    .line 162
    instance-of v0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;

    if-nez v0, :cond_4f

    .line 163
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object v0

    new-instance v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;

    invoke-direct {v1, p0}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;-><init>(Landroid/view/Window$Callback;)V

    invoke-virtual {v0, v1}, Landroid/view/Window;->setCallback(Landroid/view/Window$Callback;)V

    .line 168
    :cond_4f
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginData:Ljava/lang/String;

    invoke-virtual {p0}, Ljava/lang/String;->isEmpty()Z

    move-result p0

    if-nez p0, :cond_5a

    .line 169
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->CacheLoginData()V

    :cond_5a
    return-void
.end method

.method static initCustomTabClient()V
    .registers 3

    .line 487
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-nez v0, :cond_12

    .line 489
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "initCustomTabClient: no activity available"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-void

    .line 492
    :cond_12
    invoke-static {v0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->getPackageNameToUse(Landroid/app/Activity;)Ljava/lang/String;

    move-result-object v0

    if-nez v0, :cond_26

    .line 495
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "No package found for binding custom tab service"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    return-void

    .line 496
    :cond_26
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mContext:Landroid/content/Context;

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mConnection:Landroidx/browser/customtabs/CustomTabsServiceConnection;

    invoke-static {v1, v0, v2}, Landroidx/browser/customtabs/CustomTabsClient;->bindCustomTabsService(Landroid/content/Context;Ljava/lang/String;Landroidx/browser/customtabs/CustomTabsServiceConnection;)Z

    move-result v0

    if-eqz v0, :cond_3e

    .line 497
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "Custom tab bind successful"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    return-void

    .line 499
    :cond_3e
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "Custom tab bind fail"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    return-void
.end method

.method private static isOculus()Z
    .registers 3

    .line 552
    :try_start_0
    const-string v0, "android.os.SystemProperties"

    invoke-static {v0}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v0

    .line 553
    const-string v1, "get"

    const-class v2, Ljava/lang/String;

    filled-new-array {v2}, [Ljava/lang/Class;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v1

    .line 554
    const-string v2, "ro.product.manufacturer"

    filled-new-array {v2}, [Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v1, v0, v2}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    if-eqz v0, :cond_2b

    .line 556
    const-string v1, "Oculus"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0
    :try_end_26
    .catch Ljava/lang/ClassNotFoundException; {:try_start_0 .. :try_end_26} :catch_27
    .catch Ljava/lang/NoSuchMethodException; {:try_start_0 .. :try_end_26} :catch_27
    .catch Ljava/lang/reflect/InvocationTargetException; {:try_start_0 .. :try_end_26} :catch_27
    .catch Ljava/lang/IllegalAccessException; {:try_start_0 .. :try_end_26} :catch_27

    return v0

    :catch_27
    move-exception v0

    .line 560
    invoke-virtual {v0}, Ljava/lang/ReflectiveOperationException;->printStackTrace()V

    :cond_2b
    const/4 v0, 0x0

    return v0
.end method

.method public static resetKeychain()V
    .registers 3

    .line 211
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetApplicationContext()Landroid/content/Context;

    move-result-object v0

    if-nez v0, :cond_14

    .line 213
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object v0

    invoke-virtual {v0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object v0

    const-string v1, "resetKeychain: no application context available"

    invoke-virtual {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    return-void

    .line 216
    :cond_14
    const-string v1, "EOS_KeychainPreferences"

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v0

    invoke-interface {v0}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->clear()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->apply()V

    .line 217
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->createKeychain()V

    return-void
.end method

.method static resolveService(Landroid/app/Activity;Landroid/content/Intent;)Z
    .registers 3

    .line 510
    invoke-virtual {p0}, Landroid/app/Activity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p0

    const/4 v0, 0x0

    .line 511
    invoke-virtual {p0, p1, v0}, Landroid/content/pm/PackageManager;->resolveService(Landroid/content/Intent;I)Landroid/content/pm/ResolveInfo;

    move-result-object p0

    if-eqz p0, :cond_d

    const/4 p0, 0x1

    return p0

    :cond_d
    return v0
.end method

.method public static setUserAgent(Ljava/lang/String;)V
    .registers 1

    .line 238
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->EOSUserAgent:Ljava/lang/String;

    return-void
.end method

.method public static verifyPlatformsOptions(Ljava/lang/String;)Z
    .registers 1

    .line 243
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->ClientId:Ljava/lang/String;

    const/4 p0, 0x1

    return p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSSDK.AnonymousClass1 (com.epicgames.mobile.eossdk.EOSSDK$1)
.class Lcom/epicgames/mobile/eossdk/EOSSDK$1;
.super Landroidx/browser/customtabs/CustomTabsServiceConnection;
.source "EOSSDK.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSSDK;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 76
    invoke-direct {p0}, Landroidx/browser/customtabs/CustomTabsServiceConnection;-><init>()V

    return-void
.end method


# virtual methods
.method public onCustomTabsServiceConnected(Landroid/content/ComponentName;Landroidx/browser/customtabs/CustomTabsClient;)V
    .registers 3

    .line 79
    sput-object p2, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

    .line 81
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

    const-wide/16 p1, 0x0

    invoke-virtual {p0, p1, p2}, Landroidx/browser/customtabs/CustomTabsClient;->warmup(J)Z

    move-result p0

    if-nez p0, :cond_19

    .line 83
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Custom Tab Client warmup failed"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Warning(Ljava/lang/String;)V

    .line 86
    :cond_19
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Custom Tab Client warmup successful"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    .line 87
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

    const/4 p1, 0x0

    invoke-virtual {p0, p1}, Landroidx/browser/customtabs/CustomTabsClient;->newSession(Landroidx/browser/customtabs/CustomTabsCallback;)Landroidx/browser/customtabs/CustomTabsSession;

    move-result-object p0

    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

    .line 88
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

    if-nez p0, :cond_41

    .line 89
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Custom Tab Session failed"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    return-void

    .line 93
    :cond_41
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Custom Tab Session successful"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    return-void
.end method

.method public onServiceDisconnected(Landroid/content/ComponentName;)V
    .registers 2

    .line 98
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Custom Tab service disconnected"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Log(Ljava/lang/String;)V

    const/4 p0, 0x0

    .line 99
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsClient:Landroidx/browser/customtabs/CustomTabsClient;

    .line 100
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsSession:Landroidx/browser/customtabs/CustomTabsSession;

    .line 101
    sput-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mCustomTabsIntent:Landroidx/browser/customtabs/CustomTabsIntent;

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSSDK.AnonymousClass2 (com.epicgames.mobile.eossdk.EOSSDK$2)
.class Lcom/epicgames/mobile/eossdk/EOSSDK$2;
.super Ljava/lang/Object;
.source "EOSSDK.java"

# interfaces
.implements Landroid/app/Application$ActivityLifecycleCallbacks;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSSDK;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 257
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onActivityCreated(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 3

    return-void
.end method

.method public onActivityDestroyed(Landroid/app/Activity;)V
    .registers 2

    .line 312
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-ne p1, p0, :cond_7

    .line 313
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->-$$Nest$smcleanupActivity()V

    :cond_7
    return-void
.end method

.method public onActivityPaused(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

.method public onActivityResumed(Landroid/app/Activity;)V
    .registers 2

    .line 270
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK;->mActivity:Landroid/app/Activity;

    if-eq p1, p0, :cond_5

    goto :goto_37

    .line 273
    :cond_5
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSAuthHandlerActivity;->LoginData:Ljava/lang/String;

    invoke-virtual {p0}, Ljava/lang/String;->isEmpty()Z

    move-result p0

    if-nez p0, :cond_10

    .line 274
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->CacheLoginData()V

    .line 277
    :cond_10
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->HasCachedLoginData()Z

    move-result p0

    if-nez p0, :cond_1a

    .line 278
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->CancelLogin()V

    return-void

    .line 280
    :cond_1a
    sget-object p0, Lcom/epicgames/mobile/eossdk/EOSSDK$3;->$SwitchMap$com$epicgames$mobile$eossdk$LoginState:[I

    sget-object p1, Lcom/epicgames/mobile/eossdk/EOSSDK;->mLoginState:Lcom/epicgames/mobile/eossdk/LoginState;

    invoke-virtual {p1}, Lcom/epicgames/mobile/eossdk/LoginState;->ordinal()I

    move-result p1

    aget p0, p0, p1

    const/4 p1, 0x1

    if-eq p0, p1, :cond_38

    const/4 p1, 0x2

    if-eq p0, p1, :cond_37

    .line 290
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSLog;->Get()Lcom/epicgames/mobile/eossdk/EOSLog;

    move-result-object p0

    invoke-virtual {p0}, Lcom/epicgames/mobile/eossdk/EOSLog;->GetEOSInternalLogger()Lcom/epicgames/mobile/eossdk/EOSLogger;

    move-result-object p0

    const-string p1, "Unhandled case: unknown login state"

    invoke-virtual {p0, p1}, Lcom/epicgames/mobile/eossdk/EOSLogger;->Error(Ljava/lang/String;)V

    :cond_37
    :goto_37
    return-void

    .line 283
    :cond_38
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->GetCachedLoginData()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->CompleteLogin(Ljava/lang/String;)V

    .line 284
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSSDK;->ResetCachedLoginData()V

    return-void
.end method

.method public onActivitySaveInstanceState(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 3

    return-void
.end method

.method public onActivityStarted(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

.method public onActivityStopped(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSSDK.AnonymousClass3 (com.epicgames.mobile.eossdk.EOSSDK$3)
.class synthetic Lcom/epicgames/mobile/eossdk/EOSSDK$3;
.super Ljava/lang/Object;
.source "EOSSDK.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSSDK;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$epicgames$mobile$eossdk$LoginState:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 280
    invoke-static {}, Lcom/epicgames/mobile/eossdk/LoginState;->values()[Lcom/epicgames/mobile/eossdk/LoginState;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK$3;->$SwitchMap$com$epicgames$mobile$eossdk$LoginState:[I

    :try_start_9
    sget-object v1, Lcom/epicgames/mobile/eossdk/LoginState;->IN_PROGRESS:Lcom/epicgames/mobile/eossdk/LoginState;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/LoginState;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_12
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_12} :catch_12

    :catch_12
    :try_start_12
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSSDK$3;->$SwitchMap$com$epicgames$mobile$eossdk$LoginState:[I

    sget-object v1, Lcom/epicgames/mobile/eossdk/LoginState;->NONE:Lcom/epicgames/mobile/eossdk/LoginState;

    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/LoginState;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1d
    .catch Ljava/lang/NoSuchFieldError; {:try_start_12 .. :try_end_1d} :catch_1d

    :catch_1d
    return-void
.end method

###### Class com.epicgames.mobile.eossdk.EOSSDK.LocalWebViewClient (com.epicgames.mobile.eossdk.EOSSDK$LocalWebViewClient)
.class Lcom/epicgames/mobile/eossdk/EOSSDK$LocalWebViewClient;
.super Landroid/webkit/WebViewClient;
.source "EOSSDK.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSSDK;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "LocalWebViewClient"
.end annotation


# direct methods
.method private constructor <init>()V
    .registers 1

    .line 105
    invoke-direct {p0}, Landroid/webkit/WebViewClient;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldOverrideUrlLoading(Landroid/webkit/WebView;Landroid/webkit/WebResourceRequest;)Z
    .registers 3

    .line 108
    invoke-interface {p2}, Landroid/webkit/WebResourceRequest;->getUrl()Landroid/net/Uri;

    move-result-object p0

    invoke-virtual {p0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object p0

    .line 109
    const-string p2, "epic/auth?code="

    invoke-virtual {p0, p2}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result p2

    if-eqz p2, :cond_1d

    const/4 p2, 0x4

    .line 110
    invoke-virtual {p1, p2}, Landroid/webkit/WebView;->setVisibility(I)V

    .line 111
    invoke-static {p0}, Lcom/epicgames/mobile/eossdk/EOSSDK;->auth(Ljava/lang/String;)V

    .line 112
    invoke-virtual {p1}, Landroid/webkit/WebView;->removeAllViews()V

    .line 113
    invoke-virtual {p1}, Landroid/webkit/WebView;->destroy()V

    :cond_1d
    const/4 p0, 0x0

    return p0
.end method
