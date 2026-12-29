using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200058D")]
internal delegate void OnRejectInviteCallbackInternal(ref RejectInviteCallbackInfoInternal data);
