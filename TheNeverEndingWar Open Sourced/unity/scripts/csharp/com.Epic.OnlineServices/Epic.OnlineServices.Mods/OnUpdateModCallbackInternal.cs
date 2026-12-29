using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20003B9")]
internal delegate void OnUpdateModCallbackInternal(ref UpdateModCallbackInfoInternal data);
