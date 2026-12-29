using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20006B4")]
internal delegate void OnAuthExpirationCallbackInternal(ref AuthExpirationCallbackInfoInternal data);
