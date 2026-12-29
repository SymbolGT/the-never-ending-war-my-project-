using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20004C1")]
internal delegate void OnSendInviteCallbackInternal(ref SendInviteCallbackInfoInternal data);
