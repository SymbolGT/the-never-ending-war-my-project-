###### Class com.epicgames.mobile.eossdk.overlay.bridge.IEOSOverlayBridge (com.epicgames.mobile.eossdk.overlay.bridge.IEOSOverlayBridge)
.class public interface abstract Lcom/epicgames/mobile/eossdk/overlay/bridge/IEOSOverlayBridge;
.super Ljava/lang/Object;
.source "IEOSOverlayBridge.java"


# virtual methods
.method public Cleanup()V
    .registers 1

    return-void
.end method

.method public abstract EndWebview(Lcom/epicgames/mobile/eossdk/EOSOverlayId;J)V
.end method

.method public abstract EvaluateJS(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V
.end method

.method public abstract GetDPIScale(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)F
.end method

.method public abstract GetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;)Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;
.end method

.method public abstract GetNextJavascriptCallbackId()J
.end method

.method public abstract InvokeJavascriptCallback(Ljava/lang/String;JJZ)V
.end method

.method public abstract LoadURL(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)V
.end method

.method public OnBrowserStatus(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlay$BrowserStatus;)V
    .registers 3

    return-void
.end method

.method public abstract OnExecuteJavascriptFunction(Lcom/epicgames/mobile/eossdk/EOSOverlayId;JLjava/lang/String;)V
.end method

.method public abstract SetDisplaySettings(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Lcom/epicgames/mobile/eossdk/EOSOverlayWebviewDisplaySettings;)Z
.end method

.method public StartedLoadURL(Lcom/epicgames/mobile/eossdk/EOSOverlayId;Landroid/webkit/WebView;)V
    .registers 3

    return-void
.end method
