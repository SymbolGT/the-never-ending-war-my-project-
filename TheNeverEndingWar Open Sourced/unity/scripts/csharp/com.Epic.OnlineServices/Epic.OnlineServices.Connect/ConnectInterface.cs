using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000682")]
public sealed class ConnectInterface : Handle
{
	[Token(Token = "0x400119F")]
	public const int ADDNOTIFYAUTHEXPIRATION_API_LATEST = 1;

	[Token(Token = "0x40011A0")]
	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x40011A1")]
	public const int COPYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x40011A2")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTID_API_LATEST = 1;

	[Token(Token = "0x40011A3")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYACCOUNTTYPE_API_LATEST = 1;

	[Token(Token = "0x40011A4")]
	public const int COPYPRODUCTUSEREXTERNALACCOUNTBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40011A5")]
	public const int COPYPRODUCTUSERINFO_API_LATEST = 1;

	[Token(Token = "0x40011A6")]
	public const int CREATEDEVICEID_API_LATEST = 1;

	[Token(Token = "0x40011A7")]
	public const int CREATEDEVICEID_DEVICEMODEL_MAX_LENGTH = 64;

	[Token(Token = "0x40011A8")]
	public const int CREATEUSER_API_LATEST = 1;

	[Token(Token = "0x40011A9")]
	public const int CREDENTIALS_API_LATEST = 1;

	[Token(Token = "0x40011AA")]
	public const int DELETEDEVICEID_API_LATEST = 1;

	[Token(Token = "0x40011AB")]
	public const int EXTERNALACCOUNTINFO_API_LATEST = 1;

	[Token(Token = "0x40011AC")]
	public const int EXTERNAL_ACCOUNT_ID_MAX_LENGTH = 256;

	[Token(Token = "0x40011AD")]
	public const int GETEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	[Token(Token = "0x40011AE")]
	public const int GETEXTERNALACCOUNTMAPPING_API_LATEST = 1;

	[Token(Token = "0x40011AF")]
	public const int GETPRODUCTUSEREXTERNALACCOUNTCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011B0")]
	public const int GETPRODUCTUSERIDMAPPING_API_LATEST = 1;

	[Token(Token = "0x40011B1")]
	public const int IDTOKEN_API_LATEST = 1;

	[Token(Token = "0x40011B2")]
	public const int LINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011B3")]
	public const int LOGIN_API_LATEST = 2;

	[Token(Token = "0x40011B4")]
	public const int LOGOUT_API_LATEST = 1;

	[Token(Token = "0x40011B5")]
	public const int QUERYEXTERNALACCOUNTMAPPINGS_API_LATEST = 1;

	[Token(Token = "0x40011B6")]
	public const int QUERYEXTERNALACCOUNTMAPPINGS_MAX_ACCOUNT_IDS = 128;

	[Token(Token = "0x40011B7")]
	public const int QUERYPRODUCTUSERIDMAPPINGS_API_LATEST = 2;

	[Token(Token = "0x40011B8")]
	public const int TIME_UNDEFINED = -1;

	[Token(Token = "0x40011B9")]
	public const int TRANSFERDEVICEIDACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011BA")]
	public const int UNLINKACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40011BB")]
	public const int USERLOGININFO_API_LATEST = 2;

	[Token(Token = "0x40011BC")]
	public const int USERLOGININFO_DISPLAYNAME_MAX_LENGTH = 32;

	[Token(Token = "0x40011BD")]
	public const int VERIFYIDTOKEN_API_LATEST = 1;

	[Token(Token = "0x6001B60")]
	[Address(RVA = "0x1BAEFF0", Offset = "0x1BAAFF0", Length = "0x8")]
	public ConnectInterface()
	{
	}

	[Token(Token = "0x6001B61")]
	[Address(RVA = "0x1BAEFF8", Offset = "0x1BAAFF8", Length = "0x8")]
	public ConnectInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001B62")]
	[Address(RVA = "0x1BAF000", Offset = "0x1BAB000", Length = "0x18C")]
	public ulong AddNotifyAuthExpiration(ref AddNotifyAuthExpirationOptions options, object clientData, OnAuthExpirationCallback notification)
	{
		return 0uL;
	}

	[Token(Token = "0x6001B63")]
	[Address(RVA = "0x1BAF18C", Offset = "0x1BAB18C", Length = "0x18C")]
	public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification)
	{
		return 0uL;
	}

	[Token(Token = "0x6001B64")]
	[Address(RVA = "0x1BAF318", Offset = "0x1BAB318", Length = "0xE8")]
	public Result CopyIdToken(ref CopyIdTokenOptions options, out IdToken? outIdToken)
	{
		outIdToken = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B65")]
	[Address(RVA = "0x1BAF400", Offset = "0x1BAB400", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByAccountId(ref CopyProductUserExternalAccountByAccountIdOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		outExternalAccountInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B66")]
	[Address(RVA = "0x1BAF4EC", Offset = "0x1BAB4EC", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByAccountType(ref CopyProductUserExternalAccountByAccountTypeOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		outExternalAccountInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B67")]
	[Address(RVA = "0x1BAF5D8", Offset = "0x1BAB5D8", Length = "0xEC")]
	public Result CopyProductUserExternalAccountByIndex(ref CopyProductUserExternalAccountByIndexOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		outExternalAccountInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B68")]
	[Address(RVA = "0x1BAF6C4", Offset = "0x1BAB6C4", Length = "0xE8")]
	public Result CopyProductUserInfo(ref CopyProductUserInfoOptions options, out ExternalAccountInfo? outExternalAccountInfo)
	{
		outExternalAccountInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B69")]
	[Address(RVA = "0x1BAF7AC", Offset = "0x1BAB7AC", Length = "0x184")]
	public void CreateDeviceId(ref CreateDeviceIdOptions options, object clientData, OnCreateDeviceIdCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B6A")]
	[Address(RVA = "0x1BAF930", Offset = "0x1BAB930", Length = "0x184")]
	public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B6B")]
	[Address(RVA = "0x1BAFAB4", Offset = "0x1BABAB4", Length = "0x184")]
	public void DeleteDeviceId(ref DeleteDeviceIdOptions options, object clientData, OnDeleteDeviceIdCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B6C")]
	[Address(RVA = "0x1BAFC38", Offset = "0x1BABC38", Length = "0xCC")]
	public ProductUserId GetExternalAccountMapping(ref GetExternalAccountMappingsOptions options)
	{
		return null;
	}

	[Token(Token = "0x6001B6D")]
	[Address(RVA = "0x1BAFD04", Offset = "0x1BABD04", Length = "0xA8")]
	public ProductUserId GetLoggedInUserByIndex(int index)
	{
		return null;
	}

	[Token(Token = "0x6001B6E")]
	[Address(RVA = "0x1BAFDAC", Offset = "0x1BABDAC", Length = "0x18")]
	public int GetLoggedInUsersCount()
	{
		return 0;
	}

	[Token(Token = "0x6001B6F")]
	[Address(RVA = "0x1BAFDC4", Offset = "0x1BABDC4", Length = "0x24")]
	public LoginStatus GetLoginStatus(ProductUserId localUserId)
	{
		return LoginStatus.NotLoggedIn;
	}

	[Token(Token = "0x6001B70")]
	[Address(RVA = "0x1BAFDE8", Offset = "0x1BABDE8", Length = "0xA0")]
	public uint GetProductUserExternalAccountCount(ref GetProductUserExternalAccountCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6001B71")]
	[Address(RVA = "0x1BAFE88", Offset = "0x1BABE88", Length = "0xEC")]
	public Result GetProductUserIdMapping(ref GetProductUserIdMappingOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001B72")]
	[Address(RVA = "0x1BAFF74", Offset = "0x1BABF74", Length = "0x18C")]
	public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B73")]
	[Address(RVA = "0x1BB0100", Offset = "0x1BAC100", Length = "0x18C")]
	public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B74")]
	[Address(RVA = "0x1BB028C", Offset = "0x1BAC28C", Length = "0x184")]
	public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B75")]
	[Address(RVA = "0x1BB0410", Offset = "0x1BAC410", Length = "0x18C")]
	public void QueryExternalAccountMappings(ref QueryExternalAccountMappingsOptions options, object clientData, OnQueryExternalAccountMappingsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B76")]
	[Address(RVA = "0x1BB059C", Offset = "0x1BAC59C", Length = "0x18C")]
	public void QueryProductUserIdMappings(ref QueryProductUserIdMappingsOptions options, object clientData, OnQueryProductUserIdMappingsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B77")]
	[Address(RVA = "0x1BB0728", Offset = "0x1BAC728", Length = "0x74")]
	public void RemoveNotifyAuthExpiration(ulong inId)
	{
	}

	[Token(Token = "0x6001B78")]
	[Address(RVA = "0x1BB079C", Offset = "0x1BAC79C", Length = "0x74")]
	public void RemoveNotifyLoginStatusChanged(ulong inId)
	{
	}

	[Token(Token = "0x6001B79")]
	[Address(RVA = "0x1BB0810", Offset = "0x1BAC810", Length = "0x188")]
	public void TransferDeviceIdAccount(ref TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B7A")]
	[Address(RVA = "0x1BB0998", Offset = "0x1BAC998", Length = "0x184")]
	public void UnlinkAccount(ref UnlinkAccountOptions options, object clientData, OnUnlinkAccountCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001B7B")]
	[Address(RVA = "0x1BB0B1C", Offset = "0x1BACB1C", Length = "0x184")]
	public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate)
	{
	}
}
