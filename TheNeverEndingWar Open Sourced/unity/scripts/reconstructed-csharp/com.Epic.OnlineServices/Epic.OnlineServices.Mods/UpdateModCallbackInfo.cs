using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BF")]
public struct UpdateModCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000AAB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000AAD")]
	[FieldOffset(Offset = "0x10")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003C2")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001100")]
		[Address(RVA = "0x1B82B54", Offset = "0x1B7EB54", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001101")]
		[Address(RVA = "0x1B82B5C", Offset = "0x1B7EB5C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003C3")]
	[field: Token(Token = "0x4000AAC")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6001102")]
		[Address(RVA = "0x1B82B64", Offset = "0x1B7EB64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001103")]
		[Address(RVA = "0x1B82B6C", Offset = "0x1B7EB6C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003C4")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001104")]
		[Address(RVA = "0x1B82B74", Offset = "0x1B7EB74", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001105")]
		[Address(RVA = "0x1B82B7C", Offset = "0x1B7EB7C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003C5")]
	[field: Token(Token = "0x4000AAE")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x6001106")]
		[Address(RVA = "0x1B82B84", Offset = "0x1B7EB84", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UpdateModCallbackInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UpdateModCallbackInfo)+38]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001107")]
		[Address(RVA = "0x1B82B9C", Offset = "0x1B7EB9C", Length = "0x28")]
		set
		{
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Mods.ModIdentifier>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Mods.ModIdentifier>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001108")]
	[Address(RVA = "0x1B82BC4", Offset = "0x1B7EBC4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001109")]
	[Address(RVA = "0x1B82BCC", Offset = "0x1B7EBCC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
