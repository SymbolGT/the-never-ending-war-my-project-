###### Class com.unity3d.insights.a (com.unity3d.insights.a)
.class public final Lcom/unity3d/insights/a;
.super Ljava/lang/Object;
.source "r8-map-id-0d8efb1e876409429e8b7bbe433992b8308ebb5c2b0795f2fbf4ec7fe929b346"

# interfaces
.implements Ljava/lang/reflect/InvocationHandler;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final invoke(Ljava/lang/Object;Ljava/lang/reflect/Method;[Ljava/lang/Object;)Ljava/lang/Object;
    .registers 5

    .line 1
    invoke-virtual {p2}, Ljava/lang/reflect/Method;->getName()Ljava/lang/String;

    move-result-object p0

    const-string v0, "onSuccess"

    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-nez p0, :cond_11

    .line 2
    invoke-static {p1, p2, p3}, Lcom/unity3d/insights/AndroidAppSetIdHelper;->-$$Nest$smdefaultProxyResult(Ljava/lang/Object;Ljava/lang/reflect/Method;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    return-object p0

    :cond_11
    const/4 p0, 0x0

    if-eqz p3, :cond_52

    .line 5
    :try_start_14
    array-length p1, p3

    if-lez p1, :cond_52

    const/4 p1, 0x0

    aget-object p2, p3, p1

    if-eqz p2, :cond_52

    .line 6
    invoke-virtual {p2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object p2

    const-string v0, "getId"

    invoke-virtual {p2, v0, p0}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object p2

    .line 7
    aget-object p1, p3, p1

    invoke-virtual {p2, p1, p0}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    if-eqz p1, :cond_33

    .line 8
    invoke-virtual {p1}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p1

    goto :goto_34

    :cond_33
    move-object p1, p0

    .line 10
    :goto_34
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result p2

    if-nez p2, :cond_52

    .line 11
    invoke-static {p1}, Lcom/unity3d/insights/AndroidAppSetIdHelper;->-$$Nest$smnativeOnAndroidAppSetIdResult(Ljava/lang/String;)V
    :try_end_3d
    .catch Ljava/lang/Exception; {:try_start_14 .. :try_end_3d} :catch_3e

    return-object p0

    :catch_3e
    move-exception p1

    .line 16
    new-instance p2, Ljava/lang/StringBuilder;

    const-string p3, "AndroidAppSetIdHelper: failed to extract app set ID: "

    invoke-direct {p2, p3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    const-string p2, "Insights"

    invoke-static {p2, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 18
    :cond_52
    invoke-static {p0}, Lcom/unity3d/insights/AndroidAppSetIdHelper;->-$$Nest$smnativeOnAndroidAppSetIdResult(Ljava/lang/String;)V

    return-object p0
.end method
