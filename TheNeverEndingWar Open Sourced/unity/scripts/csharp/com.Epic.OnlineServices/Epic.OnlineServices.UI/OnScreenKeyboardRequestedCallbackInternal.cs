using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200007F")]
internal delegate void OnScreenKeyboardRequestedCallbackInternal(ref OnScreenKeyboardRequestedCallbackInfoInternal data);
