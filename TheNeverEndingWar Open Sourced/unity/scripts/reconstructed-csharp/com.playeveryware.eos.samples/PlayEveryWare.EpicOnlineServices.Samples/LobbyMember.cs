using System;
using System.Collections.Generic;
using Epic.OnlineServices;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000024")]
public class LobbyMember
{
	[Token(Token = "0x40000B0")]
	[FieldOffset(Offset = "0x10")]
	public ProductUserId ProductId;

	[Token(Token = "0x40000B1")]
	public const string DisplayNameKey = "DISPLAYNAME";

	[Token(Token = "0x40000B2")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, LobbyAttribute> MemberAttributes;

	[Token(Token = "0x40000B3")]
	[FieldOffset(Offset = "0x20")]
	public LobbyRTCState RTCState;

	[Token(Token = "0x17000004")]
	public string DisplayName
	{
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x1C00B3C", Offset = "0x1BFCB3C", Length = "0x98")]
		get
		{
			string result;
			if (MemberAttributes != null)
			{
				// not recovered: Unmanaged memory load: [3CE2AA0]
				object key = 0;
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)MemberAttributes).TryGetValue((System.__Canon)key, out System.__Canon value);
				if (value != null)
				{
					// not recovered: Unmanaged memory load: [v43 @ stack_-18_v2 (System.__Canon)+48]
					result = (string)0;
					// not recovered: Unmanaged memory load: [v43 @ stack_-18_v2 (System.__Canon)+48]
					bool flag2 = (nint)0 == 0;
					object obj = !flag2;
					if (obj != null)
					{
						goto IL_00ec;
					}
				}
				// not recovered: Unmanaged memory load: [3CE0FF0]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v59 @ X8_v9+98]
				object obj4 = 0;
				result = (string)obj4;
				goto IL_00ec;
			}
			return (string)(object)new NullReferenceException();
			IL_00ec:
			return result;
		}
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x1C00448", Offset = "0x1BFC448", Length = "0xC0")]
	public LobbyMember()
	{
		// not recovered: Unmanaged memory load: [3CE2A60]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2A70]
		object obj2 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj3 = this + 24;
		obj3 = dictionary;
		// not recovered: Method not found @1833880
		object obj4 = new object();
		object obj5 = this + 32;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
