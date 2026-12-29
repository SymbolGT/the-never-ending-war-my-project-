using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x200034B")]
public struct SetPresenceCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400098C")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400098D")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700033F")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F2A")]
		[Address(RVA = "0x1B7A528", Offset = "0x1B76528", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0x1B7A530", Offset = "0x1B76530", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000340")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F2C")]
		[Address(RVA = "0x1B7A538", Offset = "0x1B76538", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0x1B7A540", Offset = "0x1B76540", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000341")]
	[field: Token(Token = "0x400098E")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x1B7A548", Offset = "0x1B76548", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000F2F")]
		[Address(RVA = "0x1B7A550", Offset = "0x1B76550", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000342")]
	[field: Token(Token = "0x400098F")]
	[field: FieldOffset(Offset = "0x18")]
	public Result RichPresenceResultCode
	{
		[Token(Token = "0x6000F30")]
		[Address(RVA = "0x1B7A558", Offset = "0x1B76558", Length = "0x8")]
		get;
		[Token(Token = "0x6000F31")]
		[Address(RVA = "0x1B7A560", Offset = "0x1B76560", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000F32")]
	[Address(RVA = "0x1B7A568", Offset = "0x1B76568", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000F33")]
	[Address(RVA = "0x1B7A570", Offset = "0x1B76570", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
