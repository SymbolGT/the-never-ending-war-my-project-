using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CF")]
public struct CreatePlayerSanctionAppealOptions
{
	[Token(Token = "0x170001A3")]
	[field: Token(Token = "0x40005CF")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x1B613C4", Offset = "0x1B5D3C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000961")]
		[Address(RVA = "0x1B613CC", Offset = "0x1B5D3CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001A4")]
	[field: Token(Token = "0x40005D0")]
	[field: FieldOffset(Offset = "0x8")]
	public SanctionAppealReason Reason
	{
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x1B613D4", Offset = "0x1B5D3D4", Length = "0x8")]
		get;
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x1B613DC", Offset = "0x1B5D3DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001A5")]
	[field: Token(Token = "0x40005D1")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ReferenceId
	{
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x1B613E4", Offset = "0x1B5D3E4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x1B613EC", Offset = "0x1B5D3EC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
