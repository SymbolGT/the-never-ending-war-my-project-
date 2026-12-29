###### Class com.epicgames.mobile.eossdk.EOSWindowCallback (com.epicgames.mobile.eossdk.EOSWindowCallback)
.class public Lcom/epicgames/mobile/eossdk/EOSWindowCallback;
.super Ljava/lang/Object;
.source "EOSWindowCallback.java"

# interfaces
.implements Landroid/view/Window$Callback;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;
    }
.end annotation


# static fields
.field private static final Alt:I = 0x40000

.field private static final Control:I = 0x20000

.field private static final ModifierShift:I = 0x10

.field private static final Shift:I = 0x10000

.field private static keyCombination:I

.field private static previousKeyCombination:I


# instance fields
.field private final parentCallback:Landroid/view/Window$Callback;


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>(Landroid/view/Window$Callback;)V
    .registers 2

    .line 151
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 152
    iput-object p1, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    return-void
.end method

.method static resetKeyState()V
    .registers 1

    const/4 v0, 0x0

    .line 147
    sput v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    .line 148
    sput v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->previousKeyCombination:I

    return-void
.end method

.method private static setKey(IZ)V
    .registers 2

    if-eqz p1, :cond_8

    .line 202
    sget p1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    or-int/2addr p0, p1

    sput p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    return-void

    .line 204
    :cond_8
    sget p1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    not-int p0, p0

    and-int/2addr p0, p1

    sput p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    return-void
.end method


# virtual methods
.method public dispatchGenericMotionEvent(Landroid/view/MotionEvent;)Z
    .registers 2

    .line 215
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchGenericMotionEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    return p0
.end method

.method public dispatchKeyEvent(Landroid/view/KeyEvent;)Z
    .registers 6

    .line 158
    sget v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    sput v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->previousKeyCombination:I

    const/high16 v0, 0x10000

    .line 161
    invoke-virtual {p1}, Landroid/view/KeyEvent;->isShiftPressed()Z

    move-result v1

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->setKey(IZ)V

    const/high16 v0, 0x40000

    .line 162
    invoke-virtual {p1}, Landroid/view/KeyEvent;->isAltPressed()Z

    move-result v1

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->setKey(IZ)V

    const/high16 v0, 0x20000

    .line 163
    invoke-virtual {p1}, Landroid/view/KeyEvent;->isCtrlPressed()Z

    move-result v1

    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->setKey(IZ)V

    .line 166
    invoke-virtual {p1}, Landroid/view/KeyEvent;->getKeyCode()I

    move-result v0

    .line 167
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->None:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const/16 v2, 0x3e

    if-eq v0, v2, :cond_58

    const/16 v2, 0x43

    if-eq v0, v2, :cond_55

    packed-switch v0, :pswitch_data_86

    goto :goto_5a

    .line 180
    :pswitch_31
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F12:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 179
    :pswitch_34
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F11:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 178
    :pswitch_37
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F10:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 177
    :pswitch_3a
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 176
    :pswitch_3d
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 175
    :pswitch_40
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 174
    :pswitch_43
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 173
    :pswitch_46
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 172
    :pswitch_49
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 171
    :pswitch_4c
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 170
    :pswitch_4f
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 169
    :pswitch_52
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 182
    :cond_55
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Backspace:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    goto :goto_5a

    .line 181
    :cond_58
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Space:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 185
    :goto_5a
    invoke-virtual {v1}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->ordinal()I

    move-result v0

    invoke-virtual {p1}, Landroid/view/KeyEvent;->getAction()I

    move-result v1

    const/4 v2, 0x1

    const/4 v3, 0x0

    if-nez v1, :cond_68

    move v1, v2

    goto :goto_69

    :cond_68
    move v1, v3

    :goto_69
    invoke-static {v0, v1}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->setKey(IZ)V

    .line 188
    sget v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->previousKeyCombination:I

    sget v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    if-eq v0, v1, :cond_7e

    if-eqz v0, :cond_77

    .line 191
    invoke-virtual {p0, v0, v3}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->handleInput(IZ)V

    .line 193
    :cond_77
    sget v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->keyCombination:I

    if-eqz v0, :cond_7e

    .line 194
    invoke-virtual {p0, v0, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->handleInput(IZ)V

    .line 197
    :cond_7e
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchKeyEvent(Landroid/view/KeyEvent;)Z

    move-result p0

    return p0

    nop

    :pswitch_data_86
    .packed-switch 0x83
        :pswitch_52
        :pswitch_4f
        :pswitch_4c
        :pswitch_49
        :pswitch_46
        :pswitch_43
        :pswitch_40
        :pswitch_3d
        :pswitch_3a
        :pswitch_37
        :pswitch_34
        :pswitch_31
    .end packed-switch
.end method

.method public dispatchKeyShortcutEvent(Landroid/view/KeyEvent;)Z
    .registers 2

    .line 209
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchKeyShortcutEvent(Landroid/view/KeyEvent;)Z

    move-result p0

    return p0
.end method

.method public dispatchPopulateAccessibilityEvent(Landroid/view/accessibility/AccessibilityEvent;)Z
    .registers 2

    .line 217
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchPopulateAccessibilityEvent(Landroid/view/accessibility/AccessibilityEvent;)Z

    move-result p0

    return p0
.end method

.method public dispatchTouchEvent(Landroid/view/MotionEvent;)Z
    .registers 2

    .line 211
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    return p0
.end method

.method public dispatchTrackballEvent(Landroid/view/MotionEvent;)Z
    .registers 2

    .line 213
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->dispatchTrackballEvent(Landroid/view/MotionEvent;)Z

    move-result p0

    return p0
.end method

.method public native handleInput(IZ)V
.end method

.method public onActionModeFinished(Landroid/view/ActionMode;)V
    .registers 2

    .line 254
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onActionModeFinished(Landroid/view/ActionMode;)V

    return-void
.end method

.method public onActionModeStarted(Landroid/view/ActionMode;)V
    .registers 2

    .line 252
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onActionModeStarted(Landroid/view/ActionMode;)V

    return-void
.end method

.method public onAttachedToWindow()V
    .registers 1

    .line 236
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0}, Landroid/view/Window$Callback;->onAttachedToWindow()V

    return-void
.end method

.method public onContentChanged()V
    .registers 1

    .line 232
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0}, Landroid/view/Window$Callback;->onContentChanged()V

    return-void
.end method

.method public onCreatePanelMenu(ILandroid/view/Menu;)Z
    .registers 3

    .line 222
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2}, Landroid/view/Window$Callback;->onCreatePanelMenu(ILandroid/view/Menu;)Z

    move-result p0

    return p0
.end method

.method public onCreatePanelView(I)Landroid/view/View;
    .registers 2

    .line 220
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onCreatePanelView(I)Landroid/view/View;

    move-result-object p0

    return-object p0
.end method

.method public onDetachedFromWindow()V
    .registers 1

    .line 238
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0}, Landroid/view/Window$Callback;->onDetachedFromWindow()V

    return-void
.end method

.method public onMenuItemSelected(ILandroid/view/MenuItem;)Z
    .registers 3

    .line 228
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2}, Landroid/view/Window$Callback;->onMenuItemSelected(ILandroid/view/MenuItem;)Z

    move-result p0

    return p0
.end method

.method public onMenuOpened(ILandroid/view/Menu;)Z
    .registers 3

    .line 226
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2}, Landroid/view/Window$Callback;->onMenuOpened(ILandroid/view/Menu;)Z

    move-result p0

    return p0
.end method

.method public onPanelClosed(ILandroid/view/Menu;)V
    .registers 3

    .line 240
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2}, Landroid/view/Window$Callback;->onPanelClosed(ILandroid/view/Menu;)V

    return-void
.end method

.method public onPreparePanel(ILandroid/view/View;Landroid/view/Menu;)Z
    .registers 4

    .line 224
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2, p3}, Landroid/view/Window$Callback;->onPreparePanel(ILandroid/view/View;Landroid/view/Menu;)Z

    move-result p0

    return p0
.end method

.method public onSearchRequested()Z
    .registers 1

    .line 242
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0}, Landroid/view/Window$Callback;->onSearchRequested()Z

    move-result p0

    return p0
.end method

.method public onSearchRequested(Landroid/view/SearchEvent;)Z
    .registers 2

    .line 244
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onSearchRequested(Landroid/view/SearchEvent;)Z

    move-result p0

    return p0
.end method

.method public onWindowAttributesChanged(Landroid/view/WindowManager$LayoutParams;)V
    .registers 2

    .line 230
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onWindowAttributesChanged(Landroid/view/WindowManager$LayoutParams;)V

    return-void
.end method

.method public onWindowFocusChanged(Z)V
    .registers 2

    .line 234
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onWindowFocusChanged(Z)V

    return-void
.end method

.method public onWindowStartingActionMode(Landroid/view/ActionMode$Callback;)Landroid/view/ActionMode;
    .registers 2

    .line 247
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1}, Landroid/view/Window$Callback;->onWindowStartingActionMode(Landroid/view/ActionMode$Callback;)Landroid/view/ActionMode;

    move-result-object p0

    return-object p0
.end method

.method public onWindowStartingActionMode(Landroid/view/ActionMode$Callback;I)Landroid/view/ActionMode;
    .registers 3

    .line 250
    iget-object p0, p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback;->parentCallback:Landroid/view/Window$Callback;

    invoke-interface {p0, p1, p2}, Landroid/view/Window$Callback;->onWindowStartingActionMode(Landroid/view/ActionMode$Callback;I)Landroid/view/ActionMode;

    move-result-object p0

    return-object p0
.end method

###### Class com.epicgames.mobile.eossdk.EOSWindowCallback.EOSOverlayKey (com.epicgames.mobile.eossdk.EOSWindowCallback$EOSOverlayKey)
.class final enum Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;
.super Ljava/lang/Enum;
.source "EOSWindowCallback.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/epicgames/mobile/eossdk/EOSWindowCallback;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x401a
    name = "EOSOverlayKey"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Backspace:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Delete:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Down:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum End:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Escape:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F10:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F11:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F12:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F13:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F14:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F15:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F16:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F17:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F18:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F19:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F20:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F21:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F22:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F23:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F24:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum F9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Home:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Insert:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Key9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyA:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyB:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyC:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyD:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyE:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyF:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyG:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyH:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyI:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyJ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyK:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyL:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyM:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyN:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyO:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyP:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyQ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyR:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyS:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyT:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyU:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyV:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyW:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyX:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyY:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum KeyZ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Left:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum None:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Numpad9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum NumpadAsterisk:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum NumpadDivide:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum NumpadMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum NumpadPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum NumpadPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Oem8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum OemComma:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum OemMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum OemPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum OemPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum PageDown:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum PageUp:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Right:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Space:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Tab:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum Up:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

.field public static final enum _MaxKeyType:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;


# direct methods
.method private static synthetic $values()[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;
    .registers 104

    .line 29
    sget-object v1, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->None:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v2, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Space:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v3, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Backspace:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v4, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Tab:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v5, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Escape:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v6, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->PageUp:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v7, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->PageDown:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v8, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->End:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v9, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Home:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v10, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Insert:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v11, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Delete:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v12, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Left:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v13, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Up:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v14, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Right:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v15, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Down:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v16, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v17, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v18, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v19, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v20, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v21, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v22, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v23, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v24, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v25, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v26, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyA:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v27, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyB:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v28, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyC:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v29, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyD:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v30, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyE:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v31, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyF:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v32, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyG:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v33, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyH:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v34, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyI:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v35, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyJ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v36, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyK:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v37, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyL:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v38, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyM:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v39, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyN:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v40, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyO:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v41, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyP:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v42, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyQ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v43, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyR:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v44, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyS:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v45, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyT:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v46, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyU:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v47, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyV:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v48, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyW:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v49, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyX:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v50, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyY:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v51, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyZ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v52, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v53, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v54, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v55, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v56, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v57, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v58, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v59, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v60, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v61, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v62, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadAsterisk:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v63, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v64, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v65, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v66, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadDivide:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v67, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v68, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v69, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v70, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v71, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v72, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v73, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v74, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v75, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v76, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F10:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v77, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F11:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v78, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F12:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v79, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F13:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v80, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F14:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v81, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F15:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v82, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F16:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v83, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F17:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v84, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F18:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v85, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F19:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v86, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F20:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v87, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F21:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v88, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F22:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v89, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F23:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v90, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F24:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v91, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v92, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemComma:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v93, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v94, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v95, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v96, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v97, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v98, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v99, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v100, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v101, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v102, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    sget-object v103, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->_MaxKeyType:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    filled-new-array/range {v1 .. v103}, [Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    move-result-object v0

    return-object v0
.end method

.method static constructor <clinit>()V
    .registers 3

    .line 30
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "None"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->None:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 31
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Space"

    const/4 v2, 0x1

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Space:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 32
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Backspace"

    const/4 v2, 0x2

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Backspace:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 33
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Tab"

    const/4 v2, 0x3

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Tab:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 34
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Escape"

    const/4 v2, 0x4

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Escape:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 36
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "PageUp"

    const/4 v2, 0x5

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->PageUp:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 37
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "PageDown"

    const/4 v2, 0x6

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->PageDown:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 38
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "End"

    const/4 v2, 0x7

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->End:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 39
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Home"

    const/16 v2, 0x8

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Home:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 40
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Insert"

    const/16 v2, 0x9

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Insert:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 41
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Delete"

    const/16 v2, 0xa

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Delete:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 43
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Left"

    const/16 v2, 0xb

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Left:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 44
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Up"

    const/16 v2, 0xc

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Up:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 45
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Right"

    const/16 v2, 0xd

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Right:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 46
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Down"

    const/16 v2, 0xe

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Down:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 48
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key0"

    const/16 v2, 0xf

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 49
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key1"

    const/16 v2, 0x10

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 50
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key2"

    const/16 v2, 0x11

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 51
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key3"

    const/16 v2, 0x12

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 52
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key4"

    const/16 v2, 0x13

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 53
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key5"

    const/16 v2, 0x14

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 54
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key6"

    const/16 v2, 0x15

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 55
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key7"

    const/16 v2, 0x16

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 56
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key8"

    const/16 v2, 0x17

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 57
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Key9"

    const/16 v2, 0x18

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Key9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 59
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyA"

    const/16 v2, 0x19

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyA:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 60
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyB"

    const/16 v2, 0x1a

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyB:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 61
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyC"

    const/16 v2, 0x1b

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyC:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 62
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyD"

    const/16 v2, 0x1c

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyD:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 63
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyE"

    const/16 v2, 0x1d

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyE:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 64
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyF"

    const/16 v2, 0x1e

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyF:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 65
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyG"

    const/16 v2, 0x1f

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyG:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 66
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyH"

    const/16 v2, 0x20

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyH:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 67
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyI"

    const/16 v2, 0x21

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyI:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 68
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyJ"

    const/16 v2, 0x22

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyJ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 69
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyK"

    const/16 v2, 0x23

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyK:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 70
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyL"

    const/16 v2, 0x24

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyL:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 71
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyM"

    const/16 v2, 0x25

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyM:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 72
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyN"

    const/16 v2, 0x26

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyN:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 73
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyO"

    const/16 v2, 0x27

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyO:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 74
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyP"

    const/16 v2, 0x28

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyP:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 75
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyQ"

    const/16 v2, 0x29

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyQ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 76
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyR"

    const/16 v2, 0x2a

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyR:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 77
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyS"

    const/16 v2, 0x2b

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyS:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 78
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyT"

    const/16 v2, 0x2c

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyT:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 79
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyU"

    const/16 v2, 0x2d

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyU:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 80
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyV"

    const/16 v2, 0x2e

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyV:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 81
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyW"

    const/16 v2, 0x2f

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyW:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 82
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyX"

    const/16 v2, 0x30

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyX:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 83
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyY"

    const/16 v2, 0x31

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyY:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 84
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "KeyZ"

    const/16 v2, 0x32

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->KeyZ:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 86
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad0"

    const/16 v2, 0x33

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad0:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 87
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad1"

    const/16 v2, 0x34

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 88
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad2"

    const/16 v2, 0x35

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 89
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad3"

    const/16 v2, 0x36

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 90
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad4"

    const/16 v2, 0x37

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 91
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad5"

    const/16 v2, 0x38

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 92
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad6"

    const/16 v2, 0x39

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 93
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad7"

    const/16 v2, 0x3a

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 94
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad8"

    const/16 v2, 0x3b

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 95
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Numpad9"

    const/16 v2, 0x3c

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Numpad9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 96
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "NumpadAsterisk"

    const/16 v2, 0x3d

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadAsterisk:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 97
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "NumpadPlus"

    const/16 v2, 0x3e

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 98
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "NumpadMinus"

    const/16 v2, 0x3f

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 99
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "NumpadPeriod"

    const/16 v2, 0x40

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 100
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "NumpadDivide"

    const/16 v2, 0x41

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->NumpadDivide:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 102
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F1"

    const/16 v2, 0x42

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 103
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F2"

    const/16 v2, 0x43

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 104
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F3"

    const/16 v2, 0x44

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 105
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F4"

    const/16 v2, 0x45

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 106
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F5"

    const/16 v2, 0x46

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 107
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F6"

    const/16 v2, 0x47

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 108
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F7"

    const/16 v2, 0x48

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 109
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F8"

    const/16 v2, 0x49

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 110
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F9"

    const/16 v2, 0x4a

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F9:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 111
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F10"

    const/16 v2, 0x4b

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F10:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 112
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F11"

    const/16 v2, 0x4c

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F11:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 113
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F12"

    const/16 v2, 0x4d

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F12:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 114
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F13"

    const/16 v2, 0x4e

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F13:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 115
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F14"

    const/16 v2, 0x4f

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F14:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 116
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F15"

    const/16 v2, 0x50

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F15:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 117
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F16"

    const/16 v2, 0x51

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F16:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 118
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F17"

    const/16 v2, 0x52

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F17:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 119
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F18"

    const/16 v2, 0x53

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F18:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 120
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F19"

    const/16 v2, 0x54

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F19:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 121
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F20"

    const/16 v2, 0x55

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F20:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 122
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F21"

    const/16 v2, 0x56

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F21:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 123
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F22"

    const/16 v2, 0x57

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F22:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 124
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F23"

    const/16 v2, 0x58

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F23:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 125
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "F24"

    const/16 v2, 0x59

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->F24:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 127
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "OemPlus"

    const/16 v2, 0x5a

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemPlus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 128
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "OemComma"

    const/16 v2, 0x5b

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemComma:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 129
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "OemMinus"

    const/16 v2, 0x5c

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemMinus:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 130
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "OemPeriod"

    const/16 v2, 0x5d

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->OemPeriod:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 131
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem1"

    const/16 v2, 0x5e

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem1:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 132
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem2"

    const/16 v2, 0x5f

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem2:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 133
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem3"

    const/16 v2, 0x60

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem3:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 134
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem4"

    const/16 v2, 0x61

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem4:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 135
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem5"

    const/16 v2, 0x62

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem5:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 136
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem6"

    const/16 v2, 0x63

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem6:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 137
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem7"

    const/16 v2, 0x64

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem7:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 138
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "Oem8"

    const/16 v2, 0x65

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->Oem8:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 140
    new-instance v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    const-string v1, "_MaxKeyType"

    const/16 v2, 0x66

    invoke-direct {v0, v1, v2}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->_MaxKeyType:Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    .line 29
    invoke-static {}, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->$values()[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    move-result-object v0

    sput-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x1000,
            0x1000
        }
        names = {
            null,
            null
        }
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 29
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;
    .registers 2
    .annotation system Ldalvik/annotation/MethodParameters;
        accessFlags = {
            0x8000
        }
        names = {
            null
        }
    .end annotation

    .line 29
    const-class v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    return-object p0
.end method

.method public static values()[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;
    .registers 1

    .line 29
    sget-object v0, Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->$VALUES:[Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    invoke-virtual {v0}, [Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/epicgames/mobile/eossdk/EOSWindowCallback$EOSOverlayKey;

    return-object v0
.end method
