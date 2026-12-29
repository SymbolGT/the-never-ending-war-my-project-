using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
[Token(Token = "0x200079D")]
public delegate IntPtr AllocateMemoryFunc(UIntPtr sizeInBytes, UIntPtr alignment);
