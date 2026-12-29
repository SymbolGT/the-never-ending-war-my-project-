using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0x1B7879C", Offset = "0x1B7479C", Length = "0x188")]
	public unsafe ulong AddNotifyJoinGameAccepted(ref AddNotifyJoinGameAcceptedOptions options, object clientData, OnJoinGameAcceptedCallback notificationFn)
	{
		OnJoinGameAcceptedCallback onJoinGameAcceptedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onJoinGameAcceptedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyJoinGameAcceptedOptions reference = ref *(AddNotifyJoinGameAcceptedOptions*)1;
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
				obj5 = onJoinGameAcceptedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyJoinGameAcceptedOptions*)obj3;
				if (!flag2)
				{
					OnJoinGameAcceptedCallbackInternal notificationFn2 = OnJoinGameAcceptedCallbackInternalImplementation.Delegate;
					AddNotifyJoinGameAcceptedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Presence_AddNotifyJoinGameAccepted(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationFn2);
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

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0x1B78924", Offset = "0x1B74924", Length = "0x188")]
	public unsafe ulong AddNotifyOnPresenceChanged(ref AddNotifyOnPresenceChangedOptions options, object clientData, OnPresenceChangedCallback notificationHandler)
	{
		OnPresenceChangedCallback onPresenceChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onPresenceChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyOnPresenceChangedOptions reference = ref *(AddNotifyOnPresenceChangedOptions*)1;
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
				obj5 = onPresenceChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyOnPresenceChangedOptions*)obj3;
				if (!flag2)
				{
					OnPresenceChangedCallbackInternal notificationHandler2 = OnPresenceChangedCallbackInternalImplementation.Delegate;
					AddNotifyOnPresenceChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_Presence_AddNotifyOnPresenceChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, notificationHandler2);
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

	[Token(Token = "0x6000ED8")]
	[Address(RVA = "0x1B78AAC", Offset = "0x1B74AAC", Length = "0xE8")]
	public Result CopyPresence(ref CopyPresenceOptions options, out Info? outPresence)
	{
		CopyPresenceOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Presence_CopyPresence(base.InnerHandle__BackingField, ref options2, out var outPresence2);
			Helper.Dispose(ref options2);
			Helper.Get<InfoInternal, Info>(outPresence2, out outPresence);
			if (outPresence2 != (IntPtr)0)
			{
				Bindings.EOS_Presence_Info_Release(outPresence2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x1B78B94", Offset = "0x1B74B94", Length = "0xD4")]
	public Result CreatePresenceModification(ref CreatePresenceModificationOptions options, out PresenceModification outPresenceModificationHandle)
	{
		CreatePresenceModificationOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CDD9F8]
			object obj = 0;
			Result result = Bindings.EOS_Presence_CreatePresenceModification(base.InnerHandle__BackingField, ref options2, out var _);
			Helper.Dispose(ref options2);
			// not recovered: Method not found @1EA0CC8
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0x1B78C68", Offset = "0x1B74C68", Length = "0xE8")]
	public Result GetJoinInfo(ref GetJoinInfoOptions options, out Utf8String outBuffer)
	{
		GetJoinInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		IntPtr intPtr = Helper.AddAllocation(256);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_Presence_GetJoinInfo(base.InnerHandle__BackingField, ref options2, intPtr, ref inOutBufferLength);
			Helper.Dispose(ref options2);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0x1B78D50", Offset = "0x1B74D50", Length = "0xB0")]
	public bool HasExplicitPresence(ref HasExplicitPresenceOptions options)
	{
		HasExplicitPresenceOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int num = Bindings.EOS_Presence_HasExplicitPresence(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0x1B78E00", Offset = "0x1B74E00", Length = "0xB4")]
	public bool HasPresence(ref HasPresenceOptions options)
	{
		HasPresenceOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			int num = Bindings.EOS_Presence_HasPresence(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000EDD")]
	[Address(RVA = "0x1B78EB4", Offset = "0x1B74EB4", Length = "0x184")]
	public unsafe void QueryPresence(ref QueryPresenceOptions options, object clientData, OnQueryPresenceCompleteCallback completionDelegate)
	{
		OnQueryPresenceCompleteCallback onQueryPresenceCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryPresenceCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryPresenceOptionsInternal options2 = default;
			ref QueryPresenceOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryPresenceOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onQueryPresenceCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(QueryPresenceOptions*)obj3;
				if (!flag2)
				{
					OnQueryPresenceCompleteCallbackInternal completionDelegate2 = OnQueryPresenceCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Presence_QueryPresence(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000EDE")]
	[Address(RVA = "0x1B790C4", Offset = "0x1B750C4", Length = "0x74")]
	public void RemoveNotifyJoinGameAccepted(ulong inId)
	{
		Bindings.EOS_Presence_RemoveNotifyJoinGameAccepted(base.InnerHandle__BackingField, inId);
		Helper.RemoveCallbackByNotificationId(inId);
	}

	[Token(Token = "0x6000EDF")]
	[Address(RVA = "0x1B79138", Offset = "0x1B75138", Length = "0x74")]
	public void RemoveNotifyOnPresenceChanged(ulong notificationId)
	{
		Bindings.EOS_Presence_RemoveNotifyOnPresenceChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000EE0")]
	[Address(RVA = "0x1B791AC", Offset = "0x1B751AC", Length = "0x184")]
	public unsafe void SetPresence(ref SetPresenceOptions options, object clientData, SetPresenceCompleteCallback completionDelegate)
	{
		SetPresenceCompleteCallback setPresenceCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (setPresenceCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SetPresenceOptionsInternal options2 = default;
			ref SetPresenceOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SetPresenceOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = setPresenceCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(SetPresenceOptions*)obj3;
				if (!flag2)
				{
					SetPresenceCompleteCallbackInternal completionDelegate2 = SetPresenceCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Presence_SetPresence(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000EE1")]
	[Address(RVA = "0x1B79470", Offset = "0x1B75470", Length = "0x98")]
	static PresenceInterface()
	{
		// not recovered: Unmanaged memory load: [3CDDA30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDDA28]
		object obj2 = 0;
		Utf8String utf8String = (string)obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+98]
		object obj4 = 0;
		obj4 = utf8String;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
