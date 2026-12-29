using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000263")]
public struct OnUnregisterPlatformUserCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000705")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000706")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000237")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B7F")]
		[Address(RVA = "0x1B69EEC", Offset = "0x1B65EEC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B80")]
		[Address(RVA = "0x1B69EF4", Offset = "0x1B65EF4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000238")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B81")]
		[Address(RVA = "0x1B69EFC", Offset = "0x1B65EFC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B82")]
		[Address(RVA = "0x1B69F04", Offset = "0x1B65F04", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000239")]
	[field: Token(Token = "0x4000707")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String PlatformUserId
	{
		[Token(Token = "0x6000B83")]
		[Address(RVA = "0x1B69F0C", Offset = "0x1B65F0C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000B84")]
		[Address(RVA = "0x1B69F14", Offset = "0x1B65F14", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B85")]
	[Address(RVA = "0x1B69F1C", Offset = "0x1B65F1C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B86")]
	[Address(RVA = "0x1B69F24", Offset = "0x1B65F24", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
