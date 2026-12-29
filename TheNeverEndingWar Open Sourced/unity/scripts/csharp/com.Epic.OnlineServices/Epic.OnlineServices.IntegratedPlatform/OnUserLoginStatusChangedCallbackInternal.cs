using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000559")]
internal delegate void OnUserLoginStatusChangedCallbackInternal(ref UserLoginStatusChangedCallbackInfoInternal data);
