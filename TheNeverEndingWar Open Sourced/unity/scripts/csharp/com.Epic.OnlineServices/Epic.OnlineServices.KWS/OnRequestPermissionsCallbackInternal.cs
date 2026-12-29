using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x2000531")]
internal delegate void OnRequestPermissionsCallbackInternal(ref RequestPermissionsCallbackInfoInternal data);
