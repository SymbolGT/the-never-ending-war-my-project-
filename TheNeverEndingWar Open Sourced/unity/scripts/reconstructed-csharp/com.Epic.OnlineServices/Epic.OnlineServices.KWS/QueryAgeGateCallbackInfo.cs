using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200053A")]
public struct QueryAgeGateCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000E3F")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000E40")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700052D")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001666")]
		[Address(RVA = "0x1B9AE00", Offset = "0x1B96E00", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001667")]
		[Address(RVA = "0x1B9AE08", Offset = "0x1B96E08", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700052E")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001668")]
		[Address(RVA = "0x1B9AE10", Offset = "0x1B96E10", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001669")]
		[Address(RVA = "0x1B9AE18", Offset = "0x1B96E18", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700052F")]
	[field: Token(Token = "0x4000E41")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String CountryCode
	{
		[Token(Token = "0x600166A")]
		[Address(RVA = "0x1B9AE20", Offset = "0x1B96E20", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600166B")]
		[Address(RVA = "0x1B9AE28", Offset = "0x1B96E28", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000530")]
	[field: Token(Token = "0x4000E42")]
	[field: FieldOffset(Offset = "0x18")]
	public uint AgeOfConsent
	{
		[Token(Token = "0x600166C")]
		[Address(RVA = "0x1B9AE30", Offset = "0x1B96E30", Length = "0x8")]
		get;
		[Token(Token = "0x600166D")]
		[Address(RVA = "0x1B9AE38", Offset = "0x1B96E38", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600166E")]
	[Address(RVA = "0x1B9AE40", Offset = "0x1B96E40", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600166F")]
	[Address(RVA = "0x1B9AE48", Offset = "0x1B96E48", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
