using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200019E")]
internal struct SessionModificationSetJoinInProgressAllowedOptionsInternal : ISettable<SessionModificationSetJoinInProgressAllowedOptions>, IDisposable
{
	[Token(Token = "0x4000535")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000536")]
	[FieldOffset(Offset = "0x4")]
	private int m_AllowJoinInProgress;

	[Token(Token = "0x60008A9")]
	[Address(RVA = "0x1B5CB38", Offset = "0x1B58B38", Length = "0x78")]
	public void Set(ref SessionModificationSetJoinInProgressAllowedOptions other)
	{
		m_ApiVersion = 1;
		bool flag = !other.AllowJoinInProgress__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<SessionModificationSetJoinInProgressAllowedOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 4));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
	}

	[Token(Token = "0x60008AA")]
	[Address(RVA = "0x1B5CF6C", Offset = "0x1B58F6C", Length = "0x4")]
	public void Dispose()
	{
	}
}
