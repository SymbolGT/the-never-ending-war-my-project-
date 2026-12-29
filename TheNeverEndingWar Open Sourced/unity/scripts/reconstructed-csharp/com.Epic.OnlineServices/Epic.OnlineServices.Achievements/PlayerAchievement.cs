using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000844")]
public struct PlayerAchievement
{
	[Token(Token = "0x17000896")]
	[field: Token(Token = "0x4001704")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String AchievementId
	{
		[Token(Token = "0x6002267")]
		[Address(RVA = "0x1BCC34C", Offset = "0x1BC834C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002268")]
		[Address(RVA = "0x1BCC354", Offset = "0x1BC8354", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000897")]
	[field: Token(Token = "0x4001705")]
	[field: FieldOffset(Offset = "0x8")]
	public double Progress
	{
		[Token(Token = "0x6002269")]
		[Address(RVA = "0x1BCC35C", Offset = "0x1BC835C", Length = "0x8")]
		get;
		[Token(Token = "0x600226A")]
		[Address(RVA = "0x1BCC364", Offset = "0x1BC8364", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000898")]
	[field: Token(Token = "0x4001706")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe DateTimeOffset? UnlockTime
	{
		[CompilerGenerated]
		[Token(Token = "0x600226B")]
		[Address(RVA = "0x1BCC36C", Offset = "0x1BC836C", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Achievements.PlayerAchievement)+20]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600226C")]
		[Address(RVA = "0x1BCC380", Offset = "0x1BC8380", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x17000899")]
	[field: Token(Token = "0x4001707")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe PlayerStatInfo[] StatInfo
	{
		[Token(Token = "0x600226D")]
		[Address(RVA = "0x1BCC394", Offset = "0x1BC8394", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600226E")]
		[Address(RVA = "0x1BCC39C", Offset = "0x1BC839C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700089A")]
	[field: Token(Token = "0x4001708")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x600226F")]
		[Address(RVA = "0x1BCC3A4", Offset = "0x1BC83A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002270")]
		[Address(RVA = "0x1BCC3AC", Offset = "0x1BC83AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700089B")]
	[field: Token(Token = "0x4001709")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String Description
	{
		[Token(Token = "0x6002271")]
		[Address(RVA = "0x1BCC3B4", Offset = "0x1BC83B4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002272")]
		[Address(RVA = "0x1BCC3BC", Offset = "0x1BC83BC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700089C")]
	[field: Token(Token = "0x400170A")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String IconURL
	{
		[Token(Token = "0x6002273")]
		[Address(RVA = "0x1BCC3C4", Offset = "0x1BC83C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002274")]
		[Address(RVA = "0x1BCC3CC", Offset = "0x1BC83CC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700089D")]
	[field: Token(Token = "0x400170B")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Utf8String FlavorText
	{
		[Token(Token = "0x6002275")]
		[Address(RVA = "0x1BCC3D4", Offset = "0x1BC83D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002276")]
		[Address(RVA = "0x1BCC3DC", Offset = "0x1BC83DC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
