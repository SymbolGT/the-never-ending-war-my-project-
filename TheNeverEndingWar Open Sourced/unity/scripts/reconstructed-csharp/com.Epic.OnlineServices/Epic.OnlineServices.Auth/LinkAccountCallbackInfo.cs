using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D0")]
public struct LinkAccountCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40015C8")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40015C9")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000807")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002082")]
		[Address(RVA = "0x1BC4804", Offset = "0x1BC0804", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002083")]
		[Address(RVA = "0x1BC480C", Offset = "0x1BC080C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000808")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002084")]
		[Address(RVA = "0x1BC4814", Offset = "0x1BC0814", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002085")]
		[Address(RVA = "0x1BC481C", Offset = "0x1BC081C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000809")]
	[field: Token(Token = "0x40015CA")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6002086")]
		[Address(RVA = "0x1BC4824", Offset = "0x1BC0824", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002087")]
		[Address(RVA = "0x1BC482C", Offset = "0x1BC082C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700080A")]
	[field: Token(Token = "0x40015CB")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe PinGrantInfo? PinGrantInfo
	{
		[CompilerGenerated]
		[Token(Token = "0x6002088")]
		[Address(RVA = "0x1BC4834", Offset = "0x1BC0834", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LinkAccountCallbackInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LinkAccountCallbackInfo)+38]
			_ = 0;
			return (PinGrantInfo?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002089")]
		[Address(RVA = "0x1BC484C", Offset = "0x1BC084C", Length = "0x28")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.PinGrantInfo>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.PinGrantInfo>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700080B")]
	[field: Token(Token = "0x40015CC")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe EpicAccountId SelectedAccountId_DEPRECATED
	{
		[Token(Token = "0x600208A")]
		[Address(RVA = "0x1BC4874", Offset = "0x1BC0874", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600208B")]
		[Address(RVA = "0x1BC487C", Offset = "0x1BC087C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600208C")]
	[Address(RVA = "0x1BC4884", Offset = "0x1BC0884", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600208D")]
	[Address(RVA = "0x1BC488C", Offset = "0x1BC088C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
