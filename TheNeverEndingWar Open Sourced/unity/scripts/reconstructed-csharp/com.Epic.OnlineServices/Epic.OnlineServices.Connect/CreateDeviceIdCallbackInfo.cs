using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x200068D")]
public struct CreateDeviceIdCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40011D3")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40011D4")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006A4")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B96")]
		[Address(RVA = "0x1BB1178", Offset = "0x1BAD178", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B97")]
		[Address(RVA = "0x1BB1180", Offset = "0x1BAD180", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006A5")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001B98")]
		[Address(RVA = "0x1BB1188", Offset = "0x1BAD188", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001B99")]
		[Address(RVA = "0x1BB1190", Offset = "0x1BAD190", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001B9A")]
	[Address(RVA = "0x1BB1198", Offset = "0x1BAD198", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001B9B")]
	[Address(RVA = "0x1BB11A0", Offset = "0x1BAD1A0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
