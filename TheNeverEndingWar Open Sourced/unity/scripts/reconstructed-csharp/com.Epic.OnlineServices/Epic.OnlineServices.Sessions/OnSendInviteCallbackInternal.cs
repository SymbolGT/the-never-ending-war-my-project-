using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200014F")]
internal delegate void OnSendInviteCallbackInternal(ref SendInviteCallbackInfoInternal data);
