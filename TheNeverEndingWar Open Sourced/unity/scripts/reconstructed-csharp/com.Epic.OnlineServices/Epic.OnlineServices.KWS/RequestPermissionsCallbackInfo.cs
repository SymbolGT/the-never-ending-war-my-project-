using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000542")]
public struct RequestPermissionsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000E59")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000E5A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700053B")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600168A")]
		[Address(RVA = "0x1B9B22C", Offset = "0x1B9722C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600168B")]
		[Address(RVA = "0x1B9B234", Offset = "0x1B97234", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700053C")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600168C")]
		[Address(RVA = "0x1B9B23C", Offset = "0x1B9723C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600168D")]
		[Address(RVA = "0x1B9B244", Offset = "0x1B97244", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700053D")]
	[field: Token(Token = "0x4000E5B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600168E")]
		[Address(RVA = "0x1B9B24C", Offset = "0x1B9724C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600168F")]
		[Address(RVA = "0x1B9B254", Offset = "0x1B97254", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001690")]
	[Address(RVA = "0x1B9B25C", Offset = "0x1B9725C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001691")]
	[Address(RVA = "0x1B9B264", Offset = "0x1B97264", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
