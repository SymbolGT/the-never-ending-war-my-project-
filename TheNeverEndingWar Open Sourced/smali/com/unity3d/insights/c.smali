###### Class com.unity3d.insights.c (com.unity3d.insights.c)
.class public final Lcom/unity3d/insights/c;
.super Ljava/lang/Object;
.source "r8-map-id-0d8efb1e876409429e8b7bbe433992b8308ebb5c2b0795f2fbf4ec7fe929b346"

# interfaces
.implements Lcom/google/android/gms/tasks/OnCompleteListener;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 1
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final onComplete(Lcom/google/android/gms/tasks/Task;)V
    .registers 2

    .line 1
    invoke-virtual {p1}, Lcom/google/android/gms/tasks/Task;->isSuccessful()Z

    move-result p0

    if-eqz p0, :cond_10

    .line 2
    invoke-virtual {p1}, Lcom/google/android/gms/tasks/Task;->getResult()Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/String;

    .line 3
    invoke-static {p0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->-$$Nest$smnativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void

    :cond_10
    const/4 p0, 0x0

    .line 5
    invoke-static {p0}, Lcom/unity3d/insights/FirebaseIdentifiersHelper;->-$$Nest$smnativeOnFirebaseAppInstanceIdResult(Ljava/lang/String;)V

    return-void
.end method
