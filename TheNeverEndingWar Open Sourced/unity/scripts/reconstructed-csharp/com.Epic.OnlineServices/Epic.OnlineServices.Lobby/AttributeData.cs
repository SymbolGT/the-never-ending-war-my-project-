using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003EC")]
public struct AttributeData
{
	[Token(Token = "0x170003DD")]
	[field: Token(Token = "0x4000B21")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x600116B")]
		[Address(RVA = "0x1B84128", Offset = "0x1B80128", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600116C")]
		[Address(RVA = "0x1B84130", Offset = "0x1B80130", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170003DE")]
	[field: Token(Token = "0x4000B22")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe AttributeDataValue Value
	{
		[CompilerGenerated]
		[Token(Token = "0x600116D")]
		[Address(RVA = "0x1B84138", Offset = "0x1B80138", Length = "0x20")]
		readonly get
		{
			AttributeDataValue attributeDataValue = default;
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsInt64 = (long?)field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.AttributeData)+18]
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsDouble = (double?)(object)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.AttributeData)+28]
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsBool = (bool?)(object)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Lobby.AttributeData)+38]
			((AttributeDataValue*)(nint)attributeDataValue)->m_ValueType = AttributeType.Boolean;
			return (AttributeDataValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x600116E")]
		[Address(RVA = "0x1B84158", Offset = "0x1B80158", Length = "0x30")]
		set
		{
			_ = value.m_ValueType;
			_ = value.m_AsBool;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
			_ = value.m_AsDouble;
			field = value.m_AsInt64;
			// not recovered: Method not found @1833880
		}
	}
}
