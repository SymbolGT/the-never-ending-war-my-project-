using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Sessions;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000040")]
public class Session
{
	[Token(Token = "0x4000115")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x4000116")]
	[FieldOffset(Offset = "0x18")]
	public string Id;

	[Token(Token = "0x4000117")]
	[FieldOffset(Offset = "0x20")]
	public string BucketId;

	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x28")]
	public uint MaxPlayers;

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x2C")]
	public uint NumConnections;

	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x30")]
	public bool AllowJoinInProgress;

	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x31")]
	public bool InvitesAllowed;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x32")]
	public bool SanctionsEnabled;

	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x34")]
	public OnlineSessionPermissionLevel PermissionLevel;

	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x38")]
	public ActiveSession ActiveSession;

	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x40")]
	public List<SessionAttribute> Attributes;

	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x48")]
	public bool SearchResults;

	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x49")]
	public bool UpdateInProgress;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x4C")]
	public OnlineSessionState SessionState;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x50")]
	private bool? doesLocalUserOwnSession;

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x1C10E9C", Offset = "0x1C0CE9C", Length = "0x8C")]
	public unsafe bool InitFromInfoOfSessionDetails(SessionDetails session)
	{
		SessionDetailsInfo? outSessionInfo = default;
		object obj = (object)(&outSessionInfo);
		_ = 0;
		_ = 0;
		if ((object)session != null)
		{
			SessionDetailsCopyInfoOptions options = default;
			Result result = session.CopyInfo(ref options, out outSessionInfo);
			bool flag = result == Result.Success;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Method not found @3AE3D60
				object obj3 = default;
				InitFromSessionInfo(session, (SessionDetailsInfo?)(object)(&obj3));
			}
			return result == Result.Success;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x1C10F28", Offset = "0x1C0CF28", Length = "0x538")]
	public unsafe void InitFromSessionInfo(SessionDetails Session, SessionDetailsInfo? sessionDetailsInfo)
	{
		Utf8String utf8String;
		bool? flag2 = default;
		if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
		{
			// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+34]
				bool flag = (nint)0 == 0;
				bool value = !flag;
				flag2 = value;
				bool? flag3 = default;
				bool value2 = flag3.Value;
				if (this != null)
				{
					AllowJoinInProgress = value2;
					if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
					{
						// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+28]
							utf8String = (Utf8String)0;
							goto IL_00fe;
						}
					}
					utf8String = null;
					goto IL_00fe;
				}
				goto IL_08b9;
			}
		}
		object obj = 0;
		goto IL_08f0;
		IL_094d:
		uint? num = default;
		uint value3 = num.Value;
		MaxPlayers = value3;
		Utf8String utf8String2;
		if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
		{
			// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+8]
			utf8String2 = (Utf8String)0;
		}
		else
		{
			utf8String2 = null;
		}
		string text = utf8String2;
		object obj2 = this + 24;
		obj2 = text;
		// not recovered: Method not found @1833880
		obj = 1;
		goto IL_08f0;
		IL_00fe:
		string text2 = utf8String;
		object obj3 = this + 32;
		obj3 = text2;
		// not recovered: Method not found @1833880
		uint? num2;
		object obj4;
		if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
		{
			// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+38]
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
				num2 = (uint?)(object)0;
				obj4 = 0;
				goto IL_0919;
			}
		}
		num2 = (uint?)(object)0;
		obj4 = 0;
		goto IL_0919;
		IL_08f0:
		List<SessionAttribute> attributes = Attributes;
		AttributeDataValue? attributeDataValue4 = default;
		if (Attributes != null)
		{
			int version = attributes._version + 1;
			attributes._size = 0;
			attributes._version = version;
			if (attributes._size >= 1)
			{
				Array.Clear(attributes._items, 0, attributes._size);
			}
			if ((object)Session != null)
			{
				SessionDetailsGetSessionAttributeCountOptions options = default;
				uint sessionAttributeCount = Session.GetSessionAttributeCount(ref options);
				if (sessionAttributeCount == 0)
				{
					goto IL_0870;
				}
				// not recovered: Unmanaged memory load: [3CE32F8]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CE3310]
				object obj6 = 0;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
				AttributeDataValue? attributeDataValue = (AttributeDataValue?)(object)0;
				SessionDetailsCopySessionAttributeByIndexOptions options2 = (SessionDetailsCopySessionAttributeByIndexOptions)0;
				AttributeDataValue attributeDataValue2 = (AttributeDataValue)0;
				AttributeDataValue? attributeDataValue3 = (AttributeDataValue?)(object)0;
				AttributeDataValue? attributeDataValue5 = default;
				attributeDataValue4 = attributeDataValue5;
				AttributeDataValue? attributeDataValue6 = (AttributeDataValue?)(object)0;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum3 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)flag2;
				SessionDetailsAttribute? sessionDetailsAttribute = (SessionDetailsAttribute?)(object)Attributes;
				SessionDetailsAttribute? sessionDetailsAttribute2 = default;
				object obj14 = default;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum5 = default;
				while (true)
				{
					Result result = Session.CopySessionAttributeByIndex(ref options2, out var outSessionAttribute);
					bool flag4 = result == Result.Success;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						bool flag5 = (SessionDetailsAttribute)outSessionAttribute == (SessionDetailsAttribute)(object)0;
						sessionDetailsAttribute = outSessionAttribute;
						if (!flag5)
						{
							bool flag6 = (SessionDetailsAttribute)sessionDetailsAttribute2 == (SessionDetailsAttribute)(object)0;
							sessionDetailsAttribute = sessionDetailsAttribute2;
							if (!flag6)
							{
								SessionAttribute sessionAttribute = new SessionAttribute();
								Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum4;
								if ((SessionDetailsAttribute)outSessionAttribute != (SessionDetailsAttribute)(object)0)
								{
									_Il2CppInt32Enum3 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
									AttributeDataValue? attributeDataValue7 = (AttributeDataValue?)(object)0;
									object obj8 = 0;
									_Il2CppInt32Enum4 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
								}
								else
								{
									AttributeDataValue? attributeDataValue7 = (AttributeDataValue?)_Il2CppInt32Enum3;
									object obj8 = (object)(&outSessionAttribute);
									_Il2CppInt32Enum4 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
								}
								Unity.IL2CPP.Metadata.__Il2CppInt32Enum value4 = _Il2CppInt32Enum2.Value;
								if (sessionAttribute == null)
								{
									break;
								}
								sessionAttribute.Advertisement = (SessionAttributeAdvertisementType)value4;
								bool flag7 = (SessionDetailsAttribute)sessionDetailsAttribute2 == (SessionDetailsAttribute)(object)0;
								object obj9 = !flag7;
								object obj10 = ~obj9;
								bool flag8 = obj10 != null || (SessionDetailsAttribute)outSessionAttribute == (SessionDetailsAttribute)(object)0;
								object obj11 = !flag8;
								Utf8String utf8String3 = ((obj11 != null) ? null : null);
								bool flag9 = obj == null;
								object obj12 = !flag9;
								if (obj12 == null)
								{
									obj = 1;
								}
								string text3 = utf8String3;
								object obj13 = sessionAttribute + 24;
								obj13 = text3;
								// not recovered: Method not found @1833880
								if ((SessionDetailsAttribute)outSessionAttribute != (SessionDetailsAttribute)(object)0 && (SessionDetailsAttribute)sessionDetailsAttribute2 != (SessionDetailsAttribute)(object)0)
								{
									AttributeDataValue? attributeDataValue7 = (AttributeDataValue)(&obj14);
									attributeDataValue3 = (AttributeDataValue?)(object)0;
									attributeDataValue4 = (AttributeDataValue?)(object)0;
									object obj8 = 0;
								}
								else
								{
									attributeDataValue3 = (AttributeDataValue?)(object)0;
								}
								AttributeDataValue value5 = attributeDataValue.Value;
								if (0 <= 1)
								{
									if (false)
									{
										if (0 == 1)
										{
											sessionAttribute.ValueType = AttributeType.Boolean;
											long? asInt = attributeDataValue2.AsInt64;
											sessionAttribute.AsInt64 = asInt;
											_ = 0;
										}
									}
									else
									{
										sessionAttribute.ValueType = AttributeType.Boolean;
										bool? asBool = attributeDataValue2.AsBool;
										sessionAttribute.AsBool = asBool;
									}
								}
								else if (0 != 2)
								{
									if (0 == 3)
									{
										sessionAttribute.ValueType = AttributeType.Boolean;
										Utf8String asUtf = attributeDataValue2.AsUtf8;
										string text4 = asUtf;
										object obj15 = sessionAttribute + 72;
										obj15 = text4;
										// not recovered: Method not found @1833880
									}
								}
								else
								{
									sessionAttribute.ValueType = AttributeType.Boolean;
									double? asDouble = attributeDataValue2.AsDouble;
									sessionAttribute.AsDouble = asDouble;
									_ = 0;
								}
								List<System.__Canon> attributes2 = (List<System.__Canon>)(object)Attributes;
								if (Attributes == null)
								{
									break;
								}
								sessionDetailsAttribute = (SessionDetailsAttribute?)(object)attributes2._items;
								version = (int)obj6;
								int version2 = attributes2._version + 1;
								attributes2._version = version2;
								if (attributes2._items == null)
								{
									break;
								}
								int size = attributes2._size;
								// not recovered: Unmanaged memory load: [v621 @ X8_v13 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsAttribute>)+18]
								bool flag10 = (nint)size < (nint)0;
								object obj16 = !flag10;
								if (obj16 == null)
								{
									int size2 = attributes2._size + 1;
									attributes2._size = size2;
									// not recovered: Unmanaged memory load: [v621 @ X8_v13 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsAttribute>)+18]
									version = 0;
									int size3 = attributes2._size;
									// not recovered: Unmanaged memory load: [v621 @ X8_v13 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsAttribute>)+18]
									bool flag11 = (nint)size3 < (nint)0;
									object obj17 = !flag11;
									if (obj17 != null)
									{
										goto IL_08c7;
									}
									object obj18 = (Nullable)sessionDetailsAttribute + attributes2._size;
									object obj19 = obj18 + 32;
									obj19 = sessionAttribute;
									// not recovered: Method not found @1833880
									_Il2CppInt32Enum2 = _Il2CppInt32Enum4;
									attributeDataValue = attributeDataValue3;
									attributeDataValue2 = (AttributeDataValue)_Il2CppInt32Enum5;
									AttributeDataValue? attributeDataValue8 = (AttributeDataValue?)(object)0;
									AttributeDataValue? attributeDataValue9 = attributeDataValue4;
									attributeDataValue6 = (AttributeDataValue?)_Il2CppInt32Enum5;
									_Il2CppInt32Enum3 = _Il2CppInt32Enum5;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v600 @ X9_v5 (System.Int32)+38]
									sessionDetailsAttribute = (SessionDetailsAttribute?)(object)0;
									((List<System.__Canon>)(object)Attributes).AddWithResize((System.__Canon)(object)sessionAttribute);
									_Il2CppInt32Enum2 = _Il2CppInt32Enum4;
									attributeDataValue = attributeDataValue3;
									attributeDataValue2 = (AttributeDataValue)_Il2CppInt32Enum5;
									AttributeDataValue? attributeDataValue8 = (AttributeDataValue?)(object)0;
									AttributeDataValue? attributeDataValue9 = attributeDataValue4;
									attributeDataValue6 = (AttributeDataValue?)_Il2CppInt32Enum5;
									_Il2CppInt32Enum3 = _Il2CppInt32Enum5;
								}
							}
						}
					}
					SessionDetailsCopySessionAttributeByIndexOptions sessionDetailsCopySessionAttributeByIndexOptions = (SessionDetailsCopySessionAttributeByIndexOptions)(0 + 1);
					bool flag12 = (object)sessionAttributeCount != (object)sessionDetailsCopySessionAttributeByIndexOptions;
					options2 = (SessionDetailsCopySessionAttributeByIndexOptions)0;
					if (flag12)
					{
						continue;
					}
					goto IL_0870;
				}
			}
		}
		goto IL_08b9;
		IL_08c7:
		throw new IndexOutOfRangeException();
		IL_08b9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08c7;
		IL_0919:
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum6 = default;
		Unity.IL2CPP.Metadata.__Il2CppInt32Enum value6 = _Il2CppInt32Enum6.Value;
		PermissionLevel = (OnlineSessionPermissionLevel)value6;
		if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
		{
			// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [sessionDetailsInfo @ X2 (System.Nullable`1<Epic.OnlineServices.Sessions.SessionDetailsInfo>)+30]
				num2 = 0u;
				flag2 = (bool?)(object)0;
				obj4 = 0;
				goto IL_094d;
			}
		}
		flag2 = (bool?)num2;
		goto IL_094d;
		IL_0870:
		if ((SessionDetailsInfo)sessionDetailsInfo != (SessionDetailsInfo)(object)0)
		{
			SessionDetailsInfo value7 = ((SessionDetailsInfo?*)sessionDetailsInfo)->Value;
			uint numConnections = (uint)(int)(MaxPlayers - (Nullable)attributeDataValue4);
			NumConnections = numConnections;
		}
		InitActiveSession();
		UpdateInProgress = false;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x1C11460", Offset = "0x1C0D460", Length = "0x21C")]
	public void InitActiveSession()
	{
		bool flag = string.IsNullOrEmpty(Name);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		((ActiveSession)(object)(this + 56))?.Release();
		ActiveSession = null;
		// not recovered: Method not found @1833880
		Utf8String utf8String = Name;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v200 @ X0_v22+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v107 @ X8_v10+38]
		SessionsInterface sessionsInterface = ((PlatformInterface)0).GetSessionsInterface();
		CopyActiveSessionHandleOptions options = default;
		if (sessionsInterface.CopyActiveSessionHandle(ref options, out var outSessionHandle) != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CE3318]
			object obj5 = 0;
			string message = (string)obj5 + Name;
			Debug.LogError(message);
			return;
		}
		object obj6 = outSessionHandle;
		// not recovered: Method not found @1833880
		ActiveSessionCopyInfoOptions options2 = default;
		Result result = ((ActiveSession)obj6).CopyInfo(ref options2, out ActiveSessionInfo? outActiveSessionInfo);
		bool flag3 = result == Result.Success;
		object obj7 = !flag3;
		if (obj7 == null && (ActiveSessionInfo)outActiveSessionInfo != (ActiveSessionInfo)(object)0)
		{
			ActiveSessionInfo value = outActiveSessionInfo.Value;
			OnlineSessionState sessionState = default;
			SessionState = sessionState;
		}
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x1C1167C", Offset = "0x1C0D67C", Length = "0x3C")]
	public bool IsValid()
	{
		object obj;
		if (string.IsNullOrEmpty(Name))
		{
			bool flag = string.IsNullOrEmpty(Id);
			obj = (flag ? 1 : 0) ^ 1;
		}
		else
		{
			obj = 1;
		}
		return (byte)(obj & 1) != 0;
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x1C116B8", Offset = "0x1C0D6B8", Length = "0x134")]
	public override bool Equals(object other)
	{
		if (other == null)
		{
			goto IL_02bd;
		}
		// not recovered: Unmanaged memory load: [3CE3320]
		object obj = 0;
		nint num = (nint)other;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X9_v3 (Il2CppClass<System.Object>)+128]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v41 @ X8_v7+128]
		bool flag = num2 < 0;
		object obj3 = !flag;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [v40 @ X9_v3 (Il2CppClass<System.Object>)+A8]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v41 @ X8_v7+128]
			object obj5 = num3 + 0;
			// not recovered: Unmanaged memory load: [v166 @ X9_v6-8]
			if (0 == (nint)obj2 && Name != null)
			{
				string name = Name;
				// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+10]
				if (name.Equals((string)0, StringComparison.OrdinalIgnoreCase))
				{
					if (Id == null)
					{
						goto IL_02cb;
					}
					string id = Id;
					// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+18]
					if (id.Equals((string)0, StringComparison.OrdinalIgnoreCase))
					{
						if (BucketId == null)
						{
							goto IL_02cb;
						}
						string bucketId = BucketId;
						// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+20]
						if (bucketId.Equals((string)0, StringComparison.OrdinalIgnoreCase))
						{
							uint maxPlayers = MaxPlayers;
							// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+28]
							if ((nint)(int)maxPlayers == 0)
							{
								uint numConnections = NumConnections;
								// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+2C]
								if ((nint)(int)numConnections == 0)
								{
									bool allowJoinInProgress = AllowJoinInProgress;
									// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+30]
									if ((nint)(allowJoinInProgress ? 1 : 0) == 0)
									{
										bool invitesAllowed = InvitesAllowed;
										// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+31]
										if ((nint)(invitesAllowed ? 1 : 0) == 0)
										{
											OnlineSessionPermissionLevel permissionLevel = PermissionLevel;
											// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+34]
											if ((nint)permissionLevel == (nint)0)
											{
												List<SessionAttribute> attributes = Attributes;
												// not recovered: Unmanaged memory load: [other @ X1 (System.Object)+40]
												object obj6 = attributes - 0;
												return obj6 == null;
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_02bd;
			}
		}
		goto IL_02cb;
		IL_02bd:
		return false;
		IL_02cb:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x1C117EC", Offset = "0x1C0D7EC", Length = "0x14")]
	public override int GetHashCode()
	{
		if (this != null)
		{
			return base.GetHashCode();
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x1C11800", Offset = "0x1C0D800", Length = "0x21C")]
	public unsafe bool DoesLocalUserOwnSession()
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		obj = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		Handle handle;
		if (instance == null)
		{
			handle = null;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v73 @ X0_v42+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v78 @ X8_v21+10]
			handle = (Handle)0;
		}
		bool flag = handle == null;
		bool flag2 = !flag;
		object obj6 = !flag2;
		if (obj6 != null || ActiveSession == null)
		{
			goto IL_006f;
		}
		bool? flag3 = (bool?)(object)(this + 80);
		if (flag3 != (object)0)
		{
			return ((bool?*)flag3)->Value;
		}
		if ((object)ActiveSession == null)
		{
			goto IL_022c;
		}
		ActiveSessionCopyInfoOptions options = default;
		Result result = ActiveSession.CopyInfo(ref options, out var outActiveSessionInfo);
		bool flag4 = result == Result.Success;
		object obj7 = !flag4;
		bool result2 = false;
		if (obj7 == null)
		{
			bool flag5 = (ActiveSessionInfo)outActiveSessionInfo == (ActiveSessionInfo)(object)0;
			result2 = false;
			if (!flag5)
			{
				ActiveSessionInfo value = outActiveSessionInfo.Value;
				object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
				// not recovered: Method not found @3AE3D60
				SessionDetailsInfo? sessionDetailsInfo = default;
				if ((SessionDetailsInfo)sessionDetailsInfo == (SessionDetailsInfo)(object)0)
				{
					goto IL_006f;
				}
				ActiveSessionInfo value2 = outActiveSessionInfo.Value;
				// not recovered: Method not found @3AE3D60
				object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
				// not recovered: Method not found @3AE3D60
				SessionDetailsInfo value3 = sessionDetailsInfo.Value;
				Handle handle2 = default;
				if ((object)handle2 == null)
				{
					goto IL_022c;
				}
				bool value4 = handle2.Equals(handle);
				bool? flag6 = value4;
				flag3 = (bool?)(object)0;
				result2 = ((bool?*)flag3)->Value;
			}
		}
		goto IL_02e9;
		IL_006f:
		result2 = false;
		goto IL_02e9;
		IL_02e9:
		return result2;
		IL_022c:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x1C11A1C", Offset = "0x1C0DA1C", Length = "0x27C")]
	public unsafe bool TryGetRegisteredUsers(out List<ProductUserId> userIds)
	{
		ref List<ProductUserId> reference = ref *(List<ProductUserId>*)null;
		// not recovered: Method not found @1833880
		bool flag = ActiveSession == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			goto IL_00d3;
		}
		if ((object)ActiveSession != null)
		{
			ActiveSessionCopyInfoOptions options = default;
			if (ActiveSession.CopyInfo(ref options, out var _) != Result.Success)
			{
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj2 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE3328]
				object format = 0;
				// not recovered: Unmanaged memory load: [3CE3330]
				object arg = 0;
				// not recovered: Unmanaged memory load: [3CE3338]
				object arg2 = 0;
				object arg3 = default;
				string message = string.Format((string)format, arg, arg2, arg3);
				Debug.LogError(message);
				goto IL_00d3;
			}
			if ((object)ActiveSession != null)
			{
				ActiveSessionGetRegisteredPlayerCountOptions options2 = default;
				uint registeredPlayerCount = ActiveSession.GetRegisteredPlayerCount(ref options2);
				// not recovered: Unmanaged memory load: [3CD8930]
				object obj3 = 0;
				List<System.__Canon> list = new List<System.__Canon>();
				reference = ref *(List<ProductUserId>*)list;
				// not recovered: Method not found @1833880
				if (registeredPlayerCount == 0)
				{
					goto IL_02f9;
				}
				ActiveSessionGetRegisteredPlayerByIndexOptions activeSessionGetRegisteredPlayerByIndexOptions = (ActiveSessionGetRegisteredPlayerByIndexOptions)0;
				ActiveSessionGetRegisteredPlayerByIndexOptions options3 = default;
				while ((object)ActiveSession != null)
				{
					ProductUserId registeredPlayerByIndex = ActiveSession.GetRegisteredPlayerByIndex(ref options3);
					List<ProductUserId> list2 = userIds;
					if (userIds == null)
					{
						break;
					}
					ProductUserId[] items = list2._items;
					int version = list2._version + 1;
					list2._version = version;
					if (list2._items == null)
					{
						break;
					}
					bool flag3 = list2._size < items.Length;
					object obj4 = !flag3;
					if (obj4 == null)
					{
						int size = list2._size + 1;
						list2._size = size;
						bool flag4 = list2._size < items.Length;
						object obj5 = !flag4;
						if (obj5 != null)
						{
							goto IL_0315;
						}
						object obj6 = list2._items + list2._size;
						object obj7 = obj6 + 32;
						obj7 = registeredPlayerByIndex;
						// not recovered: Method not found @1833880
					}
					else
					{
						((List<System.__Canon>)(object)userIds).AddWithResize((System.__Canon)(object)registeredPlayerByIndex);
					}
					activeSessionGetRegisteredPlayerByIndexOptions = (ActiveSessionGetRegisteredPlayerByIndexOptions)(activeSessionGetRegisteredPlayerByIndexOptions + 1);
					if ((object)registeredPlayerCount != (object)activeSessionGetRegisteredPlayerByIndexOptions)
					{
						continue;
					}
					goto IL_02f9;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0315;
		IL_02f9:
		return true;
		IL_0315:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_00d3:
		return false;
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x1C11C98", Offset = "0x1C0DC98", Length = "0xEC")]
	public Session()
	{
		// not recovered: Unmanaged memory load: [3CE3340]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v46 @ X8_v3+98]
		object obj4 = 0;
		object obj5 = this + 16;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj7 = 0;
		object obj8 = this + 24;
		obj8 = obj7;
		// not recovered: Method not found @1833880
		object obj9 = obj2;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj10 = 0;
		object obj11 = this + 32;
		obj11 = obj10;
		// not recovered: Method not found @1833880
		NumConnections = 1u;
		InvitesAllowed = true;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj12 = this + 64;
		obj12 = list;
		// not recovered: Method not found @1833880
		UpdateInProgress = true;
		base._002Ector();
	}
}
