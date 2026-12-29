using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20001CB")]
internal delegate void CreatePlayerSanctionAppealCallbackInternal(ref CreatePlayerSanctionAppealCallbackInfoInternal data);
