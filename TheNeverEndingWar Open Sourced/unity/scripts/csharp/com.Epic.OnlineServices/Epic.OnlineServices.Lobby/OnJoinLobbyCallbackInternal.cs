using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000491")]
internal delegate void OnJoinLobbyCallbackInternal(ref JoinLobbyCallbackInfoInternal data);
