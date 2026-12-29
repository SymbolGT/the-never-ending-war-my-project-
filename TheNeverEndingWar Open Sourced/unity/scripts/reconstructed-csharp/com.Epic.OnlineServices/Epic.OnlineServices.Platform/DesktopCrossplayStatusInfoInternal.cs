
namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A3")]
internal struct DesktopCrossplayStatusInfoInternal : IGettable<DesktopCrossplayStatusInfo>
{
	[Token(Token = "0x4001512")]
	[FieldOffset(Offset = "0x0")]
	private DesktopCrossplayStatus m_Status;

	[Token(Token = "0x4001513")]
	[FieldOffset(Offset = "0x4")]
	private int m_ServiceInitResult;

	[Token(Token = "0x6001FC6")]
	[Address(RVA = "0x1BC1D74", Offset = "0x1BBDD74", Length = "0x18")]
	public void Get(out DesktopCrossplayStatusInfo other)
	{
		other.Status__BackingField = DesktopCrossplayStatus.Ok;
		other.Status__BackingField = m_Status;
		other.ServiceInitResult__BackingField = m_ServiceInitResult;
	}
}
