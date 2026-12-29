using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000691")]
public struct CreateUserCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40011DA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40011DB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006A8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BA2")]
		[Address(RVA = "0x1BB133C", Offset = "0x1BAD33C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BA3")]
		[Address(RVA = "0x1BB1344", Offset = "0x1BAD344", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006A9")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BA4")]
		[Address(RVA = "0x1BB134C", Offset = "0x1BAD34C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BA5")]
		[Address(RVA = "0x1BB1354", Offset = "0x1BAD354", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006AA")]
	[field: Token(Token = "0x40011DC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BA6")]
		[Address(RVA = "0x1BB135C", Offset = "0x1BAD35C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BA7")]
		[Address(RVA = "0x1BB1364", Offset = "0x1BAD364", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001BA8")]
	[Address(RVA = "0x1BB136C", Offset = "0x1BAD36C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001BA9")]
	[Address(RVA = "0x1BB1374", Offset = "0x1BAD374", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
