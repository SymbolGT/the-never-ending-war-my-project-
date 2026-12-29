using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000021")]
public class Lobby
{
	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x10")]
	public string Id;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x18")]
	public ProductUserId LobbyOwner;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x20")]
	public EpicAccountId LobbyOwnerAccountId;

	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x28")]
	public string LobbyOwnerDisplayName;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x30")]
	public string BucketId;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x38")]
	public uint MaxNumLobbyMembers;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x3C")]
	public LobbyPermissionLevel LobbyPermissionLevel;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x40")]
	public uint AvailableSlots;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x44")]
	public bool AllowInvites;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x45")]
	public bool? DisableHostMigration;

	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x47")]
	public bool IsLocalUserDeafened;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x48")]
	public string RTCRoomName;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x50")]
	public bool RTCRoomConnected;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x58")]
	public NotifyEventHandle RTCRoomConnectionChanged;

	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x60")]
	public NotifyEventHandle RTCRoomParticipantUpdate;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x68")]
	public NotifyEventHandle RTCRoomParticipantAudioUpdate;

	[Token(Token = "0x400009D")]
	[FieldOffset(Offset = "0x70")]
	public bool PresenceEnabled;

	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x71")]
	public bool RTCRoomEnabled;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x78")]
	public List<LobbyAttribute> Attributes;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x80")]
	public List<LobbyMember> Members;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x88")]
	public bool _SearchResult;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0x89")]
	public bool _BeingCreated;

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x1BF6894", Offset = "0x1BF2894", Length = "0x20")]
	public bool IsValid()
	{
		bool flag = string.IsNullOrEmpty(Id);
		object obj = !flag;
		return (byte)(1 & obj) != 0;
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x1BF5CB8", Offset = "0x1BF1CB8", Length = "0x14")]
	public bool IsOwner(ProductUserId userProductId)
	{
		return userProductId == LobbyOwner;
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x1BFF508", Offset = "0x1BFB508", Length = "0xEC")]
	public void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD9D20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v41 @ X8_v5+98]
		object obj4 = 0;
		object obj5 = this + 16;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		ProductUserId productUserId = new ProductUserId();
		object obj6 = this + 24;
		obj6 = productUserId;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v52 @ X21_v3+60]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v7+1C]
		object obj8 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v7+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v55 @ X8_v7+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v7+18]
			Array.Clear((Array)num, 0, 0);
		}
		List<LobbyMember> members = Members;
		int version = members._version + 1;
		members._size = 0;
		members._version = version;
		if (members._size >= 1)
		{
			Array.Clear(members._items, 0, members._size);
		}
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x1BFF5F4", Offset = "0x1BFB5F4", Length = "0x2A0")]
	public unsafe void InitFromLobbyHandle(string lobbyId)
	{
		bool flag = string.IsNullOrEmpty(lobbyId);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		object obj2 = this + 16;
		obj2 = lobbyId;
		// not recovered: Method not found @1833880
		Utf8String utf8String = (string)obj2;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag3 = instance == null;
		Utf8String utf8String2 = utf8String;
		IndexOutOfRangeException ex = default;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v227 @ X0_v26+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v229 @ X8_v12+10]
			utf8String2 = (Utf8String)0;
			CopyLobbyDetailsHandleOptions options = default;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			if (instance2 != null)
			{
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				bool flag4 = (object)eOSLobbyInterface == null;
				utf8String2 = null;
				if (!flag4)
				{
					if (eOSLobbyInterface.CopyLobbyDetailsHandle(ref options, out var outLobbyDetailsHandle) == Result.Success)
					{
						if (outLobbyDetailsHandle == null)
						{
							// not recovered: Unmanaged memory load: [3CE2A08]
							object message = 0;
							Debug.LogError(message);
						}
						else
						{
							InitFromLobbyDetails(outLobbyDetailsHandle);
						}
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj7 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj8 = 0;
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag5 = array == null;
					object obj9 = 0;
					nint num = (nint)(&outLobbyDetailsHandle);
					object obj10 = default;
					utf8String2 = (Utf8String)(&obj10);
					if (!flag5)
					{
						object obj11 = default;
						bool flag6 = obj11 == null;
						Utf8String utf8String3 = (Utf8String)(&obj10);
						if (!flag6)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v237 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
							utf8String3 = (Utf8String)0;
							// not recovered: Method not found @1833984
							bool flag7 = ex == null;
							obj9 = 0;
							num = (nint)(&outLobbyDetailsHandle);
							// not recovered: Unmanaged memory load: [v237 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
							utf8String2 = (Utf8String)0;
							if (flag7)
							{
								goto IL_02c9;
							}
						}
						bool flag8 = array.Length == 0;
						obj9 = 0;
						num = (nint)(&outLobbyDetailsHandle);
						utf8String2 = utf8String3;
						if (!flag8)
						{
							object obj12 = array + 32;
							obj12 = obj11;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE2A10]
							object format = 0;
							Debug.LogErrorFormat((string)format, array);
							return;
						}
						goto IL_02bb;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02bb;
		IL_02bb:
		ex = new IndexOutOfRangeException();
		goto IL_02c9;
		IL_02c9:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x1BFF894", Offset = "0x1BFB894", Length = "0x9A0")]
	public unsafe void InitFromLobbyDetails(LobbyDetails outLobbyDetailsHandle)
	{
		List<System.__Canon>.Enumerator enumerator = default;
		object obj = (object)(&enumerator);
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
		_ = 0;
		bool flag = (object)outLobbyDetailsHandle == null;
		object obj2 = 0;
		Epic.OnlineServices.Lobby.Attribute? attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)outLobbyDetailsHandle;
		uint? num = default;
		IndexOutOfRangeException ex = default;
		nint num2;
		if (!flag)
		{
			LobbyDetailsGetLobbyOwnerOptions options = default;
			ProductUserId lobbyOwner = outLobbyDetailsHandle.GetLobbyOwner(ref options);
			object obj3 = this + 24;
			if (lobbyOwner != (Handle)obj3)
			{
				LobbyOwner = lobbyOwner;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2500]
				object obj4 = 0;
				EpicAccountId epicAccountId = new EpicAccountId();
				object obj5 = this + 32;
				obj5 = epicAccountId;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v695 @ X8_v94+98]
				object obj8 = 0;
				object obj9 = this + 40;
				obj9 = obj8;
				// not recovered: Method not found @1833880
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CD87B0]
			LobbyAttribute lobbyAttribute = (LobbyAttribute)0;
			LobbyDetailsCopyInfoOptions options2 = default;
			Result result = outLobbyDetailsHandle.CopyInfo(ref options2, out var outLobbyDetailsInfo);
			if (result != Result.Success)
			{
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag2 = array == null;
				obj2 = 0;
				num = (uint?)(object)result;
				object obj11 = 0;
				num2 = (nint)(&outLobbyDetailsInfo);
				attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&num);
				if (!flag2)
				{
					object obj12 = default;
					bool flag3 = obj12 == null;
					Epic.OnlineServices.Lobby.Attribute? attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)(&num);
					if (!flag3)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v496 @ X8_v89 (Il2CppClass<System.Object[]>)+40]
						attribute2 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						obj2 = 0;
						num = (uint?)(object)result;
						obj11 = 0;
						num2 = (nint)(&outLobbyDetailsInfo);
						// not recovered: Unmanaged memory load: [v496 @ X8_v89 (Il2CppClass<System.Object[]>)+40]
						attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
						if (flag4)
						{
							goto IL_1083;
						}
					}
					bool flag5 = array.Length == 0;
					obj2 = 0;
					num = (uint?)(object)result;
					obj11 = 0;
					num2 = (nint)(&outLobbyDetailsInfo);
					attribute = attribute2;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CE2A50]
						object format = 0;
						object obj13 = array + 32;
						obj13 = obj12;
						// not recovered: Method not found @1833880
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_1075;
				}
			}
			else
			{
				if ((LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0)
				{
					// not recovered: Unmanaged memory load: [3CE2A48]
					object message = 0;
					Debug.LogError(message);
					return;
				}
				Utf8String utf8String = default;
				string text = utf8String;
				object obj14 = this + 16;
				obj14 = text;
				// not recovered: Method not found @1833880
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum;
				if ((LobbyDetailsInfo)outLobbyDetailsInfo != (LobbyDetailsInfo)(object)0)
				{
					uint value = default;
					num = value;
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)(object)0;
					num2 = unchecked((nint)null);
				}
				else
				{
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum?)num;
					num2 = (nint)(&outLobbyDetailsInfo);
				}
				uint? num4 = default;
				uint value2 = num4.Value;
				MaxNumLobbyMembers = value2;
				bool? flag6;
				if ((LobbyDetailsInfo)outLobbyDetailsInfo != (LobbyDetailsInfo)(object)0)
				{
					Unity.IL2CPP.Metadata.__Il2CppInt32Enum value3 = default;
					_Il2CppInt32Enum = value3;
					flag6 = (bool?)(object)0;
					num2 = unchecked((nint)null);
				}
				else
				{
					flag6 = (bool?)_Il2CppInt32Enum;
				}
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum? _Il2CppInt32Enum2 = default;
				Unity.IL2CPP.Metadata.__Il2CppInt32Enum value4 = _Il2CppInt32Enum2.Value;
				LobbyPermissionLevel = (LobbyPermissionLevel)value4;
				bool flag7 = (LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0;
				num = (uint?)flag6;
				if (!flag7)
				{
					object obj15 = default;
					bool flag8 = obj15 == null;
					bool value5 = !flag8;
					flag6 = value5;
					num = (uint?)(object)0;
					num2 = unchecked((nint)null);
				}
				bool? flag9 = default;
				bool value6 = flag9.Value;
				AllowInvites = value6;
				bool? flag10;
				if ((LobbyDetailsInfo)outLobbyDetailsInfo != (LobbyDetailsInfo)(object)0)
				{
					uint value7 = default;
					num = value7;
					flag10 = (bool?)(object)0;
					num2 = unchecked((nint)null);
				}
				else
				{
					flag10 = (bool?)num;
				}
				uint value8 = num4.Value;
				AvailableSlots = value8;
				Utf8String utf8String3 = default;
				Utf8String utf8String2 = (((LobbyDetailsInfo)outLobbyDetailsInfo != (LobbyDetailsInfo)(object)0) ? utf8String3 : null);
				string text2 = utf8String2;
				object obj16 = this + 48;
				obj16 = text2;
				// not recovered: Method not found @1833880
				bool flag11 = (LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0;
				num = (uint?)flag10;
				if (!flag11)
				{
					object obj17 = default;
					bool flag12 = obj17 == null;
					bool value9 = !flag12;
					flag10 = value9;
					num = (uint?)(object)0;
					num2 = unchecked((nint)null);
				}
				bool value10 = flag9.Value;
				List<LobbyAttribute> attributes = Attributes;
				RTCRoomEnabled = value10;
				bool flag13 = Attributes == null;
				obj2 = 0;
				object obj11 = 0;
				attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
				if (!flag13)
				{
					int version = attributes._version + 1;
					attributes._size = 0;
					attributes._version = version;
					bool flag14 = attributes._size < 1;
					obj11 = 0;
					if (!flag14)
					{
						Array.Clear(attributes._items, 0, attributes._size);
						obj11 = 0;
					}
					LobbyDetailsGetAttributeCountOptions options3 = default;
					uint attributeCount = outLobbyDetailsHandle.GetAttributeCount(ref options3);
					if (attributeCount == 0)
					{
						goto IL_083b;
					}
					// not recovered: Unmanaged memory load: [3CE23E8]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [3CE2A20]
					object obj19 = 0;
					LobbyDetailsCopyAttributeByIndexOptions options4 = (LobbyDetailsCopyAttributeByIndexOptions)0;
					Epic.OnlineServices.Lobby.Attribute? attribute3 = (Epic.OnlineServices.Lobby.Attribute?)(object)Attributes;
					Epic.OnlineServices.Lobby.Attribute? attribute4 = default;
					object obj21 = default;
					while (true)
					{
						Result result2 = outLobbyDetailsHandle.CopyAttributeByIndex(ref options4, out var outAttribute);
						bool flag15 = result2 == Result.Success;
						object obj20 = !flag15;
						if (obj20 == null)
						{
							bool flag16 = (Epic.OnlineServices.Lobby.Attribute)outAttribute == (Epic.OnlineServices.Lobby.Attribute)(object)0;
							attribute3 = outAttribute;
							if (!flag16)
							{
								bool flag17 = (Epic.OnlineServices.Lobby.Attribute)attribute4 == (Epic.OnlineServices.Lobby.Attribute)(object)0;
								attribute3 = attribute4;
								if (!flag17)
								{
									LobbyAttribute lobbyAttribute2 = new LobbyAttribute();
									bool flag18 = lobbyAttribute2 == null;
									obj2 = 0;
									obj11 = 0;
									num2 = (nint)(&outAttribute);
									attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&options4);
									if (flag18)
									{
										break;
									}
									// not recovered: Method not found @3AE3D60
									lobbyAttribute2.InitFromAttribute((Epic.OnlineServices.Lobby.Attribute?)(object)(&obj21));
									List<System.__Canon> attributes2 = (List<System.__Canon>)(object)Attributes;
									bool flag19 = Attributes == null;
									obj2 = 0;
									obj11 = 0;
									num2 = 88;
									attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&obj21);
									if (flag19)
									{
										break;
									}
									attribute3 = (Epic.OnlineServices.Lobby.Attribute?)(object)attributes2._items;
									version = (int)obj19;
									int version2 = attributes2._version + 1;
									attributes2._version = version2;
									bool flag20 = attributes2._items == null;
									obj2 = 0;
									obj11 = 0;
									num2 = 88;
									attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&obj21);
									if (flag20)
									{
										break;
									}
									int size = attributes2._size;
									// not recovered: Unmanaged memory load: [v1081 @ X8_v68 (System.Nullable`1<Epic.OnlineServices.Lobby.Attribute>)+18]
									bool flag21 = (nint)size < (nint)0;
									object obj22 = !flag21;
									if (obj22 == null)
									{
										int size2 = attributes2._size + 1;
										attributes2._size = size2;
										// not recovered: Unmanaged memory load: [v1081 @ X8_v68 (System.Nullable`1<Epic.OnlineServices.Lobby.Attribute>)+18]
										version = 0;
										int size3 = attributes2._size;
										// not recovered: Unmanaged memory load: [v1081 @ X8_v68 (System.Nullable`1<Epic.OnlineServices.Lobby.Attribute>)+18]
										bool flag22 = (nint)size3 < (nint)0;
										object obj23 = !flag22;
										obj2 = 0;
										obj11 = 0;
										num2 = 88;
										attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&obj21);
										if (obj23 != null)
										{
											goto IL_1075;
										}
										object obj24 = (Nullable)attribute3 + attributes2._size;
										object obj25 = obj24 + 32;
										obj25 = lobbyAttribute2;
										// not recovered: Method not found @1833880
									}
									else
									{
										// not recovered: Unmanaged memory load: [v1059 @ X9_v17 (System.Int32)+38]
										attribute3 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
										((List<System.__Canon>)(object)Attributes).AddWithResize((System.__Canon)(object)lobbyAttribute2);
									}
								}
							}
						}
						LobbyDetailsCopyAttributeByIndexOptions lobbyDetailsCopyAttributeByIndexOptions = (LobbyDetailsCopyAttributeByIndexOptions)(0 + 1);
						bool flag23 = (object)attributeCount != (object)lobbyDetailsCopyAttributeByIndexOptions;
						obj11 = 0;
						options4 = (LobbyDetailsCopyAttributeByIndexOptions)0;
						if (flag23)
						{
							continue;
						}
						goto IL_083b;
					}
				}
			}
		}
		goto IL_1067;
		IL_0fea:
		NullReferenceException ex2 = new NullReferenceException();
		obj2 = num;
		num = (uint?)(object)(&enumerator);
		num2 = unchecked((nint)null);
		LobbyDetailsGetMemberByIndexOptions lobbyDetailsGetMemberByIndexOptions;
		int num5 = (int)lobbyDetailsGetMemberByIndexOptions;
		goto IL_13e0;
		IL_10a4:
		// not recovered: Method not found @186C100
		goto IL_13e0;
		IL_083b:
		// not recovered: Unmanaged memory load: [3CE2A38]
		object obj26 = 0;
		List<System.__Canon> list = new List<System.__Canon>((IEnumerable<System.__Canon>)Members);
		// not recovered: Unmanaged memory load: [3CE2A30]
		object obj27 = 0;
		num2 = (nint)obj27;
		List<LobbyMember> members = Members;
		bool flag24 = Members == null;
		obj2 = 0;
		attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)Members;
		if (!flag24)
		{
			int version3 = members._version + 1;
			members._size = 0;
			members._version = version3;
			if (members._size >= 1)
			{
				Array.Clear(members._items, 0, members._size);
				object obj11 = 0;
			}
			LobbyDetailsGetMemberCountOptions options5 = default;
			if (outLobbyDetailsHandle.GetMemberCount(ref options5) == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2A58]
			object format2 = 0;
			ProductUserId productUserId = null;
			LobbyDetailsGetMemberByIndexOptions options6 = (LobbyDetailsGetMemberByIndexOptions)0;
			obj2 = 0;
			LobbyDetailsGetMemberAttributeCountOptions options7 = (LobbyDetailsGetMemberAttributeCountOptions)0;
			ProductUserId productUserId2 = null;
			lobbyDetailsGetMemberByIndexOptions = (LobbyDetailsGetMemberByIndexOptions)0;
			object obj28 = 0;
			ProductUserId memberByIndex = outLobbyDetailsHandle.GetMemberByIndex(ref options6);
			// not recovered: Unmanaged memory load: [3CE2A40]
			object obj29 = 0;
			LobbyMember lobbyMember = new LobbyMember();
			bool flag25 = lobbyMember == null;
			num2 = unchecked((nint)null);
			attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&options6);
			if (!flag25)
			{
				object obj30 = lobbyMember + 16;
				obj30 = memberByIndex;
				// not recovered: Method not found @1833880
				bool flag26 = Members == null;
				num2 = unchecked((nint)null);
				attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)memberByIndex;
				if (!flag26)
				{
					// not recovered: Unmanaged memory load: [3CE2A28]
					object obj31 = 0;
					object obj11 = obj31;
					((List<System.__Canon>)(object)Members).Insert((int)lobbyDetailsGetMemberByIndexOptions, (System.__Canon)(object)lobbyMember);
					// not recovered: Method not found @1833880
					uint memberAttributeCount = outLobbyDetailsHandle.GetMemberAttributeCount(ref options7);
					bool flag27 = (int)memberAttributeCount < 1;
					num2 = unchecked((nint)null);
					attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&options7);
					if (flag27)
					{
						goto IL_0e2e;
					}
					object obj32 = obj2;
					object obj33 = obj31;
					nint num6 = unchecked((nint)null);
					object obj34 = obj28;
					LobbyDetailsCopyMemberAttributeByIndexOptions options8 = default;
					object[] array2 = default;
					List<System.__Canon> list2 = default;
					object obj40 = default;
					while (true)
					{
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v30 @ X27_v1+20]
						obj2 = 0;
						// not recovered: Unmanaged memory load: [v30 @ X27_v1+20]
						_ = 0;
						Result result3 = outLobbyDetailsHandle.CopyMemberAttributeByIndex(ref options8, out var outAttribute2);
						if (result3 != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CD4F58]
							object obj35 = 0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj36 = 0;
							// not recovered: Method not found @1833988
							bool flag28 = array2 == null;
							num = (uint?)(object)result3;
							obj11 = 0;
							num2 = (nint)(&outAttribute2);
							attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&num);
							if (flag28)
							{
								break;
							}
							bool flag29 = list2 == null;
							Epic.OnlineServices.Lobby.Attribute? attribute5 = (Epic.OnlineServices.Lobby.Attribute?)(object)(&num);
							if (!flag29)
							{
								nint num7 = (nint)array2;
								// not recovered: Unmanaged memory load: [v497 @ X8_v66 (Il2CppClass<System.Object[]>)+40]
								attribute5 = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
								// not recovered: Method not found @1833984
								bool flag30 = ex == null;
								num = (uint?)(object)result3;
								obj11 = 0;
								num2 = (nint)(&outAttribute2);
								// not recovered: Unmanaged memory load: [v497 @ X8_v66 (Il2CppClass<System.Object[]>)+40]
								attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)0;
								if (flag30)
								{
									goto IL_1083;
								}
							}
							bool flag31 = array2.Length == 0;
							num = (uint?)(object)result3;
							obj11 = 0;
							num2 = (nint)(&outAttribute2);
							attribute = attribute5;
							if (flag31)
							{
								goto IL_1075;
							}
							object obj37 = array2 + 32;
							obj37 = list2;
							// not recovered: Method not found @1833880
							bool flag32 = obj34 == null;
							object obj38 = !flag32;
							if (obj38 == null)
							{
								obj34 = 1;
							}
							Debug.LogFormat((string)format2, array2);
							num = (uint?)(object)result3;
							obj11 = 0;
							num2 = unchecked((nint)null);
							attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)array2;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CE23E8]
							object obj39 = 0;
							LobbyAttribute lobbyAttribute3 = new LobbyAttribute();
							bool flag33 = lobbyAttribute3 == null;
							obj11 = 0;
							num2 = (nint)(&outAttribute2);
							attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&options8);
							if (flag33)
							{
								break;
							}
							// not recovered: Method not found @3AE3D60
							lobbyAttribute3.InitFromAttribute((Epic.OnlineServices.Lobby.Attribute?)(object)(&obj40));
							bool flag34 = Members == null;
							obj11 = 0;
							num2 = 88;
							attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)(&obj40);
							if (flag34)
							{
								break;
							}
							System.__Canon _Canon = ((List<System.__Canon>)(object)Members)[(int)lobbyDetailsGetMemberByIndexOptions];
							bool flag35 = _Canon == null;
							obj11 = 0;
							num2 = unchecked((nint)null);
							attribute = (Epic.OnlineServices.Lobby.Attribute?)lobbyDetailsGetMemberByIndexOptions;
							if (flag35)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v318 @ X0_v105 (System.__Canon)+18]
							bool flag36 = (nint)0 == 0;
							obj11 = 0;
							num2 = unchecked((nint)null);
							attribute = (Epic.OnlineServices.Lobby.Attribute?)lobbyDetailsGetMemberByIndexOptions;
							if (flag36)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [3CE2A18]
							object obj41 = 0;
							obj11 = obj41;
							// not recovered: Unmanaged memory load: [v318 @ X0_v105 (System.__Canon)+18]
							((Dictionary<System.__Canon, System.__Canon>)0).Add((System.__Canon)(object)lobbyAttribute3.Key, (System.__Canon)(object)lobbyAttribute3);
							num2 = (nint)lobbyAttribute3;
							attribute = (Epic.OnlineServices.Lobby.Attribute?)(object)lobbyAttribute3.Key;
						}
						object obj42 = 0 + 1;
						bool flag37 = (int)memberAttributeCount != (nint)obj42;
						productUserId = memberByIndex;
						obj28 = obj34;
						productUserId = memberByIndex;
						obj32 = obj2;
						obj33 = obj11;
						num6 = num2;
						if (flag37)
						{
							continue;
						}
						goto IL_0e2e;
					}
				}
			}
		}
		goto IL_1067;
		IL_103c:
		ex2 = new NullReferenceException();
		obj2 = num;
		num = (uint?)(object)(&enumerator);
		num2 = unchecked((nint)null);
		num5 = (int)lobbyDetailsGetMemberByIndexOptions;
		goto IL_13e0;
		IL_1083:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		num5 = 0;
		goto IL_10a4;
		IL_1075:
		ex = new IndexOutOfRangeException();
		goto IL_1083;
		IL_1067:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1075;
		IL_0e2e:
		if (list == null)
		{
			goto IL_1067;
		}
		List<System.__Canon>.Enumerator enumerator2 = list.GetEnumerator();
		obj = num;
		while (true)
		{
			if (enumerator.MoveNext())
			{
				if (Members == null)
				{
					break;
				}
				System.__Canon _Canon2 = ((List<System.__Canon>)(object)Members)[(int)lobbyDetailsGetMemberByIndexOptions];
				if (0 == 0)
				{
					goto IL_103c;
				}
				if (_Canon2 == null)
				{
					goto IL_0fea;
				}
				// not recovered: Unmanaged memory load: [v111 @ stack_-2A8_v6+10]
				nint num8 = 0;
				// not recovered: Unmanaged memory load: [v1267 @ X0_v86 (System.__Canon)+10]
				bool flag38 = (Handle)num8 != (Handle)0;
				bool flag39 = !flag38;
				object obj43 = !flag39;
				num2 = unchecked((nint)null);
				if (obj43 != null)
				{
					continue;
				}
				object obj44 = _Canon2 + 32;
				// not recovered: Unmanaged memory load: [v111 @ stack_-2A8_v6+20]
				obj44 = 0;
				// not recovered: Method not found @1833880
				num2 = unchecked((nint)null);
			}
			// not recovered: Method not found @277284C
			obj2 = num;
			num = (uint?)(object)(&enumerator);
			num5 = 0;
			ex3 = (ArgumentNullException)(&enumerator);
			goto IL_10a4;
		}
		ex2 = new NullReferenceException();
		obj2 = num;
		num = (uint?)(object)(&enumerator);
		num5 = 0;
		goto IL_13e0;
		IL_13e0:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x1C00508", Offset = "0x1BFC508", Length = "0x17C")]
	public Lobby()
	{
		// not recovered: Unmanaged memory load: [3CD9D20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2500]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE2A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE2A38]
		object obj4 = 0;
		ProductUserId productUserId = new ProductUserId();
		object obj5 = this + 24;
		obj5 = productUserId;
		// not recovered: Method not found @1833880
		EpicAccountId epicAccountId = new EpicAccountId();
		object obj6 = this + 32;
		obj6 = epicAccountId;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj7 = 0;
		AllowInvites = true;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v93 @ X8_v5+98]
		object obj9 = 0;
		object obj10 = this + 72;
		obj10 = obj9;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj11 = this + 120;
		obj11 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj12 = this + 128;
		obj12 = list2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
