using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000391")]
public struct ReadFileCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A1A")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000A1B")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700037F")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001035")]
		[Address(RVA = "0x1B7FCC4", Offset = "0x1B7BCC4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001036")]
		[Address(RVA = "0x1B7FCCC", Offset = "0x1B7BCCC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000380")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001037")]
		[Address(RVA = "0x1B7FCD4", Offset = "0x1B7BCD4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001038")]
		[Address(RVA = "0x1B7FCDC", Offset = "0x1B7BCDC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000381")]
	[field: Token(Token = "0x4000A1C")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001039")]
		[Address(RVA = "0x1B7FCE4", Offset = "0x1B7BCE4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600103A")]
		[Address(RVA = "0x1B7FCEC", Offset = "0x1B7BCEC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000382")]
	[field: Token(Token = "0x4000A1D")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Filename
	{
		[Token(Token = "0x600103B")]
		[Address(RVA = "0x1B7FCF4", Offset = "0x1B7BCF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600103C")]
		[Address(RVA = "0x1B7FCFC", Offset = "0x1B7BCFC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600103D")]
	[Address(RVA = "0x1B7FD04", Offset = "0x1B7BD04", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600103E")]
	[Address(RVA = "0x1B7FD0C", Offset = "0x1B7BD0C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
