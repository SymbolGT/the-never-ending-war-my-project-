using System;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027D")]
public sealed class RTCAudioInterface : Handle
{
	[Token(Token = "0x400072B")]
	public const int ADDNOTIFYAUDIOBEFORERENDER_API_LATEST = 1;

	[Token(Token = "0x400072C")]
	public const int ADDNOTIFYAUDIOBEFORESEND_API_LATEST = 1;

	[Token(Token = "0x400072D")]
	public const int ADDNOTIFYAUDIODEVICESCHANGED_API_LATEST = 1;

	[Token(Token = "0x400072E")]
	public const int ADDNOTIFYAUDIOINPUTSTATE_API_LATEST = 1;

	[Token(Token = "0x400072F")]
	public const int ADDNOTIFYAUDIOOUTPUTSTATE_API_LATEST = 1;

	[Token(Token = "0x4000730")]
	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	[Token(Token = "0x4000731")]
	public const int AUDIOBUFFER_API_LATEST = 1;

	[Token(Token = "0x4000732")]
	public const int AUDIOINPUTDEVICEINFO_API_LATEST = 1;

	[Token(Token = "0x4000733")]
	public const int AUDIOOUTPUTDEVICEINFO_API_LATEST = 1;

	[Token(Token = "0x4000734")]
	public const int COPYINPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000735")]
	public const int COPYOUTPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000736")]
	public const int GETAUDIOINPUTDEVICEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000737")]
	public const int GETAUDIOINPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000738")]
	public const int GETAUDIOOUTPUTDEVICEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000739")]
	public const int GETAUDIOOUTPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073A")]
	public const int GETINPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073B")]
	public const int GETOUTPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073C")]
	public const int INPUTDEVICEINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073D")]
	public const int OUTPUTDEVICEINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073E")]
	public const int QUERYINPUTDEVICESINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073F")]
	public const int QUERYOUTPUTDEVICESINFORMATION_API_LATEST = 1;

	[Token(Token = "0x4000740")]
	public const int REGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	[Token(Token = "0x4000741")]
	public const int REGISTERPLATFORMUSER_API_LATEST = 1;

	[Token(Token = "0x4000742")]
	public const int SENDAUDIO_API_LATEST = 1;

	[Token(Token = "0x4000743")]
	public const int SETAUDIOINPUTSETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000744")]
	public const int SETAUDIOOUTPUTSETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000745")]
	public const int SETINPUTDEVICESETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000746")]
	public const int SETOUTPUTDEVICESETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000747")]
	public const int UNREGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	[Token(Token = "0x4000748")]
	public const int UNREGISTERPLATFORMUSER_API_LATEST = 1;

	[Token(Token = "0x4000749")]
	public const int UPDATEPARTICIPANTVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074A")]
	public const int UPDATERECEIVINGVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074B")]
	public const int UPDATERECEIVING_API_LATEST = 1;

	[Token(Token = "0x400074C")]
	public const int UPDATESENDINGVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074D")]
	public const int UPDATESENDING_API_LATEST = 1;

	[Token(Token = "0x6000BD6")]
	[Address(RVA = "0x1B6B978", Offset = "0x1B67978", Length = "0x8")]
	public RTCAudioInterface()
	{
	}

	[Token(Token = "0x6000BD7")]
	[Address(RVA = "0x1B6B980", Offset = "0x1B67980", Length = "0x8")]
	public RTCAudioInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000BD8")]
	[Address(RVA = "0x1B6B988", Offset = "0x1B67988", Length = "0x198")]
	public unsafe ulong AddNotifyAudioBeforeRender(ref AddNotifyAudioBeforeRenderOptions options, object clientData, OnAudioBeforeRenderCallback completionDelegate)
	{
		OnAudioBeforeRenderCallback onAudioBeforeRenderCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAudioBeforeRenderCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyAudioBeforeRenderOptionsInternal options2 = default;
			ref AddNotifyAudioBeforeRenderOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyAudioBeforeRenderOptions*)1;
			AddNotifyAudioBeforeRenderOptionsInternal addNotifyAudioBeforeRenderOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				addNotifyAudioBeforeRenderOptionsInternal = (AddNotifyAudioBeforeRenderOptionsInternal)0;
				if (flag2)
				{
					goto IL_01dc;
				}
				if (array.Length == 0)
				{
					goto IL_01f4;
				}
				object obj5 = array + 32;
				obj5 = onAudioBeforeRenderCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyAudioBeforeRenderOptions*)obj3;
				if (!flag3)
				{
					OnAudioBeforeRenderCallbackInternal completionDelegate2 = OnAudioBeforeRenderCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeRender(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					Helper.AssignNotificationIdToCallback(clientDataPointer, num2);
					return num2;
				}
			}
			obj3 = obj2;
			addNotifyAudioBeforeRenderOptionsInternal = (AddNotifyAudioBeforeRenderOptionsInternal)0;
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
		goto IL_01dc;
		IL_01dc:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01f4;
		IL_01f4:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6000BD9")]
	[Address(RVA = "0x1B6BB20", Offset = "0x1B67B20", Length = "0x19C")]
	public unsafe ulong AddNotifyAudioBeforeSend(ref AddNotifyAudioBeforeSendOptions options, object clientData, OnAudioBeforeSendCallback completionDelegate)
	{
		OnAudioBeforeSendCallback onAudioBeforeSendCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAudioBeforeSendCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyAudioBeforeSendOptionsInternal options2 = default;
			ref AddNotifyAudioBeforeSendOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyAudioBeforeSendOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01ca;
				}
				if (array.Length == 0)
				{
					goto IL_01e2;
				}
				object obj5 = array + 32;
				obj5 = onAudioBeforeSendCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyAudioBeforeSendOptions*)obj3;
				if (!flag2)
				{
					OnAudioBeforeSendCallbackInternal completionDelegate2 = OnAudioBeforeSendCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyAudioBeforeSend(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_01ca;
		IL_01ca:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01e2;
		IL_01e2:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6000BDA")]
	[Address(RVA = "0x1B6BCBC", Offset = "0x1B67CBC", Length = "0x188")]
	public unsafe ulong AddNotifyAudioDevicesChanged(ref AddNotifyAudioDevicesChangedOptions options, object clientData, OnAudioDevicesChangedCallback completionDelegate)
	{
		OnAudioDevicesChangedCallback onAudioDevicesChangedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAudioDevicesChangedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref AddNotifyAudioDevicesChangedOptions reference = ref *(AddNotifyAudioDevicesChangedOptions*)1;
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
				obj5 = onAudioDevicesChangedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(AddNotifyAudioDevicesChangedOptions*)obj3;
				if (!flag2)
				{
					OnAudioDevicesChangedCallbackInternal completionDelegate2 = OnAudioDevicesChangedCallbackInternalImplementation.Delegate;
					AddNotifyAudioDevicesChangedOptionsInternal options2 = default;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyAudioDevicesChanged(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000BDB")]
	[Address(RVA = "0x1B6BE44", Offset = "0x1B67E44", Length = "0x19C")]
	public unsafe ulong AddNotifyAudioInputState(ref AddNotifyAudioInputStateOptions options, object clientData, OnAudioInputStateCallback completionDelegate)
	{
		OnAudioInputStateCallback onAudioInputStateCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAudioInputStateCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyAudioInputStateOptionsInternal options2 = default;
			ref AddNotifyAudioInputStateOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyAudioInputStateOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01ca;
				}
				if (array.Length == 0)
				{
					goto IL_01e2;
				}
				object obj5 = array + 32;
				obj5 = onAudioInputStateCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyAudioInputStateOptions*)obj3;
				if (!flag2)
				{
					OnAudioInputStateCallbackInternal completionDelegate2 = OnAudioInputStateCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyAudioInputState(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_01ca;
		IL_01ca:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01e2;
		IL_01e2:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6000BDC")]
	[Address(RVA = "0x1B6BFE0", Offset = "0x1B67FE0", Length = "0x19C")]
	public unsafe ulong AddNotifyAudioOutputState(ref AddNotifyAudioOutputStateOptions options, object clientData, OnAudioOutputStateCallback completionDelegate)
	{
		OnAudioOutputStateCallback onAudioOutputStateCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onAudioOutputStateCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyAudioOutputStateOptionsInternal options2 = default;
			ref AddNotifyAudioOutputStateOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyAudioOutputStateOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01ca;
				}
				if (array.Length == 0)
				{
					goto IL_01e2;
				}
				object obj5 = array + 32;
				obj5 = onAudioOutputStateCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyAudioOutputStateOptions*)obj3;
				if (!flag2)
				{
					OnAudioOutputStateCallbackInternal completionDelegate2 = OnAudioOutputStateCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyAudioOutputState(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_01ca;
		IL_01ca:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01e2;
		IL_01e2:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6000BDD")]
	[Address(RVA = "0x1B6C17C", Offset = "0x1B6817C", Length = "0x19C")]
	public unsafe ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
	{
		OnParticipantUpdatedCallback onParticipantUpdatedCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onParticipantUpdatedCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			AddNotifyParticipantUpdatedOptionsInternal options2 = default;
			ref AddNotifyParticipantUpdatedOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(AddNotifyParticipantUpdatedOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_01ca;
				}
				if (array.Length == 0)
				{
					goto IL_01e2;
				}
				object obj5 = array + 32;
				obj5 = onParticipantUpdatedCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(AddNotifyParticipantUpdatedOptions*)obj3;
				if (!flag2)
				{
					OnParticipantUpdatedCallbackInternal completionDelegate2 = OnParticipantUpdatedCallbackInternalImplementation.Delegate;
					ulong num2 = Bindings.EOS_RTCAudio_AddNotifyParticipantUpdated(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_01ca;
		IL_01ca:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		goto IL_01e2;
		IL_01e2:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		return (ulong)(long)ex4;
	}

	[Token(Token = "0x6000BDE")]
	[Address(RVA = "0x1B6C318", Offset = "0x1B68318", Length = "0xE4")]
	public Result CopyInputDeviceInformationByIndex(ref CopyInputDeviceInformationByIndexOptions options, out InputDeviceInformation? outInputDeviceInformation)
	{
		if ((object)this != null)
		{
			CopyInputDeviceInformationByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_RTCAudio_CopyInputDeviceInformationByIndex(base.InnerHandle__BackingField, ref options2, out var outInputDeviceInformation2);
			Helper.Dispose(ref options2);
			Helper.Get<InputDeviceInformationInternal, InputDeviceInformation>(outInputDeviceInformation2, out outInputDeviceInformation);
			if (outInputDeviceInformation2 != (IntPtr)0)
			{
				Bindings.EOS_RTCAudio_InputDeviceInformation_Release(outInputDeviceInformation2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BDF")]
	[Address(RVA = "0x1B6C3FC", Offset = "0x1B683FC", Length = "0xE4")]
	public Result CopyOutputDeviceInformationByIndex(ref CopyOutputDeviceInformationByIndexOptions options, out OutputDeviceInformation? outOutputDeviceInformation)
	{
		if ((object)this != null)
		{
			CopyOutputDeviceInformationByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_RTCAudio_CopyOutputDeviceInformationByIndex(base.InnerHandle__BackingField, ref options2, out var outOutputDeviceInformation2);
			Helper.Dispose(ref options2);
			Helper.Get<OutputDeviceInformationInternal, OutputDeviceInformation>(outOutputDeviceInformation2, out outOutputDeviceInformation);
			if (outOutputDeviceInformation2 != (IntPtr)0)
			{
				Bindings.EOS_RTCAudio_OutputDeviceInformation_Release(outOutputDeviceInformation2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BE0")]
	[Address(RVA = "0x1B6C4E0", Offset = "0x1B684E0", Length = "0xD8")]
	public AudioInputDeviceInfo? GetAudioInputDeviceByIndex(ref GetAudioInputDeviceByIndexOptions options)
	{
		if ((object)this != null)
		{
			GetAudioInputDeviceByIndexOptionsInternal options2 = default;
			IntPtr intPtr = Bindings.EOS_RTCAudio_GetAudioInputDeviceByIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get<AudioInputDeviceInfoInternal, AudioInputDeviceInfo>(intPtr, out AudioInputDeviceInfo? to);
			object obj = to;
			_ = 0;
			return (AudioInputDeviceInfo?)(object)(nint)intPtr;
		}
		NullReferenceException ex = new NullReferenceException();
		return (AudioInputDeviceInfo?)(object)ex;
	}

	[Token(Token = "0x6000BE1")]
	[Address(RVA = "0x1B6C5B8", Offset = "0x1B685B8", Length = "0x88")]
	public uint GetAudioInputDevicesCount(ref GetAudioInputDevicesCountOptions options)
	{
		if ((object)this != null)
		{
			GetAudioInputDevicesCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_RTCAudio_GetAudioInputDevicesCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000BE2")]
	[Address(RVA = "0x1B6C640", Offset = "0x1B68640", Length = "0xD8")]
	public AudioOutputDeviceInfo? GetAudioOutputDeviceByIndex(ref GetAudioOutputDeviceByIndexOptions options)
	{
		if ((object)this != null)
		{
			GetAudioOutputDeviceByIndexOptionsInternal options2 = default;
			IntPtr intPtr = Bindings.EOS_RTCAudio_GetAudioOutputDeviceByIndex(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			Helper.Get<AudioOutputDeviceInfoInternal, AudioOutputDeviceInfo>(intPtr, out AudioOutputDeviceInfo? to);
			object obj = to;
			_ = 0;
			return (AudioOutputDeviceInfo?)(object)(nint)intPtr;
		}
		NullReferenceException ex = new NullReferenceException();
		return (AudioOutputDeviceInfo?)(object)ex;
	}

	[Token(Token = "0x6000BE3")]
	[Address(RVA = "0x1B6C718", Offset = "0x1B68718", Length = "0x88")]
	public uint GetAudioOutputDevicesCount(ref GetAudioOutputDevicesCountOptions options)
	{
		if ((object)this != null)
		{
			GetAudioOutputDevicesCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_RTCAudio_GetAudioOutputDevicesCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000BE4")]
	[Address(RVA = "0x1B6C7A0", Offset = "0x1B687A0", Length = "0x88")]
	public uint GetInputDevicesCount(ref GetInputDevicesCountOptions options)
	{
		if ((object)this != null)
		{
			GetInputDevicesCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_RTCAudio_GetInputDevicesCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000BE5")]
	[Address(RVA = "0x1B6C828", Offset = "0x1B68828", Length = "0x88")]
	public uint GetOutputDevicesCount(ref GetOutputDevicesCountOptions options)
	{
		if ((object)this != null)
		{
			GetOutputDevicesCountOptionsInternal options2 = default;
			uint result = Bindings.EOS_RTCAudio_GetOutputDevicesCount(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000BE6")]
	[Address(RVA = "0x1B6C8B0", Offset = "0x1B688B0", Length = "0x170")]
	public unsafe void QueryInputDevicesInformation(ref QueryInputDevicesInformationOptions options, object clientData, OnQueryInputDevicesInformationCallback completionDelegate)
	{
		OnQueryInputDevicesInformationCallback onQueryInputDevicesInformationCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryInputDevicesInformationCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref QueryInputDevicesInformationOptions reference = ref *(QueryInputDevicesInformationOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_017f;
				}
				object obj5 = array + 32;
				obj5 = onQueryInputDevicesInformationCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(QueryInputDevicesInformationOptions*)obj3;
				if (!flag2)
				{
					OnQueryInputDevicesInformationCallbackInternal completionDelegate2 = OnQueryInputDevicesInformationCallbackInternalImplementation.Delegate;
					QueryInputDevicesInformationOptionsInternal options2 = default;
					Bindings.EOS_RTCAudio_QueryInputDevicesInformation(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_017f;
		IL_017f:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BE7")]
	[Address(RVA = "0x1B6CA20", Offset = "0x1B68A20", Length = "0x170")]
	public unsafe void QueryOutputDevicesInformation(ref QueryOutputDevicesInformationOptions options, object clientData, OnQueryOutputDevicesInformationCallback completionDelegate)
	{
		OnQueryOutputDevicesInformationCallback onQueryOutputDevicesInformationCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryOutputDevicesInformationCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref QueryOutputDevicesInformationOptions reference = ref *(QueryOutputDevicesInformationOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v82 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_017f;
				}
				object obj5 = array + 32;
				obj5 = onQueryOutputDevicesInformationCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(QueryOutputDevicesInformationOptions*)obj3;
				if (!flag2)
				{
					OnQueryOutputDevicesInformationCallbackInternal completionDelegate2 = OnQueryOutputDevicesInformationCallbackInternalImplementation.Delegate;
					QueryOutputDevicesInformationOptionsInternal options2 = default;
					Bindings.EOS_RTCAudio_QueryOutputDevicesInformation(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_017f;
		IL_017f:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BE8")]
	[Address(RVA = "0x1B6CB90", Offset = "0x1B68B90", Length = "0x9C")]
	public Result RegisterPlatformAudioUser(ref RegisterPlatformAudioUserOptions options)
	{
		RegisterPlatformAudioUserOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAudio_RegisterPlatformAudioUser(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BE9")]
	[Address(RVA = "0x1B6CCA8", Offset = "0x1B68CA8", Length = "0x17C")]
	public unsafe void RegisterPlatformUser(ref RegisterPlatformUserOptions options, object clientData, OnRegisterPlatformUserCallback completionDelegate)
	{
		OnRegisterPlatformUserCallback onRegisterPlatformUserCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onRegisterPlatformUserCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			RegisterPlatformUserOptionsInternal options2 = default;
			ref RegisterPlatformUserOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(RegisterPlatformUserOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onRegisterPlatformUserCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(RegisterPlatformUserOptions*)obj3;
				if (!flag2)
				{
					OnRegisterPlatformUserCallbackInternal completionDelegate2 = OnRegisterPlatformUserCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_RegisterPlatformUser(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000BEA")]
	[Address(RVA = "0x1B6CEA0", Offset = "0x1B68EA0", Length = "0x74")]
	public void RemoveNotifyAudioBeforeRender(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeRender(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BEB")]
	[Address(RVA = "0x1B6CF14", Offset = "0x1B68F14", Length = "0x74")]
	public void RemoveNotifyAudioBeforeSend(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioBeforeSend(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x1B6CF88", Offset = "0x1B68F88", Length = "0x74")]
	public void RemoveNotifyAudioDevicesChanged(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioDevicesChanged(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BED")]
	[Address(RVA = "0x1B6CFFC", Offset = "0x1B68FFC", Length = "0x74")]
	public void RemoveNotifyAudioInputState(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioInputState(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x1B6D070", Offset = "0x1B69070", Length = "0x74")]
	public void RemoveNotifyAudioOutputState(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyAudioOutputState(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x1B6D0E4", Offset = "0x1B690E4", Length = "0x74")]
	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
		Bindings.EOS_RTCAudio_RemoveNotifyParticipantUpdated(base.InnerHandle__BackingField, notificationId);
		Helper.RemoveCallbackByNotificationId(notificationId);
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x1B6D158", Offset = "0x1B69158", Length = "0xA4")]
	public Result SendAudio(ref SendAudioOptions options)
	{
		SendAudioOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAudio_SendAudio(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x1B6D1FC", Offset = "0x1B691FC", Length = "0xA4")]
	public Result SetAudioInputSettings(ref SetAudioInputSettingsOptions options)
	{
		SetAudioInputSettingsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAudio_SetAudioInputSettings(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BF2")]
	[Address(RVA = "0x1B6D2A0", Offset = "0x1B692A0", Length = "0xA4")]
	public Result SetAudioOutputSettings(ref SetAudioOutputSettingsOptions options)
	{
		SetAudioOutputSettingsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAudio_SetAudioOutputSettings(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0x1B6D344", Offset = "0x1B69344", Length = "0x184")]
	public unsafe void SetInputDeviceSettings(ref SetInputDeviceSettingsOptions options, object clientData, OnSetInputDeviceSettingsCallback completionDelegate)
	{
		OnSetInputDeviceSettingsCallback onSetInputDeviceSettingsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSetInputDeviceSettingsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SetInputDeviceSettingsOptionsInternal options2 = default;
			ref SetInputDeviceSettingsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(SetInputDeviceSettingsOptions*)1;
			SetInputDeviceSettingsOptionsInternal setInputDeviceSettingsOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				setInputDeviceSettingsOptionsInternal = (SetInputDeviceSettingsOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onSetInputDeviceSettingsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SetInputDeviceSettingsOptions*)obj6;
				if (!flag3)
				{
					OnSetInputDeviceSettingsCallbackInternal completionDelegate2 = OnSetInputDeviceSettingsCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_SetInputDeviceSettings(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			setInputDeviceSettingsOptionsInternal = (SetInputDeviceSettingsOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0x1B6D4C8", Offset = "0x1B694C8", Length = "0x188")]
	public unsafe void SetOutputDeviceSettings(ref SetOutputDeviceSettingsOptions options, object clientData, OnSetOutputDeviceSettingsCallback completionDelegate)
	{
		OnSetOutputDeviceSettingsCallback onSetOutputDeviceSettingsCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onSetOutputDeviceSettingsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SetOutputDeviceSettingsOptionsInternal options2 = default;
			ref SetOutputDeviceSettingsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(SetOutputDeviceSettingsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v93 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onSetOutputDeviceSettingsCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SetOutputDeviceSettingsOptions*)obj6;
				if (!flag3)
				{
					OnSetOutputDeviceSettingsCallbackInternal completionDelegate2 = OnSetOutputDeviceSettingsCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_SetOutputDeviceSettings(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0x1B6D650", Offset = "0x1B69650", Length = "0xA0")]
	public Result UnregisterPlatformAudioUser(ref UnregisterPlatformAudioUserOptions options)
	{
		UnregisterPlatformAudioUserOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAudio_UnregisterPlatformAudioUser(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0x1B6D6F0", Offset = "0x1B696F0", Length = "0x180")]
	public unsafe void UnregisterPlatformUser(ref UnregisterPlatformUserOptions options, object clientData, OnUnregisterPlatformUserCallback completionDelegate)
	{
		OnUnregisterPlatformUserCallback onUnregisterPlatformUserCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUnregisterPlatformUserCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UnregisterPlatformUserOptionsInternal options2 = default;
			ref UnregisterPlatformUserOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UnregisterPlatformUserOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v90 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				if (flag2)
				{
					goto IL_018b;
				}
				object obj5 = array + 32;
				obj5 = onUnregisterPlatformUserCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UnregisterPlatformUserOptions*)obj6;
				if (!flag3)
				{
					OnUnregisterPlatformUserCallbackInternal completionDelegate2 = OnUnregisterPlatformUserCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UnregisterPlatformUser(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_018b;
		IL_018b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0x1B6D870", Offset = "0x1B69870", Length = "0x188")]
	public unsafe void UpdateParticipantVolume(ref UpdateParticipantVolumeOptions options, object clientData, OnUpdateParticipantVolumeCallback completionDelegate)
	{
		OnUpdateParticipantVolumeCallback onUpdateParticipantVolumeCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateParticipantVolumeCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateParticipantVolumeOptionsInternal options2 = default;
			ref UpdateParticipantVolumeOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateParticipantVolumeOptions*)1;
			UpdateParticipantVolumeOptionsInternal updateParticipantVolumeOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				updateParticipantVolumeOptionsInternal = (UpdateParticipantVolumeOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onUpdateParticipantVolumeCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateParticipantVolumeOptions*)obj6;
				if (!flag3)
				{
					OnUpdateParticipantVolumeCallbackInternal completionDelegate2 = OnUpdateParticipantVolumeCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UpdateParticipantVolume(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			updateParticipantVolumeOptionsInternal = (UpdateParticipantVolumeOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0x1B6D9F8", Offset = "0x1B699F8", Length = "0x188")]
	public unsafe void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
	{
		OnUpdateReceivingCallback onUpdateReceivingCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateReceivingCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateReceivingOptionsInternal options2 = default;
			ref UpdateReceivingOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateReceivingOptions*)1;
			UpdateReceivingOptionsInternal updateReceivingOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v95 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				updateReceivingOptionsInternal = (UpdateReceivingOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onUpdateReceivingCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateReceivingOptions*)obj6;
				if (!flag3)
				{
					OnUpdateReceivingCallbackInternal completionDelegate2 = OnUpdateReceivingCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UpdateReceiving(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			updateReceivingOptionsInternal = (UpdateReceivingOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0x1B6DB80", Offset = "0x1B69B80", Length = "0x184")]
	public unsafe void UpdateReceivingVolume(ref UpdateReceivingVolumeOptions options, object clientData, OnUpdateReceivingVolumeCallback completionDelegate)
	{
		OnUpdateReceivingVolumeCallback onUpdateReceivingVolumeCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateReceivingVolumeCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateReceivingVolumeOptionsInternal options2 = default;
			ref UpdateReceivingVolumeOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateReceivingVolumeOptions*)1;
			UpdateReceivingVolumeOptionsInternal updateReceivingVolumeOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				updateReceivingVolumeOptionsInternal = (UpdateReceivingVolumeOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onUpdateReceivingVolumeCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateReceivingVolumeOptions*)obj6;
				if (!flag3)
				{
					OnUpdateReceivingVolumeCallbackInternal completionDelegate2 = OnUpdateReceivingVolumeCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UpdateReceivingVolume(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			updateReceivingVolumeOptionsInternal = (UpdateReceivingVolumeOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0x1B6DD04", Offset = "0x1B69D04", Length = "0x184")]
	public unsafe void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
	{
		OnUpdateSendingCallback onUpdateSendingCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateSendingCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateSendingOptionsInternal options2 = default;
			ref UpdateSendingOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateSendingOptions*)1;
			UpdateSendingOptionsInternal updateSendingOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				updateSendingOptionsInternal = (UpdateSendingOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onUpdateSendingCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateSendingOptions*)obj6;
				if (!flag3)
				{
					OnUpdateSendingCallbackInternal completionDelegate2 = OnUpdateSendingCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UpdateSending(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			updateSendingOptionsInternal = (UpdateSendingOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000BFB")]
	[Address(RVA = "0x1B6DE88", Offset = "0x1B69E88", Length = "0x184")]
	public unsafe void UpdateSendingVolume(ref UpdateSendingVolumeOptions options, object clientData, OnUpdateSendingVolumeCallback completionDelegate)
	{
		OnUpdateSendingVolumeCallback onUpdateSendingVolumeCallback = default;
		ArgumentNullException ex = default;
		object obj4;
		object obj3;
		if (onUpdateSendingVolumeCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateSendingVolumeOptionsInternal options2 = default;
			ref UpdateSendingVolumeOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = null;
			other = ref *(UpdateSendingVolumeOptions*)1;
			UpdateSendingVolumeOptionsInternal updateSendingVolumeOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj3 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				obj4 = null;
				updateSendingVolumeOptionsInternal = (UpdateSendingVolumeOptionsInternal)0;
				if (flag2)
				{
					goto IL_019d;
				}
				object obj5 = array + 32;
				obj5 = onUpdateSendingVolumeCallback;
				// not recovered: Method not found @1833880
				object obj6 = default;
				Helper.AddCallback(out var clientDataPointer, obj6, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateSendingVolumeOptions*)obj6;
				if (!flag3)
				{
					OnUpdateSendingVolumeCallbackInternal completionDelegate2 = OnUpdateSendingVolumeCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAudio_UpdateSendingVolume(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			updateSendingVolumeOptionsInternal = (UpdateSendingVolumeOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj4 = null;
		object obj7 = default;
		obj3 = obj7;
		goto IL_019d;
		IL_019d:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
