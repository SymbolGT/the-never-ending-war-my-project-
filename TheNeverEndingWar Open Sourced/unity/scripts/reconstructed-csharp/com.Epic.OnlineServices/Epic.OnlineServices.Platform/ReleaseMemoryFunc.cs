using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007B2")]
public delegate void ReleaseMemoryFunc(IntPtr pointer);
