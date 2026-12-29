using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077F")]
internal static class OnPeerAuthStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x4001484")]
	private static OnPeerAuthStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x1700079A")]
	public static OnPeerAuthStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001F0E")]
		[Address(RVA = "0x1BBC428", Offset = "0x1BB8428", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerAuthStatusChangedCallbackInternal))]
	[Token(Token = "0x6001F0F")]
	[Address(RVA = "0x1BBED50", Offset = "0x1BBAD50", Length = "0xB4")]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
	{
	}
}
