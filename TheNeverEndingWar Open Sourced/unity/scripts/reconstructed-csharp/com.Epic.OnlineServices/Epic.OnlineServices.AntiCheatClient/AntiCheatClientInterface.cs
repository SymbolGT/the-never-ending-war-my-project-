using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x200075B")]
public sealed class AntiCheatClientInterface : Handle
{
	[Token(Token = "0x400142C")]
	public const int ADDEXTERNALINTEGRITYCATALOG_API_LATEST = 1;

	[Token(Token = "0x400142D")]
	public const int ADDNOTIFYCLIENTINTEGRITYVIOLATED_API_LATEST = 1;

	[Token(Token = "0x400142E")]
	public const int ADDNOTIFYMESSAGETOPEER_API_LATEST = 1;

	[Token(Token = "0x400142F")]
	public const int ADDNOTIFYMESSAGETOSERVER_API_LATEST = 1;

	[Token(Token = "0x4001430")]
	public const int ADDNOTIFYPEERACTIONREQUIRED_API_LATEST = 1;

	[Token(Token = "0x4001431")]
	public const int ADDNOTIFYPEERAUTHSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x4001432")]
	public const int BEGINSESSION_API_LATEST = 3;

	[Token(Token = "0x4001433")]
	public const int ENDSESSION_API_LATEST = 1;

	[Token(Token = "0x4001434")]
	public const int GETMODULEBUILDID_API_LATEST = 1;

	[Token(Token = "0x4001435")]
	public const int GETPERSISTENTSETTING_API_LATEST = 1;

	[Token(Token = "0x4001436")]
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

	[Token(Token = "0x4001437")]
	public const int GETSYSTEMCONFIG_API_LATEST = 1;

	[Token(Token = "0x4001438")]
	public const int GETSYSTEMREQUIREMENTSTATUS_API_LATEST = 1;

	[Token(Token = "0x4001439")]
	public const int ONMESSAGETOPEERCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x400143A")]
	public const int ONMESSAGETOSERVERCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x400143B")]
	public static readonly IntPtr PEER_SELF;

	[Token(Token = "0x400143C")]
	public const int PERSISTENTSETTING_MAX_VALUE_LENGTH = 256;

	[Token(Token = "0x400143D")]
	public const int POLLSTATUS_API_LATEST = 1;

	[Token(Token = "0x400143E")]
	public const int PROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x400143F")]
	public const int RECEIVEMESSAGEFROMPEER_API_LATEST = 1;

	[Token(Token = "0x4001440")]
	public const int RECEIVEMESSAGEFROMSERVER_API_LATEST = 1;

	[Token(Token = "0x4001441")]
	public const int REGISTERPEER_API_LATEST = 3;

	[Token(Token = "0x4001442")]
	public const int REGISTERPEER_MAX_AUTHENTICATIONTIMEOUT = 120;

	[Token(Token = "0x4001443")]
	public const int REGISTERPEER_MIN_AUTHENTICATIONTIMEOUT = 40;

	[Token(Token = "0x4001444")]
	public const int RESERVED02_API_LATEST = 1;

	[Token(Token = "0x4001445")]
	public const int SETPERSISTENTSETTING_API_LATEST = 1;

	[Token(Token = "0x4001446")]
	public const int UNPROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x4001447")]
	public const int UNREGISTERPEER_API_LATEST = 1;

	[Token(Token = "0x6001E92")]
	[Address(RVA = "0x1BBB904", Offset = "0x1BB7904", Length = "0x8")]
	public AntiCheatClientInterface()
	{
	}

	[Token(Token = "0x6001E93")]
	[Address(RVA = "0x1BBB90C", Offset = "0x1BB790C", Length = "0x8")]
	public AntiCheatClientInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001E94")]
	[Address(RVA = "0x1BBB914", Offset = "0x1BB7914", Length = "0x9C")]
	public Result AddExternalIntegrityCatalog(ref AddExternalIntegrityCatalogOptions options)
	{
		AddExternalIntegrityCatalogOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_AddExternalIntegrityCatalog(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E95")]
	[Address(RVA = "0x1BBB9B0", Offset = "0x1BB79B0", Length = "0x188")]
	public unsafe ulong AddNotifyClientIntegrityViolated(ref AddNotifyClientIntegrityViolatedOptions options, object clientData, OnClientIntegrityViolatedCallback notificationFn)
	{
		OnClientIntegrityViolatedCallback onClientIntegrityViolatedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onClientIntegrityViolatedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyClientIntegrityViolatedOptions reference = ref *(AddNotifyClientIntegrityViolatedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onClientIntegrityViolatedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyClientIntegrityViolatedOptions*)obj3;
				if (!flag2)
				{
					OnClientIntegrityViolatedCallbackInternal notificationFn2 = OnClientIntegrityViolatedCallbackInternalImplementation.Delegate;
					AddNotifyClientIntegrityViolatedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatClient_AddNotifyClientIntegrityViolated(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001E96")]
	[Address(RVA = "0x1BBBBEC", Offset = "0x1BB7BEC", Length = "0x188")]
	public unsafe ulong AddNotifyMessageToPeer(ref AddNotifyMessageToPeerOptions options, object clientData, OnMessageToPeerCallback notificationFn)
	{
		OnMessageToPeerCallback onMessageToPeerCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onMessageToPeerCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyMessageToPeerOptions reference = ref *(AddNotifyMessageToPeerOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onMessageToPeerCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyMessageToPeerOptions*)obj3;
				if (!flag2)
				{
					OnMessageToPeerCallbackInternal notificationFn2 = OnMessageToPeerCallbackInternalImplementation.Delegate;
					AddNotifyMessageToPeerOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatClient_AddNotifyMessageToPeer(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001E97")]
	[Address(RVA = "0x1BBBE28", Offset = "0x1BB7E28", Length = "0x188")]
	public unsafe ulong AddNotifyMessageToServer(ref AddNotifyMessageToServerOptions options, object clientData, OnMessageToServerCallback notificationFn)
	{
		OnMessageToServerCallback onMessageToServerCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onMessageToServerCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyMessageToServerOptions reference = ref *(AddNotifyMessageToServerOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onMessageToServerCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyMessageToServerOptions*)obj3;
				if (!flag2)
				{
					OnMessageToServerCallbackInternal notificationFn2 = OnMessageToServerCallbackInternalImplementation.Delegate;
					AddNotifyMessageToServerOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatClient_AddNotifyMessageToServer(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001E98")]
	[Address(RVA = "0x1BBC064", Offset = "0x1BB8064", Length = "0x188")]
	public unsafe ulong AddNotifyPeerActionRequired(ref AddNotifyPeerActionRequiredOptions options, object clientData, OnPeerActionRequiredCallback notificationFn)
	{
		OnPeerActionRequiredCallback onPeerActionRequiredCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPeerActionRequiredCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyPeerActionRequiredOptions reference = ref *(AddNotifyPeerActionRequiredOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onPeerActionRequiredCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyPeerActionRequiredOptions*)obj3;
				if (!flag2)
				{
					OnPeerActionRequiredCallbackInternal notificationFn2 = OnPeerActionRequiredCallbackInternalImplementation.Delegate;
					AddNotifyPeerActionRequiredOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatClient_AddNotifyPeerActionRequired(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001E99")]
	[Address(RVA = "0x1BBC2A0", Offset = "0x1BB82A0", Length = "0x188")]
	public unsafe ulong AddNotifyPeerAuthStatusChanged(ref AddNotifyPeerAuthStatusChangedOptions options, object clientData, OnPeerAuthStatusChangedCallback notificationFn)
	{
		OnPeerAuthStatusChangedCallback onPeerAuthStatusChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPeerAuthStatusChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyPeerAuthStatusChangedOptions reference = ref *(AddNotifyPeerAuthStatusChangedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01b8;
				}
				if (array.Length == 0)
				{
					goto IL_01d0;
				}
				object obj5 = array + 32;
				obj5 = onPeerAuthStatusChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyPeerAuthStatusChangedOptions*)obj3;
				if (!flag2)
				{
					OnPeerAuthStatusChangedCallbackInternal notificationFn2 = OnPeerAuthStatusChangedCallbackInternalImplementation.Delegate;
					AddNotifyPeerAuthStatusChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatClient_AddNotifyPeerAuthStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01b8;
		IL_01b8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01d0;
		IL_01d0:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6001E9A")]
	[Address(RVA = "0x1BBC4DC", Offset = "0x1BB84DC", Length = "0xA0")]
	public Result BeginSession(ref BeginSessionOptions options)
	{
		BeginSessionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_BeginSession(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E9B")]
	[Address(RVA = "0x1BBC604", Offset = "0x1BB8604", Length = "0x88")]
	public Result EndSession(ref EndSessionOptions options)
	{
		if ((object)this != null)
		{
			EndSessionOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_EndSession(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E9C")]
	[Address(RVA = "0x1BBC698", Offset = "0x1BB8698", Length = "0x98")]
	public Result GetModuleBuildId(ref GetModuleBuildIdOptions options, out uint outModuleBuildId)
	{
		if ((object)this != null)
		{
			GetModuleBuildIdOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_GetModuleBuildId(base.InnerHandle__BackingField, ref options2, out outModuleBuildId);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E9D")]
	[Address(RVA = "0x1BBC73C", Offset = "0x1BB873C", Length = "0xFC")]
	public Result GetPersistentSetting(ref GetPersistentSettingOptions options, out PersistentSettingValue outValue, out Utf8String outValueStringBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(options.OutValueStringBufferLength__BackingField);
		if ((object)this != null)
		{
			GetPersistentSettingOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_GetPersistentSetting(base.InnerHandle__BackingField, ref options2, out var outValue2, intPtr);
			Helper.Dispose(ref options2);
			Helper.Get<PersistentSettingValueInternal, PersistentSettingValue>(ref outValue2, out outValue);
			Helper.Get(intPtr, out outValueStringBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E9E")]
	[Address(RVA = "0x1BBC854", Offset = "0x1BB8854", Length = "0xA4")]
	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
	{
		if ((object)this != null)
		{
			GetProtectMessageOutputLengthOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_GetProtectMessageOutputLength(base.InnerHandle__BackingField, ref options2, out outBufferSizeBytes);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001E9F")]
	[Address(RVA = "0x1BBC90C", Offset = "0x1BB890C", Length = "0x98")]
	public Result GetSystemConfig(ref GetSystemConfigOptions options, out AntiCheatCommonClientSystemConfig outSystemConfig)
	{
		if ((object)this != null)
		{
			GetSystemConfigOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_GetSystemConfig(base.InnerHandle__BackingField, ref options2, out outSystemConfig);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA0")]
	[Address(RVA = "0x1BBC9B0", Offset = "0x1BB89B0", Length = "0xE8")]
	public Result GetSystemRequirementStatus(ref GetSystemRequirementStatusOptions options, out AntiCheatClientSystemRequirementStatus outRequirementStatus, out Utf8String outReason)
	{
		IntPtr intPtr = Helper.AddAllocation(options.OutReasonLength__BackingField);
		if ((object)this != null)
		{
			GetSystemRequirementStatusOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_GetSystemRequirementStatus(base.InnerHandle__BackingField, ref options2, out outRequirementStatus, intPtr);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outReason);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA1")]
	[Address(RVA = "0x1BBCAB4", Offset = "0x1BB8AB4", Length = "0xE8")]
	public Result PollStatus(ref PollStatusOptions options, out AntiCheatClientViolationType outViolationType, out Utf8String outMessage)
	{
		IntPtr intPtr = Helper.AddAllocation(options.OutMessageLength__BackingField);
		if ((object)this != null)
		{
			PollStatusOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_PollStatus(base.InnerHandle__BackingField, ref options2, out outViolationType, intPtr);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outMessage);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA2")]
	[Address(RVA = "0x1BBCBB0", Offset = "0x1BB8BB0", Length = "0xE0")]
	public unsafe Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		ProtectMessageOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr outBuffer2 = Helper.AddPinnedBuffer(outBuffer);
		if ((object)this != null)
		{
			IntPtr intPtr = default;
			Result result = Bindings.EOS_AntiCheatClient_ProtectMessage(base.InnerHandle__BackingField, ref options2, outBuffer2, out *(uint*)intPtr);
			Helper.Dispose(ref options2);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA3")]
	[Address(RVA = "0x1BBCD20", Offset = "0x1BB8D20", Length = "0xA0")]
	public Result ReceiveMessageFromPeer(ref ReceiveMessageFromPeerOptions options)
	{
		ReceiveMessageFromPeerOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromPeer(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA4")]
	[Address(RVA = "0x1BBCE4C", Offset = "0x1BB8E4C", Length = "0x9C")]
	public Result ReceiveMessageFromServer(ref ReceiveMessageFromServerOptions options)
	{
		ReceiveMessageFromServerOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_ReceiveMessageFromServer(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA5")]
	[Address(RVA = "0x1BBCF6C", Offset = "0x1BB8F6C", Length = "0xA8")]
	public Result RegisterPeer(ref RegisterPeerOptions options)
	{
		RegisterPeerOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_RegisterPeer(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EA6")]
	[Address(RVA = "0x1BBD0D0", Offset = "0x1BB90D0", Length = "0x74")]
	public void RemoveNotifyClientIntegrityViolated(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyClientIntegrityViolated(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001EA7")]
	[Address(RVA = "0x1BBD144", Offset = "0x1BB9144", Length = "0x74")]
	public void RemoveNotifyMessageToPeer(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToPeer(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001EA8")]
	[Address(RVA = "0x1BBD1B8", Offset = "0x1BB91B8", Length = "0x74")]
	public void RemoveNotifyMessageToServer(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyMessageToServer(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001EA9")]
	[Address(RVA = "0x1BBD22C", Offset = "0x1BB922C", Length = "0x74")]
	public void RemoveNotifyPeerActionRequired(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyPeerActionRequired(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001EAA")]
	[Address(RVA = "0x1BBD2A0", Offset = "0x1BB92A0", Length = "0x74")]
	public void RemoveNotifyPeerAuthStatusChanged(ulong notificationId)
	{
		Bindings.EOS_AntiCheatClient_RemoveNotifyPeerAuthStatusChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001EAB")]
	[Address(RVA = "0x1BBD314", Offset = "0x1BB9314", Length = "0xBC")]
	public Result Reserved02(ref Reserved02Options options)
	{
		Reserved02OptionsInternal options2 = default;
		options2.Dispose();
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_Reserved02(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EAC")]
	[Address(RVA = "0x1BBD418", Offset = "0x1BB9418", Length = "0xA0")]
	public Result SetPersistentSetting(ref SetPersistentSettingOptions options)
	{
		SetPersistentSettingOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatClient_SetPersistentSetting(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EAD")]
	[Address(RVA = "0x1BBD58C", Offset = "0x1BB958C", Length = "0xE0")]
	public unsafe Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		UnprotectMessageOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr outBuffer2 = Helper.AddPinnedBuffer(outBuffer);
		if ((object)this != null)
		{
			IntPtr intPtr = default;
			Result result = Bindings.EOS_AntiCheatClient_UnprotectMessage(base.InnerHandle__BackingField, ref options2, outBuffer2, out *(uint*)intPtr);
			Helper.Dispose(ref options2);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EAE")]
	[Address(RVA = "0x1BBD6FC", Offset = "0x1BB96FC", Length = "0x9C")]
	public Result UnregisterPeer(ref UnregisterPeerOptions options)
	{
		if ((object)this != null)
		{
			UnregisterPeerOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatClient_UnregisterPeer(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001EAF")]
	[Address(RVA = "0x1BBD7AC", Offset = "0x1BB97AC", Length = "0x54")]
	static AntiCheatClientInterface()
	{
		// not recovered: Unmanaged memory load: [3CE0290]
		object obj = 0;
		IntPtr intPtr = (IntPtr)(-1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		obj3 = (nint)intPtr;
	}
}
