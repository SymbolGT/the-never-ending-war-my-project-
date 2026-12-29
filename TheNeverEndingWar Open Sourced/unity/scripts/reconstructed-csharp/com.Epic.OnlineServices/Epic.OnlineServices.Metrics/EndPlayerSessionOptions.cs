using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C7")]
public struct EndPlayerSessionOptions
{
	[Token(Token = "0x170003D1")]
	[field: Token(Token = "0x4000AC9")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe EndPlayerSessionOptionsAccountId AccountId
	{
		[CompilerGenerated]
		[Token(Token = "0x6001128")]
		[Address(RVA = "0x1B83280", Offset = "0x1B7F280", Length = "0x14")]
		readonly get
		{
			EndPlayerSessionOptionsAccountId endPlayerSessionOptionsAccountId = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_Epic, (EpicAccountId)field);
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Metrics.EndPlayerSessionOptions)+10]
			((EndPlayerSessionOptionsAccountId*)(nint)endPlayerSessionOptionsAccountId)->m_AccountIdType = MetricsAccountIdType.Epic;
			return (EndPlayerSessionOptionsAccountId)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001129")]
		[Address(RVA = "0x1B83294", Offset = "0x1B7F294", Length = "0x1C")]
		set
		{
			_ = value.m_AccountIdType;
			field = (EndPlayerSessionOptionsAccountId)value.m_Epic;
			// not recovered: Method not found @1833880
		}
	}
}
