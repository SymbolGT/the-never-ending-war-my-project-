###### Class com.google.crypto.tink.shaded.protobuf.MutabilityOracle (com.google.crypto.tink.shaded.protobuf.MutabilityOracle)
.class interface abstract Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;
.super Ljava/lang/Object;
.source "MutabilityOracle.java"


# static fields
.field public static final IMMUTABLE:Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 35
    new-instance v0, Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle$1;

    invoke-direct {v0}, Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle$1;-><init>()V

    sput-object v0, Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;->IMMUTABLE:Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;

    return-void
.end method


# virtual methods
.method public abstract ensureMutable()V
.end method

###### Class com.google.crypto.tink.shaded.protobuf.MutabilityOracle.AnonymousClass1 (com.google.crypto.tink.shaded.protobuf.MutabilityOracle$1)
.class Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle$1;
.super Ljava/lang/Object;
.source "MutabilityOracle.java"

# interfaces
.implements Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/crypto/tink/shaded/protobuf/MutabilityOracle;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 36
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public ensureMutable()V
    .registers 1

    .line 39
    new-instance p0, Ljava/lang/UnsupportedOperationException;

    invoke-direct {p0}, Ljava/lang/UnsupportedOperationException;-><init>()V

    throw p0
.end method
