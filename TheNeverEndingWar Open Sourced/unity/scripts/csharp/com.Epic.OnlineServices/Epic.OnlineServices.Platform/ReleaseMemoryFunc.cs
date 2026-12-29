using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x20007B2")]
public delegate void ReleaseMemoryFunc(IntPtr pointer);
