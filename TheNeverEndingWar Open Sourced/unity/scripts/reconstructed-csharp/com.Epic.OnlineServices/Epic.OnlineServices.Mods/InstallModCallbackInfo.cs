using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003A5")]
public struct InstallModCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000A70")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000A72")]
	[FieldOffset(Offset = "0x10")]
	private object ClientData__BackingField;

	[Token(Token = "0x170003A8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001099")]
		[Address(RVA = "0x1B80750", Offset = "0x1B7C750", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600109A")]
		[Address(RVA = "0x1B80758", Offset = "0x1B7C758", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170003A9")]
	[field: Token(Token = "0x4000A71")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x600109B")]
		[Address(RVA = "0x1B80760", Offset = "0x1B7C760", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600109C")]
		[Address(RVA = "0x1B80768", Offset = "0x1B7C768", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003AA")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600109D")]
		[Address(RVA = "0x1B80770", Offset = "0x1B7C770", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600109E")]
		[Address(RVA = "0x1B80778", Offset = "0x1B7C778", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003AB")]
	[field: Token(Token = "0x4000A73")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ModIdentifier? Mod
	{
		[CompilerGenerated]
		[Token(Token = "0x600109F")]
		[Address(RVA = "0x1B80780", Offset = "0x1B7C780", Length = "0x18")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.InstallModCallbackInfo)+28]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Mods.InstallModCallbackInfo)+38]
			_ = 0;
			return (ModIdentifier?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60010A0")]
		[Address(RVA = "0x1B80798", Offset = "0x1B7C798", Length = "0x28")]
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

	[Token(Token = "0x60010A1")]
	[Address(RVA = "0x1B807C0", Offset = "0x1B7C7C0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60010A2")]
	[Address(RVA = "0x1B807C8", Offset = "0x1B7C7C8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
