###### Class com.unity3d.insights.b (com.unity3d.insights.b)
.class public final Lcom/unity3d/insights/b;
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

    const-string v0, "onFailure"

    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-nez p0, :cond_11

    .line 2
    invoke-static {p1, p2, p3}, Lcom/unity3d/insights/AndroidAppSetIdHelper;->-$$Nest$smdefaultProxyResult(Ljava/lang/Object;Ljava/lang/reflect/Method;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    return-object p0

    :cond_11
    const/4 p0, 0x0

    .line 4
    invoke-static {p0}, Lcom/unity3d/insights/AndroidAppSetIdHelper;->-$$Nest$smnativeOnAndroidAppSetIdResult(Ljava/lang/String;)V

    return-object p0
.end method
