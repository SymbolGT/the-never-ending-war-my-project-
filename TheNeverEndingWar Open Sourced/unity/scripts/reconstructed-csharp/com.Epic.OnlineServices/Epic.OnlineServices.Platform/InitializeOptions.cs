using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A6")]
public struct InitializeOptions
{
	[Token(Token = "0x170007CA")]
	[field: Token(Token = "0x4001515")]
	[field: FieldOffset(Offset = "0x0")]
	public IntPtr AllocateMemoryFunction
	{
		[Token(Token = "0x6001FC9")]
		[Address(RVA = "0x1BC1D90", Offset = "0x1BBDD90", Length = "0x8")]
		get;
		[Token(Token = "0x6001FCA")]
		[Address(RVA = "0x1BC1D98", Offset = "0x1BBDD98", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007CB")]
	[field: Token(Token = "0x4001516")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr ReallocateMemoryFunction
	{
		[Token(Token = "0x6001FCB")]
		[Address(RVA = "0x1BC1DA0", Offset = "0x1BBDDA0", Length = "0x8")]
		get;
		[Token(Token = "0x6001FCC")]
		[Address(RVA = "0x1BC1DA8", Offset = "0x1BBDDA8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007CC")]
	[field: Token(Token = "0x4001517")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr ReleaseMemoryFunction
	{
		[Token(Token = "0x6001FCD")]
		[Address(RVA = "0x1BC1DB0", Offset = "0x1BBDDB0", Length = "0x8")]
		get;
		[Token(Token = "0x6001FCE")]
		[Address(RVA = "0x1BC1DB8", Offset = "0x1BBDDB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007CD")]
	[field: Token(Token = "0x4001518")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ProductName
	{
		[Token(Token = "0x6001FCF")]
		[Address(RVA = "0x1BC1DC0", Offset = "0x1BBDDC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FD0")]
		[Address(RVA = "0x1BC1DC8", Offset = "0x1BBDDC8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007CE")]
	[field: Token(Token = "0x4001519")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String ProductVersion
	{
		[Token(Token = "0x6001FD1")]
		[Address(RVA = "0x1BC1DD0", Offset = "0x1BBDDD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001FD2")]
		[Address(RVA = "0x1BC1DD8", Offset = "0x1BBDDD8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007CF")]
	[field: Token(Token = "0x400151A")]
	[field: FieldOffset(Offset = "0x28")]
	public IntPtr Reserved
	{
		[Token(Token = "0x6001FD3")]
		[Address(RVA = "0x1BC1DE0", Offset = "0x1BBDDE0", Length = "0x8")]
		get;
		[Token(Token = "0x6001FD4")]
		[Address(RVA = "0x1BC1DE8", Offset = "0x1BBDDE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D0")]
	[field: Token(Token = "0x400151B")]
	[field: FieldOffset(Offset = "0x30")]
	public IntPtr SystemInitializeOptions
	{
		[Token(Token = "0x6001FD5")]
		[Address(RVA = "0x1BC1DF0", Offset = "0x1BBDDF0", Length = "0x8")]
		get;
		[Token(Token = "0x6001FD6")]
		[Address(RVA = "0x1BC1DF8", Offset = "0x1BBDDF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D1")]
	public unsafe InitializeThreadAffinity? OverrideThreadAffinity
	{
		[CompilerGenerated]
		[Token(Token = "0x6001FD7")]
		[Address(RVA = "0x1BC1E00", Offset = "0x1BBDE00", Length = "0x10")]
		readonly get
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			// not recovered: Method not found @3AE3D60
			InitializeThreadAffinity? result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001FD8")]
		[Address(RVA = "0x1BC1E10", Offset = "0x1BBDE10", Length = "0xC")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			// not recovered: Method not found @3AE3E70
		}
	}
}
