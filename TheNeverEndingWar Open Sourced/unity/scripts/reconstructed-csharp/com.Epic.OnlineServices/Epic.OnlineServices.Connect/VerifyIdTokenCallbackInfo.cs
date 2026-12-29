using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006EC")]
public struct VerifyIdTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400127B")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400127C")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000700")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CEE")]
		[Address(RVA = "0x1BB6BE8", Offset = "0x1BB2BE8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CEF")]
		[Address(RVA = "0x1BB6BF0", Offset = "0x1BB2BF0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000701")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CF0")]
		[Address(RVA = "0x1BB6BF8", Offset = "0x1BB2BF8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CF1")]
		[Address(RVA = "0x1BB6C00", Offset = "0x1BB2C00", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000702")]
	[field: Token(Token = "0x400127D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId ProductUserId
	{
		[Token(Token = "0x6001CF2")]
		[Address(RVA = "0x1BB6C08", Offset = "0x1BB2C08", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CF3")]
		[Address(RVA = "0x1BB6C10", Offset = "0x1BB2C10", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000703")]
	[field: Token(Token = "0x400127E")]
	[field: FieldOffset(Offset = "0x18")]
	public bool IsAccountInfoPresent
	{
		[Token(Token = "0x6001CF4")]
		[Address(RVA = "0x1BB6C18", Offset = "0x1BB2C18", Length = "0x8")]
		get;
		[Token(Token = "0x6001CF5")]
		[Address(RVA = "0x1BB6C20", Offset = "0x1BB2C20", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000704")]
	[field: Token(Token = "0x400127F")]
	[field: FieldOffset(Offset = "0x1C")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001CF6")]
		[Address(RVA = "0x1BB6C28", Offset = "0x1BB2C28", Length = "0x8")]
		get;
		[Token(Token = "0x6001CF7")]
		[Address(RVA = "0x1BB6C30", Offset = "0x1BB2C30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000705")]
	[field: Token(Token = "0x4001280")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String AccountId
	{
		[Token(Token = "0x6001CF8")]
		[Address(RVA = "0x1BB6C38", Offset = "0x1BB2C38", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CF9")]
		[Address(RVA = "0x1BB6C40", Offset = "0x1BB2C40", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000706")]
	[field: Token(Token = "0x4001281")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String Platform
	{
		[Token(Token = "0x6001CFA")]
		[Address(RVA = "0x1BB6C48", Offset = "0x1BB2C48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CFB")]
		[Address(RVA = "0x1BB6C50", Offset = "0x1BB2C50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000707")]
	[field: Token(Token = "0x4001282")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String DeviceType
	{
		[Token(Token = "0x6001CFC")]
		[Address(RVA = "0x1BB6C58", Offset = "0x1BB2C58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CFD")]
		[Address(RVA = "0x1BB6C60", Offset = "0x1BB2C60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000708")]
	[field: Token(Token = "0x4001283")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String ClientId
	{
		[Token(Token = "0x6001CFE")]
		[Address(RVA = "0x1BB6C68", Offset = "0x1BB2C68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CFF")]
		[Address(RVA = "0x1BB6C70", Offset = "0x1BB2C70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000709")]
	[field: Token(Token = "0x4001284")]
	[field: FieldOffset(Offset = "0x40")]
	public unsafe Utf8String ProductId
	{
		[Token(Token = "0x6001D00")]
		[Address(RVA = "0x1BB6C78", Offset = "0x1BB2C78", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D01")]
		[Address(RVA = "0x1BB6C80", Offset = "0x1BB2C80", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700070A")]
	[field: Token(Token = "0x4001285")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Utf8String SandboxId
	{
		[Token(Token = "0x6001D02")]
		[Address(RVA = "0x1BB6C88", Offset = "0x1BB2C88", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D03")]
		[Address(RVA = "0x1BB6C90", Offset = "0x1BB2C90", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700070B")]
	[field: Token(Token = "0x4001286")]
	[field: FieldOffset(Offset = "0x50")]
	public unsafe Utf8String DeploymentId
	{
		[Token(Token = "0x6001D04")]
		[Address(RVA = "0x1BB6C98", Offset = "0x1BB2C98", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001D05")]
		[Address(RVA = "0x1BB6CA0", Offset = "0x1BB2CA0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001D06")]
	[Address(RVA = "0x1BB6CA8", Offset = "0x1BB2CA8", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001D07")]
	[Address(RVA = "0x1BB6CB0", Offset = "0x1BB2CB0", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
