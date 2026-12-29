using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200083D")]
public struct OnQueryPlayerAchievementsCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40016F3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40016F4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700088B")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002245")]
		[Address(RVA = "0x1BCBCCC", Offset = "0x1BC7CCC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002246")]
		[Address(RVA = "0x1BCBCD4", Offset = "0x1BC7CD4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700088C")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002247")]
		[Address(RVA = "0x1BCBCDC", Offset = "0x1BC7CDC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002248")]
		[Address(RVA = "0x1BCBCE4", Offset = "0x1BC7CE4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700088D")]
	[field: Token(Token = "0x40016F5")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6002249")]
		[Address(RVA = "0x1BCBCEC", Offset = "0x1BC7CEC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600224A")]
		[Address(RVA = "0x1BCBCF4", Offset = "0x1BC7CF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700088E")]
	[field: Token(Token = "0x40016F6")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600224B")]
		[Address(RVA = "0x1BCBCFC", Offset = "0x1BC7CFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600224C")]
		[Address(RVA = "0x1BCBD04", Offset = "0x1BC7D04", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600224D")]
	[Address(RVA = "0x1BCBD0C", Offset = "0x1BC7D0C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600224E")]
	[Address(RVA = "0x1BCBD14", Offset = "0x1BC7D14", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
