using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20003B6")]
internal delegate void OnUninstallModCallbackInternal(ref UninstallModCallbackInfoInternal data);
