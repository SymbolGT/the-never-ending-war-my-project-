using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000667")]
public struct RejectRequestToJoinCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400114E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400114F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000672")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001AF2")]
		[Address(RVA = "0x1BAE448", Offset = "0x1BAA448", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001AF3")]
		[Address(RVA = "0x1BAE450", Offset = "0x1BAA450", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000673")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001AF4")]
		[Address(RVA = "0x1BAE458", Offset = "0x1BAA458", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001AF5")]
		[Address(RVA = "0x1BAE460", Offset = "0x1BAA460", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000674")]
	[field: Token(Token = "0x4001150")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001AF6")]
		[Address(RVA = "0x1BAE468", Offset = "0x1BAA468", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AF7")]
		[Address(RVA = "0x1BAE470", Offset = "0x1BAA470", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000675")]
	[field: Token(Token = "0x4001151")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001AF8")]
		[Address(RVA = "0x1BAE478", Offset = "0x1BAA478", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001AF9")]
		[Address(RVA = "0x1BAE480", Offset = "0x1BAA480", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001AFA")]
	[Address(RVA = "0x1BAE488", Offset = "0x1BAA488", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001AFB")]
	[Address(RVA = "0x1BAE490", Offset = "0x1BAA490", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
