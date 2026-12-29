using System;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002BB")]
public sealed class RTCAdminInterface : Handle
{
	[Token(Token = "0x4000811")]
	public const int COPYUSERTOKENBYINDEX_API_LATEST = 2;

	[Token(Token = "0x4000812")]
	public const int COPYUSERTOKENBYUSERID_API_LATEST = 2;

	[Token(Token = "0x4000813")]
	public const int KICK_API_LATEST = 1;

	[Token(Token = "0x4000814")]
	public const int QUERYJOINROOMTOKEN_API_LATEST = 3;

	[Token(Token = "0x4000815")]
	public const int SETPARTICIPANTHARDMUTE_API_LATEST = 1;

	[Token(Token = "0x4000816")]
	public const int USERTOKEN_API_LATEST = 1;

	[Token(Token = "0x6000CFC")]
	[Address(RVA = "0x1B70AE4", Offset = "0x1B6CAE4", Length = "0x8")]
	public RTCAdminInterface()
	{
	}

	[Token(Token = "0x6000CFD")]
	[Address(RVA = "0x1B70AEC", Offset = "0x1B6CAEC", Length = "0x8")]
	public RTCAdminInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000CFE")]
	[Address(RVA = "0x1B70AF4", Offset = "0x1B6CAF4", Length = "0xE4")]
	public Result CopyUserTokenByIndex(ref CopyUserTokenByIndexOptions options, out UserToken? outUserToken)
	{
		if ((object)this != null)
		{
			CopyUserTokenByIndexOptionsInternal options2 = default;
			Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByIndex(base.InnerHandle__BackingField, ref options2, out var outUserToken2);
			Helper.Dispose(ref options2);
			Helper.Get<UserTokenInternal, UserToken>(outUserToken2, out outUserToken);
			if (outUserToken2 != (IntPtr)0)
			{
				Bindings.EOS_RTCAdmin_UserToken_Release(outUserToken2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000CFF")]
	[Address(RVA = "0x1B70BD8", Offset = "0x1B6CBD8", Length = "0xE8")]
	public Result CopyUserTokenByUserId(ref CopyUserTokenByUserIdOptions options, out UserToken? outUserToken)
	{
		CopyUserTokenByUserIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_RTCAdmin_CopyUserTokenByUserId(base.InnerHandle__BackingField, ref options2, out var outUserToken2);
			Helper.Dispose(ref options2);
			Helper.Get<UserTokenInternal, UserToken>(outUserToken2, out outUserToken);
			if (outUserToken2 != (IntPtr)0)
			{
				Bindings.EOS_RTCAdmin_UserToken_Release(outUserToken2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000D00")]
	[Address(RVA = "0x1B70CC0", Offset = "0x1B6CCC0", Length = "0x184")]
	public unsafe void Kick(ref KickOptions options, object clientData, OnKickCompleteCallback completionDelegate)
	{
		OnKickCompleteCallback onKickCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onKickCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			KickOptionsInternal options2 = default;
			ref KickOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(KickOptions*)1;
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
				obj5 = onKickCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(KickOptions*)obj3;
				if (!flag2)
				{
					OnKickCompleteCallbackInternal completionDelegate2 = OnKickCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAdmin_Kick(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000D01")]
	[Address(RVA = "0x1B70E44", Offset = "0x1B6CE44", Length = "0x188")]
	public unsafe void QueryJoinRoomToken(ref QueryJoinRoomTokenOptions options, object clientData, OnQueryJoinRoomTokenCompleteCallback completionDelegate)
	{
		OnQueryJoinRoomTokenCompleteCallback onQueryJoinRoomTokenCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onQueryJoinRoomTokenCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			QueryJoinRoomTokenOptionsInternal options2 = default;
			ref QueryJoinRoomTokenOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(QueryJoinRoomTokenOptions*)1;
			QueryJoinRoomTokenOptionsInternal queryJoinRoomTokenOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v97 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				queryJoinRoomTokenOptionsInternal = (QueryJoinRoomTokenOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onQueryJoinRoomTokenCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(QueryJoinRoomTokenOptions*)obj3;
				if (!flag3)
				{
					OnQueryJoinRoomTokenCompleteCallbackInternal completionDelegate2 = OnQueryJoinRoomTokenCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAdmin_QueryJoinRoomToken(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			queryJoinRoomTokenOptionsInternal = (QueryJoinRoomTokenOptionsInternal)0;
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
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000D02")]
	[Address(RVA = "0x1B70FCC", Offset = "0x1B6CFCC", Length = "0x180")]
	public unsafe void SetParticipantHardMute(ref SetParticipantHardMuteOptions options, object clientData, OnSetParticipantHardMuteCompleteCallback completionDelegate)
	{
		OnSetParticipantHardMuteCompleteCallback onSetParticipantHardMuteCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSetParticipantHardMuteCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SetParticipantHardMuteOptionsInternal options2 = default;
			ref SetParticipantHardMuteOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SetParticipantHardMuteOptions*)1;
			SetParticipantHardMuteOptionsInternal setParticipantHardMuteOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				setParticipantHardMuteOptionsInternal = (SetParticipantHardMuteOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onSetParticipantHardMuteCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SetParticipantHardMuteOptions*)obj3;
				if (!flag3)
				{
					OnSetParticipantHardMuteCompleteCallbackInternal completionDelegate2 = OnSetParticipantHardMuteCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_RTCAdmin_SetParticipantHardMute(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			setParticipantHardMuteOptionsInternal = (SetParticipantHardMuteOptionsInternal)0;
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
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
