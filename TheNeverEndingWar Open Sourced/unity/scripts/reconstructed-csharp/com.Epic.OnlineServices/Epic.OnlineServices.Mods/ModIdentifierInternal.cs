using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AB")]
internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
{
	[Token(Token = "0x4000A87")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000A88")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_NamespaceId;

	[Token(Token = "0x4000A89")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_ItemId;

	[Token(Token = "0x4000A8A")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ArtifactId;

	[Token(Token = "0x4000A8B")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_Title;

	[Token(Token = "0x4000A8C")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_Version;

	[Token(Token = "0x60010B7")]
	[Address(RVA = "0x1B80AFC", Offset = "0x1B7CAFC", Length = "0x120")]
	public unsafe void Get(out ModIdentifier other)
	{
		other.Version__BackingField = null;
		other.NamespaceId__BackingField = null;
		other.ArtifactId__BackingField = null;
		Helper.Get(m_NamespaceId, out Utf8String to);
		other.NamespaceId__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_ItemId, out Utf8String to2);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to2;
		// not recovered: Method not found @1833880
		Helper.Get(m_ArtifactId, out Utf8String to3);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		obj2 = to3;
		// not recovered: Method not found @1833880
		Helper.Get(m_Title, out Utf8String to4);
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj3 = to4;
		// not recovered: Method not found @1833880
		Helper.Get(m_Version, out Utf8String to5);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 32));
		obj4 = to5;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60010B8")]
	[Address(RVA = "0x1B80C1C", Offset = "0x1B7CC1C", Length = "0xBC")]
	public void Set(ref ModIdentifier other)
	{
		Dispose();
		m_ApiVersion = 1;
		Helper.Set(other.NamespaceId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set(other.ItemId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.ArtifactId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.Title__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Set(other.Version__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}

	[Token(Token = "0x60010B9")]
	[Address(RVA = "0x1B80CD8", Offset = "0x1B7CCD8", Length = "0x88")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<ModIdentifierInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}
}
