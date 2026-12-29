using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006DA")]
public struct QueryExternalAccountMappingsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001244")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001245")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006E4")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CA4")]
		[Address(RVA = "0x1BB6174", Offset = "0x1BB2174", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CA5")]
		[Address(RVA = "0x1BB617C", Offset = "0x1BB217C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006E5")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CA6")]
		[Address(RVA = "0x1BB6184", Offset = "0x1BB2184", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CA7")]
		[Address(RVA = "0x1BB618C", Offset = "0x1BB218C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006E6")]
	[field: Token(Token = "0x4001246")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CA8")]
		[Address(RVA = "0x1BB6194", Offset = "0x1BB2194", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CA9")]
		[Address(RVA = "0x1BB619C", Offset = "0x1BB219C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001CAA")]
	[Address(RVA = "0x1BB61A4", Offset = "0x1BB21A4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001CAB")]
	[Address(RVA = "0x1BB61AC", Offset = "0x1BB21AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
