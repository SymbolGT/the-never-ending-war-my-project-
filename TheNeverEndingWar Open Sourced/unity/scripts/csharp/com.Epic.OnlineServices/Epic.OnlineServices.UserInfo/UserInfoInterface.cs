using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000054")]
public sealed class UserInfoInterface : Handle
{
	[Token(Token = "0x40001E9")]
	public const int BESTDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001EA")]
	public const int COPYBESTDISPLAYNAMEWITHPLATFORM_API_LATEST = 1;

	[Token(Token = "0x40001EB")]
	public const int COPYBESTDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001EC")]
	public const int COPYEXTERNALUSERINFOBYACCOUNTID_API_LATEST = 1;

	[Token(Token = "0x40001ED")]
	public const int COPYEXTERNALUSERINFOBYACCOUNTTYPE_API_LATEST = 1;

	[Token(Token = "0x40001EE")]
	public const int COPYEXTERNALUSERINFOBYINDEX_API_LATEST = 1;

	[Token(Token = "0x40001EF")]
	public const int COPYUSERINFO_API_LATEST = 3;

	[Token(Token = "0x40001F0")]
	public const int EXTERNALUSERINFO_API_LATEST = 2;

	[Token(Token = "0x40001F1")]
	public const int GETEXTERNALUSERINFOCOUNT_API_LATEST = 1;

	[Token(Token = "0x40001F2")]
	public const int GETLOCALPLATFORMTYPE_API_LATEST = 1;

	[Token(Token = "0x40001F3")]
	public const int MAX_DISPLAYNAME_CHARACTERS = 16;

	[Token(Token = "0x40001F4")]
	public const int MAX_DISPLAYNAME_UTF8_LENGTH = 64;

	[Token(Token = "0x40001F5")]
	public const int QUERYUSERINFOBYDISPLAYNAME_API_LATEST = 1;

	[Token(Token = "0x40001F6")]
	public const int QUERYUSERINFOBYEXTERNALACCOUNT_API_LATEST = 1;

	[Token(Token = "0x40001F7")]
	public const int QUERYUSERINFO_API_LATEST = 1;

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x1B49CB4", Offset = "0x1B45CB4", Length = "0x8")]
	public UserInfoInterface()
	{
	}

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x1B49CBC", Offset = "0x1B45CBC", Length = "0x28")]
	public UserInfoInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x1B49CE4", Offset = "0x1B45CE4", Length = "0xE0")]
	public Result CopyBestDisplayName(ref CopyBestDisplayNameOptions options, out BestDisplayName? outBestDisplayName)
	{
		outBestDisplayName = null;
		return Result.Success;
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0x1B49DC4", Offset = "0x1B45DC4", Length = "0xE0")]
	public Result CopyBestDisplayNameWithPlatform(ref CopyBestDisplayNameWithPlatformOptions options, out BestDisplayName? outBestDisplayName)
	{
		outBestDisplayName = null;
		return Result.Success;
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0x1B49EA4", Offset = "0x1B45EA4", Length = "0xE0")]
	public Result CopyExternalUserInfoByAccountId(ref CopyExternalUserInfoByAccountIdOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		outExternalUserInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x600041B")]
	[Address(RVA = "0x1B49F84", Offset = "0x1B45F84", Length = "0xE0")]
	public Result CopyExternalUserInfoByAccountType(ref CopyExternalUserInfoByAccountTypeOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		outExternalUserInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0x1B4A064", Offset = "0x1B46064", Length = "0xE0")]
	public Result CopyExternalUserInfoByIndex(ref CopyExternalUserInfoByIndexOptions options, out ExternalUserInfo? outExternalUserInfo)
	{
		outExternalUserInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0x1B4A144", Offset = "0x1B46144", Length = "0xE0")]
	public Result CopyUserInfo(ref CopyUserInfoOptions options, out UserInfoData? outUserInfo)
	{
		outUserInfo = null;
		return Result.Success;
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0x1B4A224", Offset = "0x1B46224", Length = "0x9C")]
	public uint GetExternalUserInfoCount(ref GetExternalUserInfoCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0x1B4A2C0", Offset = "0x1B462C0", Length = "0x84")]
	public uint GetLocalPlatformType(ref GetLocalPlatformTypeOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000420")]
	[Address(RVA = "0x1B4A344", Offset = "0x1B46344", Length = "0x17C")]
	public void QueryUserInfo(ref QueryUserInfoOptions options, object clientData, OnQueryUserInfoCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000421")]
	[Address(RVA = "0x1B4A4C0", Offset = "0x1B464C0", Length = "0x17C")]
	public void QueryUserInfoByDisplayName(ref QueryUserInfoByDisplayNameOptions options, object clientData, OnQueryUserInfoByDisplayNameCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000422")]
	[Address(RVA = "0x1B4A63C", Offset = "0x1B4663C", Length = "0x178")]
	public void QueryUserInfoByExternalAccount(ref QueryUserInfoByExternalAccountOptions options, object clientData, OnQueryUserInfoByExternalAccountCallback completionDelegate)
	{
	}
}
