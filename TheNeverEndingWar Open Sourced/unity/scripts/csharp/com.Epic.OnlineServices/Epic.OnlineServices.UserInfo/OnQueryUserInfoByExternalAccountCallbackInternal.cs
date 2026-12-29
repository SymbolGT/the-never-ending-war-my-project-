using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000041")]
internal delegate void OnQueryUserInfoByExternalAccountCallbackInternal(ref QueryUserInfoByExternalAccountCallbackInfoInternal data);
