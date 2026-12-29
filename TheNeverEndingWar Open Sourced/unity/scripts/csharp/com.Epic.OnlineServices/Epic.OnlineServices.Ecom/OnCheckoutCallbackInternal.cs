using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20005E4")]
internal delegate void OnCheckoutCallbackInternal(ref CheckoutCallbackInfoInternal data);
