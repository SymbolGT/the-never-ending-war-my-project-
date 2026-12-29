using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000821")]
public struct Definition
{
	[Token(Token = "0x17000864")]
	[field: Token(Token = "0x40016A7")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x60021C9")]
		[Address(RVA = "0x1BCA3CC", Offset = "0x1BC63CC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021CA")]
		[Address(RVA = "0x1BCA3D4", Offset = "0x1BC63D4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000865")]
	[field: Token(Token = "0x40016A8")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x60021CB")]
		[Address(RVA = "0x1BCA3DC", Offset = "0x1BC63DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021CC")]
		[Address(RVA = "0x1BCA3E4", Offset = "0x1BC63E4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000866")]
	[field: Token(Token = "0x40016A9")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String Description
	{
		[Token(Token = "0x60021CD")]
		[Address(RVA = "0x1BCA3EC", Offset = "0x1BC63EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021CE")]
		[Address(RVA = "0x1BCA3F4", Offset = "0x1BC63F4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000867")]
	[field: Token(Token = "0x40016AA")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String LockedDisplayName
	{
		[Token(Token = "0x60021CF")]
		[Address(RVA = "0x1BCA3FC", Offset = "0x1BC63FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021D0")]
		[Address(RVA = "0x1BCA404", Offset = "0x1BC6404", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000868")]
	[field: Token(Token = "0x40016AB")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String LockedDescription
	{
		[Token(Token = "0x60021D1")]
		[Address(RVA = "0x1BCA40C", Offset = "0x1BC640C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021D2")]
		[Address(RVA = "0x1BCA414", Offset = "0x1BC6414", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000869")]
	[field: Token(Token = "0x40016AC")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String HiddenDescription
	{
		[Token(Token = "0x60021D3")]
		[Address(RVA = "0x1BCA41C", Offset = "0x1BC641C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021D4")]
		[Address(RVA = "0x1BCA424", Offset = "0x1BC6424", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700086A")]
	[field: Token(Token = "0x40016AD")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String CompletionDescription
	{
		[Token(Token = "0x60021D5")]
		[Address(RVA = "0x1BCA42C", Offset = "0x1BC642C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021D6")]
		[Address(RVA = "0x1BCA434", Offset = "0x1BC6434", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700086B")]
	[field: Token(Token = "0x40016AE")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String UnlockedIconId
	{
		[Token(Token = "0x60021D7")]
		[Address(RVA = "0x1BCA43C", Offset = "0x1BC643C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021D8")]
		[Address(RVA = "0x1BCA444", Offset = "0x1BC6444", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700086C")]
	[field: Token(Token = "0x40016AF")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String LockedIconId
	{
		[Token(Token = "0x60021D9")]
		[Address(RVA = "0x1BCA44C", Offset = "0x1BC644C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021DA")]
		[Address(RVA = "0x1BCA454", Offset = "0x1BC6454", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700086D")]
	[field: Token(Token = "0x40016B0")]
	[field: FieldOffset(Offset = "0x48")]
	public bool IsHidden
	{
		[Token(Token = "0x60021DB")]
		[Address(RVA = "0x1BCA45C", Offset = "0x1BC645C", Length = "0x8")]
		get;
		[Token(Token = "0x60021DC")]
		[Address(RVA = "0x1BCA464", Offset = "0x1BC6464", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700086E")]
	[field: Token(Token = "0x40016B1")]
	[field: FieldOffset(Offset = "0x50")]
	public unsafe StatThresholds[] StatThresholds
	{
		[Token(Token = "0x60021DD")]
		[Address(RVA = "0x1BCA46C", Offset = "0x1BC646C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60021DE")]
		[Address(RVA = "0x1BCA474", Offset = "0x1BC6474", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
