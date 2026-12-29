using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200047F")]
public struct LocalRTCOptions
{
	[Token(Token = "0x17000498")]
	[field: Token(Token = "0x4000D08")]
	[field: FieldOffset(Offset = "0x0")]
	public uint Flags
	{
		[Token(Token = "0x60013CA")]
		[Address(RVA = "0x1B8EAE0", Offset = "0x1B8AAE0", Length = "0x8")]
		get;
		[Token(Token = "0x60013CB")]
		[Address(RVA = "0x1B8EAE8", Offset = "0x1B8AAE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000499")]
	[field: Token(Token = "0x4000D09")]
	[field: FieldOffset(Offset = "0x4")]
	public bool UseManualAudioInput
	{
		[Token(Token = "0x60013CC")]
		[Address(RVA = "0x1B8EAF0", Offset = "0x1B8AAF0", Length = "0x8")]
		get;
		[Token(Token = "0x60013CD")]
		[Address(RVA = "0x1B8EAF8", Offset = "0x1B8AAF8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700049A")]
	[field: Token(Token = "0x4000D0A")]
	[field: FieldOffset(Offset = "0x5")]
	public bool UseManualAudioOutput
	{
		[Token(Token = "0x60013CE")]
		[Address(RVA = "0x1B8EB00", Offset = "0x1B8AB00", Length = "0x8")]
		get;
		[Token(Token = "0x60013CF")]
		[Address(RVA = "0x1B8EB08", Offset = "0x1B8AB08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700049B")]
	[field: Token(Token = "0x4000D0B")]
	[field: FieldOffset(Offset = "0x6")]
	public bool LocalAudioDeviceInputStartsMuted
	{
		[Token(Token = "0x60013D0")]
		[Address(RVA = "0x1B8EB10", Offset = "0x1B8AB10", Length = "0x8")]
		get;
		[Token(Token = "0x60013D1")]
		[Address(RVA = "0x1B8EB18", Offset = "0x1B8AB18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700049C")]
	[field: Token(Token = "0x4000D0C")]
	[field: FieldOffset(Offset = "0x8")]
	public IntPtr Reserved
	{
		[Token(Token = "0x60013D2")]
		[Address(RVA = "0x1B8EB20", Offset = "0x1B8AB20", Length = "0x8")]
		get;
		[Token(Token = "0x60013D3")]
		[Address(RVA = "0x1B8EB28", Offset = "0x1B8AB28", Length = "0x8")]
		set;
	}
}
