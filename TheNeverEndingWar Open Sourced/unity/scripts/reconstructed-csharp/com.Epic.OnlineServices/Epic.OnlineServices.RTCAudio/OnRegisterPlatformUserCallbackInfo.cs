using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000254")]
public struct OnRegisterPlatformUserCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006F0")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40006F1")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000228")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B43")]
		[Address(RVA = "0x1B68DF4", Offset = "0x1B64DF4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B44")]
		[Address(RVA = "0x1B68DFC", Offset = "0x1B64DFC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000229")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B45")]
		[Address(RVA = "0x1B68E04", Offset = "0x1B64E04", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B46")]
		[Address(RVA = "0x1B68E0C", Offset = "0x1B64E0C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700022A")]
	[field: Token(Token = "0x40006F2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String PlatformUserId
	{
		[Token(Token = "0x6000B47")]
		[Address(RVA = "0x1B68E14", Offset = "0x1B64E14", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000B48")]
		[Address(RVA = "0x1B68E1C", Offset = "0x1B64E1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B49")]
	[Address(RVA = "0x1B68E24", Offset = "0x1B64E24", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B4A")]
	[Address(RVA = "0x1B68E2C", Offset = "0x1B64E2C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
