using System;
using System.Runtime.InteropServices;
using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000728")]
internal struct LogEventParamPairParamValueInternal : ISettable<LogEventParamPairParamValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001373")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientHandle;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001374")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_String;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001375")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private uint m_UInt32;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001376")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_Int32;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001377")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private ulong m_UInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001378")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_Int64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001379")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private Vec3fInternal m_Vec3f;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400137A")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private QuatInternal m_Quat;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400137B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private float m_Float;

	[Token(Token = "0x6001DBC")]
	[Address(RVA = "0x1BBA70C", Offset = "0x1BB670C", Length = "0x2CC")]
	public void Set(ref LogEventParamPairParamValue other)
	{
	}

	[Token(Token = "0x6001DBD")]
	[Address(RVA = "0x1BBA9D8", Offset = "0x1BB69D8", Length = "0x70")]
	public void Dispose()
	{
	}
}
