using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003BB")]
public struct UninstallModCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A9E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000AA0")]
	[FieldOffset(Offset = "0x10")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003BB")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60010EE")]
		[Address(RVA = "0x1B828D8", Offset = "0x1B7E8D8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010EF")]
		[Address(RVA = "0x1B828E0", Offset = "0x1B7E8E0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003BC")]
	[field: Token(Token = "0x4000A9F")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60010F0")]
		[Address(RVA = "0x1B828E8", Offset = "0x1B7E8E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60010F1")]
		[Address(RVA = "0x1B828F0", Offset = "0x1B7E8F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003BD")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60010F2")]
		[Address(RVA = "0x1B828F8", Offset = "0x1B7E8F8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60010F3")]
		[Address(RVA = "0x1B82900", Offset = "0x1B7E900", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003BE")]
	[field: Token(Token = "0x4000AA1")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x60010F4")]
		[Address(RVA = "0x1B82908", Offset = "0x1B7E908", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UninstallModCallbackInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.UninstallModCallbackInfo)+38]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60010F5")]
		[Address(RVA = "0x1B82920", Offset = "0x1B7E920", Length = "0x28")]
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

	[Token(Token = "0x60010F6")]
	[Address(RVA = "0x1B82948", Offset = "0x1B7E948", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60010F7")]
	[Address(RVA = "0x1B82950", Offset = "0x1B7E950", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
