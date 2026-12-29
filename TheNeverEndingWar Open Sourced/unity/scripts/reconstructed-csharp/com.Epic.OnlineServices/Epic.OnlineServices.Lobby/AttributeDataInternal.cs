using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20003ED")]
internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
{
	[Token(Token = "0x4000B23")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000B24")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_Key;

	[Token(Token = "0x4000B25")]
	[FieldOffset(Offset = "0x10")]
	private AttributeDataValueInternal m_Value;

	[Token(Token = "0x4000B26")]
	[FieldOffset(Offset = "0x18")]
	private AttributeType m_ValueType;

	[Token(Token = "0x600116F")]
	[Address(RVA = "0x1B84188", Offset = "0x1B80188", Length = "0xDC")]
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

	[Token(Token = "0x6001170")]
	[Address(RVA = "0x1B843E8", Offset = "0x1B803E8", Length = "0xE8")]
	public unsafe void Set(ref AttributeData other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.Key__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		object obj = default;
		AttributeDataValue? attributeDataValue = (AttributeDataValue)(&obj);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		// not recovered: Method not found @1EB28EC
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Lobby.AttributeData&)+38]
		m_ValueType = AttributeType.Boolean;
	}

	[Token(Token = "0x6001171")]
	[Address(RVA = "0x1B844D0", Offset = "0x1B804D0", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataInternal, AttributeDataValueInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
	}
}
