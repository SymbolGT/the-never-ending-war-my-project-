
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
	{
		// not recovered: Unmanaged memory load: [3CE1838]
		object obj = 0;
		base._002Ector(aLong);
		object obj2 = this + 32;
		obj2 = aRemoveDelegate;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000234")]
	[Address(RVA = "0x1BE784C", Offset = "0x1BE384C", Length = "0x48")]
	protected override void ReleaseHandle()
	{
		nint num = (nint)this;
		// not recovered: Indirect call: [v6 @ X8_v2 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+190] (should have been resolved before IL gen)
		object obj2 = default;
		object obj = obj2 & 1;
		if (obj != null)
		{
			RemoveDelegate removeDelegate = this.removeDelegate;
			// not recovered: Indirect call: v35.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			_ = 0;
		}
	}

	[Token(Token = "0x6000235")]
	[Address(RVA = "0x1BE7894", Offset = "0x1BE3894", Length = "0x10")]
	public override bool IsValid()
	{
		// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.NotifyEventHandle)+10]
		bool flag = (nint)0 == 0;
		return !flag;
	}
}
