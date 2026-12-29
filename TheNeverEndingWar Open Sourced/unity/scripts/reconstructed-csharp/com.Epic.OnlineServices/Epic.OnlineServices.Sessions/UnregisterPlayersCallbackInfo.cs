using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BE")]
public struct UnregisterPlayersCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40005A8")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40005A9")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700018F")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000922")]
		[Address(RVA = "0x1B60940", Offset = "0x1B5C940", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000923")]
		[Address(RVA = "0x1B60948", Offset = "0x1B5C948", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000190")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000924")]
		[Address(RVA = "0x1B60950", Offset = "0x1B5C950", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000925")]
		[Address(RVA = "0x1B60958", Offset = "0x1B5C958", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000191")]
	[field: Token(Token = "0x40005AA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId[] UnregisteredPlayers
	{
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x1B60960", Offset = "0x1B5C960", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x1B60968", Offset = "0x1B5C968", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000928")]
	[Address(RVA = "0x1B60970", Offset = "0x1B5C970", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000929")]
	[Address(RVA = "0x1B60978", Offset = "0x1B5C978", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
