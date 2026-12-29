using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200010F")]
internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
{
	[Token(Token = "0x400041B")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400041C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x400041D")]
	[FieldOffset(Offset = "0x10")]
	private AttributeDataValueInternal m_Value;

	[Token(Token = "0x400041E")]
	[FieldOffset(Offset = "0x18")]
	private AttributeType m_ValueType;

	[Token(Token = "0x60006AB")]
	[Address(RVA = "0x1B54B30", Offset = "0x1B50B30", Length = "0xD8")]
	public unsafe void Get(out AttributeData other)
	{
		other.Key__BackingField = null;
		_ = 0;
		_ = 0;
		_ = 0;
		Helper.Get(m_Key, out Utf8String to);
		other.Key__BackingField = to;
		// not recovered: Method not found @1833880
		AttributeDataValueInternal attributeDataValueInternal = (AttributeDataValueInternal)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		int? arrayLength = default;
		((AttributeDataValueInternal*)attributeDataValueInternal)->Get(out var other2, m_ValueType, arrayLength);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		other.Value__BackingField = other2;
		_ = 0;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60006AC")]
	[Address(RVA = "0x1B54D84", Offset = "0x1B50D84", Length = "0xE4")]
	public unsafe void Set(ref AttributeData other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		AttributeDataValue? attributeDataValue = (AttributeDataValue)(&obj);
		object obj2 = default;
		Helper.Set((AttributeDataValue?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, AttributeDataValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Sessions.AttributeData&)+38]
		m_ValueType = AttributeType.Boolean;
	}

	[Token(Token = "0x60006AD")]
	[Address(RVA = "0x1B54E68", Offset = "0x1B50E68", Length = "0x60")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, AttributeDataValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
