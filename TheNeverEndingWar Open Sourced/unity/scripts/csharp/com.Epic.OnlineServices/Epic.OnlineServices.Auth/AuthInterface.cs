using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B9")]
public sealed class AuthInterface : Handle
{
	[Token(Token = "0x4001588")]
	public const int ANDROID_CREDENTIALSOPTIONS_API_LATEST = 1;

	[Token(Token = "0x4001589")]
	public const int ACCOUNTFEATURERESTRICTEDINFO_API_LATEST = 1;

	[Token(Token = "0x400158A")]
	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x400158B")]
	public const int CANCELLOGIN_API_LATEST = 1;

	[Token(Token = "0x400158C")]
	public const int COPYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x400158D")]
	public const int COPYUSERAUTHTOKEN_API_LATEST = 1;

	[Token(Token = "0x400158E")]
	public const int CREDENTIALS_API_LATEST = 4;

	[Token(Token = "0x400158F")]
	public const int DELETEPERSISTENTAUTH_API_LATEST = 2;

	[Token(Token = "0x4001590")]
	public const int IDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001591")]
	public const int LINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x4001592")]
	public const int LOGIN_API_LATEST = 4;

	[Token(Token = "0x4001593")]
	public const int LOGOUT_API_LATEST = 1;

	[Token(Token = "0x4001594")]
	public const int PINGRANTINFO_API_LATEST = 2;

	[Token(Token = "0x4001595")]
	public const int QUERYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001596")]
	public const int TOKEN_API_LATEST = 2;

	[Token(Token = "0x4001597")]
	public const int VERIFYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x4001598")]
	public const int VERIFYUSERAUTH_API_LATEST = 1;

	[Token(Token = "0x6002039")]
	[Address(RVA = "0x1BC2948", Offset = "0x1BBE948", Length = "0x184")]
	public void Login(ref AndroidLoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
	}

	[Token(Token = "0x600203A")]
	[Address(RVA = "0x1BC2ACC", Offset = "0x1BBEACC", Length = "0x8")]
	public AuthInterface()
	{
	}

	[Token(Token = "0x600203B")]
	[Address(RVA = "0x1BC2AD4", Offset = "0x1BBEAD4", Length = "0x8")]
	public AuthInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600203C")]
	[Address(RVA = "0x1BC2ADC", Offset = "0x1BBEADC", Length = "0x18C")]
	public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
	{
		return 0uL;
	}

	[Token(Token = "0x600203D")]
	[Address(RVA = "0x1BC2C74", Offset = "0x1BBEC74", Length = "0x170")]
	public void CancelLogin(ref CancelLoginOptions options, object clientData, OnCancelLoginCallback completionDelegate)
	{
	}

	[Token(Token = "0x600203E")]
	[Address(RVA = "0x1BC2EA4", Offset = "0x1BBEEA4", Length = "0xE4")]
	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		outIdToken = null;
		return Result.Success;
	}

	[Token(Token = "0x600203F")]
	[Address(RVA = "0x1BC3004", Offset = "0x1BBF004", Length = "0xE4")]
	public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Token? outUserAuthToken)
	{
		outUserAuthToken = null;
		return Result.Success;
	}

	[Token(Token = "0x6002040")]
	[Address(RVA = "0x1BC30F4", Offset = "0x1BBF0F4", Length = "0x17C")]
	public void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate)
	{
	}

	[Token(Token = "0x6002041")]
	[Address(RVA = "0x1BC33A0", Offset = "0x1BBF3A0", Length = "0xA8")]
	public EpicAccountId GetLoggedInAccountByIndex(int index)
	{
		return null;
	}

	[Token(Token = "0x6002042")]
	[Address(RVA = "0x1BC3448", Offset = "0x1BBF448", Length = "0x18")]
	public int GetLoggedInAccountsCount()
	{
		return 0;
	}

	[Token(Token = "0x6002043")]
	[Address(RVA = "0x1BC3460", Offset = "0x1BBF460", Length = "0x24")]
	public LoginStatus GetLoginStatus(EpicAccountId localUserId)
	{
		return LoginStatus.NotLoggedIn;
	}

	[Token(Token = "0x6002044")]
	[Address(RVA = "0x1BC3484", Offset = "0x1BBF484", Length = "0xBC")]
	public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index)
	{
		return null;
	}

	[Token(Token = "0x6002045")]
	[Address(RVA = "0x1BC3540", Offset = "0x1BBF540", Length = "0x24")]
	public uint GetMergedAccountsCount(EpicAccountId localUserId)
	{
		return 0u;
	}

	[Token(Token = "0x6002046")]
	[Address(RVA = "0x1BC3564", Offset = "0x1BBF564", Length = "0xC0")]
	public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId)
	{
		outSelectedAccountId = null;
		return Result.Success;
	}

	[Token(Token = "0x6002047")]
	[Address(RVA = "0x1BC3624", Offset = "0x1BBF624", Length = "0x188")]
	public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
	{
	}

	[Token(Token = "0x6002048")]
	[Address(RVA = "0x1BC3840", Offset = "0x1BBF840", Length = "0x184")]
	public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
	}

	[Token(Token = "0x6002049")]
	[Address(RVA = "0x1BC3A8C", Offset = "0x1BBFA8C", Length = "0x180")]
	public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
	{
	}

	[Token(Token = "0x600204A")]
	[Address(RVA = "0x1BC3C88", Offset = "0x1BBFC88", Length = "0x18C")]
	public void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate)
	{
	}

	[Token(Token = "0x600204B")]
	[Address(RVA = "0x1BC3E14", Offset = "0x1BBFE14", Length = "0x74")]
	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
	}

	[Token(Token = "0x600204C")]
	[Address(RVA = "0x1BC3E88", Offset = "0x1BBFE88", Length = "0x184")]
	public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
	{
	}

	[Token(Token = "0x600204D")]
	[Address(RVA = "0x1BC400C", Offset = "0x1BC000C", Length = "0x184")]
	public void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate)
	{
	}
}
