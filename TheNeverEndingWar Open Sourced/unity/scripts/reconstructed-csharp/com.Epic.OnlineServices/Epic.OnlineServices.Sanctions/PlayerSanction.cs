using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D6")]
public struct PlayerSanction
{
	[Token(Token = "0x170001A8")]
	[field: Token(Token = "0x40005DA")]
	[field: FieldOffset(Offset = "0x0")]
	public long TimePlaced
	{
		[Token(Token = "0x6000976")]
		[Address(RVA = "0x1B61A54", Offset = "0x1B5DA54", Length = "0x8")]
		get;
		[Token(Token = "0x6000977")]
		[Address(RVA = "0x1B61A5C", Offset = "0x1B5DA5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001A9")]
	[field: Token(Token = "0x40005DB")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String Action
	{
		[Token(Token = "0x6000978")]
		[Address(RVA = "0x1B61A64", Offset = "0x1B5DA64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000979")]
		[Address(RVA = "0x1B61A6C", Offset = "0x1B5DA6C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001AA")]
	[field: Token(Token = "0x40005DC")]
	[field: FieldOffset(Offset = "0x10")]
	public long TimeExpires
	{
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x1B61A74", Offset = "0x1B5DA74", Length = "0x8")]
		get;
		[Token(Token = "0x600097B")]
		[Address(RVA = "0x1B61A7C", Offset = "0x1B5DA7C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170001AB")]
	[field: Token(Token = "0x40005DD")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ReferenceId
	{
		[Token(Token = "0x600097C")]
		[Address(RVA = "0x1B61A84", Offset = "0x1B5DA84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600097D")]
		[Address(RVA = "0x1B61A8C", Offset = "0x1B5DA8C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
