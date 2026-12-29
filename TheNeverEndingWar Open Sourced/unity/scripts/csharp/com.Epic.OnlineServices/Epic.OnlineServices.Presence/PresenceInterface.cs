using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000332")]
public sealed class PresenceInterface : Handle
{
	[Token(Token = "0x400093D")]
	public const int ADDNOTIFYJOINGAMEACCEPTED_API_LATEST = 2;

	[Token(Token = "0x400093E")]
	public const int ADDNOTIFYONPRESENCECHANGED_API_LATEST = 1;

	[Token(Token = "0x400093F")]
	public const int COPYPRESENCE_API_LATEST = 3;

	[Token(Token = "0x4000940")]
	public const int CREATEPRESENCEMODIFICATION_API_LATEST = 1;

	[Token(Token = "0x4000941")]
	public const int DATARECORD_API_LATEST = 1;

	[Token(Token = "0x4000942")]
	public const int DATA_MAX_KEYS = 32;

	[Token(Token = "0x4000943")]
	public const int DATA_MAX_KEY_LENGTH = 64;

	[Token(Token = "0x4000944")]
	public const int DATA_MAX_VALUE_LENGTH = 255;

	[Token(Token = "0x4000945")]
	public const int DELETEDATA_API_LATEST = 1;

	[Token(Token = "0x4000946")]
	public const int GETJOININFO_API_LATEST = 1;

	[Token(Token = "0x4000947")]
	public const int HASEXPLICITPRESENCE_API_LATEST = 1;

	[Token(Token = "0x4000948")]
	public const int HASPRESENCE_API_LATEST = 1;

	[Token(Token = "0x4000949")]
	public const int INFO_API_LATEST = 3;

	[Token(Token = "0x400094A")]
	public static readonly Utf8String KEY_PLATFORM_PRESENCE;

	[Token(Token = "0x400094B")]
	public const int PRESENCEMODIFICATION_DATARECORDID_API_LATEST = 1;

	[Token(Token = "0x400094C")]
	public const int PRESENCEMODIFICATION_DELETEDATA_API_LATEST = 1;

	[Token(Token = "0x400094D")]
	public const int PRESENCEMODIFICATION_JOININFO_MAX_LENGTH = 255;

	[Token(Token = "0x400094E")]
	public const int PRESENCEMODIFICATION_SETDATA_API_LATEST = 1;

	[Token(Token = "0x400094F")]
	public const int PRESENCEMODIFICATION_SETJOININFO_API_LATEST = 1;

	[Token(Token = "0x4000950")]
	public const int PRESENCEMODIFICATION_SETRAWRICHTEXT_API_LATEST = 1;

	[Token(Token = "0x4000951")]
	public const int PRESENCEMODIFICATION_SETSTATUS_API_LATEST = 1;

	[Token(Token = "0x4000952")]
	public const int PRESENCEMODIFICATION_SETTEMPLATEDATA_API_LATEST = 1;

	[Token(Token = "0x4000953")]
	public const int PRESENCEMODIFICATION_SETTEMPLATEID_API_LATEST = 1;

	[Token(Token = "0x4000954")]
	public const int QUERYPRESENCE_API_LATEST = 1;

	[Token(Token = "0x4000955")]
	public const int RICH_TEXT_MAX_VALUE_LENGTH = 255;

	[Token(Token = "0x4000956")]
	public const int SETDATA_API_LATEST = 1;

	[Token(Token = "0x4000957")]
	public const int SETPRESENCE_API_LATEST = 1;

	[Token(Token = "0x4000958")]
	public const int SETRAWRICHTEXT_API_LATEST = 1;

	[Token(Token = "0x4000959")]
	public const int SETSTATUS_API_LATEST = 1;

	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0x1B7878C", Offset = "0x1B7478C", Length = "0x8")]
	public PresenceInterface()
	{
	}

	[Token(Token = "0x6000ED5")]
	[Address(RVA = "0x1B78794", Offset = "0x1B74794", Length = "0x8")]
	public PresenceInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0x1B7879C", Offset = "0x1B7479C", Length = "0x188")]
	public ulong AddNotifyJoinGameAccepted(ref AddNotifyJoinGameAcceptedOptions options, object clientData, OnJoinGameAcceptedCallback notificationFn)
	{
		return 0uL;
	}

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0x1B78924", Offset = "0x1B74924", Length = "0x188")]
	public ulong AddNotifyOnPresenceChanged(ref AddNotifyOnPresenceChangedOptions options, object clientData, OnPresenceChangedCallback notificationHandler)
	{
		return 0uL;
	}

	[Token(Token = "0x6000ED8")]
	[Address(RVA = "0x1B78AAC", Offset = "0x1B74AAC", Length = "0xE8")]
	public Result CopyPresence(ref CopyPresenceOptions options, out Info? outPresence)
	{
		outPresence = null;
		return Result.Success;
	}

	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x1B78B94", Offset = "0x1B74B94", Length = "0xD4")]
	public Result CreatePresenceModification(ref CreatePresenceModificationOptions options, out PresenceModification outPresenceModificationHandle)
	{
		outPresenceModificationHandle = null;
		return Result.Success;
	}

	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0x1B78C68", Offset = "0x1B74C68", Length = "0xE8")]
	public Result GetJoinInfo(ref GetJoinInfoOptions options, out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0x1B78D50", Offset = "0x1B74D50", Length = "0xB0")]
	public bool HasExplicitPresence(ref HasExplicitPresenceOptions options)
	{
		return false;
	}

	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0x1B78E00", Offset = "0x1B74E00", Length = "0xB4")]
	public bool HasPresence(ref HasPresenceOptions options)
	{
		return false;
	}

	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0x1B78EB4", Offset = "0x1B74EB4", Length = "0x184")]
	public void QueryPresence(ref QueryPresenceOptions options, object clientData, OnQueryPresenceCompleteCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0x1B790C4", Offset = "0x1B750C4", Length = "0x74")]
	public void RemoveNotifyJoinGameAccepted(ulong inId)
	{
	}

	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0x1B79138", Offset = "0x1B75138", Length = "0x74")]
	public void RemoveNotifyOnPresenceChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0x1B791AC", Offset = "0x1B751AC", Length = "0x184")]
	public void SetPresence(ref SetPresenceOptions options, object clientData, SetPresenceCompleteCallback completionDelegate)
	{
	}
}
