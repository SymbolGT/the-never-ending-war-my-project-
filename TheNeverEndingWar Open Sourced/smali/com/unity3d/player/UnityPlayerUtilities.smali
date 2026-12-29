###### Class com.unity3d.player.UnityPlayerUtilities (com.unity3d.player.UnityPlayerUtilities)
.class final Lcom/unity3d/player/UnityPlayerUtilities;
.super Ljava/lang/Object;
.source "SourceFile"


# instance fields
.field private m_DumpReferenceTables:Ljava/lang/reflect/Method;

.field private m_DumpReferenceTablesMethodQueried:Z


# direct methods
.method constructor <init>()V
    .registers 2

    .line 4
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    .line 6
    iput-boolean v0, p0, Lcom/unity3d/player/UnityPlayerUtilities;->m_DumpReferenceTablesMethodQueried:Z

    return-void
.end method


# virtual methods
.method public declared-synchronized dumpReferenceTables()Z
    .registers 5

    monitor-enter p0

    .line 11
    :try_start_1
    iget-boolean v0, p0, Lcom/unity3d/player/UnityPlayerUtilities;->m_DumpReferenceTablesMethodQueried:Z

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-nez v0, :cond_26

    .line 12
    iput-boolean v2, p0, Lcom/unity3d/player/UnityPlayerUtilities;->m_DumpReferenceTablesMethodQueried:Z
    :try_end_9
    .catchall {:try_start_1 .. :try_end_9} :catchall_36

    .line 14
    :try_start_9
    const-string v0, "android.os.Debug"

    invoke-static {v0}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v0

    .line 15
    const-string v3, "dumpReferenceTables"

    invoke-virtual {v0, v3, v1}, Ljava/lang/Class;->getDeclaredMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v0

    iput-object v0, p0, Lcom/unity3d/player/UnityPlayerUtilities;->m_DumpReferenceTables:Ljava/lang/reflect/Method;

    .line 16
    invoke-virtual {v0, v2}, Ljava/lang/reflect/Method;->setAccessible(Z)V
    :try_end_1a
    .catch Ljava/lang/NoSuchMethodException; {:try_start_9 .. :try_end_1a} :catch_20
    .catchall {:try_start_9 .. :try_end_1a} :catchall_1b

    goto :goto_26

    :catchall_1b
    move-exception v0

    .line 24
    :try_start_1c
    invoke-virtual {v0}, Ljava/lang/Throwable;->printStackTrace()V

    goto :goto_26

    :catch_20
    move-exception v0

    .line 21
    sget-object v3, Ljava/lang/System;->err:Ljava/io/PrintStream;

    invoke-virtual {v3, v0}, Ljava/io/PrintStream;->println(Ljava/lang/Object;)V

    .line 28
    :cond_26
    :goto_26
    iget-object v0, p0, Lcom/unity3d/player/UnityPlayerUtilities;->m_DumpReferenceTables:Ljava/lang/reflect/Method;
    :try_end_28
    .catchall {:try_start_1c .. :try_end_28} :catchall_36

    if-eqz v0, :cond_33

    .line 30
    :try_start_2a
    invoke-virtual {v0, v1, v1}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_2d
    .catch Ljava/lang/Exception; {:try_start_2a .. :try_end_2d} :catch_2f
    .catchall {:try_start_2a .. :try_end_2d} :catchall_36

    monitor-exit p0

    return v2

    :catch_2f
    move-exception v0

    .line 33
    :try_start_30
    invoke-virtual {v0}, Ljava/lang/Throwable;->printStackTrace()V
    :try_end_33
    .catchall {:try_start_30 .. :try_end_33} :catchall_36

    :cond_33
    monitor-exit p0

    const/4 p0, 0x0

    return p0

    :catchall_36
    move-exception v0

    :try_start_37
    monitor-exit p0
    :try_end_38
    .catchall {:try_start_37 .. :try_end_38} :catchall_36

    throw v0
.end method
