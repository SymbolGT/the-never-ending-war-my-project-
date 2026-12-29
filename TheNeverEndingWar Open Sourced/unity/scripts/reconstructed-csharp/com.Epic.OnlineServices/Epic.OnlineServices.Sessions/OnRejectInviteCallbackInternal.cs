using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200014C")]
internal delegate void OnRejectInviteCallbackInternal(ref RejectInviteCallbackInfoInternal data);
