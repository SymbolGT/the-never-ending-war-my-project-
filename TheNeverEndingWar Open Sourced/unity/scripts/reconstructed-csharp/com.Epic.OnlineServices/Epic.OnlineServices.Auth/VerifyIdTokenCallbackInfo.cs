using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x2000804")]
public struct VerifyIdTokenCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001643")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4001644")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000843")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002158")]
		[Address(RVA = "0x1BC7F64", Offset = "0x1BC3F64", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002159")]
		[Address(RVA = "0x1BC7F6C", Offset = "0x1BC3F6C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000844")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600215A")]
		[Address(RVA = "0x1BC7F74", Offset = "0x1BC3F74", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600215B")]
		[Address(RVA = "0x1BC7F7C", Offset = "0x1BC3F7C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000845")]
	[field: Token(Token = "0x4001645")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ApplicationId
	{
		[Token(Token = "0x600215C")]
		[Address(RVA = "0x1BC7F84", Offset = "0x1BC3F84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600215D")]
		[Address(RVA = "0x1BC7F8C", Offset = "0x1BC3F8C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000846")]
	[field: Token(Token = "0x4001646")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String ClientId
	{
		[Token(Token = "0x600215E")]
		[Address(RVA = "0x1BC7F94", Offset = "0x1BC3F94", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600215F")]
		[Address(RVA = "0x1BC7F9C", Offset = "0x1BC3F9C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000847")]
	[field: Token(Token = "0x4001647")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String ProductId
	{
		[Token(Token = "0x6002160")]
		[Address(RVA = "0x1BC7FA4", Offset = "0x1BC3FA4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002161")]
		[Address(RVA = "0x1BC7FAC", Offset = "0x1BC3FAC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000848")]
	[field: Token(Token = "0x4001648")]
	[field: FieldOffset(Offset = "0x28")]
	public unsafe Utf8String SandboxId
	{
		[Token(Token = "0x6002162")]
		[Address(RVA = "0x1BC7FB4", Offset = "0x1BC3FB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002163")]
		[Address(RVA = "0x1BC7FBC", Offset = "0x1BC3FBC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000849")]
	[field: Token(Token = "0x4001649")]
	[field: FieldOffset(Offset = "0x30")]
	public unsafe Utf8String DeploymentId
	{
		[Token(Token = "0x6002164")]
		[Address(RVA = "0x1BC7FC4", Offset = "0x1BC3FC4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002165")]
		[Address(RVA = "0x1BC7FCC", Offset = "0x1BC3FCC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700084A")]
	[field: Token(Token = "0x400164A")]
	[field: FieldOffset(Offset = "0x38")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x6002166")]
		[Address(RVA = "0x1BC7FD4", Offset = "0x1BC3FD4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002167")]
		[Address(RVA = "0x1BC7FDC", Offset = "0x1BC3FDC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700084B")]
	[field: Token(Token = "0x400164B")]
	[field: FieldOffset(Offset = "0x40")]
	public bool IsExternalAccountInfoPresent
	{
		[Token(Token = "0x6002168")]
		[Address(RVA = "0x1BC7FE4", Offset = "0x1BC3FE4", Length = "0x8")]
		get;
		[Token(Token = "0x6002169")]
		[Address(RVA = "0x1BC7FEC", Offset = "0x1BC3FEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700084C")]
	[field: Token(Token = "0x400164C")]
	[field: FieldOffset(Offset = "0x44")]
	public ExternalAccountType ExternalAccountIdType
	{
		[Token(Token = "0x600216A")]
		[Address(RVA = "0x1BC7FF4", Offset = "0x1BC3FF4", Length = "0x8")]
		get;
		[Token(Token = "0x600216B")]
		[Address(RVA = "0x1BC7FFC", Offset = "0x1BC3FFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700084D")]
	[field: Token(Token = "0x400164D")]
	[field: FieldOffset(Offset = "0x48")]
	public unsafe Utf8String ExternalAccountId
	{
		[Token(Token = "0x600216C")]
		[Address(RVA = "0x1BC8004", Offset = "0x1BC4004", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600216D")]
		[Address(RVA = "0x1BC800C", Offset = "0x1BC400C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700084E")]
	[field: Token(Token = "0x400164E")]
	[field: FieldOffset(Offset = "0x50")]
	public unsafe Utf8String ExternalAccountDisplayName
	{
		[Token(Token = "0x600216E")]
		[Address(RVA = "0x1BC8014", Offset = "0x1BC4014", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600216F")]
		[Address(RVA = "0x1BC801C", Offset = "0x1BC401C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700084F")]
	[field: Token(Token = "0x400164F")]
	[field: FieldOffset(Offset = "0x58")]
	public unsafe Utf8String Platform
	{
		[Token(Token = "0x6002170")]
		[Address(RVA = "0x1BC8024", Offset = "0x1BC4024", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6002171")]
		[Address(RVA = "0x1BC802C", Offset = "0x1BC402C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6002172")]
	[Address(RVA = "0x1BC8034", Offset = "0x1BC4034", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002173")]
	[Address(RVA = "0x1BC803C", Offset = "0x1BC403C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
