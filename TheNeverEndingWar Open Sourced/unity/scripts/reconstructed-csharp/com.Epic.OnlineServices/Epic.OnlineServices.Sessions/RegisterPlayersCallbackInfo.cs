using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200016C")]
public struct RegisterPlayersCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40004A6")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40004A7")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000139")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x1B5AD60", Offset = "0x1B56D60", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x1B5AD68", Offset = "0x1B56D68", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700013A")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60007E7")]
		[Address(RVA = "0x1B5AD70", Offset = "0x1B56D70", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007E8")]
		[Address(RVA = "0x1B5AD78", Offset = "0x1B56D78", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700013B")]
	[field: Token(Token = "0x40004A8")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId[] RegisteredPlayers
	{
		[Token(Token = "0x60007E9")]
		[Address(RVA = "0x1B5AD80", Offset = "0x1B56D80", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007EA")]
		[Address(RVA = "0x1B5AD88", Offset = "0x1B56D88", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700013C")]
	[field: Token(Token = "0x40004A9")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId[] SanctionedPlayers
	{
		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x1B5AD90", Offset = "0x1B56D90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007EC")]
		[Address(RVA = "0x1B5AD98", Offset = "0x1B56D98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60007ED")]
	[Address(RVA = "0x1B5ADA0", Offset = "0x1B56DA0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60007EE")]
	[Address(RVA = "0x1B5ADA8", Offset = "0x1B56DA8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
