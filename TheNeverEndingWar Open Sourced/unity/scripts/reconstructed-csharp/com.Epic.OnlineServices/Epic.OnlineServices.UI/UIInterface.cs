using System;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x20000AE")]
public sealed class UIInterface : Handle
{
	[Token(Token = "0x4000324")]
	public const int ACKNOWLEDGECORRELATIONID_API_LATEST = 1;

	[Token(Token = "0x4000325")]
	public const int ACKNOWLEDGEEVENTID_API_LATEST = 1;

	[Token(Token = "0x4000326")]
	public const int ADDNOTIFYDISPLAYSETTINGSUPDATED_API_LATEST = 1;

	[Token(Token = "0x4000327")]
	public const int ADDNOTIFYMEMORYMONITOROPTIONS_API_LATEST = 1;

	[Token(Token = "0x4000328")]
	public const int ADDNOTIFYMEMORYMONITOR_API_LATEST = 1;

	[Token(Token = "0x4000329")]
	public const int ADDNOTIFYONSCREENKEYBOARDREQUESTED_API_LATEST = 1;

	[Token(Token = "0x400032A")]
	public const int CONFIGUREONSCREENKEYBOARD_API_LATEST = 1;

	[Token(Token = "0x400032B")]
	public const int EVENTID_INVALID = 0;

	[Token(Token = "0x400032C")]
	public const int GETFRIENDSEXCLUSIVEINPUT_API_LATEST = 1;

	[Token(Token = "0x400032D")]
	public const int GETFRIENDSVISIBLE_API_LATEST = 1;

	[Token(Token = "0x400032E")]
	public const int GETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	[Token(Token = "0x400032F")]
	public const int GETTOGGLEFRIENDSKEY_API_LATEST = 1;

	[Token(Token = "0x4000330")]
	public const int HIDEFRIENDS_API_LATEST = 1;

	[Token(Token = "0x4000331")]
	public const int ISSOCIALOVERLAYPAUSED_API_LATEST = 1;

	[Token(Token = "0x4000332")]
	public const int PAUSESOCIALOVERLAY_API_LATEST = 1;

	[Token(Token = "0x4000333")]
	public const int PREPRESENT_API_LATEST = 1;

	[Token(Token = "0x4000334")]
	public const int RECT_API_LATEST = 1;

	[Token(Token = "0x4000335")]
	public const int REPORTINPUTSTATE_API_LATEST = 2;

	[Token(Token = "0x4000336")]
	public const int SETDISPLAYPREFERENCE_API_LATEST = 1;

	[Token(Token = "0x4000337")]
	public const int SETTOGGLEFRIENDSBUTTON_API_LATEST = 1;

	[Token(Token = "0x4000338")]
	public const int SETTOGGLEFRIENDSKEY_API_LATEST = 1;

	[Token(Token = "0x4000339")]
	public const int SHOWBLOCKPLAYER_API_LATEST = 1;

	[Token(Token = "0x400033A")]
	public const int SHOWFRIENDS_API_LATEST = 1;

	[Token(Token = "0x400033B")]
	public const int SHOWNATIVEPROFILE_API_LATEST = 1;

	[Token(Token = "0x400033C")]
	public const int SHOWREPORTPLAYER_API_LATEST = 1;

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1B4E028", Offset = "0x1B4A028", Length = "0x8")]
	public UIInterface()
	{
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1B4E030", Offset = "0x1B4A030", Length = "0x28")]
	public UIInterface(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1B4E058", Offset = "0x1B4A058", Length = "0xA4")]
	public Result AcknowledgeEventId(ref AcknowledgeEventIdOptions options)
	{
		if ((object)this != null)
		{
			AcknowledgeEventIdOptionsInternal options2 = default;
			Result result = Bindings.EOS_UI_AcknowledgeEventId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1B4E0FC", Offset = "0x1B4A0FC", Length = "0x17C")]
	public unsafe ulong AddNotifyDisplaySettingsUpdated(ref AddNotifyDisplaySettingsUpdatedOptions options, object clientData, OnDisplaySettingsUpdatedCallback notificationFn)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (notificationFn != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyDisplaySettingsUpdatedOptions reference = ref *(AddNotifyDisplaySettingsUpdatedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v80 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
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
				obj5 = notificationFn;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyDisplaySettingsUpdatedOptions*)obj3;
				if (!flag2)
				{
					OnDisplaySettingsUpdatedCallbackInternal notificationFn2 = OnDisplaySettingsUpdatedCallbackInternalImplementation.Delegate;
					AddNotifyDisplaySettingsUpdatedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_UI_AddNotifyDisplaySettingsUpdated(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x1B4E278", Offset = "0x1B4A278", Length = "0x17C")]
	public unsafe ulong AddNotifyMemoryMonitor(ref AddNotifyMemoryMonitorOptions options, object clientData, OnMemoryMonitorCallback notificationFn)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (notificationFn != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyMemoryMonitorOptions reference = ref *(AddNotifyMemoryMonitorOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v80 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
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
				obj5 = notificationFn;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyMemoryMonitorOptions*)obj3;
				if (!flag2)
				{
					OnMemoryMonitorCallbackInternal notificationFn2 = OnMemoryMonitorCallbackInternalImplementation.Delegate;
					AddNotifyMemoryMonitorOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_UI_AddNotifyMemoryMonitor(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x1B4E3F4", Offset = "0x1B4A3F4", Length = "0x17C")]
	public unsafe ulong AddNotifyOnScreenKeyboardRequested(ref AddNotifyOnScreenKeyboardRequestedOptions options, object clientData, OnScreenKeyboardRequestedCallback notificationFn)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (notificationFn != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyOnScreenKeyboardRequestedOptions reference = ref *(AddNotifyOnScreenKeyboardRequestedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v80 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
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
				obj5 = notificationFn;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyOnScreenKeyboardRequestedOptions*)obj3;
				if (!flag2)
				{
					OnScreenKeyboardRequestedCallbackInternal notificationFn2 = OnScreenKeyboardRequestedCallbackInternalImplementation.Delegate;
					AddNotifyOnScreenKeyboardRequestedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_UI_AddNotifyOnScreenKeyboardRequested(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x600053D")]
	[Address(RVA = "0x1B4E570", Offset = "0x1B4A570", Length = "0x9C")]
	public Result ConfigureOnScreenKeyboard(ref ConfigureOnScreenKeyboardOptions options)
	{
		ConfigureOnScreenKeyboardOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UI_ConfigureOnScreenKeyboard(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600053E")]
	[Address(RVA = "0x1B4E60C", Offset = "0x1B4A60C", Length = "0xA8")]
	public bool GetFriendsExclusiveInput(ref GetFriendsExclusiveInputOptions options)
	{
		GetFriendsExclusiveInputOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int num = Bindings.EOS_UI_GetFriendsExclusiveInput(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600053F")]
	[Address(RVA = "0x1B4E6B4", Offset = "0x1B4A6B4", Length = "0xA8")]
	public bool GetFriendsVisible(ref GetFriendsVisibleOptions options)
	{
		GetFriendsVisibleOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int num = Bindings.EOS_UI_GetFriendsVisible(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000540")]
	[Address(RVA = "0x1B4E75C", Offset = "0x1B4A75C", Length = "0x14")]
	public NotificationLocation GetNotificationLocationPreference()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_UI_GetNotificationLocationPreference(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (NotificationLocation)ex;
	}

	[Token(Token = "0x6000541")]
	[Address(RVA = "0x1B4E770", Offset = "0x1B4A770", Length = "0x84")]
	public InputStateButtonFlags GetToggleFriendsButton(ref GetToggleFriendsButtonOptions options)
	{
		if ((object)this != null)
		{
			GetToggleFriendsButtonOptionsInternal options2 = default;
			InputStateButtonFlags result = Bindings.EOS_UI_GetToggleFriendsButton(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (InputStateButtonFlags)ex;
	}

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x1B4E7F4", Offset = "0x1B4A7F4", Length = "0x84")]
	public KeyCombination GetToggleFriendsKey(ref GetToggleFriendsKeyOptions options)
	{
		if ((object)this != null)
		{
			GetToggleFriendsKeyOptionsInternal options2 = default;
			KeyCombination result = Bindings.EOS_UI_GetToggleFriendsKey(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (KeyCombination)ex;
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x1B4E878", Offset = "0x1B4A878", Length = "0x174")]
	public unsafe void HideFriends(ref HideFriendsOptions options, object clientData, OnHideFriendsCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			HideFriendsOptionsInternal options2 = default;
			ref HideFriendsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(HideFriendsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(HideFriendsOptions*)obj3;
				if (!flag2)
				{
					OnHideFriendsCallbackInternal completionDelegate2 = OnHideFriendsCallbackInternalImplementation.Delegate;
					Bindings.EOS_UI_HideFriends(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x1B4E9EC", Offset = "0x1B4A9EC", Length = "0x94")]
	public bool IsSocialOverlayPaused(ref IsSocialOverlayPausedOptions options)
	{
		if ((object)this != null)
		{
			IsSocialOverlayPausedOptionsInternal options2 = default;
			int num = Bindings.EOS_UI_IsSocialOverlayPaused(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x1B4EA80", Offset = "0x1B4AA80", Length = "0x8C")]
	public bool IsValidButtonCombination(InputStateButtonFlags buttonCombination)
	{
		if ((object)this != null)
		{
			int num = Bindings.EOS_UI_IsValidButtonCombination(base.InnerHandle__BackingField, buttonCombination);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x1B4EB0C", Offset = "0x1B4AB0C", Length = "0x8C")]
	public bool IsValidKeyCombination(KeyCombination keyCombination)
	{
		if ((object)this != null)
		{
			int num = Bindings.EOS_UI_IsValidKeyCombination(base.InnerHandle__BackingField, keyCombination);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x1B4EB98", Offset = "0x1B4AB98", Length = "0x98")]
	public Result PauseSocialOverlay(ref PauseSocialOverlayOptions options)
	{
		PauseSocialOverlayOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UI_PauseSocialOverlay(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x1B4EC30", Offset = "0x1B4AC30", Length = "0xA4")]
	public Result PrePresent(ref PrePresentOptions options)
	{
		PrePresentOptionsInternal options2 = default;
		options2.Dispose();
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UI_PrePresent(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x1B4ECD4", Offset = "0x1B4ACD4", Length = "0x6C")]
	public void RemoveNotifyDisplaySettingsUpdated(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyDisplaySettingsUpdated(base.InnerHandle__BackingField, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x1B4ED40", Offset = "0x1B4AD40", Length = "0x6C")]
	public void RemoveNotifyMemoryMonitor(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyMemoryMonitor(base.InnerHandle__BackingField, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x1B4EDAC", Offset = "0x1B4ADAC", Length = "0x6C")]
	public void RemoveNotifyOnScreenKeyboardRequested(ulong id)
	{
		Bindings.EOS_UI_RemoveNotifyOnScreenKeyboardRequested(base.InnerHandle__BackingField, id);
		Helper.RemoveCallbackByNotificationId(id);
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x1B4EE18", Offset = "0x1B4AE18", Length = "0xA4")]
	public Result ReportInputState(ref ReportInputStateOptions options)
	{
		ReportInputStateOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_UI_ReportInputState(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600054D")]
	[Address(RVA = "0x1B4EEBC", Offset = "0x1B4AEBC", Length = "0x98")]
	public Result SetDisplayPreference(ref SetDisplayPreferenceOptions options)
	{
		if ((object)this != null)
		{
			SetDisplayPreferenceOptionsInternal options2 = default;
			Result result = Bindings.EOS_UI_SetDisplayPreference(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x1B4EF54", Offset = "0x1B4AF54", Length = "0x98")]
	public Result SetToggleFriendsButton(ref SetToggleFriendsButtonOptions options)
	{
		if ((object)this != null)
		{
			SetToggleFriendsButtonOptionsInternal options2 = default;
			Result result = Bindings.EOS_UI_SetToggleFriendsButton(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600054F")]
	[Address(RVA = "0x1B4EFEC", Offset = "0x1B4AFEC", Length = "0x98")]
	public Result SetToggleFriendsKey(ref SetToggleFriendsKeyOptions options)
	{
		if ((object)this != null)
		{
			SetToggleFriendsKeyOptionsInternal options2 = default;
			Result result = Bindings.EOS_UI_SetToggleFriendsKey(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000550")]
	[Address(RVA = "0x1B4F084", Offset = "0x1B4B084", Length = "0x17C")]
	public unsafe void ShowBlockPlayer(ref ShowBlockPlayerOptions options, object clientData, OnShowBlockPlayerCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ShowBlockPlayerOptionsInternal options2 = default;
			ref ShowBlockPlayerOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(ShowBlockPlayerOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(ShowBlockPlayerOptions*)obj3;
				if (!flag2)
				{
					OnShowBlockPlayerCallbackInternal completionDelegate2 = OnShowBlockPlayerCallbackInternalImplementation.Delegate;
					Bindings.EOS_UI_ShowBlockPlayer(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000551")]
	[Address(RVA = "0x1B4F200", Offset = "0x1B4B200", Length = "0x174")]
	public unsafe void ShowFriends(ref ShowFriendsOptions options, object clientData, OnShowFriendsCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ShowFriendsOptionsInternal options2 = default;
			ref ShowFriendsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(ShowFriendsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(ShowFriendsOptions*)obj3;
				if (!flag2)
				{
					OnShowFriendsCallbackInternal completionDelegate2 = OnShowFriendsCallbackInternalImplementation.Delegate;
					Bindings.EOS_UI_ShowFriends(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x1B4F374", Offset = "0x1B4B374", Length = "0x17C")]
	public unsafe void ShowNativeProfile(ref ShowNativeProfileOptions options, object clientData, OnShowNativeProfileCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ShowNativeProfileOptionsInternal options2 = default;
			ref ShowNativeProfileOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(ShowNativeProfileOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(ShowNativeProfileOptions*)obj3;
				if (!flag2)
				{
					OnShowNativeProfileCallbackInternal completionDelegate2 = OnShowNativeProfileCallbackInternalImplementation.Delegate;
					Bindings.EOS_UI_ShowNativeProfile(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1B4F4F0", Offset = "0x1B4B4F0", Length = "0x17C")]
	public unsafe void ShowReportPlayer(ref ShowReportPlayerOptions options, object clientData, OnShowReportPlayerCallback completionDelegate)
	{
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (completionDelegate != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			ShowReportPlayerOptionsInternal options2 = default;
			ref ShowReportPlayerOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(ShowReportPlayerOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = completionDelegate;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(ShowReportPlayerOptions*)obj3;
				if (!flag2)
				{
					OnShowReportPlayerCallbackInternal completionDelegate2 = OnShowReportPlayerCallbackInternalImplementation.Delegate;
					Bindings.EOS_UI_ShowReportPlayer(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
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
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
