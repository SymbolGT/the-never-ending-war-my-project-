using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000590")]
internal delegate void OnSendInviteCallbackInternal(ref SendInviteCallbackInfoInternal data);
