using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20005EA")]
internal delegate void OnQueryEntitlementsCallbackInternal(ref QueryEntitlementsCallbackInfoInternal data);
