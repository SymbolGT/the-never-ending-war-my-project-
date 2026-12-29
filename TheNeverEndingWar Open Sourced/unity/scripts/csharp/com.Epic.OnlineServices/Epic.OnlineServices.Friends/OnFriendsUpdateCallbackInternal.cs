using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Friends;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000585")]
internal delegate void OnFriendsUpdateCallbackInternal(ref OnFriendsUpdateInfoInternal data);
