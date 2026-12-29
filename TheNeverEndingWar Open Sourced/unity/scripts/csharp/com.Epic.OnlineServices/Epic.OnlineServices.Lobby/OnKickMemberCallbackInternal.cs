using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000497")]
internal delegate void OnKickMemberCallbackInternal(ref KickMemberCallbackInfoInternal data);
