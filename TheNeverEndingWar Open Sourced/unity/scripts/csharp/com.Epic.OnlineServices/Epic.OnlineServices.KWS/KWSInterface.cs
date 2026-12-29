using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000522")]
public sealed class KWSInterface : Handle
{
	[Token(Token = "0x4000E18")]
	public const int ADDNOTIFYPERMISSIONSUPDATERECEIVED_API_LATEST = 1;

	[Token(Token = "0x4000E19")]
	public const int COPYPERMISSIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000E1A")]
	public const int CREATEUSER_API_LATEST = 1;

	[Token(Token = "0x4000E1B")]
	public const int GETPERMISSIONBYKEY_API_LATEST = 1;

	[Token(Token = "0x4000E1C")]
	public const int GETPERMISSIONSCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000E1D")]
	public const int MAX_PERMISSIONS = 16;

	[Token(Token = "0x4000E1E")]
	public const int MAX_PERMISSION_LENGTH = 32;

	[Token(Token = "0x4000E1F")]
	public const int PERMISSIONSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000E20")]
	public const int QUERYAGEGATE_API_LATEST = 1;

	[Token(Token = "0x4000E21")]
	public const int QUERYPERMISSIONS_API_LATEST = 1;

	[Token(Token = "0x4000E22")]
	public const int REQUESTPERMISSIONS_API_LATEST = 1;

	[Token(Token = "0x4000E23")]
	public const int UPDATEPARENTEMAIL_API_LATEST = 1;

	[Token(Token = "0x6001609")]
	[Address(RVA = "0x1B98480", Offset = "0x1B94480", Length = "0x8")]
	public KWSInterface()
	{
	}

	[Token(Token = "0x600160A")]
	[Address(RVA = "0x1B98488", Offset = "0x1B94488", Length = "0x8")]
	public KWSInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600160B")]
	[Address(RVA = "0x1B98490", Offset = "0x1B94490", Length = "0x188")]
	public ulong AddNotifyPermissionsUpdateReceived(ref AddNotifyPermissionsUpdateReceivedOptions options, object clientData, OnPermissionsUpdateReceivedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x600160C")]
	[Address(RVA = "0x1B986CC", Offset = "0x1B946CC", Length = "0xE8")]
	public Result CopyPermissionByIndex(ref CopyPermissionByIndexOptions options, out PermissionStatus? outPermission)
	{
		outPermission = null;
		return Result.Success;
	}

	[Token(Token = "0x600160D")]
	[Address(RVA = "0x1B987B4", Offset = "0x1B947B4", Length = "0x180")]
	public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate)
	{
	}

	[Token(Token = "0x600160E")]
	[Address(RVA = "0x1B989E8", Offset = "0x1B949E8", Length = "0xB0")]
	public Result GetPermissionByKey(ref GetPermissionByKeyOptions options, out KWSPermissionStatus outPermission)
	{
		outPermission = default;
		return Result.Success;
	}

	[Token(Token = "0x600160F")]
	[Address(RVA = "0x1B98A98", Offset = "0x1B94A98", Length = "0x9C")]
	public int GetPermissionsCount(ref GetPermissionsCountOptions options)
	{
		return 0;
	}

	[Token(Token = "0x6001610")]
	[Address(RVA = "0x1B98B34", Offset = "0x1B94B34", Length = "0x180")]
	public void QueryAgeGate(ref QueryAgeGateOptions options, object clientData, OnQueryAgeGateCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001611")]
	[Address(RVA = "0x1B98D68", Offset = "0x1B94D68", Length = "0x184")]
	public void QueryPermissions(ref QueryPermissionsOptions options, object clientData, OnQueryPermissionsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001612")]
	[Address(RVA = "0x1B98EEC", Offset = "0x1B94EEC", Length = "0x74")]
	public void RemoveNotifyPermissionsUpdateReceived(ulong inId)
	{
	}

	[Token(Token = "0x6001613")]
	[Address(RVA = "0x1B98F60", Offset = "0x1B94F60", Length = "0x188")]
	public void RequestPermissions(ref RequestPermissionsOptions options, object clientData, OnRequestPermissionsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6001614")]
	[Address(RVA = "0x1B990E8", Offset = "0x1B950E8", Length = "0x18C")]
	public void UpdateParentEmail(ref UpdateParentEmailOptions options, object clientData, OnUpdateParentEmailCallback completionDelegate)
	{
	}
}
