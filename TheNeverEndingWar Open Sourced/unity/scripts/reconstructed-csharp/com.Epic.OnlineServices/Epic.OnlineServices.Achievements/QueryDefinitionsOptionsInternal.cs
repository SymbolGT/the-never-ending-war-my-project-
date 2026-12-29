using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000849")]
internal struct QueryDefinitionsOptionsInternal : ISettable<QueryDefinitionsOptions>, IDisposable
{
	[Token(Token = "0x4001720")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4001721")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4001722")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_EpicUserId_DEPRECATED;

	[Token(Token = "0x4001723")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_HiddenAchievementIds_DEPRECATED;

	[Token(Token = "0x4001724")]
	[FieldOffset(Offset = "0x20")]
	private uint m_HiddenAchievementsCount_DEPRECATED;

	[Token(Token = "0x6002285")]
	[Address(RVA = "0x1BC9944", Offset = "0x1BC5944", Length = "0xA4")]
	public void Set(ref QueryDefinitionsOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		Helper.Set((Handle)other.LocalUserId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Set((Handle)other.EpicUserId_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Set(other.HiddenAchievementIds_DEPRECATED__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)), out System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)), true);
	}

	[Token(Token = "0x6002286")]
	[Address(RVA = "0x1BCC670", Offset = "0x1BC8670", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<QueryDefinitionsOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
