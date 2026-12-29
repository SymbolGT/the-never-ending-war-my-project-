using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A7")]
internal struct InitializeOptionsInternal : ISettable<InitializeOptions>, IDisposable
{
	[Token(Token = "0x400151D")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400151E")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_AllocateMemoryFunction;

	[Token(Token = "0x400151F")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ReallocateMemoryFunction;

	[Token(Token = "0x4001520")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ReleaseMemoryFunction;

	[Token(Token = "0x4001521")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ProductName;

	[Token(Token = "0x4001522")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x4001523")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_Reserved;

	[Token(Token = "0x4001524")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_SystemInitializeOptions;

	[Token(Token = "0x4001525")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_OverrideThreadAffinity;

	[Token(Token = "0x6001FD9")]
	[Address(RVA = "0x1BBFFC8", Offset = "0x1BBBFC8", Length = "0x168")]
	public void Set(ref InitializeOptions other)
	{
	}

	[Token(Token = "0x6001FDA")]
	[Address(RVA = "0x1BC1E1C", Offset = "0x1BBDE1C", Length = "0x88")]
	public void Dispose()
	{
	}
}
