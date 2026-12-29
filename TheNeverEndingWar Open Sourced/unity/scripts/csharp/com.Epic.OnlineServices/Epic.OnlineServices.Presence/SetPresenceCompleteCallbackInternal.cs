using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200034E")]
internal delegate void SetPresenceCompleteCallbackInternal(ref SetPresenceCallbackInfoInternal data);
