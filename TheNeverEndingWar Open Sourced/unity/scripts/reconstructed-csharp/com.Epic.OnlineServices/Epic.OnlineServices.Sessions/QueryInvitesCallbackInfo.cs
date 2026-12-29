using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000168")]
public struct QueryInvitesCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400049D")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400049E")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000134")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60007D7")]
		[Address(RVA = "0x1B5AB48", Offset = "0x1B56B48", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x1B5AB50", Offset = "0x1B56B50", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000135")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x1B5AB58", Offset = "0x1B56B58", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x1B5AB60", Offset = "0x1B56B60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000136")]
	[field: Token(Token = "0x400049F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60007DB")]
		[Address(RVA = "0x1B5AB68", Offset = "0x1B56B68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x1B5AB70", Offset = "0x1B56B70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1B5AB78", Offset = "0x1B56B78", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x1B5AB80", Offset = "0x1B56B80", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
