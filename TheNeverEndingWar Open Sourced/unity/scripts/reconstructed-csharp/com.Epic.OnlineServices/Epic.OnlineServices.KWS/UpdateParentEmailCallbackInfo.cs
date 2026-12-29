using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000546")]
public struct UpdateParentEmailCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000E65")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000E66")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000541")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600169A")]
		[Address(RVA = "0x1B9B478", Offset = "0x1B97478", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600169B")]
		[Address(RVA = "0x1B9B480", Offset = "0x1B97480", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000542")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600169C")]
		[Address(RVA = "0x1B9B488", Offset = "0x1B97488", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600169D")]
		[Address(RVA = "0x1B9B490", Offset = "0x1B97490", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000543")]
	[field: Token(Token = "0x4000E67")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600169E")]
		[Address(RVA = "0x1B9B498", Offset = "0x1B97498", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600169F")]
		[Address(RVA = "0x1B9B4A0", Offset = "0x1B974A0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60016A0")]
	[Address(RVA = "0x1B9B4A8", Offset = "0x1B974A8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60016A1")]
	[Address(RVA = "0x1B9B4B0", Offset = "0x1B974B0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
