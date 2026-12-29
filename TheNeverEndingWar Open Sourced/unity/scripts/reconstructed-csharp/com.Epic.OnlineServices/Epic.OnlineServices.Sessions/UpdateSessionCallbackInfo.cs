using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001C2")]
public struct UpdateSessionCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40005B5")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40005B6")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000195")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000932")]
		[Address(RVA = "0x1B60AFC", Offset = "0x1B5CAFC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x1B60B04", Offset = "0x1B5CB04", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000196")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000934")]
		[Address(RVA = "0x1B60B0C", Offset = "0x1B5CB0C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x1B60B14", Offset = "0x1B5CB14", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000197")]
	[field: Token(Token = "0x40005B7")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String SessionName
	{
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x1B60B1C", Offset = "0x1B5CB1C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x1B60B24", Offset = "0x1B5CB24", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000198")]
	[field: Token(Token = "0x40005B8")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String SessionId
	{
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x1B60B2C", Offset = "0x1B5CB2C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x1B60B34", Offset = "0x1B5CB34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600093A")]
	[Address(RVA = "0x1B60B3C", Offset = "0x1B5CB3C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x1B60B44", Offset = "0x1B5CB44", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
