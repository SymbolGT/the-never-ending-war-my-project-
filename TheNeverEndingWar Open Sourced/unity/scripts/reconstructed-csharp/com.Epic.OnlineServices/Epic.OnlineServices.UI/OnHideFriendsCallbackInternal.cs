using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000078")]
internal delegate void OnHideFriendsCallbackInternal(ref HideFriendsCallbackInfoInternal data);
