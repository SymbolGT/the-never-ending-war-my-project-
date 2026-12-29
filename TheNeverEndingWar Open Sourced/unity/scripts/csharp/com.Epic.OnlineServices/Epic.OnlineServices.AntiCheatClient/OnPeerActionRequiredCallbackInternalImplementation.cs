using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200077C")]
internal static class OnPeerActionRequiredCallbackInternalImplementation
{
	[Token(Token = "0x4001483")]
	private static OnPeerActionRequiredCallbackInternal s_Delegate;

	[Token(Token = "0x17000799")]
	public static OnPeerActionRequiredCallbackInternal Delegate
	{
		[Token(Token = "0x6001F04")]
		[Address(RVA = "0x1BBC1EC", Offset = "0x1BB81EC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnPeerActionRequiredCallbackInternal))]
	[Token(Token = "0x6001F05")]
	[Address(RVA = "0x1BBE980", Offset = "0x1BBA980", Length = "0xB0")]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data)
	{
	}
}
