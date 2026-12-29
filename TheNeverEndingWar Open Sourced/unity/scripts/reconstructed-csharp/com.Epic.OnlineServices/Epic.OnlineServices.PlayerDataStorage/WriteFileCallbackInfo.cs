using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000398")]
public struct WriteFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A3E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000A3F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000390")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x600105D")]
		[Address(RVA = "0x1B800A0", Offset = "0x1B7C0A0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600105E")]
		[Address(RVA = "0x1B800A8", Offset = "0x1B7C0A8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000391")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600105F")]
		[Address(RVA = "0x1B800B0", Offset = "0x1B7C0B0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001060")]
		[Address(RVA = "0x1B800B8", Offset = "0x1B7C0B8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000392")]
	[field: Token(Token = "0x4000A40")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001061")]
		[Address(RVA = "0x1B800C0", Offset = "0x1B7C0C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001062")]
		[Address(RVA = "0x1B800C8", Offset = "0x1B7C0C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000393")]
	[field: Token(Token = "0x4000A41")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x6001063")]
		[Address(RVA = "0x1B800D0", Offset = "0x1B7C0D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001064")]
		[Address(RVA = "0x1B800D8", Offset = "0x1B7C0D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001065")]
	[Address(RVA = "0x1B800E0", Offset = "0x1B7C0E0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001066")]
	[Address(RVA = "0x1B800E8", Offset = "0x1B7C0E8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
