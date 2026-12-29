using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200015B")]
internal delegate void OnSessionInviteRejectedCallbackInternal(ref SessionInviteRejectedCallbackInfoInternal data);
