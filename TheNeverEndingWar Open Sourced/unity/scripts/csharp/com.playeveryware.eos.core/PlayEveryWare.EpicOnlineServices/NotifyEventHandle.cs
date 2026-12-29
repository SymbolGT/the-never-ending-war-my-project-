using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000076")]
public class NotifyEventHandle : GenericSafeHandle<ulong>
{
	[Token(Token = "0x2000077")]
	public delegate void RemoveDelegate(ulong aHandle);

	[Token(Token = "0x4000133")]
	[FieldOffset(Offset = "0x20")]
	private RemoveDelegate removeDelegate;

	[Token(Token = "0x6000233")]
	[Address(RVA = "0x1BE4084", Offset = "0x1BE0084", Length = "0x6C")]
	public NotifyEventHandle(ulong aLong, RemoveDelegate aRemoveDelegate)
		: base(0uL)
	{
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1BE784C", Offset = "0x1BE384C", Length = "0x48")]
	protected override void ReleaseHandle()
	{
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1BE7894", Offset = "0x1BE3894", Length = "0x10")]
	public override bool IsValid()
	{
		return false;
	}
}
