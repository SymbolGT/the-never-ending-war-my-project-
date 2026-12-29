###### Class com.google.crypto.tink.subtle.Base64 (com.google.crypto.tink.subtle.Base64)
.class public final Lcom/google/crypto/tink/subtle/Base64;
.super Ljava/lang/Object;
.source "Base64.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/crypto/tink/subtle/Base64$Encoder;,
        Lcom/google/crypto/tink/subtle/Base64$Decoder;,
        Lcom/google/crypto/tink/subtle/Base64$Coder;
    }
.end annotation


# static fields
.field static final synthetic $assertionsDisabled:Z = false

.field public static final CRLF:I = 0x4

.field public static final DEFAULT:I = 0x0

.field public static final NO_CLOSE:I = 0x10

.field public static final NO_PADDING:I = 0x1

.field public static final NO_WRAP:I = 0x2

.field public static final URL_SAFE:I = 0x8

.field private static final UTF_8:Ljava/nio/charset/Charset;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 34
    const-string v0, "UTF-8"

    invoke-static {v0}, Ljava/nio/charset/Charset;->forName(Ljava/lang/String;)Ljava/nio/charset/Charset;

    move-result-object v0

    sput-object v0, Lcom/google/crypto/tink/subtle/Base64;->UTF_8:Ljava/nio/charset/Charset;

    return-void
.end method

.method private constructor <init>()V
    .registers 1

    .line 728
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static decode(Ljava/lang/String;)[B
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0
        }
        names = {
            "input"
        }
    .end annotation

    const/4 v0, 0x2

    .line 96
    invoke-static {p0, v0}, Lcom/google/crypto/tink/subtle/Base64;->decode(Ljava/lang/String;I)[B

    move-result-object p0

    return-object p0
.end method

.method public static decode(Ljava/lang/String;I)[B
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "str",
            "flags"
        }
    .end annotation

    .line 116
    sget-object v0, Lcom/google/crypto/tink/subtle/Base64;->UTF_8:Ljava/nio/charset/Charset;

    invoke-virtual {p0, v0}, Ljava/lang/String;->getBytes(Ljava/nio/charset/Charset;)[B

    move-result-object p0

    invoke-static {p0, p1}, Lcom/google/crypto/tink/subtle/Base64;->decode([BI)[B

    move-result-object p0

    return-object p0
.end method

.method public static decode([BI)[B
    .registers 4
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "input",
            "flags"
        }
    .end annotation

    const/4 v0, 0x0

    .line 131
    array-length v1, p0

    invoke-static {p0, v0, v1, p1}, Lcom/google/crypto/tink/subtle/Base64;->decode([BIII)[B

    move-result-object p0

    return-object p0
.end method

.method public static decode([BIII)[B
    .registers 6
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "flags"
        }
    .end annotation

    .line 150
    new-instance v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;

    mul-int/lit8 v1, p2, 0x3

    div-int/lit8 v1, v1, 0x4

    new-array v1, v1, [B

    invoke-direct {v0, p3, v1}, Lcom/google/crypto/tink/subtle/Base64$Decoder;-><init>(I[B)V

    const/4 p3, 0x1

    .line 152
    invoke-virtual {v0, p0, p1, p2, p3}, Lcom/google/crypto/tink/subtle/Base64$Decoder;->process([BIIZ)Z

    move-result p0

    if-eqz p0, :cond_29

    .line 157
    iget p0, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->op:I

    iget-object p1, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->output:[B

    array-length p1, p1

    if-ne p0, p1, :cond_1c

    .line 158
    iget-object p0, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->output:[B

    return-object p0

    .line 163
    :cond_1c
    iget p0, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->op:I

    new-array p0, p0, [B

    .line 164
    iget-object p1, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->output:[B

    iget p2, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->op:I

    const/4 p3, 0x0

    invoke-static {p1, p3, p0, p3, p2}, Ljava/lang/System;->arraycopy(Ljava/lang/Object;ILjava/lang/Object;II)V

    return-object p0

    .line 153
    :cond_29
    new-instance p0, Ljava/lang/IllegalArgumentException;

    const-string p1, "bad base-64"

    invoke-direct {p0, p1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw p0
.end method

.method public static encode([B)Ljava/lang/String;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x10
        }
        names = {
            "input"
        }
    .end annotation

    const/4 v0, 0x2

    .line 430
    invoke-static {p0, v0}, Lcom/google/crypto/tink/subtle/Base64;->encodeToString([BI)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method public static encode([BI)[B
    .registers 4
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "input",
            "flags"
        }
    .end annotation

    const/4 v0, 0x0

    .line 480
    array-length v1, p0

    invoke-static {p0, v0, v1, p1}, Lcom/google/crypto/tink/subtle/Base64;->encode([BIII)[B

    move-result-object p0

    return-object p0
.end method

.method public static encode([BIII)[B
    .registers 9
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "flags"
        }
    .end annotation

    .line 493
    new-instance v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;

    const/4 v1, 0x0

    invoke-direct {v0, p3, v1}, Lcom/google/crypto/tink/subtle/Base64$Encoder;-><init>(I[B)V

    .line 496
    div-int/lit8 p3, p2, 0x3

    mul-int/lit8 p3, p3, 0x4

    .line 499
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doPadding:Z

    const/4 v2, 0x2

    const/4 v3, 0x1

    if-eqz v1, :cond_17

    .line 500
    rem-int/lit8 v1, p2, 0x3

    if-lez v1, :cond_23

    add-int/lit8 p3, p3, 0x4

    goto :goto_23

    .line 504
    :cond_17
    rem-int/lit8 v1, p2, 0x3

    if-eq v1, v3, :cond_21

    if-eq v1, v2, :cond_1e

    goto :goto_23

    :cond_1e
    add-int/lit8 p3, p3, 0x3

    goto :goto_23

    :cond_21
    add-int/lit8 p3, p3, 0x2

    .line 519
    :cond_23
    :goto_23
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doNewline:Z

    if-eqz v1, :cond_36

    if-lez p2, :cond_36

    add-int/lit8 v1, p2, -0x1

    .line 520
    div-int/lit8 v1, v1, 0x39

    add-int/2addr v1, v3

    iget-boolean v4, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v4, :cond_33

    goto :goto_34

    :cond_33
    move v2, v3

    :goto_34
    mul-int/2addr v1, v2

    add-int/2addr p3, v1

    .line 523
    :cond_36
    new-array p3, p3, [B

    iput-object p3, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->output:[B

    .line 524
    invoke-virtual {v0, p0, p1, p2, v3}, Lcom/google/crypto/tink/subtle/Base64$Encoder;->process([BIIZ)Z

    .line 528
    iget-object p0, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->output:[B

    return-object p0
.end method

.method public static encodeToString([BI)Ljava/lang/String;
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "input",
            "flags"
        }
    .end annotation

    .line 447
    :try_start_0
    new-instance v0, Ljava/lang/String;

    invoke-static {p0, p1}, Lcom/google/crypto/tink/subtle/Base64;->encode([BI)[B

    move-result-object p0

    const-string p1, "US-ASCII"

    invoke-direct {v0, p0, p1}, Ljava/lang/String;-><init>([BLjava/lang/String;)V
    :try_end_b
    .catch Ljava/io/UnsupportedEncodingException; {:try_start_0 .. :try_end_b} :catch_c

    return-object v0

    :catch_c
    move-exception p0

    .line 450
    new-instance p1, Ljava/lang/AssertionError;

    invoke-direct {p1, p0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw p1
.end method

.method public static encodeToString([BIII)Ljava/lang/String;
    .registers 5
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "flags"
        }
    .end annotation

    .line 465
    :try_start_0
    new-instance v0, Ljava/lang/String;

    invoke-static {p0, p1, p2, p3}, Lcom/google/crypto/tink/subtle/Base64;->encode([BIII)[B

    move-result-object p0

    const-string p1, "US-ASCII"

    invoke-direct {v0, p0, p1}, Ljava/lang/String;-><init>([BLjava/lang/String;)V
    :try_end_b
    .catch Ljava/io/UnsupportedEncodingException; {:try_start_0 .. :try_end_b} :catch_c

    return-object v0

    :catch_c
    move-exception p0

    .line 468
    new-instance p1, Ljava/lang/AssertionError;

    invoke-direct {p1, p0}, Ljava/lang/AssertionError;-><init>(Ljava/lang/Object;)V

    throw p1
.end method

.method public static urlSafeDecode(Ljava/lang/String;)[B
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0
        }
        names = {
            "input"
        }
    .end annotation

    const/16 v0, 0xb

    .line 101
    invoke-static {p0, v0}, Lcom/google/crypto/tink/subtle/Base64;->decode(Ljava/lang/String;I)[B

    move-result-object p0

    return-object p0
.end method

.method public static urlSafeEncode([B)Ljava/lang/String;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x10
        }
        names = {
            "input"
        }
    .end annotation

    const/16 v0, 0xb

    .line 435
    invoke-static {p0, v0}, Lcom/google/crypto/tink/subtle/Base64;->encodeToString([BI)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

###### Class com.google.crypto.tink.subtle.Base64.Coder (com.google.crypto.tink.subtle.Base64$Coder)
.class abstract Lcom/google/crypto/tink/subtle/Base64$Coder;
.super Ljava/lang/Object;
.source "Base64.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/crypto/tink/subtle/Base64;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x408
    name = "Coder"
.end annotation


# instance fields
.field public op:I

.field public output:[B


# direct methods
.method constructor <init>()V
    .registers 1

    .line 67
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public abstract maxOutputSize(I)I
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0
        }
        names = {
            "len"
        }
    .end annotation
.end method

.method public abstract process([BIIZ)Z
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "finish"
        }
    .end annotation
.end method

###### Class com.google.crypto.tink.subtle.Base64.Decoder (com.google.crypto.tink.subtle.Base64$Decoder)
.class Lcom/google/crypto/tink/subtle/Base64$Decoder;
.super Lcom/google/crypto/tink/subtle/Base64$Coder;
.source "Base64.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/crypto/tink/subtle/Base64;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "Decoder"
.end annotation


# static fields
.field private static final DECODE:[I

.field private static final DECODE_WEBSAFE:[I

.field private static final EQUALS:I = -0x2

.field private static final SKIP:I = -0x1


# instance fields
.field private final alphabet:[I

.field private state:I

.field private value:I


# direct methods
.method static constructor <clinit>()V
    .registers 1

    const/16 v0, 0x100

    .line 170
    new-array v0, v0, [I

    fill-array-data v0, :array_14

    sput-object v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->DECODE:[I

    const/16 v0, 0x100

    .line 193
    new-array v0, v0, [I

    fill-array-data v0, :array_218

    sput-object v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->DECODE_WEBSAFE:[I

    return-void

    nop

    :array_14
    .array-data 4
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        0x3e
        -0x1
        -0x1
        -0x1
        0x3f
        0x34
        0x35
        0x36
        0x37
        0x38
        0x39
        0x3a
        0x3b
        0x3c
        0x3d
        -0x1
        -0x1
        -0x1
        -0x2
        -0x1
        -0x1
        -0x1
        0x0
        0x1
        0x2
        0x3
        0x4
        0x5
        0x6
        0x7
        0x8
        0x9
        0xa
        0xb
        0xc
        0xd
        0xe
        0xf
        0x10
        0x11
        0x12
        0x13
        0x14
        0x15
        0x16
        0x17
        0x18
        0x19
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        0x1a
        0x1b
        0x1c
        0x1d
        0x1e
        0x1f
        0x20
        0x21
        0x22
        0x23
        0x24
        0x25
        0x26
        0x27
        0x28
        0x29
        0x2a
        0x2b
        0x2c
        0x2d
        0x2e
        0x2f
        0x30
        0x31
        0x32
        0x33
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
    .end array-data

    :array_218
    .array-data 4
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        0x3e
        -0x1
        -0x1
        0x34
        0x35
        0x36
        0x37
        0x38
        0x39
        0x3a
        0x3b
        0x3c
        0x3d
        -0x1
        -0x1
        -0x1
        -0x2
        -0x1
        -0x1
        -0x1
        0x0
        0x1
        0x2
        0x3
        0x4
        0x5
        0x6
        0x7
        0x8
        0x9
        0xa
        0xb
        0xc
        0xd
        0xe
        0xf
        0x10
        0x11
        0x12
        0x13
        0x14
        0x15
        0x16
        0x17
        0x18
        0x19
        -0x1
        -0x1
        -0x1
        -0x1
        0x3f
        -0x1
        0x1a
        0x1b
        0x1c
        0x1d
        0x1e
        0x1f
        0x20
        0x21
        0x22
        0x23
        0x24
        0x25
        0x26
        0x27
        0x28
        0x29
        0x2a
        0x2b
        0x2c
        0x2d
        0x2e
        0x2f
        0x30
        0x31
        0x32
        0x33
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
        -0x1
    .end array-data
.end method

.method public constructor <init>(I[B)V
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "flags",
            "output"
        }
    .end annotation

    .line 229
    invoke-direct {p0}, Lcom/google/crypto/tink/subtle/Base64$Coder;-><init>()V

    .line 230
    iput-object p2, p0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->output:[B

    and-int/lit8 p1, p1, 0x8

    if-nez p1, :cond_c

    .line 232
    sget-object p1, Lcom/google/crypto/tink/subtle/Base64$Decoder;->DECODE:[I

    goto :goto_e

    :cond_c
    sget-object p1, Lcom/google/crypto/tink/subtle/Base64$Decoder;->DECODE_WEBSAFE:[I

    :goto_e
    iput-object p1, p0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->alphabet:[I

    const/4 p1, 0x0

    .line 233
    iput p1, p0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    .line 234
    iput p1, p0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->value:I

    return-void
.end method


# virtual methods
.method public maxOutputSize(I)I
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0
        }
        names = {
            "len"
        }
    .end annotation

    mul-int/lit8 p1, p1, 0x3

    .line 240
    div-int/lit8 p1, p1, 0x4

    add-int/lit8 p1, p1, 0xa

    return p1
.end method

.method public process([BIIZ)Z
    .registers 21
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "finish"
        }
    .end annotation

    move-object/from16 v0, p0

    .line 251
    iget v1, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    const/4 v2, 0x0

    const/4 v3, 0x6

    if-ne v1, v3, :cond_9

    return v2

    :cond_9
    add-int v4, p3, p2

    .line 264
    iget v5, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->value:I

    .line 266
    iget-object v6, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->output:[B

    .line 267
    iget-object v7, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->alphabet:[I

    move v9, v2

    move v8, v5

    move v5, v1

    move/from16 v1, p2

    :goto_16
    const/4 v10, 0x3

    const/4 v11, 0x4

    const/4 v12, 0x2

    const/4 v13, 0x1

    if-ge v1, v4, :cond_eb

    if-nez v5, :cond_63

    :goto_1e
    add-int/lit8 v14, v1, 0x4

    if-gt v14, v4, :cond_5f

    .line 271
    aget-byte v8, p1, v1

    and-int/lit16 v8, v8, 0xff

    aget v8, v7, v8

    shl-int/lit8 v8, v8, 0x12

    add-int/lit8 v15, v1, 0x1

    aget-byte v15, p1, v15

    and-int/lit16 v15, v15, 0xff

    aget v15, v7, v15

    shl-int/lit8 v15, v15, 0xc

    or-int/2addr v8, v15

    add-int/lit8 v15, v1, 0x2

    aget-byte v15, p1, v15

    and-int/lit16 v15, v15, 0xff

    aget v15, v7, v15

    shl-int/2addr v15, v3

    or-int/2addr v8, v15

    add-int/lit8 v15, v1, 0x3

    aget-byte v15, p1, v15

    and-int/lit16 v15, v15, 0xff

    aget v15, v7, v15

    or-int/2addr v8, v15

    if-ltz v8, :cond_5f

    add-int/lit8 v1, v9, 0x2

    int-to-byte v15, v8

    .line 278
    aput-byte v15, v6, v1

    add-int/lit8 v1, v9, 0x1

    shr-int/lit8 v15, v8, 0x8

    int-to-byte v15, v15

    .line 279
    aput-byte v15, v6, v1

    shr-int/lit8 v1, v8, 0x10

    int-to-byte v1, v1

    .line 280
    aput-byte v1, v6, v9

    add-int/lit8 v9, v9, 0x3

    move v1, v14

    goto :goto_1e

    :cond_5f
    if-lt v1, v4, :cond_63

    goto/16 :goto_eb

    :cond_63
    add-int/lit8 v14, v1, 0x1

    .line 294
    aget-byte v1, p1, v1

    and-int/lit16 v1, v1, 0xff

    aget v1, v7, v1

    const/4 v15, -0x1

    if-eqz v5, :cond_dd

    if-eq v5, v13, :cond_d2

    const/4 v13, -0x2

    if-eq v5, v12, :cond_be

    const/4 v12, 0x5

    if-eq v5, v10, :cond_8c

    if-eq v5, v11, :cond_81

    if-eq v5, v12, :cond_7c

    goto/16 :goto_e8

    :cond_7c
    if-eq v1, v15, :cond_e8

    .line 365
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_81
    if-ne v1, v13, :cond_87

    add-int/lit8 v5, v5, 0x1

    goto/16 :goto_e8

    :cond_87
    if-eq v1, v15, :cond_e8

    .line 358
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_8c
    if-ltz v1, :cond_a7

    shl-int/lit8 v5, v8, 0x6

    or-int/2addr v1, v5

    add-int/lit8 v5, v9, 0x2

    int-to-byte v8, v1

    .line 336
    aput-byte v8, v6, v5

    add-int/lit8 v5, v9, 0x1

    shr-int/lit8 v8, v1, 0x8

    int-to-byte v8, v8

    .line 337
    aput-byte v8, v6, v5

    shr-int/lit8 v5, v1, 0x10

    int-to-byte v5, v5

    .line 338
    aput-byte v5, v6, v9

    add-int/lit8 v9, v9, 0x3

    move v8, v1

    move v5, v2

    goto :goto_e8

    :cond_a7
    if-ne v1, v13, :cond_b9

    add-int/lit8 v1, v9, 0x1

    shr-int/lit8 v5, v8, 0x2

    int-to-byte v5, v5

    .line 344
    aput-byte v5, v6, v1

    shr-int/lit8 v1, v8, 0xa

    int-to-byte v1, v1

    .line 345
    aput-byte v1, v6, v9

    add-int/lit8 v9, v9, 0x2

    move v5, v12

    goto :goto_e8

    :cond_b9
    if-eq v1, v15, :cond_e8

    .line 349
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_be
    if-ltz v1, :cond_c1

    goto :goto_d4

    :cond_c1
    if-ne v1, v13, :cond_cd

    add-int/lit8 v1, v9, 0x1

    shr-int/lit8 v5, v8, 0x4

    int-to-byte v5, v5

    .line 324
    aput-byte v5, v6, v9

    move v9, v1

    move v5, v11

    goto :goto_e8

    :cond_cd
    if-eq v1, v15, :cond_e8

    .line 327
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_d2
    if-ltz v1, :cond_d8

    :goto_d4
    shl-int/lit8 v8, v8, 0x6

    or-int/2addr v1, v8

    goto :goto_df

    :cond_d8
    if-eq v1, v15, :cond_e8

    .line 312
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_dd
    if-ltz v1, :cond_e3

    :goto_df
    add-int/lit8 v5, v5, 0x1

    move v8, v1

    goto :goto_e8

    :cond_e3
    if-eq v1, v15, :cond_e8

    .line 302
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_e8
    :goto_e8
    move v1, v14

    goto/16 :goto_16

    :cond_eb
    :goto_eb
    if-nez p4, :cond_f4

    .line 377
    iput v5, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    .line 378
    iput v8, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->value:I

    .line 379
    iput v9, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->op:I

    return v13

    :cond_f4
    if-eq v5, v13, :cond_11c

    if-eq v5, v12, :cond_10f

    if-eq v5, v10, :cond_100

    if-eq v5, v11, :cond_fd

    goto :goto_117

    .line 408
    :cond_fd
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2

    :cond_100
    add-int/lit8 v1, v9, 0x1

    shr-int/lit8 v2, v8, 0xa

    int-to-byte v2, v2

    .line 403
    aput-byte v2, v6, v9

    add-int/lit8 v9, v9, 0x2

    shr-int/lit8 v2, v8, 0x2

    int-to-byte v2, v2

    .line 404
    aput-byte v2, v6, v1

    goto :goto_117

    :cond_10f
    add-int/lit8 v1, v9, 0x1

    shr-int/lit8 v2, v8, 0x4

    int-to-byte v2, v2

    .line 398
    aput-byte v2, v6, v9

    move v9, v1

    .line 418
    :goto_117
    iput v5, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    .line 419
    iput v9, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->op:I

    return v13

    .line 393
    :cond_11c
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Decoder;->state:I

    return v2
.end method

###### Class com.google.crypto.tink.subtle.Base64.Encoder (com.google.crypto.tink.subtle.Base64$Encoder)
.class Lcom/google/crypto/tink/subtle/Base64$Encoder;
.super Lcom/google/crypto/tink/subtle/Base64$Coder;
.source "Base64.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/crypto/tink/subtle/Base64;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "Encoder"
.end annotation


# static fields
.field static final synthetic $assertionsDisabled:Z = false

.field private static final ENCODE:[B

.field private static final ENCODE_WEBSAFE:[B

.field public static final LINE_GROUPS:I = 0x13


# instance fields
.field private final alphabet:[B

.field private count:I

.field public final doCr:Z

.field public final doNewline:Z

.field public final doPadding:Z

.field private final tail:[B

.field tailLen:I


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 531
    const-class v0, Lcom/google/crypto/tink/subtle/Base64;

    const/16 v0, 0x40

    .line 539
    new-array v0, v0, [B

    fill-array-data v0, :array_16

    sput-object v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->ENCODE:[B

    const/16 v0, 0x40

    .line 547
    new-array v0, v0, [B

    fill-array-data v0, :array_3a

    sput-object v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->ENCODE_WEBSAFE:[B

    return-void

    nop

    :array_16
    .array-data 1
        0x41t
        0x42t
        0x43t
        0x44t
        0x45t
        0x46t
        0x47t
        0x48t
        0x49t
        0x4at
        0x4bt
        0x4ct
        0x4dt
        0x4et
        0x4ft
        0x50t
        0x51t
        0x52t
        0x53t
        0x54t
        0x55t
        0x56t
        0x57t
        0x58t
        0x59t
        0x5at
        0x61t
        0x62t
        0x63t
        0x64t
        0x65t
        0x66t
        0x67t
        0x68t
        0x69t
        0x6at
        0x6bt
        0x6ct
        0x6dt
        0x6et
        0x6ft
        0x70t
        0x71t
        0x72t
        0x73t
        0x74t
        0x75t
        0x76t
        0x77t
        0x78t
        0x79t
        0x7at
        0x30t
        0x31t
        0x32t
        0x33t
        0x34t
        0x35t
        0x36t
        0x37t
        0x38t
        0x39t
        0x2bt
        0x2ft
    .end array-data

    :array_3a
    .array-data 1
        0x41t
        0x42t
        0x43t
        0x44t
        0x45t
        0x46t
        0x47t
        0x48t
        0x49t
        0x4at
        0x4bt
        0x4ct
        0x4dt
        0x4et
        0x4ft
        0x50t
        0x51t
        0x52t
        0x53t
        0x54t
        0x55t
        0x56t
        0x57t
        0x58t
        0x59t
        0x5at
        0x61t
        0x62t
        0x63t
        0x64t
        0x65t
        0x66t
        0x67t
        0x68t
        0x69t
        0x6at
        0x6bt
        0x6ct
        0x6dt
        0x6et
        0x6ft
        0x70t
        0x71t
        0x72t
        0x73t
        0x74t
        0x75t
        0x76t
        0x77t
        0x78t
        0x79t
        0x7at
        0x30t
        0x31t
        0x32t
        0x33t
        0x34t
        0x35t
        0x36t
        0x37t
        0x38t
        0x39t
        0x2dt
        0x5ft
    .end array-data
.end method

.method public constructor <init>(I[B)V
    .registers 6
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0
        }
        names = {
            "flags",
            "output"
        }
    .end annotation

    .line 563
    invoke-direct {p0}, Lcom/google/crypto/tink/subtle/Base64$Coder;-><init>()V

    .line 564
    iput-object p2, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->output:[B

    and-int/lit8 p2, p1, 0x1

    const/4 v0, 0x0

    const/4 v1, 0x1

    if-nez p2, :cond_d

    move p2, v1

    goto :goto_e

    :cond_d
    move p2, v0

    .line 566
    :goto_e
    iput-boolean p2, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doPadding:Z

    and-int/lit8 p2, p1, 0x2

    if-nez p2, :cond_16

    move p2, v1

    goto :goto_17

    :cond_16
    move p2, v0

    .line 567
    :goto_17
    iput-boolean p2, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doNewline:Z

    and-int/lit8 v2, p1, 0x4

    if-eqz v2, :cond_1e

    goto :goto_1f

    :cond_1e
    move v1, v0

    .line 568
    :goto_1f
    iput-boolean v1, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    and-int/lit8 p1, p1, 0x8

    if-nez p1, :cond_28

    .line 569
    sget-object p1, Lcom/google/crypto/tink/subtle/Base64$Encoder;->ENCODE:[B

    goto :goto_2a

    :cond_28
    sget-object p1, Lcom/google/crypto/tink/subtle/Base64$Encoder;->ENCODE_WEBSAFE:[B

    :goto_2a
    iput-object p1, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->alphabet:[B

    const/4 p1, 0x2

    .line 571
    new-array p1, p1, [B

    iput-object p1, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    .line 572
    iput v0, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    if-eqz p2, :cond_38

    const/16 p1, 0x13

    goto :goto_39

    :cond_38
    const/4 p1, -0x1

    .line 574
    :goto_39
    iput p1, p0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->count:I

    return-void
.end method


# virtual methods
.method public maxOutputSize(I)I
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0
        }
        names = {
            "len"
        }
    .end annotation

    mul-int/lit8 p1, p1, 0x8

    .line 580
    div-int/lit8 p1, p1, 0x5

    add-int/lit8 p1, p1, 0xa

    return p1
.end method

.method public process([BIIZ)Z
    .registers 22
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x0,
            0x0,
            0x0,
            0x0
        }
        names = {
            "input",
            "offset",
            "len",
            "finish"
        }
    .end annotation

    move-object/from16 v0, p0

    .line 586
    iget-object v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->alphabet:[B

    .line 587
    iget-object v2, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->output:[B

    .line 589
    iget v3, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->count:I

    add-int v4, p3, p2

    .line 599
    iget v5, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    const/4 v6, 0x2

    const/4 v7, 0x0

    const/4 v8, -0x1

    const/4 v9, 0x1

    if-eq v5, v9, :cond_31

    if-eq v5, v6, :cond_15

    goto :goto_50

    :cond_15
    add-int/lit8 v5, p2, 0x1

    if-gt v5, v4, :cond_50

    .line 616
    iget-object v10, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    aget-byte v11, v10, v7

    and-int/lit16 v11, v11, 0xff

    shl-int/lit8 v11, v11, 0x10

    aget-byte v10, v10, v9

    and-int/lit16 v10, v10, 0xff

    shl-int/lit8 v10, v10, 0x8

    or-int/2addr v10, v11

    aget-byte v11, p1, p2

    and-int/lit16 v11, v11, 0xff

    or-int/2addr v10, v11

    .line 617
    iput v7, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    move v11, v5

    goto :goto_53

    :cond_31
    add-int/lit8 v5, p2, 0x2

    if-gt v5, v4, :cond_50

    .line 608
    iget-object v5, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    aget-byte v5, v5, v7

    and-int/lit16 v5, v5, 0xff

    shl-int/lit8 v5, v5, 0x10

    add-int/lit8 v10, p2, 0x1

    aget-byte v11, p1, p2

    and-int/lit16 v11, v11, 0xff

    shl-int/lit8 v11, v11, 0x8

    or-int/2addr v5, v11

    add-int/lit8 v11, p2, 0x2

    aget-byte v10, p1, v10

    and-int/lit16 v10, v10, 0xff

    or-int/2addr v10, v5

    .line 609
    iput v7, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    goto :goto_53

    :cond_50
    :goto_50
    move/from16 v11, p2

    move v10, v8

    :goto_53
    const/16 v5, 0x13

    const/16 v12, 0xd

    const/4 v13, 0x4

    const/16 v14, 0xa

    if-eq v10, v8, :cond_90

    shr-int/lit8 v8, v10, 0x12

    and-int/lit8 v8, v8, 0x3f

    .line 625
    aget-byte v8, v1, v8

    aput-byte v8, v2, v7

    shr-int/lit8 v8, v10, 0xc

    and-int/lit8 v8, v8, 0x3f

    .line 626
    aget-byte v8, v1, v8

    aput-byte v8, v2, v9

    shr-int/lit8 v8, v10, 0x6

    and-int/lit8 v8, v8, 0x3f

    .line 627
    aget-byte v8, v1, v8

    aput-byte v8, v2, v6

    and-int/lit8 v8, v10, 0x3f

    .line 628
    aget-byte v8, v1, v8

    const/4 v10, 0x3

    aput-byte v8, v2, v10

    add-int/lit8 v3, v3, -0x1

    if-nez v3, :cond_8e

    .line 630
    iget-boolean v3, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v3, :cond_87

    .line 631
    aput-byte v12, v2, v13

    const/4 v3, 0x5

    goto :goto_88

    :cond_87
    move v3, v13

    :goto_88
    add-int/lit8 v8, v3, 0x1

    .line 633
    aput-byte v14, v2, v3

    move v3, v5

    goto :goto_91

    :cond_8e
    move v8, v13

    goto :goto_91

    :cond_90
    move v8, v7

    :goto_91
    add-int/lit8 v10, v11, 0x3

    if-gt v10, v4, :cond_ee

    .line 644
    aget-byte v15, p1, v11

    and-int/lit16 v15, v15, 0xff

    shl-int/lit8 v15, v15, 0x10

    add-int/lit8 v16, v11, 0x1

    move/from16 p3, v6

    aget-byte v6, p1, v16

    and-int/lit16 v6, v6, 0xff

    shl-int/lit8 v6, v6, 0x8

    or-int/2addr v6, v15

    add-int/lit8 v11, v11, 0x2

    aget-byte v11, p1, v11

    and-int/lit16 v11, v11, 0xff

    or-int/2addr v6, v11

    shr-int/lit8 v11, v6, 0x12

    and-int/lit8 v11, v11, 0x3f

    .line 645
    aget-byte v11, v1, v11

    aput-byte v11, v2, v8

    add-int/lit8 v11, v8, 0x1

    shr-int/lit8 v15, v6, 0xc

    and-int/lit8 v15, v15, 0x3f

    .line 646
    aget-byte v15, v1, v15

    aput-byte v15, v2, v11

    add-int/lit8 v11, v8, 0x2

    shr-int/lit8 v15, v6, 0x6

    and-int/lit8 v15, v15, 0x3f

    .line 647
    aget-byte v15, v1, v15

    aput-byte v15, v2, v11

    add-int/lit8 v11, v8, 0x3

    and-int/lit8 v6, v6, 0x3f

    .line 648
    aget-byte v6, v1, v6

    aput-byte v6, v2, v11

    add-int/lit8 v6, v8, 0x4

    add-int/lit8 v3, v3, -0x1

    if-nez v3, :cond_e9

    .line 652
    iget-boolean v3, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v3, :cond_e0

    add-int/lit8 v8, v8, 0x5

    .line 653
    aput-byte v12, v2, v6

    move v6, v8

    :cond_e0
    add-int/lit8 v8, v6, 0x1

    .line 655
    aput-byte v14, v2, v6

    move/from16 v6, p3

    move v3, v5

    move v11, v10

    goto :goto_91

    :cond_e9
    move v8, v6

    move v11, v10

    move/from16 v6, p3

    goto :goto_91

    :cond_ee
    move/from16 p3, v6

    if-eqz p4, :cond_1ba

    .line 666
    iget v6, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    sub-int v10, v11, v6

    add-int/lit8 v15, v4, -0x1

    const/16 v16, 0x3d

    if-ne v10, v15, :cond_13f

    if-lez v6, :cond_104

    .line 668
    iget-object v4, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    aget-byte v4, v4, v7

    move v7, v9

    goto :goto_106

    :cond_104
    aget-byte v4, p1, v11

    :goto_106
    and-int/lit16 v4, v4, 0xff

    shl-int/2addr v4, v13

    sub-int/2addr v6, v7

    .line 669
    iput v6, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    add-int/lit8 v5, v8, 0x1

    shr-int/lit8 v6, v4, 0x6

    and-int/lit8 v6, v6, 0x3f

    .line 670
    aget-byte v6, v1, v6

    aput-byte v6, v2, v8

    add-int/lit8 v6, v8, 0x2

    and-int/lit8 v4, v4, 0x3f

    .line 671
    aget-byte v1, v1, v4

    aput-byte v1, v2, v5

    .line 672
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doPadding:Z

    if-eqz v1, :cond_12a

    add-int/lit8 v1, v8, 0x3

    .line 673
    aput-byte v16, v2, v6

    add-int/lit8 v6, v8, 0x4

    .line 674
    aput-byte v16, v2, v1

    .line 676
    :cond_12a
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doNewline:Z

    if-eqz v1, :cond_13c

    .line 677
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v1, :cond_137

    add-int/lit8 v1, v6, 0x1

    .line 678
    aput-byte v12, v2, v6

    move v6, v1

    :cond_137
    add-int/lit8 v1, v6, 0x1

    .line 680
    aput-byte v14, v2, v6

    move v6, v1

    :cond_13c
    move v8, v6

    goto/16 :goto_1e4

    :cond_13f
    sub-int v10, v11, v6

    add-int/lit8 v4, v4, -0x2

    if-ne v10, v4, :cond_1a3

    if-le v6, v9, :cond_14d

    .line 685
    iget-object v4, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    aget-byte v4, v4, v7

    move v7, v9

    goto :goto_153

    :cond_14d
    add-int/lit8 v4, v11, 0x1

    aget-byte v5, p1, v11

    move v11, v4

    move v4, v5

    :goto_153
    and-int/lit16 v4, v4, 0xff

    shl-int/2addr v4, v14

    if-lez v6, :cond_160

    .line 686
    iget-object v5, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    add-int/lit8 v10, v7, 0x1

    aget-byte v5, v5, v7

    move v7, v10

    goto :goto_162

    :cond_160
    aget-byte v5, p1, v11

    :goto_162
    and-int/lit16 v5, v5, 0xff

    shl-int/lit8 v5, v5, 0x2

    or-int/2addr v4, v5

    sub-int/2addr v6, v7

    .line 687
    iput v6, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    add-int/lit8 v5, v8, 0x1

    shr-int/lit8 v6, v4, 0xc

    and-int/lit8 v6, v6, 0x3f

    .line 688
    aget-byte v6, v1, v6

    aput-byte v6, v2, v8

    add-int/lit8 v6, v8, 0x2

    shr-int/lit8 v7, v4, 0x6

    and-int/lit8 v7, v7, 0x3f

    .line 689
    aget-byte v7, v1, v7

    aput-byte v7, v2, v5

    add-int/lit8 v5, v8, 0x3

    and-int/lit8 v4, v4, 0x3f

    .line 690
    aget-byte v1, v1, v4

    aput-byte v1, v2, v6

    .line 691
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doPadding:Z

    if-eqz v1, :cond_18f

    add-int/lit8 v8, v8, 0x4

    .line 692
    aput-byte v16, v2, v5

    move v5, v8

    .line 694
    :cond_18f
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doNewline:Z

    if-eqz v1, :cond_1a1

    .line 695
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v1, :cond_19c

    add-int/lit8 v1, v5, 0x1

    .line 696
    aput-byte v12, v2, v5

    move v5, v1

    :cond_19c
    add-int/lit8 v1, v5, 0x1

    .line 698
    aput-byte v14, v2, v5

    move v5, v1

    :cond_1a1
    move v8, v5

    goto :goto_1e4

    .line 700
    :cond_1a3
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doNewline:Z

    if-eqz v1, :cond_1e4

    if-lez v8, :cond_1e4

    if-eq v3, v5, :cond_1e4

    .line 701
    iget-boolean v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->doCr:Z

    if-eqz v1, :cond_1b4

    add-int/lit8 v1, v8, 0x1

    .line 702
    aput-byte v12, v2, v8

    move v8, v1

    :cond_1b4
    add-int/lit8 v1, v8, 0x1

    .line 704
    aput-byte v14, v2, v8

    move v8, v1

    goto :goto_1e4

    :cond_1ba
    add-int/lit8 v1, v4, -0x1

    if-ne v11, v1, :cond_1cb

    .line 714
    iget-object v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    iget v2, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    add-int/lit8 v4, v2, 0x1

    iput v4, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    aget-byte v4, p1, v11

    aput-byte v4, v1, v2

    goto :goto_1e4

    :cond_1cb
    add-int/lit8 v4, v4, -0x2

    if-ne v11, v4, :cond_1e4

    .line 716
    iget-object v1, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tail:[B

    iget v2, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    add-int/lit8 v4, v2, 0x1

    iput v4, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    aget-byte v5, p1, v11

    aput-byte v5, v1, v2

    add-int/lit8 v2, v2, 0x2

    .line 717
    iput v2, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->tailLen:I

    add-int/2addr v11, v9

    aget-byte v2, p1, v11

    aput-byte v2, v1, v4

    .line 721
    :cond_1e4
    :goto_1e4
    iput v8, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->op:I

    .line 722
    iput v3, v0, Lcom/google/crypto/tink/subtle/Base64$Encoder;->count:I

    return v9
.end method
