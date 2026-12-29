using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20005F3")]
internal delegate void OnQueryOwnershipCallbackInternal(ref QueryOwnershipCallbackInfoInternal data);
