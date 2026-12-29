using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x2000799")]
internal struct AndroidInitializeOptionsInternal : ISettable<AndroidInitializeOptions>, IDisposable
{
	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllocateMemoryFunction;

	[Token(Token = "0x40014DC")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReallocateMemoryFunction;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ReleaseMemoryFunction;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductName;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_Reserved;

	[Token(Token = "0x40014E1")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_SystemInitializeOptions;

	[Token(Token = "0x40014E2")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_OverrideThreadAffinity;

	[Token(Token = "0x6001F7C")]
	[Address(RVA = "0x1BBFA38", Offset = "0x1BBBA38", Length = "0x18C")]
	public void Set(ref AndroidInitializeOptions other)
	{
	}

	[Token(Token = "0x6001F7D")]
	[Address(RVA = "0x1BBFBC4", Offset = "0x1BBBBC4", Length = "0x88")]
	public void Dispose()
	{
	}
}
