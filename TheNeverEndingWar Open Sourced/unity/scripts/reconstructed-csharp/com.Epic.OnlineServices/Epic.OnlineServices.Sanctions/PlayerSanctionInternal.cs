using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001D7")]
internal struct PlayerSanctionInternal : IGettable<PlayerSanction>
{
	[Token(Token = "0x40005DE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40005DF")]
	[FieldOffset(Offset = "0x8")]
	private long m_TimePlaced;

	[Token(Token = "0x40005E0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_Action;

	[Token(Token = "0x40005E1")]
	[FieldOffset(Offset = "0x18")]
	private long m_TimeExpires;

	[Token(Token = "0x40005E2")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ReferenceId;

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x1B61A94", Offset = "0x1B5DA94", Length = "0xC8")]
	public unsafe void Get(out PlayerSanction other)
	{
		other.TimePlaced__BackingField = 0L;
		other.TimeExpires__BackingField = 0L;
		other.TimePlaced__BackingField = m_TimePlaced;
		Helper.Get(m_Action, out Utf8String to);
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj = to;
		// not recovered: Method not found @1833880
		other.TimeExpires__BackingField = m_TimeExpires;
		Helper.Get(m_ReferenceId, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		obj2 = to2;
		// not recovered: Method not found @1833880
	}
}
