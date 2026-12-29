###### Class com.unity3d.insights.FirebaseIdentifiersHelper (com.unity3d.insights.FirebaseIdentifiersHelper)
.class Lcom/unity3d/insights/FirebaseIdentifiersHelper;
.super Ljava/lang/Object;
.source "r8-map-id-0d8efb1e876409429e8b7bbe433992b8308ebb5c2b0795f2fbf4ec7fe929b346"


# direct methods
.method static bridge synthetic -$$Nest$smnativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V
    .registers 1

    invoke-static {p0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method private static native nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V
.end method

.method public static requestFirebaseIdentifiers(Landroid/content/Context;)V
    .registers 5

    const/4 v0, 0x0

    .line 1
    :try_start_1
    const-string v1, "com.google.firebase.analytics.FirebaseAnalytics"

    invoke-static {v1}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v1

    .line 2
    const-string v2, "getInstance"

    const-class v3, Landroid/content/Context;

    filled-new-array {v3}, [Ljava/lang/Class;

    move-result-object v3

    invoke-virtual {v1, v2, v3}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v2

    .line 3
    invoke-static {v2, v1}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->validateGetInstanceMethod(Ljava/lang/reflect/Method;Ljava/lang/Class;)Z

    move-result v3

    if-nez v3, :cond_1d

    .line 4
    invoke-static {v0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void

    .line 8
    :cond_1d
    filled-new-array {p0}, [Ljava/lang/Object;

    move-result-object p0

    invoke-virtual {v2, v0, p0}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    if-nez p0, :cond_2b

    .line 10
    invoke-static {v0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void

    .line 14
    :cond_2b
    const-string v2, "getAppInstanceId"

    invoke-virtual {v1, v2, v0}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v1

    .line 15
    invoke-static {v1}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->validateGetAppInstanceIdMethod(Ljava/lang/reflect/Method;)Z

    move-result v2

    if-nez v2, :cond_3b

    .line 16
    invoke-static {v0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void

    .line 20
    :cond_3b
    invoke-virtual {v1, p0, v0}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Lcom/google/android/gms/tasks/Task;

    .line 21
    new-instance v1, Lcom/unity3d/insights/c;

    invoke-direct {v1}, Lcom/unity3d/insights/c;-><init>()V

    .line 32
    invoke-virtual {p0, v1}, Lcom/google/android/gms/tasks/Task;->addOnCompleteListener(Lcom/google/android/gms/tasks/OnCompleteListener;)Lcom/google/android/gms/tasks/Task;
    :try_end_49
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_49} :catch_4a

    return-void

    .line 34
    :catch_4a
    invoke-static {v0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->nativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void
.end method

.method private static validateGetAppInstanceIdMethod(Ljava/lang/reflect/Method;)Z
    .registers 4

    const/4 v0, 0x0

    if-nez p0, :cond_4

    return v0

    .line 1
    :cond_4
    invoke-virtual {p0}, Ljava/lang/reflect/Method;->getParameterCount()I

    move-result v1

    if-eqz v1, :cond_b

    return v0

    .line 5
    :cond_b
    invoke-virtual {p0}, Ljava/lang/reflect/Method;->getGenericReturnType()Ljava/lang/reflect/Type;

    move-result-object p0

    if-eqz p0, :cond_31

    .line 6
    instance-of v1, p0, Ljava/lang/reflect/ParameterizedType;

    if-nez v1, :cond_16

    goto :goto_31

    .line 10
    :cond_16
    check-cast p0, Ljava/lang/reflect/ParameterizedType;

    .line 11
    invoke-interface {p0}, Ljava/lang/reflect/ParameterizedType;->getRawType()Ljava/lang/reflect/Type;

    move-result-object v1

    const-class v2, Lcom/google/android/gms/tasks/Task;

    if-eq v1, v2, :cond_21

    return v0

    .line 15
    :cond_21
    invoke-interface {p0}, Ljava/lang/reflect/ParameterizedType;->getActualTypeArguments()[Ljava/lang/reflect/Type;

    move-result-object p0

    .line 16
    array-length v1, p0

    const/4 v2, 0x1

    if-ne v1, v2, :cond_31

    aget-object p0, p0, v0

    const-class v1, Ljava/lang/String;

    if-eq p0, v1, :cond_30

    goto :goto_31

    :cond_30
    return v2

    :cond_31
    :goto_31
    return v0
.end method

.method private static validateGetInstanceMethod(Ljava/lang/reflect/Method;Ljava/lang/Class;)Z
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/reflect/Method;",
            "Ljava/lang/Class<",
            "*>;)Z"
        }
    .end annotation

    const/4 v0, 0x0

    if-nez p0, :cond_4

    return v0

    .line 1
    :cond_4
    invoke-virtual {p0}, Ljava/lang/reflect/Method;->getReturnType()Ljava/lang/Class;

    move-result-object p0

    if-eq p0, p1, :cond_b

    return v0

    :cond_b
    const/4 p0, 0x1

    return p0
.end method
