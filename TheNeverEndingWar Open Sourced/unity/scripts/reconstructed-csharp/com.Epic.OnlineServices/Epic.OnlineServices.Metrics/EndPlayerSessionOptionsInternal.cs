using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C8")]
internal struct EndPlayerSessionOptionsInternal : ISettable<EndPlayerSessionOptions>, IDisposable
{
	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0x4")]
	private MetricsAccountIdType m_AccountIdType;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0x8")]
	private EndPlayerSessionOptionsAccountIdInternal m_AccountId;

	[Token(Token = "0x600112A")]
	[Address(RVA = "0x1B832B0", Offset = "0x1B7F2B0", Length = "0xBC")]
	public unsafe void Set(ref EndPlayerSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		object obj = default;
		EndPlayerSessionOptionsAccountId? endPlayerSessionOptionsAccountId = (EndPlayerSessionOptionsAccountId)(&obj);
		object obj2 = default;
		Helper.Set((EndPlayerSessionOptionsAccountId?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsInternal, EndPlayerSessionOptionsAccountIdInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Metrics.EndPlayerSessionOptions&)+10]
		m_AccountIdType = MetricsAccountIdType.Epic;
	}

	[Token(Token = "0x600112B")]
	[Address(RVA = "0x1B8336C", Offset = "0x1B7F36C", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<EndPlayerSessionOptionsInternal, EndPlayerSessionOptionsAccountIdInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
	}
}
