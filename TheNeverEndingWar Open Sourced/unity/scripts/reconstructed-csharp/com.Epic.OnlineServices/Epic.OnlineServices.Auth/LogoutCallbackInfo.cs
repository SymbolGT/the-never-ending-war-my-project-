using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007DD")]
public struct LogoutCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001606")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001607")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000820")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60020BE")]
		[Address(RVA = "0x1BC4F1C", Offset = "0x1BC0F1C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60020BF")]
		[Address(RVA = "0x1BC4F24", Offset = "0x1BC0F24", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000821")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60020C0")]
		[Address(RVA = "0x1BC4F2C", Offset = "0x1BC0F2C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60020C1")]
		[Address(RVA = "0x1BC4F34", Offset = "0x1BC0F34", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000822")]
	[field: Token(Token = "0x4001608")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60020C2")]
		[Address(RVA = "0x1BC4F3C", Offset = "0x1BC0F3C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60020C3")]
		[Address(RVA = "0x1BC4F44", Offset = "0x1BC0F44", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60020C4")]
	[Address(RVA = "0x1BC4F4C", Offset = "0x1BC0F4C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60020C5")]
	[Address(RVA = "0x1BC4F54", Offset = "0x1BC0F54", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
