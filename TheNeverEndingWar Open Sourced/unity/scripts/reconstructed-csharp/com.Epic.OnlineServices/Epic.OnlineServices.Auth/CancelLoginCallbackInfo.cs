using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007C0")]
public struct CancelLoginCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40015A8")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40015A9")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170007F8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002053")]
		[Address(RVA = "0x1BC422C", Offset = "0x1BC022C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002054")]
		[Address(RVA = "0x1BC4234", Offset = "0x1BC0234", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170007F9")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002055")]
		[Address(RVA = "0x1BC423C", Offset = "0x1BC023C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002056")]
		[Address(RVA = "0x1BC4244", Offset = "0x1BC0244", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6002057")]
	[Address(RVA = "0x1BC424C", Offset = "0x1BC024C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002058")]
	[Address(RVA = "0x1BC4254", Offset = "0x1BC0254", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
