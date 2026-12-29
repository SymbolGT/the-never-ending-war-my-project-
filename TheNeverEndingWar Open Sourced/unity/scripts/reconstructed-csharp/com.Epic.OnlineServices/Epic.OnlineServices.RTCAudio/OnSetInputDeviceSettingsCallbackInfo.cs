using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x2000259")]
public struct OnSetInputDeviceSettingsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006F7")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40006F8")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700022D")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B57")]
		[Address(RVA = "0x1B6939C", Offset = "0x1B6539C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B58")]
		[Address(RVA = "0x1B693A4", Offset = "0x1B653A4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700022E")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B59")]
		[Address(RVA = "0x1B693AC", Offset = "0x1B653AC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B5A")]
		[Address(RVA = "0x1B693B4", Offset = "0x1B653B4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700022F")]
	[field: Token(Token = "0x40006F9")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RealDeviceId
	{
		[Token(Token = "0x6000B5B")]
		[Address(RVA = "0x1B693BC", Offset = "0x1B653BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000B5C")]
		[Address(RVA = "0x1B693C4", Offset = "0x1B653C4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B5D")]
	[Address(RVA = "0x1B693CC", Offset = "0x1B653CC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B5E")]
	[Address(RVA = "0x1B693D4", Offset = "0x1B653D4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
