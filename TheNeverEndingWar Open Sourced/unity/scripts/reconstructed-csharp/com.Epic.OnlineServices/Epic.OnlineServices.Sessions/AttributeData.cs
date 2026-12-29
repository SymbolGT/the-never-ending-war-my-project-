using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010E")]
public struct AttributeData
{
	[Token(Token = "0x170000F3")]
	[field: Token(Token = "0x4000419")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Key
	{
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x1B54AD0", Offset = "0x1B50AD0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x1B54AD8", Offset = "0x1B50AD8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000F4")]
	[field: Token(Token = "0x400041A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe AttributeDataValue Value
	{
		[CompilerGenerated]
		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x1B54AE0", Offset = "0x1B50AE0", Length = "0x20")]
		readonly get
		{
			AttributeDataValue attributeDataValue = default;
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsInt64 = (long?)field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Sessions.AttributeData)+18]
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsDouble = (double?)(object)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Sessions.AttributeData)+28]
			((AttributeDataValue*)(nint)attributeDataValue)->m_AsBool = (bool?)(object)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Sessions.AttributeData)+38]
			((AttributeDataValue*)(nint)attributeDataValue)->m_ValueType = AttributeType.Boolean;
			return (AttributeDataValue)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x1B54B00", Offset = "0x1B50B00", Length = "0x30")]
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
