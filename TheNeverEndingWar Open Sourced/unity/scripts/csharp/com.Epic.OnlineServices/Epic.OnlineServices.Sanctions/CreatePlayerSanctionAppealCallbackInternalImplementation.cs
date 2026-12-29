using Cpp2ILInjected;

namespace Epic.OnlineServices.Sanctions;

[Token(Token = "0x20001CC")]
internal static class CreatePlayerSanctionAppealCallbackInternalImplementation
{
	[Token(Token = "0x40005C8")]
	private static CreatePlayerSanctionAppealCallbackInternal s_Delegate;

	[Token(Token = "0x1700019E")]
	public static CreatePlayerSanctionAppealCallbackInternal Delegate
	{
		[Token(Token = "0x6000954")]
		[Address(RVA = "0x1B611F0", Offset = "0x1B5D1F0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(CreatePlayerSanctionAppealCallbackInternal))]
	[Token(Token = "0x6000955")]
	[Address(RVA = "0x1B6113C", Offset = "0x1B5D13C", Length = "0xB4")]
	public static void EntryPoint(ref CreatePlayerSanctionAppealCallbackInfoInternal data)
	{
	}
}
