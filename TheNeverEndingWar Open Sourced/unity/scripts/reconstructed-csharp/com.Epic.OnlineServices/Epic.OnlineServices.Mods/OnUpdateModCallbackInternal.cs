using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20003B9")]
internal delegate void OnUpdateModCallbackInternal(ref UpdateModCallbackInfoInternal data);
