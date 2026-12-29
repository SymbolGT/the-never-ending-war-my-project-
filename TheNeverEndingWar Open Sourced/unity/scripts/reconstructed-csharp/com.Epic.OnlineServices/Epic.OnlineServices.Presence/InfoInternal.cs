using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000324")]
internal struct InfoInternal : IGettable<Info>
{
	[Token(Token = "0x400091F")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000920")]
	[FieldOffset(Offset = "0x4")]
	private Status m_Status;

	[Token(Token = "0x4000921")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_UserId;

	[Token(Token = "0x4000922")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ProductId;

	[Token(Token = "0x4000923")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ProductVersion;

	[Token(Token = "0x4000924")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Platform;

	[Token(Token = "0x4000925")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_RichText;

	[Token(Token = "0x4000926")]
	[FieldOffset(Offset = "0x30")]
	private int m_RecordsCount;

	[Token(Token = "0x4000927")]
	[FieldOffset(Offset = "0x38")]
	private IntPtr m_Records;

	[Token(Token = "0x4000928")]
	[FieldOffset(Offset = "0x40")]
	private IntPtr m_ProductName;

	[Token(Token = "0x4000929")]
	[FieldOffset(Offset = "0x48")]
	private IntPtr m_IntegratedPlatform;

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x1B77580", Offset = "0x1B73580", Length = "0x1C4")]
	public unsafe void Get(out Info other)
	{
		other.IntegratedPlatform__BackingField = null;
		other.Status__BackingField = Status.Offline;
		other.ProductId__BackingField = null;
		other.Platform__BackingField = null;
		other.Records__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		other.Status__BackingField = m_Status;
		// not recovered: Unmanaged memory load: [3CDD920]
		object obj2 = 0;
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		Helper.Get(m_ProductId, out Utf8String to);
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj5 = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_ProductVersion, out Utf8String to2);
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj6 = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_Platform, out Utf8String to3);
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj7 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_RichText, out Utf8String to4);
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
		obj8 = to4;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA7754
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 48));
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		Helper.Get(m_ProductName, out Utf8String to5);
		object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 56));
		obj11 = to5;
		// not recovered: Method not found @1833880
		Helper.Get(m_IntegratedPlatform, out Utf8String to6);
		object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 64));
		obj12 = to6;
		// not recovered: Method not found @1833880
	}
}
