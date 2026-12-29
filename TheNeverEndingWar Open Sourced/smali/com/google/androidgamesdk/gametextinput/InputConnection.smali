###### Class com.google.androidgamesdk.gametextinput.InputConnection (com.google.androidgamesdk.gametextinput.InputConnection)
.class public Lcom/google/androidgamesdk/gametextinput/InputConnection;
.super Landroid/view/inputmethod/BaseInputConnection;
.source "InputConnection.java"

# interfaces
.implements Landroid/view/View$OnKeyListener;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;
    }
.end annotation


# static fields
.field private static INVALID_INDEX:I = -0x1

.field private static final MAX_LENGTH_FOR_SINGLE_LINE_EDIT_TEXT:I = 0x1388

.field private static final TAG:Ljava/lang/String; = "gti.InputConnection"


# instance fields
.field private final imm:Landroid/view/inputmethod/InputMethodManager;

.field private listener:Lcom/google/androidgamesdk/gametextinput/Listener;

.field private final mEditable:Landroid/text/Editable;

.field private mSoftKeyboardActive:Z

.field private final settings:Lcom/google/androidgamesdk/gametextinput/Settings;

.field private final targetView:Landroid/view/View;


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Landroid/view/View;Lcom/google/androidgamesdk/gametextinput/Settings;)V
    .registers 7

    .line 103
    iget-object v0, p3, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v0, v0, Landroid/view/inputmethod/EditorInfo;->inputType:I

    const/4 v1, 0x0

    if-eqz v0, :cond_9

    const/4 v0, 0x1

    goto :goto_a

    :cond_9
    move v0, v1

    :goto_a
    invoke-direct {p0, p2, v0}, Landroid/view/inputmethod/BaseInputConnection;-><init>(Landroid/view/View;Z)V

    .line 104
    const-string v0, "gti.InputConnection"

    const-string v2, "InputConnection created"

    invoke-static {v0, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 106
    iput-object p2, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    .line 107
    iput-object p3, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    .line 108
    const-string v0, "input_method"

    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    if-eqz p1, :cond_41

    .line 112
    check-cast p1, Landroid/view/inputmethod/InputMethodManager;

    iput-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->imm:Landroid/view/inputmethod/InputMethodManager;

    .line 113
    new-instance p1, Landroid/text/SpannableStringBuilder;

    invoke-direct {p1}, Landroid/text/SpannableStringBuilder;-><init>()V

    iput-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    .line 117
    invoke-virtual {p2}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object p1

    check-cast p1, Landroid/app/Activity;

    invoke-virtual {p1}, Landroid/app/Activity;->getWindow()Landroid/view/Window;

    move-result-object p1

    .line 116
    invoke-static {p1, v1}, Landroidx/core/view/WindowCompat;->setDecorFitsSystemWindows(Landroid/view/Window;Z)V

    .line 118
    invoke-virtual {p2, p0}, Landroid/view/View;->setOnKeyListener(Landroid/view/View$OnKeyListener;)V

    .line 120
    iget-object p1, p3, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    invoke-virtual {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V

    return-void

    .line 110
    :cond_41
    new-instance p0, Ljava/lang/RuntimeException;

    const-string p1, "Can\'t get IMM"

    invoke-direct {p0, p1}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/String;)V

    throw p0
.end method

.method private static findIndexBackward(Ljava/lang/CharSequence;II)I
    .registers 7

    .line 631
    invoke-interface {p0}, Ljava/lang/CharSequence;->length()I

    move-result v0

    if-ltz p1, :cond_43

    if-ge v0, p1, :cond_9

    goto :goto_43

    :cond_9
    if-gez p2, :cond_e

    .line 636
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_e
    const/4 v0, 0x0

    :goto_f
    move v1, v0

    :goto_10
    if-nez p2, :cond_13

    return p1

    :cond_13
    add-int/lit8 p1, p1, -0x1

    if-gez p1, :cond_1d

    if-eqz v1, :cond_1c

    .line 647
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_1c
    return v0

    .line 651
    :cond_1d
    invoke-interface {p0, p1}, Ljava/lang/CharSequence;->charAt(I)C

    move-result v2

    if-eqz v1, :cond_2f

    .line 653
    invoke-static {v2}, Ljava/lang/Character;->isHighSurrogate(C)Z

    move-result v1

    if-nez v1, :cond_2c

    .line 654
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_2c
    add-int/lit8 p2, p2, -0x1

    goto :goto_f

    .line 660
    :cond_2f
    invoke-static {v2}, Ljava/lang/Character;->isSurrogate(C)Z

    move-result v3

    if-nez v3, :cond_38

    add-int/lit8 p2, p2, -0x1

    goto :goto_10

    .line 664
    :cond_38
    invoke-static {v2}, Ljava/lang/Character;->isHighSurrogate(C)Z

    move-result v1

    if-eqz v1, :cond_41

    .line 665
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_41
    const/4 v1, 0x1

    goto :goto_10

    .line 633
    :cond_43
    :goto_43
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0
.end method

.method private static findIndexForward(Ljava/lang/CharSequence;II)I
    .registers 8

    .line 676
    invoke-interface {p0}, Ljava/lang/CharSequence;->length()I

    move-result v0

    if-ltz p1, :cond_47

    if-ge v0, p1, :cond_9

    goto :goto_47

    :cond_9
    if-gez p2, :cond_e

    .line 681
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_e
    const/4 v1, 0x0

    :goto_f
    move v2, v1

    :goto_10
    if-nez p2, :cond_13

    return p1

    :cond_13
    if-lt p1, v0, :cond_1b

    if-eqz v2, :cond_1a

    .line 692
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_1a
    return v0

    .line 696
    :cond_1b
    invoke-interface {p0, p1}, Ljava/lang/CharSequence;->charAt(I)C

    move-result v3

    if-eqz v2, :cond_2f

    .line 698
    invoke-static {v3}, Ljava/lang/Character;->isLowSurrogate(C)Z

    move-result v2

    if-nez v2, :cond_2a

    .line 699
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_2a
    add-int/lit8 p2, p2, -0x1

    add-int/lit8 p1, p1, 0x1

    goto :goto_f

    .line 706
    :cond_2f
    invoke-static {v3}, Ljava/lang/Character;->isSurrogate(C)Z

    move-result v4

    if-nez v4, :cond_3a

    add-int/lit8 p2, p2, -0x1

    add-int/lit8 p1, p1, 0x1

    goto :goto_10

    .line 711
    :cond_3a
    invoke-static {v3}, Ljava/lang/Character;->isLowSurrogate(C)Z

    move-result v2

    if-eqz v2, :cond_43

    .line 712
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0

    :cond_43
    add-int/lit8 p1, p1, 0x1

    const/4 v2, 0x1

    goto :goto_10

    .line 678
    :cond_47
    :goto_47
    sget p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->INVALID_INDEX:I

    return p0
.end method

.method private getComposingRegion()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;
    .registers 3

    .line 427
    new-instance v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-static {v1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getComposingSpanStart(Landroid/text/Spannable;)I

    move-result v1

    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-static {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getComposingSpanEnd(Landroid/text/Spannable;)I

    move-result p0

    invoke-direct {v0, v1, p0}, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;-><init>(II)V

    return-object v0
.end method

.method private getSelection()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;
    .registers 3

    .line 422
    new-instance v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    .line 423
    invoke-static {v1}, Landroid/text/Selection;->getSelectionStart(Ljava/lang/CharSequence;)I

    move-result v1

    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-static {p0}, Landroid/text/Selection;->getSelectionEnd(Ljava/lang/CharSequence;)I

    move-result p0

    invoke-direct {v0, v1, p0}, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;-><init>(II)V

    return-object v0
.end method

.method private immUpdateSelection()V
    .registers 11

    .line 411
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSelection()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v0

    .line 412
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getComposingRegion()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v1

    .line 413
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "immUpdateSelection: "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget v3, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v3, ","

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v4, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-virtual {v2, v4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v4, ". "

    invoke-virtual {v2, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v4, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-virtual {v2, v4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v3, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    const-string v3, "gti.InputConnection"

    invoke-static {v3, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 416
    iget-object v2, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object v2, v2, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v3, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iput v3, v2, Landroid/view/inputmethod/EditorInfo;->initialSelStart:I

    .line 417
    iget-object v2, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object v2, v2, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v3, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    iput v3, v2, Landroid/view/inputmethod/EditorInfo;->initialSelEnd:I

    .line 418
    iget-object v4, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->imm:Landroid/view/inputmethod/InputMethodManager;

    iget-object v5, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    iget v6, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v7, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    iget v8, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v9, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-virtual/range {v4 .. v9}, Landroid/view/inputmethod/InputMethodManager;->updateSelection(Landroid/view/View;IIII)V

    return-void
.end method

.method private processKeyEvent(Landroid/view/KeyEvent;)Z
    .registers 10

    const/4 v0, 0x0

    if-nez p1, :cond_4

    return v0

    .line 434
    :cond_4
    invoke-virtual {p1}, Landroid/view/KeyEvent;->getKeyCode()I

    move-result v1

    .line 437
    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    iget-object v3, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-virtual {v3}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v3

    filled-new-array {v2, v3}, [Ljava/lang/Object;

    move-result-object v2

    .line 436
    const-string v3, "processKeyEvent(key=%d) text=%s"

    invoke-static {v3, v2}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    .line 435
    const-string v3, "gti.InputConnection"

    invoke-static {v3, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 439
    iget-object v2, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object v2, v2, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v2, v2, Landroid/view/inputmethod/EditorInfo;->inputType:I

    const/high16 v4, 0x20000

    and-int/2addr v2, v4

    const/4 v4, 0x1

    if-nez v2, :cond_45

    const/16 v2, 0x42

    if-eq v1, v2, :cond_35

    const/16 v2, 0xa0

    if-ne v1, v2, :cond_45

    .line 441
    :cond_35
    invoke-virtual {p1}, Landroid/view/KeyEvent;->hasNoModifiers()Z

    move-result v2

    if-eqz v2, :cond_45

    .line 442
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object p1, p1, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget p1, p1, Landroid/view/inputmethod/EditorInfo;->actionId:I

    invoke-direct {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->sendEditorAction(I)Z

    return v4

    .line 445
    :cond_45
    invoke-virtual {p1}, Landroid/view/KeyEvent;->getAction()I

    move-result v2

    if-eqz v2, :cond_4c

    return v0

    .line 452
    :cond_4c
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSelection()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v2

    .line 453
    iget v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    const/4 v6, -0x1

    if-ne v5, v6, :cond_65

    .line 454
    iget-object v5, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v5}, Landroid/text/Editable;->length()I

    move-result v5

    iput v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    .line 455
    iget-object v5, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v5}, Landroid/text/Editable;->length()I

    move-result v5

    iput v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    :cond_65
    const/16 v5, 0x15

    if-ne v1, v5, :cond_83

    .line 459
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    if-ne p1, v0, :cond_7b

    .line 460
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-static {p1, v0, v4}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->findIndexBackward(Ljava/lang/CharSequence;II)I

    move-result p1

    .line 461
    invoke-virtual {p0, p1, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    goto :goto_82

    .line 463
    :cond_7b
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-virtual {p0, p1, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    :goto_82
    return v4

    :cond_83
    const/16 v5, 0x16

    if-ne v1, v5, :cond_a1

    .line 468
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    if-ne p1, v0, :cond_99

    .line 469
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-static {p1, v0, v4}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->findIndexForward(Ljava/lang/CharSequence;II)I

    move-result p1

    .line 470
    invoke-virtual {p0, p1, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    goto :goto_a0

    .line 472
    :cond_99
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-virtual {p0, p1, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    :goto_a0
    return v4

    :cond_a1
    const/16 v5, 0x7a

    if-ne v1, v5, :cond_a9

    .line 477
    invoke-virtual {p0, v0, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    return v4

    :cond_a9
    const/16 v5, 0x7b

    if-ne v1, v5, :cond_bd

    .line 481
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {p1}, Landroid/text/Editable;->length()I

    move-result p1

    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v0}, Landroid/text/Editable;->length()I

    move-result v0

    invoke-virtual {p0, p1, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    return v4

    :cond_bd
    const/16 v5, 0x70

    const/16 v7, 0x43

    if-eq v1, v7, :cond_13c

    if-ne v1, v5, :cond_c6

    goto :goto_13c

    .line 506
    :cond_c6
    invoke-virtual {p1}, Landroid/view/KeyEvent;->getUnicodeChar()I

    move-result v1

    if-nez v1, :cond_cd

    return v0

    .line 510
    :cond_cd
    iget v1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    if-eq v1, v5, :cond_e7

    .line 511
    const-string v1, "processKeyEvent: deleting selection"

    new-array v5, v0, [Ljava/lang/Object;

    invoke-static {v1, v5}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v3, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 512
    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    iget v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v7, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-interface {v1, v5, v7}, Landroid/text/Editable;->delete(II)Landroid/text/Editable;

    .line 515
    :cond_e7
    invoke-virtual {p1}, Landroid/view/KeyEvent;->getUnicodeChar()I

    move-result p1

    int-to-char p1, p1

    invoke-static {p1}, Ljava/lang/Character;->toString(C)Ljava/lang/String;

    move-result-object p1

    .line 516
    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    iget v5, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-interface {v1, v5, p1}, Landroid/text/Editable;->insert(ILjava/lang/CharSequence;)Landroid/text/Editable;

    .line 517
    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v1}, Landroid/text/Editable;->length()I

    move-result v1

    .line 521
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getComposingRegion()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v5

    .line 522
    iget v7, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    if-ne v7, v6, :cond_112

    .line 523
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSelection()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v5

    .line 524
    iget v7, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    if-ne v7, v6, :cond_112

    .line 525
    new-instance v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    invoke-direct {v5, v0, v0}, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;-><init>(II)V

    .line 529
    :cond_112
    iget v0, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    add-int/2addr v0, v1

    iput v0, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    .line 530
    iget v0, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v1, v5, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setComposingRegion(II)Z

    .line 531
    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    invoke-virtual {p1}, Ljava/lang/String;->length()I

    move-result p1

    add-int/2addr v0, p1

    .line 532
    invoke-virtual {p0, v0, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    .line 533
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-virtual {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object p0

    filled-new-array {p0}, [Ljava/lang/Object;

    move-result-object p0

    const-string p1, "processKeyEvent: exit, text=%s"

    invoke-static {p1, p0}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    invoke-static {v3, p0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return v4

    .line 485
    :cond_13c
    :goto_13c
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v3, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    if-eq p1, v3, :cond_14c

    .line 486
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v0, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-interface {p0, p1, v0}, Landroid/text/Editable;->delete(II)Landroid/text/Editable;

    return v4

    :cond_14c
    if-ne v1, v7, :cond_159

    .line 490
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    if-lez p1, :cond_159

    .line 491
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->finishComposingText()Z

    .line 492
    invoke-virtual {p0, v4, v0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->deleteSurroundingTextInCodePoints(II)Z

    return v4

    :cond_159
    if-ne v1, v5, :cond_16c

    .line 497
    iget p1, v2, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v1}, Landroid/text/Editable;->length()I

    move-result v1

    if-ge p1, v1, :cond_16c

    .line 498
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->finishComposingText()Z

    .line 499
    invoke-virtual {p0, v0, v4}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->deleteSurroundingTextInCodePoints(II)Z

    return v4

    :cond_16c
    return v0
.end method

.method private sendEditorAction(I)Z
    .registers 2

    .line 617
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->listener:Lcom/google/androidgamesdk/gametextinput/Listener;

    if-eqz p0, :cond_9

    .line 619
    invoke-interface {p0, p1}, Lcom/google/androidgamesdk/gametextinput/Listener;->onEditorAction(I)V

    const/4 p0, 0x1

    return p0

    :cond_9
    const/4 p0, 0x0

    return p0
.end method

.method private final stateUpdated()V
    .registers 9

    .line 538
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSelection()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v0

    .line 539
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getComposingRegion()Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;

    move-result-object v1

    .line 540
    new-instance v2, Lcom/google/androidgamesdk/gametextinput/State;

    iget-object v3, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    .line 541
    invoke-virtual {v3}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v3

    iget v4, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v5, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    iget v6, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iget v7, v1, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    invoke-direct/range {v2 .. v7}, Lcom/google/androidgamesdk/gametextinput/State;-><init>(Ljava/lang/String;IIII)V

    .line 542
    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object v1, v1, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v3, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->first:I

    iput v3, v1, Landroid/view/inputmethod/EditorInfo;->initialSelStart:I

    .line 543
    iget-object v1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object v1, v1, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget v0, v0, Lcom/google/androidgamesdk/gametextinput/GameTextInput$Pair;->second:I

    iput v0, v1, Landroid/view/inputmethod/EditorInfo;->initialSelEnd:I

    .line 546
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->listener:Lcom/google/androidgamesdk/gametextinput/Listener;

    if-eqz p0, :cond_33

    const/4 v0, 0x0

    .line 551
    invoke-interface {p0, v2, v0}, Lcom/google/androidgamesdk/gametextinput/Listener;->stateChanged(Lcom/google/androidgamesdk/gametextinput/State;Z)V

    :cond_33
    return-void
.end method


# virtual methods
.method public closeConnection()V
    .registers 3

    .line 388
    const-string v0, "gti.InputConnection"

    const-string v1, "closeConnection"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 389
    invoke-super {p0}, Landroid/view/inputmethod/BaseInputConnection;->closeConnection()V

    return-void
.end method

.method public commitCompletion(Landroid/view/inputmethod/CompletionInfo;)Z
    .registers 4

    .line 301
    const-string v0, "gti.InputConnection"

    const-string v1, "commitCompletion"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 302
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->commitCompletion(Landroid/view/inputmethod/CompletionInfo;)Z

    move-result p0

    return p0
.end method

.method public commitCorrection(Landroid/view/inputmethod/CorrectionInfo;)Z
    .registers 4

    .line 307
    const-string v0, "gti.InputConnection"

    const-string v1, "commitCompletion"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 308
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->commitCorrection(Landroid/view/inputmethod/CorrectionInfo;)Z

    move-result p0

    return p0
.end method

.method public commitText(Ljava/lang/CharSequence;I)Z
    .registers 5

    .line 314
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "commitText: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    .line 317
    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/CharSequence;)Ljava/lang/StringBuilder;

    const-string v1, ", new pos = "

    .line 318
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 319
    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    .line 320
    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 314
    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 321
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->commitText(Ljava/lang/CharSequence;I)Z

    move-result p0

    return p0
.end method

.method public deleteSurroundingText(II)Z
    .registers 5

    .line 327
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "deleteSurroundingText: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 328
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->deleteSurroundingText(II)Z

    move-result p0

    return p0
.end method

.method public deleteSurroundingTextInCodePoints(II)Z
    .registers 5

    .line 334
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "deleteSurroundingTextInCodePoints: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 335
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->deleteSurroundingTextInCodePoints(II)Z

    move-result p0

    return p0
.end method

.method public endBatchEdit()Z
    .registers 3

    .line 294
    const-string v0, "gti.InputConnection"

    const-string v1, "endBatchEdit"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 295
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->stateUpdated()V

    .line 296
    invoke-super {p0}, Landroid/view/inputmethod/BaseInputConnection;->endBatchEdit()Z

    move-result p0

    return p0
.end method

.method public finishComposingText()Z
    .registers 3

    .line 288
    const-string v0, "gti.InputConnection"

    const-string v1, "finishComposingText"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 289
    invoke-super {p0}, Landroid/view/inputmethod/BaseInputConnection;->finishComposingText()Z

    move-result p0

    return p0
.end method

.method public getEditable()Landroid/text/Editable;
    .registers 3

    .line 256
    const-string v0, "gti.InputConnection"

    const-string v1, "getEditable"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 257
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    return-object p0
.end method

.method public final getEditorInfo()Landroid/view/inputmethod/EditorInfo;
    .registers 1

    .line 167
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    return-object p0
.end method

.method public getExtractedText(Landroid/view/inputmethod/ExtractedTextRequest;I)Landroid/view/inputmethod/ExtractedText;
    .registers 5

    .line 400
    const-string v0, "gti.InputConnection"

    const-string v1, "getExtractedText"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 401
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->getExtractedText(Landroid/view/inputmethod/ExtractedTextRequest;I)Landroid/view/inputmethod/ExtractedText;

    move-result-object p0

    return-object p0
.end method

.method public getImeInsets()Landroidx/core/graphics/Insets;
    .registers 2

    .line 561
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    if-nez p0, :cond_7

    .line 562
    sget-object p0, Landroidx/core/graphics/Insets;->NONE:Landroidx/core/graphics/Insets;

    return-object p0

    .line 565
    :cond_7
    invoke-static {p0}, Landroidx/core/view/ViewCompat;->getRootWindowInsets(Landroid/view/View;)Landroidx/core/view/WindowInsetsCompat;

    move-result-object p0

    if-nez p0, :cond_10

    .line 568
    sget-object p0, Landroidx/core/graphics/Insets;->NONE:Landroidx/core/graphics/Insets;

    return-object p0

    .line 571
    :cond_10
    invoke-static {}, Landroidx/core/view/WindowInsetsCompat$Type;->ime()I

    move-result v0

    invoke-virtual {p0, v0}, Landroidx/core/view/WindowInsetsCompat;->getInsets(I)Landroidx/core/graphics/Insets;

    move-result-object p0

    return-object p0
.end method

.method public final getListener()Lcom/google/androidgamesdk/gametextinput/Listener;
    .registers 1

    .line 220
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->listener:Lcom/google/androidgamesdk/gametextinput/Listener;

    return-object p0
.end method

.method public getSelectedText(I)Ljava/lang/CharSequence;
    .registers 4

    .line 348
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->getSelectedText(I)Ljava/lang/CharSequence;

    move-result-object p0

    if-nez p0, :cond_8

    .line 350
    const-string p0, ""

    .line 352
    :cond_8
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "getSelectedText: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p1, ", result: "

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    const-string v0, "gti.InputConnection"

    invoke-static {v0, p1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return-object p0
.end method

.method public final getSoftKeyboardActive()Z
    .registers 1

    .line 137
    iget-boolean p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mSoftKeyboardActive:Z

    return p0
.end method

.method public getTextAfterCursor(II)Ljava/lang/CharSequence;
    .registers 5

    .line 359
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "getTextAfterCursor: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    if-gez p1, :cond_30

    .line 361
    new-instance p0, Ljava/lang/StringBuilder;

    const-string p2, "getTextAfterCursor: returning null to due to an invalid length="

    invoke-direct {p0, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v1, p0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p0, 0x0

    return-object p0

    .line 364
    :cond_30
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->getTextAfterCursor(II)Ljava/lang/CharSequence;

    move-result-object p0

    return-object p0
.end method

.method public getTextBeforeCursor(II)Ljava/lang/CharSequence;
    .registers 5

    .line 370
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "getTextBeforeCursor: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", flags="

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    if-gez p1, :cond_30

    .line 372
    new-instance p0, Ljava/lang/StringBuilder;

    const-string p2, "getTextBeforeCursor: returning null to due to an invalid length="

    invoke-direct {p0, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v1, p0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p0, 0x0

    return-object p0

    .line 375
    :cond_30
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->getTextBeforeCursor(II)Ljava/lang/CharSequence;

    move-result-object p0

    return-object p0
.end method

.method public isSoftwareKeyboardVisible()Z
    .registers 2

    .line 580
    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    const/4 v0, 0x0

    if-nez p0, :cond_6

    return v0

    .line 584
    :cond_6
    invoke-static {p0}, Landroidx/core/view/ViewCompat;->getRootWindowInsets(Landroid/view/View;)Landroidx/core/view/WindowInsetsCompat;

    move-result-object p0

    if-nez p0, :cond_d

    return v0

    .line 590
    :cond_d
    invoke-static {}, Landroidx/core/view/WindowInsetsCompat$Type;->ime()I

    move-result v0

    invoke-virtual {p0, v0}, Landroidx/core/view/WindowInsetsCompat;->isVisible(I)Z

    move-result p0

    return p0
.end method

.method public onKey(Landroid/view/View;ILandroid/view/KeyEvent;)Z
    .registers 4

    .line 237
    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "onKey: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    const-string p2, "gti.InputConnection"

    invoke-static {p2, p1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 238
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->getSoftKeyboardActive()Z

    move-result p1

    const/4 p2, 0x0

    if-nez p1, :cond_1b

    return p2

    .line 242
    :cond_1b
    invoke-direct {p0, p3}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->processKeyEvent(Landroid/view/KeyEvent;)Z

    move-result p1

    if-eqz p1, :cond_2c

    .line 245
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->stateUpdated()V

    .line 246
    invoke-direct {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->immUpdateSelection()V

    .line 247
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->restartInput()V

    const/4 p0, 0x1

    return p0

    :cond_2c
    return p2
.end method

.method public performEditorAction(I)Z
    .registers 4

    .line 602
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "performEditorAction, action="

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    if-nez p1, :cond_1a

    .line 605
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->performEditorAction(I)Z

    move-result p0

    return p0

    .line 607
    :cond_1a
    invoke-direct {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->sendEditorAction(I)Z

    move-result p0

    return p0
.end method

.method public performPrivateCommand(Ljava/lang/String;Landroid/os/Bundle;)Z
    .registers 5

    .line 406
    const-string v0, "gti.InputConnection"

    const-string v1, "performPrivateCommand"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 407
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->performPrivateCommand(Ljava/lang/String;Landroid/os/Bundle;)Z

    move-result p0

    return p0
.end method

.method public requestCursorUpdates(I)Z
    .registers 4

    .line 381
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "Request cursor updates: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 382
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->requestCursorUpdates(I)Z

    move-result p0

    return p0
.end method

.method public restartInput()V
    .registers 2

    .line 128
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->imm:Landroid/view/inputmethod/InputMethodManager;

    iget-object p0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    invoke-virtual {v0, p0}, Landroid/view/inputmethod/InputMethodManager;->restartInput(Landroid/view/View;)V

    return-void
.end method

.method public sendKeyEvent(Landroid/view/KeyEvent;)Z
    .registers 4

    .line 341
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "sendKeyEvent: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 342
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->sendKeyEvent(Landroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method public setComposingRegion(II)Z
    .registers 5

    .line 281
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "setComposingRegion: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 282
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->setComposingRegion(II)Z

    move-result p0

    return p0
.end method

.method public setComposingText(Ljava/lang/CharSequence;I)Z
    .registers 5

    .line 272
    invoke-static {p2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    filled-new-array {p1, v0}, [Ljava/lang/Object;

    move-result-object v0

    .line 271
    const-string v1, "setComposingText=\'%s\' newCursorPosition=%d"

    invoke-static {v1, v0}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    .line 270
    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    if-nez p1, :cond_17

    const/4 p0, 0x0

    return p0

    .line 276
    :cond_17
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->setComposingText(Ljava/lang/CharSequence;I)Z

    move-result p0

    return p0
.end method

.method public final setEditorInfo(Landroid/view/inputmethod/EditorInfo;)V
    .registers 6

    .line 176
    const-string v0, "gti.InputConnection"

    const-string v1, "setEditorInfo"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 177
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iput-object p1, v0, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    .line 182
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->settings:Lcom/google/androidgamesdk/gametextinput/Settings;

    iget-object p1, p1, Lcom/google/androidgamesdk/gametextinput/Settings;->mEditorInfo:Landroid/view/inputmethod/EditorInfo;

    iget p1, p1, Landroid/view/inputmethod/EditorInfo;->inputType:I

    const/high16 v0, 0x20000

    and-int/2addr p1, v0

    .line 187
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    const/4 v1, 0x0

    if-nez p1, :cond_32

    const/4 p1, 0x2

    .line 183
    new-array p1, p1, [Landroid/text/InputFilter;

    new-instance v2, Landroid/text/InputFilter$LengthFilter;

    const/16 v3, 0x1388

    invoke-direct {v2, v3}, Landroid/text/InputFilter$LengthFilter;-><init>(I)V

    aput-object v2, p1, v1

    new-instance v1, Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;

    const/4 v2, 0x0

    invoke-direct {v1, p0, v2}, Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;-><init>(Lcom/google/androidgamesdk/gametextinput/InputConnection;Lcom/google/androidgamesdk/gametextinput/InputConnection$1;)V

    const/4 p0, 0x1

    aput-object v1, p1, p0

    invoke-interface {v0, p1}, Landroid/text/Editable;->setFilters([Landroid/text/InputFilter;)V

    return-void

    .line 187
    :cond_32
    new-array p0, v1, [Landroid/text/InputFilter;

    invoke-interface {v0, p0}, Landroid/text/Editable;->setFilters([Landroid/text/InputFilter;)V

    return-void
.end method

.method public setImeConsumesInput(Z)Z
    .registers 4

    .line 394
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "setImeConsumesInput: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 395
    invoke-super {p0, p1}, Landroid/view/inputmethod/BaseInputConnection;->setImeConsumesInput(Z)Z

    move-result p0

    return p0
.end method

.method public final setListener(Lcom/google/androidgamesdk/gametextinput/Listener;)Lcom/google/androidgamesdk/gametextinput/InputConnection;
    .registers 2

    .line 230
    iput-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->listener:Lcom/google/androidgamesdk/gametextinput/Listener;

    return-object p0
.end method

.method public setSelection(II)Z
    .registers 5

    .line 263
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "setSelection: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 264
    invoke-super {p0, p1, p2}, Landroid/view/inputmethod/BaseInputConnection;->setSelection(II)Z

    move-result p0

    return p0
.end method

.method public final setSoftKeyboardActive(ZI)V
    .registers 5

    .line 148
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "setSoftKeyboardActive, active: "

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 150
    iput-boolean p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mSoftKeyboardActive:Z

    if-eqz p1, :cond_2a

    .line 152
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    const/4 v0, 0x1

    invoke-virtual {p1, v0}, Landroid/view/View;->setFocusableInTouchMode(Z)V

    .line 153
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    invoke-virtual {p1}, Landroid/view/View;->requestFocus()Z

    .line 154
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->imm:Landroid/view/inputmethod/InputMethodManager;

    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    invoke-virtual {p1, v0, p2}, Landroid/view/inputmethod/InputMethodManager;->showSoftInput(Landroid/view/View;I)Z

    goto :goto_35

    .line 156
    :cond_2a
    iget-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->imm:Landroid/view/inputmethod/InputMethodManager;

    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->targetView:Landroid/view/View;

    invoke-virtual {v0}, Landroid/view/View;->getWindowToken()Landroid/os/IBinder;

    move-result-object v0

    invoke-virtual {p1, v0, p2}, Landroid/view/inputmethod/InputMethodManager;->hideSoftInputFromWindow(Landroid/os/IBinder;I)Z

    .line 158
    :goto_35
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->restartInput()V

    return-void
.end method

.method public final setState(Lcom/google/androidgamesdk/gametextinput/State;)V
    .registers 5

    if-nez p1, :cond_3

    return-void

    .line 200
    :cond_3
    new-instance v0, Ljava/lang/StringBuilder;

    const-string v1, "setState: \'"

    invoke-direct {v0, v1}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v1, p1, Lcom/google/androidgamesdk/gametextinput/State;->text:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "\', selection=("

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v1, p1, Lcom/google/androidgamesdk/gametextinput/State;->selectionStart:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ","

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v2, p1, Lcom/google/androidgamesdk/gametextinput/State;->selectionEnd:I

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v2, "), composing region=("

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v2, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionStart:I

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v1, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionEnd:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ")"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const-string v1, "gti.InputConnection"

    invoke-static {v1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 204
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v0}, Landroid/text/Editable;->clear()V

    .line 205
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    invoke-interface {v0}, Landroid/text/Editable;->clearSpans()V

    .line 206
    iget-object v0, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection;->mEditable:Landroid/text/Editable;

    const/4 v1, 0x0

    iget-object v2, p1, Lcom/google/androidgamesdk/gametextinput/State;->text:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Landroid/text/Editable;->insert(ILjava/lang/CharSequence;)Landroid/text/Editable;

    .line 207
    iget v0, p1, Lcom/google/androidgamesdk/gametextinput/State;->selectionStart:I

    iget v1, p1, Lcom/google/androidgamesdk/gametextinput/State;->selectionEnd:I

    invoke-virtual {p0, v0, v1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setSelection(II)Z

    .line 208
    iget v0, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionStart:I

    iget v1, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionEnd:I

    if-eq v0, v1, :cond_69

    .line 209
    iget v0, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionStart:I

    iget p1, p1, Lcom/google/androidgamesdk/gametextinput/State;->composingRegionEnd:I

    invoke-virtual {p0, v0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->setComposingRegion(II)Z

    .line 211
    :cond_69
    invoke-virtual {p0}, Lcom/google/androidgamesdk/gametextinput/InputConnection;->restartInput()V

    return-void
.end method

###### Class com.google.androidgamesdk.gametextinput.InputConnection.AnonymousClass1 (com.google.androidgamesdk.gametextinput.InputConnection$1)
.class synthetic Lcom/google/androidgamesdk/gametextinput/InputConnection$1;
.super Ljava/lang/Object;
.source "InputConnection.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/androidgamesdk/gametextinput/InputConnection;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation

###### Class com.google.androidgamesdk.gametextinput.InputConnection.singleLineFilter (com.google.androidgamesdk.gametextinput.InputConnection$singleLineFilter)
.class Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;
.super Ljava/lang/Object;
.source "InputConnection.java"

# interfaces
.implements Landroid/text/InputFilter;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/google/androidgamesdk/gametextinput/InputConnection;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "singleLineFilter"
.end annotation


# instance fields
.field final synthetic this$0:Lcom/google/androidgamesdk/gametextinput/InputConnection;


# direct methods
.method private constructor <init>(Lcom/google/androidgamesdk/gametextinput/InputConnection;)V
    .registers 2

    .line 62
    iput-object p1, p0, Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;->this$0:Lcom/google/androidgamesdk/gametextinput/InputConnection;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method synthetic constructor <init>(Lcom/google/androidgamesdk/gametextinput/InputConnection;Lcom/google/androidgamesdk/gametextinput/InputConnection$1;)V
    .registers 3

    .line 62
    invoke-direct {p0, p1}, Lcom/google/androidgamesdk/gametextinput/InputConnection$singleLineFilter;-><init>(Lcom/google/androidgamesdk/gametextinput/InputConnection;)V

    return-void
.end method


# virtual methods
.method public filter(Ljava/lang/CharSequence;IILandroid/text/Spanned;II)Ljava/lang/CharSequence;
    .registers 13

    .line 66
    new-instance p0, Ljava/lang/StringBuilder;

    sub-int p4, p3, p2

    invoke-direct {p0, p4}, Ljava/lang/StringBuilder;-><init>(I)V

    const/4 p4, 0x1

    move p5, p2

    :goto_9
    if-ge p5, p3, :cond_1b

    .line 69
    invoke-interface {p1, p5}, Ljava/lang/CharSequence;->charAt(I)C

    move-result p6

    const/16 v0, 0xa

    if-ne p6, v0, :cond_15

    const/4 p4, 0x0

    goto :goto_18

    .line 74
    :cond_15
    invoke-virtual {p0, p6}, Ljava/lang/StringBuilder;->append(C)Ljava/lang/StringBuilder;

    :goto_18
    add-int/lit8 p5, p5, 0x1

    goto :goto_9

    :cond_1b
    if-eqz p4, :cond_1f

    const/4 p0, 0x0

    return-object p0

    .line 82
    :cond_1f
    instance-of p3, p1, Landroid/text/Spanned;

    if-eqz p3, :cond_36

    .line 83
    new-instance v4, Landroid/text/SpannableString;

    invoke-direct {v4, p0}, Landroid/text/SpannableString;-><init>(Ljava/lang/CharSequence;)V

    .line 84
    move-object v0, p1

    check-cast v0, Landroid/text/Spanned;

    invoke-virtual {p0}, Ljava/lang/StringBuilder;->length()I

    move-result v2

    const/4 v3, 0x0

    const/4 v5, 0x0

    move v1, p2

    invoke-static/range {v0 .. v5}, Landroid/text/TextUtils;->copySpansFrom(Landroid/text/Spanned;IILjava/lang/Class;Landroid/text/Spannable;I)V

    return-object v4

    :cond_36
    return-object p0
.end method
