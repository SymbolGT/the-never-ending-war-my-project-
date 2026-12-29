using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000552")]
public sealed class IntegratedPlatformInterface : Handle
{
	[Token(Token = "0x4000E7A")]
	public const int ADDNOTIFYUSERLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x4000E7B")]
	public const int CLEARUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	[Token(Token = "0x4000E7C")]
	public const int CREATEINTEGRATEDPLATFORMOPTIONSCONTAINER_API_LATEST = 1;

	[Token(Token = "0x4000E7D")]
	public const int FINALIZEDEFERREDUSERLOGOUT_API_LATEST = 1;

	[Token(Token = "0x4000E7E")]
	public const int INTEGRATEDPLATFORMOPTIONSCONTAINER_ADD_API_LATEST = 1;

	[Token(Token = "0x4000E7F")]
	public const int OPTIONS_API_LATEST = 1;

	[Token(Token = "0x4000E80")]
	public const int SETUSERLOGINSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000E81")]
	public const int SETUSERPRELOGOUTCALLBACK_API_LATEST = 1;

	[Token(Token = "0x60016B8")]
	[Address(RVA = "0x1B9B818", Offset = "0x1B97818", Length = "0x8")]
	public IntegratedPlatformInterface()
	{
	}

	[Token(Token = "0x60016B9")]
	[Address(RVA = "0x1B9B820", Offset = "0x1B97820", Length = "0x8")]
	public IntegratedPlatformInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60016BA")]
	[Address(RVA = "0x1B9B828", Offset = "0x1B97828", Length = "0x188")]
	public ulong AddNotifyUserLoginStatusChanged(ref AddNotifyUserLoginStatusChangedOptions options, object clientData, OnUserLoginStatusChangedCallback callbackFunction)
	{
		return 0uL;
	}

	[Token(Token = "0x60016BB")]
	[Address(RVA = "0x1B9BA64", Offset = "0x1B97A64", Length = "0x7C")]
	public void ClearUserPreLogoutCallback(ref ClearUserPreLogoutCallbackOptions options)
	{
	}

	[Token(Token = "0x60016BC")]
	[Address(RVA = "0x1B9BAE0", Offset = "0x1B97AE0", Length = "0xB0")]
	public static Result CreateIntegratedPlatformOptionsContainer(ref CreateIntegratedPlatformOptionsContainerOptions options, out IntegratedPlatformOptionsContainer outIntegratedPlatformOptionsContainerHandle)
	{
		outIntegratedPlatformOptionsContainerHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x60016BD")]
	[Address(RVA = "0x1B9BB90", Offset = "0x1B97B90", Length = "0xA0")]
	public Result FinalizeDeferredUserLogout(ref FinalizeDeferredUserLogoutOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60016BE")]
	[Address(RVA = "0x1B9BC30", Offset = "0x1B97C30", Length = "0x74")]
	public void RemoveNotifyUserLoginStatusChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x60016BF")]
	[Address(RVA = "0x1B9BCA4", Offset = "0x1B97CA4", Length = "0xA0")]
	public Result SetUserLoginStatus(ref SetUserLoginStatusOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x60016C0")]
	[Address(RVA = "0x1B9BDDC", Offset = "0x1B97DDC", Length = "0x178")]
	public Result SetUserPreLogoutCallback(ref SetUserPreLogoutCallbackOptions options, object clientData, OnUserPreLogoutCallback callbackFunction)
	{
		return Result.Success;
	}
}
