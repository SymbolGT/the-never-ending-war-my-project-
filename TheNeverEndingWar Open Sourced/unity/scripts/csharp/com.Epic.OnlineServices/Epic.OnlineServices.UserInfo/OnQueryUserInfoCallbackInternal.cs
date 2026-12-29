using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000044")]
internal delegate void OnQueryUserInfoCallbackInternal(ref QueryUserInfoCallbackInfoInternal data);
