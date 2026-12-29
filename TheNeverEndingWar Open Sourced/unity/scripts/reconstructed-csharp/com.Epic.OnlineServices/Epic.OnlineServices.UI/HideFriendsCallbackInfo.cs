using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000067")]
public struct HideFriendsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400020D")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400020E")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000051")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1B4AA9C", Offset = "0x1B46A9C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x1B4AAA4", Offset = "0x1B46AA4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000052")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x1B4AAAC", Offset = "0x1B46AAC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x1B4AAB4", Offset = "0x1B46AB4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000053")]
	[field: Token(Token = "0x400020F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x1B4AABC", Offset = "0x1B46ABC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x1B4AAC4", Offset = "0x1B46AC4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000447")]
	[Address(RVA = "0x1B4AACC", Offset = "0x1B46ACC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000448")]
	[Address(RVA = "0x1B4AAD4", Offset = "0x1B46AD4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
