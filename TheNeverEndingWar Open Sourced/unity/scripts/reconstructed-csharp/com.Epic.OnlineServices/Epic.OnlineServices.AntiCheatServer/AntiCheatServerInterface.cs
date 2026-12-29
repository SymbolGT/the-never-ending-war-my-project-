using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006F6")]
public sealed class AntiCheatServerInterface : Handle
{
	[Token(Token = "0x4001299")]
	public const int ADDNOTIFYCLIENTACTIONREQUIRED_API_LATEST = 1;

	[Token(Token = "0x400129A")]
	public const int ADDNOTIFYCLIENTAUTHSTATUSCHANGED_API_LATEST = 1;

	[Token(Token = "0x400129B")]
	public const int ADDNOTIFYMESSAGETOCLIENT_API_LATEST = 1;

	[Token(Token = "0x400129C")]
	public const int BEGINSESSION_API_LATEST = 3;

	[Token(Token = "0x400129D")]
	public const int BEGINSESSION_MAX_REGISTERTIMEOUT = 120;

	[Token(Token = "0x400129E")]
	public const int BEGINSESSION_MIN_REGISTERTIMEOUT = 10;

	[Token(Token = "0x400129F")]
	public const int ENDSESSION_API_LATEST = 1;

	[Token(Token = "0x40012A0")]
	public const int GETPROTECTMESSAGEOUTPUTLENGTH_API_LATEST = 1;

	[Token(Token = "0x40012A1")]
	public const int ONMESSAGETOCLIENTCALLBACK_MAX_MESSAGE_SIZE = 512;

	[Token(Token = "0x40012A2")]
	public const int PROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x40012A3")]
	public const int RECEIVEMESSAGEFROMCLIENT_API_LATEST = 1;

	[Token(Token = "0x40012A4")]
	public const int REGISTERCLIENT_API_LATEST = 4;

	[Token(Token = "0x40012A5")]
	public const int SETCLIENTNETWORKSTATE_API_LATEST = 1;

	[Token(Token = "0x40012A6")]
	public const int UNPROTECTMESSAGE_API_LATEST = 1;

	[Token(Token = "0x40012A7")]
	public const int UNREGISTERCLIENT_API_LATEST = 1;

	[Token(Token = "0x6001D14")]
	[Address(RVA = "0x1BB7044", Offset = "0x1BB3044", Length = "0x8")]
	public AntiCheatServerInterface()
	{
	}

	[Token(Token = "0x6001D15")]
	[Address(RVA = "0x1BB704C", Offset = "0x1BB304C", Length = "0x8")]
	public AntiCheatServerInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001D16")]
	[Address(RVA = "0x1BB7054", Offset = "0x1BB3054", Length = "0x188")]
	public unsafe ulong AddNotifyClientActionRequired(ref AddNotifyClientActionRequiredOptions options, object clientData, OnClientActionRequiredCallback notificationFn)
	{
		OnClientActionRequiredCallback onClientActionRequiredCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onClientActionRequiredCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyClientActionRequiredOptions reference = ref *(AddNotifyClientActionRequiredOptions*)1;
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
				obj5 = onClientActionRequiredCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyClientActionRequiredOptions*)obj3;
				if (!flag2)
				{
					OnClientActionRequiredCallbackInternal notificationFn2 = OnClientActionRequiredCallbackInternalImplementation.Delegate;
					AddNotifyClientActionRequiredOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatServer_AddNotifyClientActionRequired(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001D17")]
	[Address(RVA = "0x1BB7290", Offset = "0x1BB3290", Length = "0x188")]
	public unsafe ulong AddNotifyClientAuthStatusChanged(ref AddNotifyClientAuthStatusChangedOptions options, object clientData, OnClientAuthStatusChangedCallback notificationFn)
	{
		OnClientAuthStatusChangedCallback onClientAuthStatusChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onClientAuthStatusChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyClientAuthStatusChangedOptions reference = ref *(AddNotifyClientAuthStatusChangedOptions*)1;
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
				obj5 = onClientAuthStatusChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyClientAuthStatusChangedOptions*)obj3;
				if (!flag2)
				{
					OnClientAuthStatusChangedCallbackInternal notificationFn2 = OnClientAuthStatusChangedCallbackInternalImplementation.Delegate;
					AddNotifyClientAuthStatusChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatServer_AddNotifyClientAuthStatusChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001D18")]
	[Address(RVA = "0x1BB74CC", Offset = "0x1BB34CC", Length = "0x188")]
	public unsafe ulong AddNotifyMessageToClient(ref AddNotifyMessageToClientOptions options, object clientData, OnMessageToClientCallback notificationFn)
	{
		OnMessageToClientCallback onMessageToClientCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onMessageToClientCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyMessageToClientOptions reference = ref *(AddNotifyMessageToClientOptions*)1;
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
				obj5 = onMessageToClientCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyMessageToClientOptions*)obj3;
				if (!flag2)
				{
					OnMessageToClientCallbackInternal notificationFn2 = OnMessageToClientCallbackInternalImplementation.Delegate;
					AddNotifyMessageToClientOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_AntiCheatServer_AddNotifyMessageToClient(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6001D19")]
	[Address(RVA = "0x1BB7708", Offset = "0x1BB3708", Length = "0xA0")]
	public Result BeginSession(ref BeginSessionOptions options)
	{
		BeginSessionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_BeginSession(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1A")]
	[Address(RVA = "0x1BB784C", Offset = "0x1BB384C", Length = "0x88")]
	public Result EndSession(ref EndSessionOptions options)
	{
		if ((object)this != null)
		{
			EndSessionOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_EndSession(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1B")]
	[Address(RVA = "0x1BB78E0", Offset = "0x1BB38E0", Length = "0xA4")]
	public Result GetProtectMessageOutputLength(ref GetProtectMessageOutputLengthOptions options, out uint outBufferSizeBytes)
	{
		if ((object)this != null)
		{
			GetProtectMessageOutputLengthOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_GetProtectMessageOutputLength(base.InnerHandle__BackingField, ref options2, out outBufferSizeBytes);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1C")]
	[Address(RVA = "0x1BB7998", Offset = "0x1BB3998", Length = "0xA0")]
	public Result LogEvent(ref LogEventOptions options)
	{
		LogEventOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_LogEvent(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1D")]
	[Address(RVA = "0x1BB7AE0", Offset = "0x1BB3AE0", Length = "0x9C")]
	public Result LogGameRoundEnd(ref LogGameRoundEndOptions options)
	{
		if ((object)this != null)
		{
			LogGameRoundEndOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_LogGameRoundEnd(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1E")]
	[Address(RVA = "0x1BB7B90", Offset = "0x1BB3B90", Length = "0xA4")]
	public Result LogGameRoundStart(ref LogGameRoundStartOptions options)
	{
		LogGameRoundStartOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_LogGameRoundStart(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D1F")]
	[Address(RVA = "0x1BB7CE4", Offset = "0x1BB3CE4", Length = "0x9C")]
	public Result LogPlayerDespawn(ref LogPlayerDespawnOptions options)
	{
		if ((object)this != null)
		{
			LogPlayerDespawnOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerDespawn(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D20")]
	[Address(RVA = "0x1BB7D94", Offset = "0x1BB3D94", Length = "0xA0")]
	public Result LogPlayerRevive(ref LogPlayerReviveOptions options)
	{
		if ((object)this != null)
		{
			LogPlayerReviveOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerRevive(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D21")]
	[Address(RVA = "0x1BB7E50", Offset = "0x1BB3E50", Length = "0xA4")]
	public Result LogPlayerSpawn(ref LogPlayerSpawnOptions options)
	{
		if ((object)this != null)
		{
			LogPlayerSpawnOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerSpawn(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D22")]
	[Address(RVA = "0x1BB7F18", Offset = "0x1BB3F18", Length = "0xAC")]
	public Result LogPlayerTakeDamage(ref LogPlayerTakeDamageOptions options)
	{
		LogPlayerTakeDamageOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerTakeDamage(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D23")]
	[Address(RVA = "0x1BB81AC", Offset = "0x1BB41AC", Length = "0xA8")]
	public Result LogPlayerTick(ref LogPlayerTickOptions options)
	{
		LogPlayerTickOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerTick(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D24")]
	[Address(RVA = "0x1BB8368", Offset = "0x1BB4368", Length = "0xB4")]
	public Result LogPlayerUseAbility(ref LogPlayerUseAbilityOptions options)
	{
		if ((object)this != null)
		{
			LogPlayerUseAbilityOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerUseAbility(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D25")]
	[Address(RVA = "0x1BB8448", Offset = "0x1BB4448", Length = "0x9C")]
	public Result LogPlayerUseWeapon(ref LogPlayerUseWeaponOptions options)
	{
		LogPlayerUseWeaponOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_LogPlayerUseWeapon(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D26")]
	[Address(RVA = "0x1BB859C", Offset = "0x1BB459C", Length = "0xE4")]
	public unsafe Result ProtectMessage(ref ProtectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		ProtectMessageOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr outBuffer2 = Helper.AddPinnedBuffer(outBuffer);
		if ((object)this != null)
		{
			IntPtr intPtr = default;
			Result result = Bindings.EOS_AntiCheatServer_ProtectMessage(base.InnerHandle__BackingField, ref options2, outBuffer2, out *(uint*)intPtr);
			Helper.Dispose(ref options2);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D27")]
	[Address(RVA = "0x1BB8718", Offset = "0x1BB4718", Length = "0xA0")]
	public Result ReceiveMessageFromClient(ref ReceiveMessageFromClientOptions options)
	{
		ReceiveMessageFromClientOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_ReceiveMessageFromClient(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D28")]
	[Address(RVA = "0x1BB8844", Offset = "0x1BB4844", Length = "0xA8")]
	public Result RegisterClient(ref RegisterClientOptions options)
	{
		RegisterClientOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_RegisterClient(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D29")]
	[Address(RVA = "0x1BB89B4", Offset = "0x1BB49B4", Length = "0xA0")]
	public Result RegisterEvent(ref RegisterEventOptions options)
	{
		RegisterEventOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_RegisterEvent(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D2A")]
	[Address(RVA = "0x1BB8B0C", Offset = "0x1BB4B0C", Length = "0x74")]
	public void RemoveNotifyClientActionRequired(ulong notificationId)
	{
		Bindings.EOS_AntiCheatServer_RemoveNotifyClientActionRequired(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001D2B")]
	[Address(RVA = "0x1BB8B80", Offset = "0x1BB4B80", Length = "0x74")]
	public void RemoveNotifyClientAuthStatusChanged(ulong notificationId)
	{
		Bindings.EOS_AntiCheatServer_RemoveNotifyClientAuthStatusChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001D2C")]
	[Address(RVA = "0x1BB8BF4", Offset = "0x1BB4BF4", Length = "0x74")]
	public void RemoveNotifyMessageToClient(ulong notificationId)
	{
		Bindings.EOS_AntiCheatServer_RemoveNotifyMessageToClient(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6001D2D")]
	[Address(RVA = "0x1BB8C68", Offset = "0x1BB4C68", Length = "0xA4")]
	public Result SetClientDetails(ref SetClientDetailsOptions options)
	{
		if ((object)this != null)
		{
			SetClientDetailsOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_SetClientDetails(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D2E")]
	[Address(RVA = "0x1BB8D30", Offset = "0x1BB4D30", Length = "0xA0")]
	public Result SetClientNetworkState(ref SetClientNetworkStateOptions options)
	{
		SetClientNetworkStateOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_SetClientNetworkState(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D2F")]
	[Address(RVA = "0x1BB8E50", Offset = "0x1BB4E50", Length = "0x9C")]
	public Result SetGameSessionId(ref SetGameSessionIdOptions options)
	{
		SetGameSessionIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_AntiCheatServer_SetGameSessionId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D30")]
	[Address(RVA = "0x1BB8F68", Offset = "0x1BB4F68", Length = "0xE4")]
	public unsafe Result UnprotectMessage(ref UnprotectMessageOptions options, ArraySegment<byte> outBuffer, out uint outBytesWritten)
	{
		UnprotectMessageOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr outBuffer2 = Helper.AddPinnedBuffer(outBuffer);
		if ((object)this != null)
		{
			IntPtr intPtr = default;
			Result result = Bindings.EOS_AntiCheatServer_UnprotectMessage(base.InnerHandle__BackingField, ref options2, outBuffer2, out *(uint*)intPtr);
			Helper.Dispose(ref options2);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001D31")]
	[Address(RVA = "0x1BB90E4", Offset = "0x1BB50E4", Length = "0x9C")]
	public Result UnregisterClient(ref UnregisterClientOptions options)
	{
		if ((object)this != null)
		{
			UnregisterClientOptionsInternal options2 = default;
			Result result = Bindings.EOS_AntiCheatServer_UnregisterClient(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
