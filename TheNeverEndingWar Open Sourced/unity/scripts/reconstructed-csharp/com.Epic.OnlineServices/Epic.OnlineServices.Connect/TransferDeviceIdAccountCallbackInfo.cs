using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E2")]
public struct TransferDeviceIdAccountCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001260")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001261")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006F2")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CC8")]
		[Address(RVA = "0x1BB6650", Offset = "0x1BB2650", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CC9")]
		[Address(RVA = "0x1BB6658", Offset = "0x1BB2658", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006F3")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CCA")]
		[Address(RVA = "0x1BB6660", Offset = "0x1BB2660", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CCB")]
		[Address(RVA = "0x1BB6668", Offset = "0x1BB2668", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006F4")]
	[field: Token(Token = "0x4001262")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CCC")]
		[Address(RVA = "0x1BB6670", Offset = "0x1BB2670", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CCD")]
		[Address(RVA = "0x1BB6678", Offset = "0x1BB2678", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001CCE")]
	[Address(RVA = "0x1BB6680", Offset = "0x1BB2680", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001CCF")]
	[Address(RVA = "0x1BB6688", Offset = "0x1BB2688", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
