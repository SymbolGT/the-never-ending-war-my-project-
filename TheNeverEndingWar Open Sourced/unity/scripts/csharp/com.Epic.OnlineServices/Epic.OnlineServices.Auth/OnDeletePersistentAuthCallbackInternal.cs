using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007E5")]
internal delegate void OnDeletePersistentAuthCallbackInternal(ref DeletePersistentAuthCallbackInfoInternal data);
