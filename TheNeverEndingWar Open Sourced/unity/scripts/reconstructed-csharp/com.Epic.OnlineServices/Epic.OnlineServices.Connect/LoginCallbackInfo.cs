using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A9")]
public struct LoginCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001219")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400121A")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006C6")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BF6")]
		[Address(RVA = "0x1BB2020", Offset = "0x1BAE020", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BF7")]
		[Address(RVA = "0x1BB2028", Offset = "0x1BAE028", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006C7")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BF8")]
		[Address(RVA = "0x1BB2030", Offset = "0x1BAE030", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BF9")]
		[Address(RVA = "0x1BB2038", Offset = "0x1BAE038", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006C8")]
	[field: Token(Token = "0x400121B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BFA")]
		[Address(RVA = "0x1BB2040", Offset = "0x1BAE040", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BFB")]
		[Address(RVA = "0x1BB2048", Offset = "0x1BAE048", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006C9")]
	[field: Token(Token = "0x400121C")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ContinuanceToken ContinuanceToken
	{
		[Token(Token = "0x6001BFC")]
		[Address(RVA = "0x1BB2050", Offset = "0x1BAE050", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BFD")]
		[Address(RVA = "0x1BB2058", Offset = "0x1BAE058", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001BFE")]
	[Address(RVA = "0x1BB2060", Offset = "0x1BAE060", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001BFF")]
	[Address(RVA = "0x1BB2068", Offset = "0x1BAE068", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
