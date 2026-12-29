using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200052B")]
internal delegate void OnQueryAgeGateCallbackInternal(ref QueryAgeGateCallbackInfoInternal data);
