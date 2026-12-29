using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082E")]
public struct OnAchievementsUnlockedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40016DD")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700087C")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002209")]
		[Address(RVA = "0x1BCADB8", Offset = "0x1BC6DB8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600220A")]
		[Address(RVA = "0x1BCADC0", Offset = "0x1BC6DC0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700087D")]
	[field: Token(Token = "0x40016DE")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId UserId
	{
		[Token(Token = "0x600220B")]
		[Address(RVA = "0x1BCADC8", Offset = "0x1BC6DC8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600220C")]
		[Address(RVA = "0x1BCADD0", Offset = "0x1BC6DD0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700087E")]
	[field: Token(Token = "0x40016DF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String[] AchievementIds
	{
		[Token(Token = "0x600220D")]
		[Address(RVA = "0x1BCADD8", Offset = "0x1BC6DD8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600220E")]
		[Address(RVA = "0x1BCADE0", Offset = "0x1BC6DE0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600220F")]
	[Address(RVA = "0x1BCADE8", Offset = "0x1BC6DE8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002210")]
	[Address(RVA = "0x1BCADF0", Offset = "0x1BC6DF0", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
