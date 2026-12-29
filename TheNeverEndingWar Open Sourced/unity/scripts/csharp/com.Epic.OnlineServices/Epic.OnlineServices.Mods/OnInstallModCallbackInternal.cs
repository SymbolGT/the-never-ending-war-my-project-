using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20003B3")]
internal delegate void OnInstallModCallbackInternal(ref InstallModCallbackInfoInternal data);
