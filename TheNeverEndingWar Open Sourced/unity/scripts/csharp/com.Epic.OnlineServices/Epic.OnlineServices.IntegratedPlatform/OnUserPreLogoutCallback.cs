using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055B")]
public delegate IntegratedPlatformPreLogoutAction OnUserPreLogoutCallback(ref UserPreLogoutCallbackInfo data);
