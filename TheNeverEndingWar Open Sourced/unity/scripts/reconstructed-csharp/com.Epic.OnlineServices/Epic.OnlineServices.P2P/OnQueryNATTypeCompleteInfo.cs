using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200088E")]
public struct OnQueryNATTypeCompleteInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40017EB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40017EC")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170008E9")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002383")]
		[Address(RVA = "0x1BD1A04", Offset = "0x1BCDA04", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002384")]
		[Address(RVA = "0x1BD1A0C", Offset = "0x1BCDA0C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170008EA")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002385")]
		[Address(RVA = "0x1BD1A14", Offset = "0x1BCDA14", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002386")]
		[Address(RVA = "0x1BD1A1C", Offset = "0x1BCDA1C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170008EB")]
	[field: Token(Token = "0x40017ED")]
	[field: FieldOffset(Offset = "0x10")]
	public NATType NATType
	{
		[Token(Token = "0x6002387")]
		[Address(RVA = "0x1BD1A24", Offset = "0x1BCDA24", Length = "0x8")]
		get;
		[Token(Token = "0x6002388")]
		[Address(RVA = "0x1BD1A2C", Offset = "0x1BCDA2C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6002389")]
	[Address(RVA = "0x1BD1A34", Offset = "0x1BCDA34", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600238A")]
	[Address(RVA = "0x1BD1A3C", Offset = "0x1BCDA3C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
