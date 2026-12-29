using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20001D4")]
internal delegate void OnQueryActivePlayerSanctionsCallbackInternal(ref QueryActivePlayerSanctionsCallbackInfoInternal data);
