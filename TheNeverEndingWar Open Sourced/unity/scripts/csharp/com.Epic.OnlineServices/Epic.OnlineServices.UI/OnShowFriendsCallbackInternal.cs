using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200008A")]
internal delegate void OnShowFriendsCallbackInternal(ref ShowFriendsCallbackInfoInternal data);
