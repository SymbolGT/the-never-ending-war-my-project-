using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000833")]
public struct OnAchievementsUnlockedCallbackV2Info : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40016E5")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000881")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600221D")]
		[Address(RVA = "0x1BCB2C8", Offset = "0x1BC72C8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600221E")]
		[Address(RVA = "0x1BCB2D0", Offset = "0x1BC72D0", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000882")]
	[field: Token(Token = "0x40016E6")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId UserId
	{
		[Token(Token = "0x600221F")]
		[Address(RVA = "0x1BCB2D8", Offset = "0x1BC72D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002220")]
		[Address(RVA = "0x1BCB2E0", Offset = "0x1BC72E0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000883")]
	[field: Token(Token = "0x40016E7")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String AchievementId
	{
		[Token(Token = "0x6002221")]
		[Address(RVA = "0x1BCB2E8", Offset = "0x1BC72E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002222")]
		[Address(RVA = "0x1BCB2F0", Offset = "0x1BC72F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000884")]
	[field: Token(Token = "0x40016E8")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe DateTimeOffset? UnlockTime
	{
		[CompilerGenerated]
		[Token(Token = "0x6002223")]
		[Address(RVA = "0x1BCB2F8", Offset = "0x1BC72F8", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Achievements.OnAchievementsUnlockedCallbackV2Info)+28]
			_ = 0;
			return (DateTimeOffset?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002224")]
		[Address(RVA = "0x1BCB30C", Offset = "0x1BC730C", Length = "0x14")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<System.DateTimeOffset>)+10]
			_ = 0;
			field = value;
		}
	}

	[Token(Token = "0x6002225")]
	[Address(RVA = "0x1BCB320", Offset = "0x1BC7320", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002226")]
	[Address(RVA = "0x1BCB328", Offset = "0x1BC7328", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
