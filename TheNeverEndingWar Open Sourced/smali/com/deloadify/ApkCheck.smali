###### Class com.deloadify.ApkCheck (com.deloadify.ApkCheck)
.class public final Lcom/deloadify/ApkCheck;
.super Ljava/lang/Object;
.source "ApkCheck.java"


# static fields
.field private static final ROOT:Ljava/lang/String; = "assets/bin/Data/Managed/"


# direct methods
.method private constructor <init>()V
    .registers 1

    .line 13
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method private static fill(Ljava/io/InputStream;[B)I
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    const/4 v0, 0x0

    .line 57
    :goto_1
    array-length v1, p1

    if-ge v0, v1, :cond_f

    .line 58
    array-length v1, p1

    sub-int/2addr v1, v0

    invoke-virtual {p0, p1, v0, v1}, Ljava/io/InputStream;->read([BII)I

    move-result v1

    if-gez v1, :cond_d

    goto :goto_f

    :cond_d
    add-int/2addr v0, v1

    goto :goto_1

    :cond_f
    :goto_f
    return v0
.end method

.method public static find(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .line 16
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    .line 17
    new-instance v1, Ljava/io/File;

    invoke-direct {v1, p1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    .line 18
    invoke-virtual {v1}, Ljava/io/File;->exists()Z

    move-result p1

    const-string v2, ""

    if-nez p1, :cond_13

    return-object v2

    .line 19
    :cond_13
    new-instance p1, Ljava/util/zip/ZipFile;

    invoke-direct {p1, p0}, Ljava/util/zip/ZipFile;-><init>(Ljava/lang/String;)V

    .line 20
    :try_start_18
    invoke-static {p1, v1, v2, v0}, Lcom/deloadify/ApkCheck;->walk(Ljava/util/zip/ZipFile;Ljava/io/File;Ljava/lang/String;Ljava/lang/StringBuilder;)V
    :try_end_1b
    .catchall {:try_start_18 .. :try_end_1b} :catchall_23

    .line 21
    invoke-virtual {p1}, Ljava/util/zip/ZipFile;->close()V

    .line 22
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :catchall_23
    move-exception p0

    .line 19
    :try_start_24
    invoke-virtual {p1}, Ljava/util/zip/ZipFile;->close()V
    :try_end_27
    .catchall {:try_start_24 .. :try_end_27} :catchall_28

    goto :goto_2c

    :catchall_28
    move-exception p1

    invoke-virtual {p0, p1}, Ljava/lang/Throwable;->addSuppressed(Ljava/lang/Throwable;)V

    :goto_2c
    throw p0
.end method

.method private static matches(Ljava/util/zip/ZipFile;Ljava/util/zip/ZipEntry;Ljava/io/File;)Z
    .registers 10
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .line 40
    invoke-virtual {p1}, Ljava/util/zip/ZipEntry;->getSize()J

    move-result-wide v0

    invoke-virtual {p2}, Ljava/io/File;->length()J

    move-result-wide v2

    cmp-long v0, v0, v2

    const/4 v1, 0x0

    if-eqz v0, :cond_e

    return v1

    .line 41
    :cond_e
    invoke-virtual {p0, p1}, Ljava/util/zip/ZipFile;->getInputStream(Ljava/util/zip/ZipEntry;)Ljava/io/InputStream;

    move-result-object p0

    :try_start_12
    new-instance p1, Ljava/io/FileInputStream;

    invoke-direct {p1, p2}, Ljava/io/FileInputStream;-><init>(Ljava/io/File;)V
    :try_end_17
    .catchall {:try_start_12 .. :try_end_17} :catchall_5b

    const/high16 p2, 0x10000

    .line 42
    :try_start_19
    new-array v0, p2, [B

    .line 43
    new-array v2, p2, [B

    .line 45
    :cond_1d
    invoke-static {p0, v0}, Lcom/deloadify/ApkCheck;->fill(Ljava/io/InputStream;[B)I

    move-result v3

    .line 46
    invoke-static {p1, v2}, Lcom/deloadify/ApkCheck;->fill(Ljava/io/InputStream;[B)I

    move-result v4
    :try_end_25
    .catchall {:try_start_19 .. :try_end_25} :catchall_51

    if-eq v3, v4, :cond_30

    .line 52
    :try_start_27
    invoke-virtual {p1}, Ljava/io/InputStream;->close()V
    :try_end_2a
    .catchall {:try_start_27 .. :try_end_2a} :catchall_5b

    if-eqz p0, :cond_2f

    invoke-virtual {p0}, Ljava/io/InputStream;->close()V

    :cond_2f
    return v1

    :cond_30
    move v4, v1

    :goto_31
    if-ge v4, v3, :cond_45

    .line 48
    :try_start_33
    aget-byte v5, v0, v4

    aget-byte v6, v2, v4
    :try_end_37
    .catchall {:try_start_33 .. :try_end_37} :catchall_51

    if-eq v5, v6, :cond_42

    .line 52
    :try_start_39
    invoke-virtual {p1}, Ljava/io/InputStream;->close()V
    :try_end_3c
    .catchall {:try_start_39 .. :try_end_3c} :catchall_5b

    if-eqz p0, :cond_41

    invoke-virtual {p0}, Ljava/io/InputStream;->close()V

    :cond_41
    return v1

    :cond_42
    add-int/lit8 v4, v4, 0x1

    goto :goto_31

    :cond_45
    if-ge v3, p2, :cond_1d

    :try_start_47
    invoke-virtual {p1}, Ljava/io/InputStream;->close()V
    :try_end_4a
    .catchall {:try_start_47 .. :try_end_4a} :catchall_5b

    const/4 p1, 0x1

    if-eqz p0, :cond_50

    invoke-virtual {p0}, Ljava/io/InputStream;->close()V

    :cond_50
    return p1

    :catchall_51
    move-exception p2

    .line 41
    :try_start_52
    invoke-virtual {p1}, Ljava/io/InputStream;->close()V
    :try_end_55
    .catchall {:try_start_52 .. :try_end_55} :catchall_56

    goto :goto_5a

    :catchall_56
    move-exception p1

    :try_start_57
    invoke-virtual {p2, p1}, Ljava/lang/Throwable;->addSuppressed(Ljava/lang/Throwable;)V

    :goto_5a
    throw p2
    :try_end_5b
    .catchall {:try_start_57 .. :try_end_5b} :catchall_5b

    :catchall_5b
    move-exception p1

    if-eqz p0, :cond_66

    :try_start_5e
    invoke-virtual {p0}, Ljava/io/InputStream;->close()V
    :try_end_61
    .catchall {:try_start_5e .. :try_end_61} :catchall_62

    goto :goto_66

    :catchall_62
    move-exception p0

    invoke-virtual {p1, p0}, Ljava/lang/Throwable;->addSuppressed(Ljava/lang/Throwable;)V

    :cond_66
    :goto_66
    throw p1
.end method

.method private static walk(Ljava/util/zip/ZipFile;Ljava/io/File;Ljava/lang/String;Ljava/lang/StringBuilder;)V
    .registers 10
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    .line 26
    invoke-virtual {p1}, Ljava/io/File;->listFiles()[Ljava/io/File;

    move-result-object v0

    if-eqz v0, :cond_60

    .line 28
    array-length p1, v0

    const/4 v1, 0x0

    :goto_8
    if-ge v1, p1, :cond_5f

    aget-object v2, v0, v1

    .line 29
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/io/File;->getName()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    .line 30
    invoke-virtual {v2}, Ljava/io/File;->isDirectory()Z

    move-result v4

    if-eqz v4, :cond_3a

    .line 31
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, "/"

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-static {p0, v2, v3, p3}, Lcom/deloadify/ApkCheck;->walk(Ljava/util/zip/ZipFile;Ljava/io/File;Ljava/lang/String;Ljava/lang/StringBuilder;)V

    goto :goto_5c

    .line 34
    :cond_3a
    new-instance v4, Ljava/lang/StringBuilder;

    const-string v5, "assets/bin/Data/Managed/"

    invoke-direct {v4, v5}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v4, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {p0, v4}, Ljava/util/zip/ZipFile;->getEntry(Ljava/lang/String;)Ljava/util/zip/ZipEntry;

    move-result-object v4

    if-eqz v4, :cond_5c

    .line 35
    invoke-static {p0, v4, v2}, Lcom/deloadify/ApkCheck;->matches(Ljava/util/zip/ZipFile;Ljava/util/zip/ZipEntry;Ljava/io/File;)Z

    move-result v2

    if-nez v2, :cond_5c

    invoke-virtual {p3, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const/16 v2, 0xa

    invoke-virtual {p3, v2}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    :cond_5c
    :goto_5c
    add-int/lit8 v1, v1, 0x1

    goto :goto_8

    :cond_5f
    return-void

    .line 27
    :cond_60
    new-instance p0, Ljava/io/IOException;

    new-instance p2, Ljava/lang/StringBuilder;

    const-string p3, "Cannot list "

    invoke-direct {p2, p3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-direct {p0, p1}, Ljava/io/IOException;-><init>(Ljava/lang/String;)V

    throw p0
.end method
