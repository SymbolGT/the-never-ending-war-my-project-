using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000110")]
public class RoomComputer : MonoBehaviour
{
	[Token(Token = "0x4000953")]
	[FieldOffset(Offset = "0x20")]
	public TextMeshPro screen;

	[Token(Token = "0x4000954")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshPro playersScreen;

	[Token(Token = "0x4000955")]
	[FieldOffset(Offset = "0x30")]
	public Transform flash;

	[Token(Token = "0x4000956")]
	[FieldOffset(Offset = "0x38")]
	public float flashTime;

	[Token(Token = "0x4000957")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] pressers;

	[Token(Token = "0x4000958")]
	[FieldOffset(Offset = "0x48")]
	public int maxCodeLength;

	[Token(Token = "0x4000959")]
	[FieldOffset(Offset = "0x4C")]
	public float keyCooldown;

	[Token(Token = "0x400095A")]
	[FieldOffset(Offset = "0x50")]
	public float globalCooldown;

	[Token(Token = "0x400095B")]
	[FieldOffset(Offset = "0x58")]
	public AudioSource clickSource;

	[Token(Token = "0x400095C")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip clickClip;

	[Token(Token = "0x400095D")]
	[FieldOffset(Offset = "0x68")]
	public float clickVolume;

	[Token(Token = "0x400095E")]
	[FieldOffset(Offset = "0x6C")]
	public float hapticStrength;

	[Token(Token = "0x400095F")]
	[FieldOffset(Offset = "0x70")]
	public float hapticTime;

	[Token(Token = "0x4000960")]
	private static readonly string[] _0024GwNmDv;

	[Token(Token = "0x4000961")]
	private static readonly int[] _0024WfoKVG;

	[Token(Token = "0x4000962")]
	private const float _0024IXAgzR = 9f;

	[Token(Token = "0x4000963")]
	private const int _0024dyctaJ = 5;

	[Token(Token = "0x4000964")]
	private const int _0024TlCtnl = 8;

	[Token(Token = "0x4000965")]
	[FieldOffset(Offset = "0x74")]
	private int _0024kcdyDK;

	[Token(Token = "0x4000966")]
	[FieldOffset(Offset = "0x78")]
	private RoomKey[] _0024jTAbmn;

	[Token(Token = "0x4000967")]
	[FieldOffset(Offset = "0x80")]
	private int _0024sBCQQW;

	[Token(Token = "0x4000968")]
	[FieldOffset(Offset = "0x84")]
	private float _0024kTfThc;

	[Token(Token = "0x4000969")]
	[FieldOffset(Offset = "0x88")]
	private float _0024DiCdsy;

	[Token(Token = "0x400096A")]
	[FieldOffset(Offset = "0x90")]
	private string _0024kqStwL;

	[Token(Token = "0x400096B")]
	[FieldOffset(Offset = "0x98")]
	private string _0024MtcwCs;

	[Token(Token = "0x400096C")]
	[FieldOffset(Offset = "0xA0")]
	private string _0024ugcctD;

	[Token(Token = "0x400096D")]
	[FieldOffset(Offset = "0xA8")]
	private string _0024TwUiHl;

	[Token(Token = "0x400096E")]
	[FieldOffset(Offset = "0xB0")]
	private string _0024BHarYW;

	[Token(Token = "0x400096F")]
	[FieldOffset(Offset = "0xB8")]
	private float _0024mViUIR;

	[Token(Token = "0x4000970")]
	[FieldOffset(Offset = "0xC0")]
	private string _0024rKEeTt;

	[Token(Token = "0x4000971")]
	[FieldOffset(Offset = "0xC8")]
	private readonly StringBuilder _0024MPcdBZ;

	[Token(Token = "0x4000972")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024TuGryy;

	[Token(Token = "0x4000973")]
	[FieldOffset(Offset = "0xD4")]
	private int _0024HlcEnV;

	[Token(Token = "0x600078A")]
	[Address(RVA = "0x1AF3700", Offset = "0x1AEF700", Length = "0x304")]
	private void Start()
	{
		bool flag = (object)this == null;
		IntPtr intPtr = default;
		string text = (string)(nint)intPtr;
		UnityEngine.Object obj7;
		object obj6;
		bool flag2;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDAAE8]
			object obj = 0;
			flag2 = (byte)(int)obj != 0;
			// not recovered: Method not found @1E46280
			object obj2 = this + 120;
			object obj3 = default;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			object obj4 = this + 64;
			object obj5 = obj4;
			if (obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v162 @ X8_v8+18]
				if ((nint)0 != 0)
				{
					obj6 = this + 96;
					obj7 = (UnityEngine.Object)obj6;
					goto IL_060f;
				}
			}
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v220 @ X8_v21+98]
			object obj10 = 0;
			UnityEngine.Object obj11 = (UnityEngine.Object)obj10;
			if (!(UnityEngine.Object)obj10)
			{
				goto IL_031f;
			}
			// not recovered: Unmanaged memory load: [3CD4D18]
			object obj12 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			bool flag3 = obj10 == null;
			text = (string)2;
			if (!flag3)
			{
				object obj13 = default;
				bool flag4 = obj13 == null;
				text = (string)2;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v78 @ X22_v9 (UnityEngine.Object)+30]
					bool flag5 = (nint)0 == 0;
					string text2 = (string)2;
					if (!flag5)
					{
						object obj14 = obj13;
						// not recovered: Unmanaged memory load: [v185 @ X8_v31+40]
						text2 = (string)0;
						// not recovered: Method not found @1833984
						bool flag6 = ex == null;
						// not recovered: Unmanaged memory load: [v185 @ X8_v31+40]
						text = (string)0;
						if (flag6)
						{
							goto IL_05d7;
						}
					}
					// not recovered: Unmanaged memory load: [v96 @ X0_v45+18]
					bool flag7 = (nint)0 == 0;
					text = text2;
					if (!flag7)
					{
						object obj15 = obj13 + 32;
						// not recovered: Unmanaged memory load: [v78 @ X22_v9 (UnityEngine.Object)+30]
						obj15 = 0;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v78 @ X22_v9 (UnityEngine.Object)+38]
						bool flag8 = (nint)0 == 0;
						// not recovered: Unmanaged memory load: [v78 @ X22_v9 (UnityEngine.Object)+30]
						string text3 = (string)0;
						if (!flag8)
						{
							object obj16 = obj13;
							// not recovered: Unmanaged memory load: [v186 @ X8_v30+40]
							text3 = (string)0;
							// not recovered: Method not found @1833984
							bool flag9 = ex == null;
							// not recovered: Unmanaged memory load: [v186 @ X8_v30+40]
							text = (string)0;
							if (flag9)
							{
								goto IL_05d7;
							}
						}
						// not recovered: Unmanaged memory load: [v96 @ X0_v45+18]
						object obj17 = 0 & 0xFFFFFFFEL;
						bool flag10 = obj17 == null;
						text = text3;
						if (!flag10)
						{
							object obj18 = obj13 + 40;
							// not recovered: Unmanaged memory load: [v78 @ X22_v9 (UnityEngine.Object)+38]
							obj18 = 0;
							// not recovered: Method not found @1833880
							obj4 = obj13;
							// not recovered: Method not found @1833880
							goto IL_031f;
						}
					}
					goto IL_05c9;
				}
			}
		}
		goto IL_05bb;
		IL_05bb:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_05c9;
		IL_031f:
		obj6 = this + 96;
		obj7 = (UnityEngine.Object)obj6;
		goto IL_060f;
		IL_060f:
		bool flag11 = obj7;
		bool flag12 = !flag11;
		object obj19 = !flag12;
		if (obj19 == null)
		{
			AudioClip audioClip = ((RoomComputer)flag11)._0024aDkhel();
			obj6 = audioClip;
			// not recovered: Method not found @1833880
		}
		object obj20 = this + 88;
		if ((bool)(UnityEngine.Object)obj20)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj21 = 0;
		object obj22 = default;
		GameObject gameObject = new GameObject((string)obj22);
		// not recovered: Unmanaged memory load: [3CDAAF0]
		obj22 = 0;
		text = (string)obj22;
		bool flag13 = (object)gameObject == null;
		flag2 = false;
		if (!flag13)
		{
			Transform transform = gameObject.transform;
			Transform parent = base.transform;
			bool flag14 = (object)transform == null;
			flag2 = false;
			text = null;
			if (!flag14)
			{
				transform.SetParent(parent, worldPositionStays: false);
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj23 = 0;
				// not recovered: Method not found @1E8AC94
				string text4 = default;
				obj20 = text4;
				// not recovered: Method not found @1833880
				bool flag15 = obj20 == null;
				object obj24 = 0;
				flag2 = false;
				text = text4;
				if (!flag15)
				{
					((AudioSource)obj20).spatialBlend = 1f;
					bool flag16 = obj20 == null;
					double num = 1.0;
					obj24 = 0;
					flag2 = false;
					text = null;
					if (!flag16)
					{
						((AudioSource)obj20).minDistance = 0.5f;
						bool flag17 = obj20 == null;
						num = 0.5;
						obj24 = 0;
						flag2 = false;
						text = null;
						if (!flag17)
						{
							((AudioSource)obj20).maxDistance = 8f;
							bool flag18 = obj20 == null;
							num = 8.0;
							obj24 = 0;
							flag2 = false;
							text = null;
							if (!flag18)
							{
								((AudioSource)obj20).playOnAwake = false;
								return;
							}
						}
					}
				}
			}
		}
		goto IL_05bb;
		IL_05c9:
		ex = new IndexOutOfRangeException();
		goto IL_05d7;
		IL_05d7:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600078B")]
	[Address(RVA = "0x1AF3B98", Offset = "0x1AEFB98", Length = "0x164")]
	private void Update()
	{
		bool flag = _0024AwnkRO();
		if (flag && pressers != null)
		{
			_0024qxMTzV();
		}
		if ((bool)flash)
		{
			GameObject gameObject = flash.gameObject;
			if (gameObject.activeSelf)
			{
				float time = Time.time;
				if (time > _0024kTfThc)
				{
					GameObject gameObject2 = flash.gameObject;
					gameObject2.SetActive(value: false);
				}
			}
		}
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			bool flag3 = _0024rKEeTt == null;
			object obj2 = !flag3;
			if (obj2 != null)
			{
				return;
			}
		}
		float time2 = Time.time;
		if (!(time2 < _0024TuGryy))
		{
			float time3 = Time.time;
			float num = time3;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num2 = num + 0f;
			_0024TuGryy = num2;
			_0024gaLOuf();
		}
		if ((bool)playersScreen)
		{
			float time4 = Time.time;
			if (!(time4 < _0024DiCdsy))
			{
				float time5 = Time.time;
				float num3 = time5 + 0.5f;
				_0024DiCdsy = num3;
				_0024QTYMNT();
			}
		}
	}

	[Token(Token = "0x600078C")]
	[Address(RVA = "0x1AF3CFC", Offset = "0x1AEFCFC", Length = "0x128")]
	private bool _0024AwnkRO()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v60 @ X20_v4 (UnityEngine.Object)+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v60 @ X20_v4 (UnityEngine.Object)+20]
					Transform transform = ((Component)0).transform;
					if ((object)transform != null)
					{
						Vector3 position = transform.position;
						if ((object)this != null)
						{
							Transform transform2 = base.transform;
							if ((object)transform2 != null)
							{
								Vector3 position2 = transform2.position;
								object obj6 = default;
								object obj5 = obj6 - obj6;
								object obj8 = default;
								object obj7 = obj8 - obj8;
								object obj10 = default;
								object obj9 = obj10 - obj10;
								object obj11 = obj5 * obj5;
								object obj12 = obj7 * obj7;
								object obj13 = obj11 + obj12;
								object obj14 = obj9 * obj9;
								object obj15 = obj14 + obj13;
								object obj16 = obj15 - 1117913088;
								return (nint)obj16 < 0;
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	[Token(Token = "0x600078D")]
	[Address(RVA = "0x1AF3E24", Offset = "0x1AEFE24", Length = "0x1E4")]
	private void _0024qxMTzV()
	{
		RoomKey[] array = _0024jTAbmn;
		object obj = 0;
		object obj2 = 0;
		Vector3 vector2 = default;
		while (true)
		{
			IL_0429:
			if ((nint)obj2 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj2 < array.Length;
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			Transform[] array2 = pressers;
			object obj4 = (object)array + obj2;
			// not recovered: Unmanaged memory load: [v309 @ X8_v8+20]
			RoomKey roomKey = (RoomKey)0;
			int num = 0;
			while (true)
			{
				if (num >= array2.Length)
				{
					goto IL_01d4;
				}
				bool flag2 = num < array2.Length;
				object obj5 = !flag2;
				if (obj5 != null)
				{
					break;
				}
				object obj6 = array2 + num;
				bool flag3 = obj == null;
				object obj7 = !flag3;
				if (obj7 == null)
				{
					obj = 1;
				}
				// not recovered: Unmanaged memory load: [v323 @ X8_v15+20]
				bool held;
				if ((bool)(UnityEngine.Object)0)
				{
					Transform[] array3 = pressers;
					bool flag4 = num < array3.Length;
					object obj8 = !flag4;
					if (obj8 != null)
					{
						break;
					}
					object obj9 = array3 + num;
					int _ = num;
					// not recovered: Unmanaged memory load: [v199 @ X8_v19+20]
					Vector3 vector = GorillaBodyRig._0024MDzDwd(_, (Transform)0);
					bool flag5 = roomKey._0024mGvdiW(vector2);
					bool flag6 = !flag5;
					object obj10 = !flag6;
					if (obj10 != null)
					{
						int num2 = (int)(num & 0x80000000L);
						bool flag7 = num2 == 0;
						object obj11 = !flag7;
						if (obj11 != null)
						{
							goto IL_01d4;
						}
						bool flag8 = (byte)(~(roomKey.held ? 1u : 0u)) != 0;
						object obj12 = !flag8;
						if (obj12 == null)
						{
							float time = Time.time;
							bool flag9 = time < roomKey.readyTime;
							vector2 = (Vector3)time;
							if (!flag9)
							{
								float time2 = Time.time;
								bool flag10 = time2 < _0024mViUIR;
								vector2 = (Vector3)time2;
								if (!flag10)
								{
									float time3 = Time.time;
									float readyTime = time3 + keyCooldown;
									roomKey.readyTime = readyTime;
									float time4 = Time.time;
									vector2 = (Vector3)(time4 + globalCooldown);
									_0024mViUIR = (float)vector2;
									roomKey._0024yyjnpy = 1f;
									_0024EmUQrk(roomKey);
									_0024vWXqhk(roomKey.value);
									Transform transform = roomKey.transform;
									Vector3 position = transform.position;
									_0024SwSWaF(vector2, num);
								}
							}
						}
						held = true;
						goto IL_03da;
					}
				}
				array2 = pressers;
				num++;
				bool flag11 = pressers == null;
				object obj13 = !flag11;
				if (obj13 != null)
				{
					continue;
				}
				goto IL_0364;
				IL_03da:
				roomKey.held = held;
				obj2++;
				array = _0024jTAbmn;
				bool flag12 = _0024jTAbmn == null;
				object obj14 = !flag12;
				if (obj14 != null)
				{
					goto IL_0429;
				}
				goto IL_0364;
				IL_01d4:
				held = false;
				goto IL_03da;
				IL_0364:
				throw new NullReferenceException();
			}
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600078E")]
	[Address(RVA = "0x1AF4FD4", Offset = "0x1AF0FD4", Length = "0xA3C")]
	public void _0024vWXqhk(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDAB98]
		object obj = 0;
		_0024TuGryy = 0f;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDAB00]
		object obj5 = 0;
		if (_1 == (string)obj)
		{
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v96 @ X0_v187+98]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj9 = 0;
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v415 @ X9_v14+98]
			object obj11 = 0;
			object obj12;
			if (!(UnityEngine.Object)obj11)
			{
				obj12 = 0;
			}
			else
			{
				object obj13 = obj9;
				// not recovered: Unmanaged memory load: [v762 @ X8_v144+98]
				object obj14 = 0;
				bool flag = ((SessionRules)obj14)._0024yOjqiO;
				obj12 = flag;
			}
			object obj15 = _0024sBCQQW + 1;
			object obj16 = obj12;
			// not recovered: Unmanaged memory load: [v99 @ X8_v133+18]
			object obj17 = obj16 + 0;
			object obj18 = obj15 / obj17;
			object obj19 = obj18 * obj17;
			int num = obj15 - obj19;
			_0024sBCQQW = num;
			return;
		}
		// not recovered: Unmanaged memory load: [3CDABA0]
		object obj20 = 0;
		string text8;
		if (_1 == (string)obj20)
		{
			bool flag2 = _0024sBCQQW != 1;
			int num2 = _0024sBCQQW;
			if (!flag2)
			{
				_0024yUYurn(-1);
				num2 = _0024sBCQQW;
			}
			bool flag3 = num2 == 0;
			object obj21 = !flag3;
			if (obj21 == null)
			{
				object obj22 = this + 152;
				string text = (string)obj22;
				int length = text._stringLength - 1;
				if (text._stringLength >= 1)
				{
					string text2 = text.Substring(0, length);
					_0024MtcwCs = text2;
					// not recovered: Method not found @1833880
					num2 = _0024sBCQQW;
				}
				else
				{
					num2 = 0;
				}
			}
			object obj23 = obj5;
			if (_0024sBCQQW != 1)
			{
			}
			// not recovered: Unmanaged memory load: [v322 @ X0_v147+98]
			object obj24 = 0;
			object obj25 = obj24;
			int num3 = num2;
			// not recovered: Unmanaged memory load: [v366 @ X8_v108+18]
			if ((nint)num3 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD94E8]
				object obj26 = 0;
				object obj27 = obj26;
				// not recovered: Unmanaged memory load: [v907 @ X9_v11+98]
				object obj28 = 0;
				if ((bool)(UnityEngine.Object)obj28)
				{
					object obj29 = obj26;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v124+98]
					object obj30 = 0;
					((SessionRules)obj30)._0024QqiWAD();
				}
			}
			int num4 = _0024sBCQQW;
			if (_0024sBCQQW == 4)
			{
				object obj31 = this + 160;
				string text3 = (string)obj31;
				int length2 = text3._stringLength - 1;
				if (text3._stringLength < 1)
				{
					return;
				}
				string text4 = text3.Substring(0, length2);
				_0024ugcctD = text4;
				// not recovered: Method not found @1833880
				num4 = _0024sBCQQW;
			}
			if (num4 == 3)
			{
				string text5 = _0024SehLLw();
				if (text5._stringLength >= 1)
				{
					string text6 = _0024SehLLw();
					string text7 = _0024SehLLw();
					int length3 = text7._stringLength - 1;
					text8 = text6.Substring(0, length3);
					goto IL_0569;
				}
				return;
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CDAB90]
		object obj32 = 0;
		int num5;
		if (_1 == (string)obj32)
		{
			bool flag4 = _0024sBCQQW == 0;
			object obj33 = !flag4;
			num5 = _0024sBCQQW;
			if (obj33 == null)
			{
				if ((bool)(UnityEngine.Object)obj4)
				{
					object obj34 = this + 152;
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [v352 @ X8_v89+10]
					if ((nint)0 >= (nint)1)
					{
						// not recovered: Unmanaged memory load: [3CD94E8]
						object obj36 = 0;
						object obj37 = obj36;
						// not recovered: Unmanaged memory load: [v991 @ X8_v93+98]
						object obj38 = 0;
						if ((bool)(UnityEngine.Object)obj38)
						{
							object obj39 = obj36;
							// not recovered: Unmanaged memory load: [v1063 @ X8_v98+98]
							object obj40 = 0;
							if (((SessionRules)obj40)._0024claHJu((string)obj34))
							{
								// not recovered: Unmanaged memory load: [3CD4A78]
								object obj41 = 0;
								obj34 = obj41;
								// not recovered: Method not found @1833880
								goto IL_0750;
							}
						}
						((RoomManager)obj4)._0024NJZMZt((string)obj34);
					}
				}
				goto IL_0750;
			}
			goto IL_0c09;
		}
		// not recovered: Unmanaged memory load: [3CDAA10]
		object obj42 = 0;
		if (_1 == (string)obj42)
		{
			if ((bool)(UnityEngine.Object)obj4)
			{
				((RoomManager)obj4)._0024VfoFzz();
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4A18]
		object obj43 = 0;
		if (_1 == (string)obj43)
		{
			if ((bool)(UnityEngine.Object)obj4)
			{
				((RoomManager)obj4)._0024Jflghp();
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CDABA8]
		object obj44 = 0;
		string text9 = (string)obj44;
		if (_1.StartsWith((string)obj44))
		{
			// not recovered: Method not found @1A3DBBC
			UnityEngine.Object obj45 = default;
			if ((bool)obj45)
			{
				string s = _1.Substring(6);
				if (int.TryParse(s, out var result))
				{
					// not recovered: Method not found @1A3DBBC
					PlayerColor playerColor = default;
					playerColor._0024CakPcz(result);
				}
			}
			return;
		}
		if (_1._stringLength != 1)
		{
			return;
		}
		string text14;
		object obj56;
		if (_0024sBCQQW != 5)
		{
			if (_0024sBCQQW != 2)
			{
				if (_0024sBCQQW == 1)
				{
					_0024yUYurn(1);
					return;
				}
				object obj46 = obj5;
				// not recovered: Unmanaged memory load: [v326 @ X0_v31+98]
				object obj47 = 0;
				object obj48 = obj47;
				int num6 = _0024sBCQQW;
				// not recovered: Unmanaged memory load: [v370 @ X8_v28+18]
				if ((nint)num6 == 0)
				{
					// not recovered: Unmanaged memory load: [3CD94E8]
					object obj49 = 0;
					object obj50 = obj49;
					// not recovered: Unmanaged memory load: [v1183 @ X9_v7+98]
					object obj51 = 0;
					bool flag5 = (UnityEngine.Object)obj51;
					bool flag6 = !flag5;
					text9 = null;
					if (!flag6)
					{
						object obj52 = obj49;
						// not recovered: Unmanaged memory load: [v1220 @ X8_v46+98]
						object obj53 = 0;
						char _2 = _1[0];
						((SessionRules)obj53)._0024gVJNpU(_2);
						return;
					}
				}
				if (_1._stringLength != 1)
				{
					return;
				}
				int num7 = _0024sBCQQW;
				if (_0024sBCQQW == 3)
				{
					string text10 = _0024SehLLw();
					if (text10._stringLength <= 11)
					{
						string text11 = _0024SehLLw();
						text8 = text11 + _1;
						int length3 = 0;
						goto IL_0569;
					}
					if (_1._stringLength != 1)
					{
						return;
					}
					num7 = _0024sBCQQW;
				}
				if (num7 != 4)
				{
					bool flag7 = num7 == 0;
					object obj54 = !flag7;
					if (obj54 != null)
					{
						return;
					}
					object obj55 = this + 152;
					string text12 = (string)obj55;
					if (text12._stringLength >= maxCodeLength)
					{
						return;
					}
					string text13 = text12 + _1;
					obj55 = text13;
					int length3 = 0;
					text14 = text13;
					obj56 = obj55;
				}
				else
				{
					object obj57 = this + 160;
					string text15 = (string)obj57;
					if (text15._stringLength > 7)
					{
						return;
					}
					string text16 = text15 + _1;
					obj57 = text16;
					int length3 = 0;
					text14 = text16;
					obj56 = obj57;
				}
				goto IL_0e60;
			}
			char c = _1[0];
			((RoomComputer)c)._0024GUtEga(c);
			return;
		}
		char _3 = _1[0];
		_0024JrMUOP((RoomManager)obj4, _3);
		return;
		IL_0c09:
		bool flag8 = num5 != 1;
		int num8 = num5;
		if (!flag8)
		{
			_0024yUYurn(1);
			num8 = _0024sBCQQW;
		}
		if (num8 == 3)
		{
			_0024iFLoyJ((RoomManager)obj4);
			num8 = _0024sBCQQW;
		}
		if (num8 == 4)
		{
			_0024EtSKYp();
			num8 = _0024sBCQQW;
		}
		object obj58 = obj5;
		if (num5 != 1)
		{
		}
		// not recovered: Unmanaged memory load: [v324 @ X0_v99+98]
		object obj59 = 0;
		object obj60 = obj59;
		int num9 = num8;
		// not recovered: Unmanaged memory load: [v368 @ X8_v67+18]
		if ((nint)num9 == 0)
		{
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj61 = 0;
			object obj62 = obj61;
			// not recovered: Unmanaged memory load: [v1023 @ X8_v71+98]
			object obj63 = 0;
			if (_0024sBCQQW != 0)
			{
			}
			if ((bool)(UnityEngine.Object)obj63)
			{
				object obj64 = obj61;
				// not recovered: Unmanaged memory load: [v1095 @ X8_v76+98]
				object obj65 = 0;
				((SessionRules)obj65)._0024CbhqUi();
			}
		}
		return;
		IL_0569:
		object obj66 = this + 168;
		obj66 = text8;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj67 = 0;
		text14 = (string)obj67;
		object obj68 = this + 176;
		obj68 = obj67;
		obj56 = obj68;
		goto IL_0e60;
		IL_0750:
		num5 = _0024sBCQQW;
		goto IL_0c09;
		IL_0e60:
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600078F")]
	[Address(RVA = "0x1AF638C", Offset = "0x1AF238C", Length = "0x130")]
	private void _0024EtSKYp()
	{
		// not recovered: Unmanaged memory load: [3CD98B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v7+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = this + 160;
		string text = (string)obj4;
		if (text._stringLength != 0)
		{
			string _ = text.ToUpperInvariant();
			((MoveCode)obj3)._0024xGStaJ(_);
			object obj5 = this + 168;
			obj5 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v109 @ X19_v6-8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v126 @ X8_v12+10]
			if ((nint)0 == 8)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj7 = 0;
				obj4 = obj7;
				// not recovered: Method not found @1833880
			}
		}
		else
		{
			((MoveCode)obj3)._0024OkCbnb();
		}
	}

	[Token(Token = "0x6000790")]
	[Address(RVA = "0x1AF4EB0", Offset = "0x1AF0EB0", Length = "0x124")]
	private void _0024EmUQrk(RoomKey _1)
	{
		if ((bool)flash)
		{
			Transform transform = _1.transform;
			Vector3 position = transform.position;
			Vector3 vector = default;
			flash.position = vector;
			Transform transform2 = _1.transform;
			Quaternion rotation = transform2.rotation;
			flash.rotation = (Quaternion)vector;
			flash.localScale = _1.pressSize;
			GameObject gameObject = flash.gameObject;
			gameObject.SetActive(value: true);
			float time = Time.time;
			float num = time + flashTime;
			_0024kTfThc = num;
		}
	}

	[Token(Token = "0x6000791")]
	[Address(RVA = "0x1AF5A10", Offset = "0x1AF1A10", Length = "0x140")]
	private void _0024SwSWaF(Vector3 _1, int _2)
	{
		if ((bool)clickClip)
		{
			Transform transform = clickSource.transform;
			transform.position = _1;
			// not recovered: Unmanaged memory load: [A1DE60]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D974]
			float pitch = UnityEngine.Random.Range(num, 0f);
			clickSource.pitch = pitch;
			clickSource.PlayOneShot(clickClip, clickVolume);
		}
		bool flag = _2 == 0;
		object obj = !flag;
		object obj2 = ~obj;
		XRNode node = ((obj2 != null) ? XRNode.LeftHand : XRNode.RightHand);
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
		InputDevice inputDevice = default;
		if (inputDevice.isValid)
		{
			bool flag2 = inputDevice.SendHapticImpulse(0u, hapticStrength, hapticTime);
		}
	}

	[Token(Token = "0x6000792")]
	[Address(RVA = "0x1AF4008", Offset = "0x1AF0008", Length = "0x574")]
	private void _0024gaLOuf()
	{
		if (!screen)
		{
			return;
		}
		if (_0024MPcdBZ != null)
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v240 @ X8_v11+98]
			object _ = 0;
			StringBuilder stringBuilder = _0024MPcdBZ.Clear();
			if (_0024MPcdBZ != null)
			{
				// not recovered: Unmanaged memory load: [3CDAB48]
				object value = 0;
				StringBuilder stringBuilder2 = _0024MPcdBZ.Append((string)value);
				DateTime now = DateTime.Now;
				// not recovered: Unmanaged memory load: [3CDAB28]
				object obj3 = 0;
				DateTime dateTime = default;
				string value2 = dateTime.ToString((string)obj3);
				if (stringBuilder2 != null)
				{
					StringBuilder stringBuilder3 = stringBuilder2.Append(value2);
					if (stringBuilder3 != null)
					{
						// not recovered: Unmanaged memory load: [3CD95D0]
						object value3 = 0;
						StringBuilder stringBuilder4 = stringBuilder3.Append((string)value3);
						// not recovered: Unmanaged memory load: [3CDAB00]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [3CDAB50]
						object value4 = 0;
						// not recovered: Unmanaged memory load: [3CDAB08]
						object value5 = 0;
						object obj5 = 4;
						object obj6 = 0;
						string text = default;
						while (true)
						{
							object obj7 = obj4;
							bool flag = obj6 == null;
							object obj8 = !flag;
							if (obj8 == null)
							{
								obj6 = 1;
							}
							// not recovered: Unmanaged memory load: [v539 @ X0_v76+98]
							object obj9 = 0;
							object obj10 = obj9;
							if (obj9 == null)
							{
								break;
							}
							object obj11 = obj5 - 4;
							// not recovered: Unmanaged memory load: [v452 @ X8_v25+18]
							StringBuilder stringBuilder6;
							object value6;
							if ((nint)obj11 < 0)
							{
								if ((nint)obj11 == _0024sBCQQW)
								{
									if (_0024MPcdBZ == null)
									{
										break;
									}
									StringBuilder stringBuilder5 = _0024MPcdBZ.Append((string)value4);
									object obj12 = obj4;
									// not recovered: Unmanaged memory load: [v564 @ X8_v62+98]
									object obj13 = 0;
									object obj14 = obj13;
									if (obj13 == null)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v442 @ X8_v64+18]
									bool flag2 = (nint)obj11 < 0;
									object obj15 = !flag2;
									if (obj15 == null)
									{
										if (stringBuilder5 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v442 @ X8_v64+v118 @ X26_v6*8]
										stringBuilder6 = stringBuilder5.Append((string)0);
										if (stringBuilder6 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [3CDAB10]
										value6 = 0;
										goto IL_0aac;
									}
								}
								else
								{
									if (_0024MPcdBZ == null)
									{
										break;
									}
									StringBuilder stringBuilder7 = _0024MPcdBZ.Append((string)value5);
									object obj16 = obj4;
									// not recovered: Unmanaged memory load: [v566 @ X8_v58+98]
									object obj17 = 0;
									object obj18 = obj17;
									if (obj17 == null)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v443 @ X8_v60+18]
									bool flag3 = (nint)obj11 < 0;
									object obj19 = !flag3;
									if (obj19 == null)
									{
										if (stringBuilder7 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v443 @ X8_v60+v118 @ X26_v6*8]
										stringBuilder6 = stringBuilder7.Append((string)0);
										if (stringBuilder6 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [3CDAB20]
										value6 = 0;
										goto IL_0aac;
									}
								}
								goto IL_0a3d;
							}
							// not recovered: Unmanaged memory load: [3CD94E8]
							object obj20 = 0;
							object obj21 = obj20;
							// not recovered: Unmanaged memory load: [v560 @ X8_v31+98]
							object obj22 = 0;
							UnityEngine.Object obj23 = (UnityEngine.Object)obj22;
							if ((bool)(UnityEngine.Object)obj22)
							{
								if (obj22 == null)
								{
									break;
								}
								if (((SessionRules)obj22)._0024yOjqiO)
								{
									object obj24 = obj4;
									// not recovered: Unmanaged memory load: [v592 @ X8_v48+98]
									object obj25 = 0;
									object obj26 = obj25;
									if (obj25 == null || _0024MPcdBZ == null)
									{
										break;
									}
									int num = _0024sBCQQW;
									// not recovered: Unmanaged memory load: [v445 @ X8_v50+18]
									object value7;
									if ((nint)num == 0)
									{
										// not recovered: Unmanaged memory load: [3CDAB38]
										value7 = 0;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CDAB18]
										value7 = 0;
									}
									StringBuilder stringBuilder8 = _0024MPcdBZ.Append((string)value7);
								}
							}
							if (_0024MPcdBZ == null)
							{
								break;
							}
							StringBuilder stringBuilder9 = _0024MPcdBZ.Append('\n');
							if (_0024MPcdBZ == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [3CDAB30]
							object value8 = 0;
							StringBuilder stringBuilder10 = _0024MPcdBZ.Append((string)value8);
							object obj27 = obj4;
							// not recovered: Unmanaged memory load: [v596 @ X8_v36+98]
							object obj28 = 0;
							object obj29 = obj28;
							if (obj28 == null)
							{
								break;
							}
							int num2 = _0024sBCQQW;
							int num3 = _0024sBCQQW;
							// not recovered: Unmanaged memory load: [v359 @ X9_v7+18]
							object obj30;
							if ((nint)num3 == 0)
							{
								if ((bool)(UnityEngine.Object)obj22)
								{
									if (obj22 == null)
									{
										break;
									}
									bool flag4 = ((SessionRules)obj22)._0024yOjqiO;
									obj30 = (flag4 ? 1 : 0) ^ 1;
								}
								else
								{
									obj30 = 1;
								}
								num2 = _0024sBCQQW;
							}
							else
							{
								obj30 = 1;
							}
							if (num2 > 1)
							{
								if (num2 != 2)
								{
									if (num2 != 3)
									{
										if (num2 != 5)
										{
											goto IL_084b;
										}
										_0024OnqNup((RoomManager)_);
										object obj31 = obj30 & 1;
										bool flag5 = obj31 == null;
										object obj32 = !flag5;
										if (obj32 != null)
										{
											goto IL_0885;
										}
									}
									else
									{
										_0024TeAxne((RoomManager)_);
										object obj33 = obj30 & 1;
										bool flag6 = obj33 == null;
										object obj34 = !flag6;
										if (obj34 != null)
										{
											goto IL_0885;
										}
									}
								}
								else
								{
									_0024UYaZaH();
									object obj35 = obj30 & 1;
									bool flag7 = obj35 == null;
									object obj36 = !flag7;
									if (obj36 != null)
									{
										goto IL_0885;
									}
								}
							}
							else if (num2 != 0)
							{
								if (num2 != 1)
								{
									goto IL_084b;
								}
								_0024QyvyRF();
								object obj37 = obj30 & 1;
								bool flag8 = obj37 == null;
								object obj38 = !flag8;
								if (obj38 != null)
								{
									goto IL_0885;
								}
							}
							else
							{
								_0024WzAmNf((RoomManager)_);
								object obj39 = obj30 & 1;
								bool flag9 = obj39 == null;
								object obj40 = !flag9;
								if (obj40 != null)
								{
									goto IL_0885;
								}
							}
							goto IL_08cc;
							IL_0967:
							StringBuilder stringBuilder11 = _0024MPcdBZ;
							if (_0024MPcdBZ == null)
							{
								break;
							}
							nint num4 = (nint)stringBuilder11;
							// not recovered: Indirect call: [v149 @ X8_v41 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
							object obj41 = this + 192;
							if (text != (string)obj41)
							{
								_0024rKEeTt = text;
								// not recovered: Method not found @1833880
								TextMeshPro textMeshPro = screen;
								if ((object)screen == null)
								{
									break;
								}
								nint num5 = (nint)textMeshPro;
								// not recovered: Indirect call: [v148 @ X8_v42 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
							}
							return;
							IL_0885:
							if (_0024MPcdBZ == null)
							{
								break;
							}
							StringBuilder stringBuilder12 = _0024MPcdBZ.Append('\n');
							goto IL_0917;
							IL_0aac:
							StringBuilder stringBuilder13 = stringBuilder6.Append((string)value6);
							obj5++;
							continue;
							IL_08cc:
							if (obj22 == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v457 @ X21_v10 (UnityEngine.Object)+60]
							bool flag10 = (nint)0 == 4;
							object obj42 = 0;
							if (!flag10)
							{
								goto IL_0917;
							}
							goto IL_0967;
							IL_084b:
							object obj43 = obj30 & 1;
							if (obj43 != null)
							{
								_0024vgxdLO((RoomManager)_);
								goto IL_0885;
							}
							_0024Yvaqdv((SessionRules)obj22);
							goto IL_08cc;
							IL_0917:
							if (_0024MPcdBZ == null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [3CDAB40]
							object value9 = 0;
							StringBuilder stringBuilder14 = _0024MPcdBZ.Append((string)value9);
							obj42 = 0;
							goto IL_0967;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a3d;
		IL_0a3d:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000793")]
	[Address(RVA = "0x1AF6B4C", Offset = "0x1AF2B4C", Length = "0x62C")]
	private void _0024WzAmNf(RoomManager _1)
	{
		if (SessionRules._0024EtIUmn(out var _2, out var _))
		{
			_0024QkndYG(_2, null);
			return;
		}
		string _7;
		string _8;
		object obj3;
		int num = default;
		if (!_1 || string.IsNullOrEmpty(_1._0024zmtAXF))
		{
			// not recovered: Unmanaged memory load: [3CDAC20]
			object _4 = 0;
			// not recovered: Unmanaged memory load: [3CD49D0]
			object _5 = 0;
			_0024MyzbnF((string)_5, (string)_4);
			// not recovered: Unmanaged memory load: [3CDAC50]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CDAC40]
			object _6 = 0;
			_0024MyzbnF((string)_6, (string)obj);
			// not recovered: Unmanaged memory load: [3CDAC58]
			object obj2 = 0;
			_7 = (string)obj;
			_8 = (string)obj2;
			num = 0;
			obj3 = 1;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD49D0]
			object _9 = 0;
			// not recovered: Unmanaged memory load: [3CD6240]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDAC28]
			object obj5 = 0;
			string _10 = (string)obj4 + _1._0024vxzzyN + (string)obj5;
			_0024MyzbnF((string)_9, _10);
			// not recovered: Unmanaged memory load: [3CDAC40]
			object _11 = 0;
			string _12 = _1._0024BJlIFZ;
			_0024MyzbnF((string)_11, _12);
			// not recovered: Unmanaged memory load: [3CDAC58]
			object obj6 = 0;
			_8 = (string)obj6;
			string text = num.ToString();
			if (!_1._0024TqSyLa)
			{
			}
			uint num2 = default;
			string text2 = num2.ToString();
			// not recovered: Unmanaged memory load: [3CDAB78]
			object obj7 = 0;
			string text3 = text + (string)obj7 + text2;
			num = _1._0024XAnCoK;
			obj3 = 0;
			_7 = text3;
		}
		_0024MyzbnF(_8, _7);
		object obj8;
		if ((bool)_1)
		{
			obj8 = _1 + 72;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDAC60]
			obj8 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD98F8]
		object obj9 = 0;
		bool flag = obj3 == null;
		// not recovered: Unmanaged memory load: [3CDAC48]
		object _13 = 0;
		object obj10 = !flag;
		object obj11 = ~obj10;
		if (obj11 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAC18]
			obj9 = 0;
		}
		string text4 = ((string)obj8).ToUpperInvariant();
		// not recovered: Unmanaged memory load: [3CD7290]
		object obj12 = 0;
		string _14 = (string)obj9 + text4 + (string)obj12;
		_0024MyzbnF((string)_13, _14);
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj13 = 0;
		object obj14 = obj13;
		// not recovered: Unmanaged memory load: [v512 @ X0_v72+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [3CD4A68]
		object _15 = 0;
		// not recovered: Unmanaged memory load: [v480 @ X8_v18+10]
		object obj16 = 0 & 0x80000000L;
		bool flag2 = obj16 == null;
		object obj17 = !flag2;
		string _16;
		if (obj17 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAC50]
			object obj18 = 0;
			_16 = (string)obj18;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v512 @ X0_v72+98]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v508 @ X8_v56+10]
			string text5 = Teams._0024MVTLNc(0);
			_16 = text5;
		}
		_0024MyzbnF((string)_15, _16);
		// not recovered: Unmanaged memory load: [3CD4900]
		object obj20 = 0;
		object obj21 = obj20;
		// not recovered: Unmanaged memory load: [v525 @ X8_v23+98]
		object obj22 = 0;
		if ((bool)(UnityEngine.Object)obj22)
		{
			object obj23 = obj20;
			// not recovered: Unmanaged memory load: [v554 @ X8_v45+98]
			object obj24 = 0;
			string _17 = ((MapVote)obj24)._0024DMCVaP();
			// not recovered: Unmanaged memory load: [3CD7300]
			object _18 = 0;
			_0024MyzbnF((string)_18, _17);
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj25 = 0;
		object obj26 = obj25;
		// not recovered: Unmanaged memory load: [v574 @ X0_v33+98]
		object obj27 = 0;
		if ((bool)(UnityEngine.Object)obj27)
		{
			string text6 = num.ToString();
			string text7 = num.ToString();
			// not recovered: Unmanaged memory load: [3CDAB78]
			object obj28 = 0;
			string _19 = text6 + (string)obj28 + text7;
			// not recovered: Unmanaged memory load: [3CDAC30]
			object _20 = 0;
			_0024MyzbnF((string)_20, _19);
		}
		StringBuilder stringBuilder = _0024MPcdBZ.Append('\n');
		// not recovered: Unmanaged memory load: [3CDAC68]
		object value = 0;
		StringBuilder stringBuilder2 = _0024MPcdBZ.Append((string)value);
		StringBuilder stringBuilder3 = stringBuilder2.Append(_0024MtcwCs);
		float time = Time.time;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		object obj29 = default;
		float num3 = time - (float)obj29;
		if (num3 < 0f || (!((double)num3 > 1.0) && (double)num3 < 0.5))
		{
			StringBuilder stringBuilder4 = _0024MPcdBZ.Append('_');
		}
		// not recovered: Unmanaged memory load: [3CDAC38]
		object value2 = 0;
		StringBuilder stringBuilder5 = _0024MPcdBZ.Append((string)value2);
	}

	[Token(Token = "0x6000794")]
	[Address(RVA = "0x1AF69A0", Offset = "0x1AF29A0", Length = "0x1AC")]
	private void _0024JrMUOP(RoomManager _1, char _2)
	{
		if (!_1)
		{
			return;
		}
		int num = _2 & 0xFFFF;
		switch (num)
		{
		case 81:
			_1._0024VfoFzz();
			return;
		case 84:
		{
			bool flag = TrainingGrounds._0024TuhcKq;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD48A0]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v132 @ X0_v15+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v268 @ X8_v16+10]
				object obj5 = 0 & 0x80000000L;
				bool flag3 = obj5 == null;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					TrainingGrounds._0024fBMzoD();
				}
			}
			return;
		}
		case 48:
		{
			List<RoomManager._0024MSbhlf> servers = _1.Servers;
			int num2 = _0024kcdyDK + 8;
			object obj7 = num2 - servers._size;
			bool flag4 = (nint)obj7 < 0;
			int num3 = num2 ^ servers._size;
			int num4 = num2 ^ obj7;
			int num5 = num3 & num4;
			bool flag5 = num5 < 0;
			bool flag6 = flag4 == flag5;
			object obj8 = !flag6;
			object obj9 = ~obj8;
			int num6 = ((obj9 == null) ? num2 : 0);
			_0024kcdyDK = num6;
			return;
		}
		}
		object obj10 = num - 49;
		bool flag7 = (nint)obj10 < 7;
		object obj11 = !flag7;
		object obj12 = obj10 - 7;
		bool flag8 = obj12 == null;
		object obj13 = !flag8;
		object obj14 = obj11 & obj13;
		if (obj14 == null)
		{
			List<System.__Canon> servers2 = (List<System.__Canon>)(object)_1.Servers;
			int num7 = _2 & 0xFFFF;
			object obj15 = num7 + _0024kcdyDK;
			int num8 = obj15 - 49;
			if (num8 < servers2._size)
			{
				System.__Canon _Canon = servers2[num8];
				// not recovered: Unmanaged memory load: [v231 @ X0_v24 (System.__Canon)+10]
				_1._0024NJZMZt((string)0);
			}
		}
	}

	[Token(Token = "0x6000795")]
	[Address(RVA = "0x1AF7A98", Offset = "0x1AF3A98", Length = "0x604")]
	private unsafe void _0024OnqNup(RoomManager _1)
	{
		if (!_1)
		{
			return;
		}
		_1._0024CnNWGc();
		List<RoomManager._0024MSbhlf> servers = _1.Servers;
		if (_0024kcdyDK >= servers._size)
		{
			_0024kcdyDK = 0;
		}
		// not recovered: Unmanaged memory load: [3CDAD28]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		List<RoomManager._0024MSbhlf> servers2 = _1.Servers;
		bool flag = servers2._size == 0;
		object obj = !flag;
		List<System.__Canon> list = (List<System.__Canon>)(object)servers2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CDAD30]
			object value2 = 0;
			StringBuilder stringBuilder2 = _0024MPcdBZ.Append((string)value2);
			object value3;
			if (!_1._0024YdsBBn)
			{
				// not recovered: Unmanaged memory load: [3CD99A8]
				value3 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDAD68]
				value3 = 0;
			}
			StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
			// not recovered: Unmanaged memory load: [3CD95D0]
			object value4 = 0;
			StringBuilder stringBuilder4 = stringBuilder3.Append((string)value4);
			list = (List<System.__Canon>)(object)_1.Servers;
		}
		// not recovered: Unmanaged memory load: [3CDAD58]
		object value5 = 0;
		// not recovered: Unmanaged memory load: [3CDAD40]
		object value6 = 0;
		int num = _0024kcdyDK;
		while (num < list._size)
		{
			object obj2 = _0024kcdyDK + 8;
			if (num >= (nint)obj2)
			{
				break;
			}
			System.__Canon _Canon = list[num];
			object obj3;
			if (string.IsNullOrEmpty(_1._0024zmtAXF))
			{
				obj3 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v538 @ X0_v26 (System.__Canon)+10]
				bool flag2 = (string)0 == _1._0024vxzzyN;
				obj3 = flag2;
			}
			// not recovered: Unmanaged memory load: [3CD6240]
			object value7 = 0;
			StringBuilder stringBuilder5 = _0024MPcdBZ.Append((string)value7);
			object obj4 = num - _0024kcdyDK;
			int value8 = obj4 + 1;
			StringBuilder stringBuilder6 = stringBuilder5.Append(value8);
			// not recovered: Unmanaged memory load: [3CDAD88]
			object value9 = 0;
			StringBuilder stringBuilder7 = stringBuilder6.Append((string)value9);
			// not recovered: Unmanaged memory load: [3CDAD18]
			object value10 = 0;
			// not recovered: Unmanaged memory load: [v538 @ X0_v26 (System.__Canon)+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CDAD38]
				value10 = 0;
			}
			StringBuilder stringBuilder8 = stringBuilder7.Append((string)value10);
			StringBuilder stringBuilder9 = stringBuilder8.Append((string)value5);
			// not recovered: Unmanaged memory load: [v538 @ X0_v26 (System.__Canon)+20]
			object obj5;
			string value11;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CDAD48]
				obj5 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4900]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v631 @ X8_v65+98]
				object obj8 = 0;
				if ((bool)(UnityEngine.Object)obj8)
				{
					// not recovered: Unmanaged memory load: [3CD4900]
					object obj9 = 0;
					object obj10 = obj9;
					// not recovered: Unmanaged memory load: [v655 @ X8_v74+98]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v538 @ X0_v26 (System.__Canon)+18]
					string text = ((MapVote)obj11)._0024IlSeGu((string)0);
					value11 = text;
					goto IL_03be;
				}
				// not recovered: Unmanaged memory load: [3CD4A78]
				obj5 = 0;
			}
			value11 = (string)obj5;
			goto IL_03be;
			IL_03be:
			StringBuilder stringBuilder10 = stringBuilder9.Append(value11);
			StringBuilder stringBuilder11 = _0024MPcdBZ.Append((string)value6);
			int num2 = _Canon + 40;
			int num3 = num2 + -4;
			string value12;
			if (((int*)num3)->m_value < ((int*)num2)->m_value)
			{
				string text2 = ((int*)num3)->ToString();
				string text3 = ((int*)num2)->ToString();
				// not recovered: Unmanaged memory load: [3CDAB78]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [3CDAD40]
				value6 = 0;
				string text4 = text2 + (string)obj12 + text3;
				value12 = text4;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDAD90]
				object obj13 = 0;
				value12 = (string)obj13;
			}
			StringBuilder stringBuilder12 = stringBuilder11.Append(value12);
			// not recovered: Unmanaged memory load: [3CDAD70]
			object value13 = 0;
			StringBuilder stringBuilder13 = _0024MPcdBZ.Append((string)value13);
			// not recovered: Unmanaged memory load: [3CDAD80]
			object value14 = 0;
			bool flag3 = obj3 == null;
			object obj14 = !flag3;
			if (obj14 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				value14 = 0;
				// not recovered: Unmanaged memory load: [v538 @ X0_v26 (System.__Canon)+21]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CDAD98]
					value14 = 0;
				}
			}
			StringBuilder stringBuilder14 = stringBuilder13.Append((string)value14);
			StringBuilder stringBuilder15 = stringBuilder14.Append('\n');
			list = (List<System.__Canon>)(object)_1.Servers;
			num++;
			bool flag4 = _1.Servers == null;
			object obj15 = !flag4;
			if (obj15 == null)
			{
				throw new NullReferenceException();
			}
		}
		// not recovered: Unmanaged memory load: [3CDAD20]
		object value15 = 0;
		StringBuilder stringBuilder16 = _0024MPcdBZ.Append((string)value15);
		List<RoomManager._0024MSbhlf> servers3 = _1.Servers;
		object obj16 = servers3._size - 8;
		bool flag5 = (nint)obj16 < 0;
		bool flag6 = obj16 == null;
		int num4 = servers3._size ^ 8;
		int num5 = servers3._size ^ obj16;
		int num6 = num4 & num5;
		bool flag7 = num6 < 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object value16 = 0;
		bool flag8 = flag5 == flag7;
		object obj17 = !flag6;
		object obj18 = flag8 & obj17;
		object obj19 = ~obj18;
		if (obj19 == null)
		{
			// not recovered: Unmanaged memory load: [3CDAD50]
			value16 = 0;
		}
		StringBuilder stringBuilder17 = stringBuilder16.Append((string)value16);
		// not recovered: Unmanaged memory load: [3CDAD60]
		object value17 = 0;
		StringBuilder stringBuilder18 = stringBuilder17.Append((string)value17);
		// not recovered: Unmanaged memory load: [3CDAD78]
		object value18 = 0;
		StringBuilder stringBuilder19 = _0024MPcdBZ.Append((string)value18);
		string value19 = _1._0024CXcMXE.ToUpperInvariant();
		StringBuilder stringBuilder20 = stringBuilder19.Append(value19);
		StringBuilder stringBuilder21 = stringBuilder20.Append((string)value17);
	}

	[Token(Token = "0x6000796")]
	[Address(RVA = "0x1AF9318", Offset = "0x1AF5318", Length = "0x470")]
	private void _0024QkndYG(int _1, string _2)
	{
		object obj;
		if (_0024asCRaI._0024nSmJve(out var _3))
		{
			obj = 1;
		}
		else
		{
			bool flag = Shield._0024mjODaw(out _3);
			object obj2 = _1 - 60;
			bool flag2 = (nint)obj2 < 0;
			bool flag3 = obj2 == null;
			int num = _1 ^ 0x3C;
			int num2 = _1 ^ obj2;
			int num3 = num & num2;
			bool flag4 = num3 < 0;
			bool flag5 = flag2 == flag4;
			object obj3 = !flag3;
			object obj4 = flag5 & obj3;
			obj = flag | obj4;
		}
		// not recovered: Unmanaged memory load: [3CDAFA8]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		// not recovered: Unmanaged memory load: [3CDAF68]
		object value2 = 0;
		// not recovered: Unmanaged memory load: [3CDAFB0]
		object obj5 = 0;
		object obj6 = obj & 1;
		bool flag6 = obj6 == null;
		object obj7 = !flag6;
		object obj8 = ~obj7;
		if (obj8 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAFE0]
			obj5 = 0;
		}
		object obj9 = _1 - 65534;
		bool flag7 = (nint)obj9 < 0;
		bool flag8 = obj9 == null;
		int num4 = _1 ^ 0xFFFE;
		int num5 = _1 ^ obj9;
		int num6 = num4 & num5;
		bool flag9 = num6 < 0;
		bool flag10 = flag7 == flag9;
		object obj10 = !flag8;
		object obj11 = flag10 & obj10;
		object obj12 = ~obj11;
		if (obj12 != null)
		{
			value2 = obj5;
		}
		StringBuilder stringBuilder2 = stringBuilder.Append((string)value2);
		// not recovered: Unmanaged memory load: [3CDAF98]
		object value3 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
		if (_2._stringLength >= 1)
		{
			// not recovered: Unmanaged memory load: [3CDAF70]
			object _4 = 0;
			_0024MyzbnF((string)_4, _2);
		}
		StringBuilder stringBuilder4;
		object value4;
		if (_1 >= 65535)
		{
			// not recovered: Unmanaged memory load: [3CDAFC0]
			object _5 = 0;
			// not recovered: Unmanaged memory load: [3CDAFB8]
			object _6 = 0;
			_0024MyzbnF((string)_5, (string)_6);
			stringBuilder4 = _0024MPcdBZ;
			// not recovered: Unmanaged memory load: [3CDAFD8]
			value4 = 0;
		}
		else
		{
			string text = _0024ChooSc(_1);
			// not recovered: Unmanaged memory load: [3CD6240]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [3CDAC28]
			object obj14 = 0;
			string _7 = (string)obj13 + text + (string)obj14;
			// not recovered: Unmanaged memory load: [3CDAFC0]
			object _8 = 0;
			_0024MyzbnF((string)_8, _7);
			DateTime now = DateTime.Now;
			DateTime dateTime2 = default;
			DateTime dateTime = dateTime2.AddMinutes(_1);
			// not recovered: Unmanaged memory load: [3CDAF60]
			object obj15 = 0;
			object obj16 = _1 - 1080;
			bool flag11 = (nint)obj16 < 0;
			bool flag12 = obj16 == null;
			int num7 = _1 ^ 0x438;
			int num8 = _1 ^ obj16;
			int num9 = num7 & num8;
			bool flag13 = num9 < 0;
			// not recovered: Unmanaged memory load: [3CDAF90]
			object _9 = 0;
			bool flag14 = flag11 == flag13;
			object obj17 = !flag12;
			object obj18 = flag14 & obj17;
			object obj19 = ~obj18;
			if (obj19 != null)
			{
				// not recovered: Unmanaged memory load: [3CDAB28]
				obj15 = 0;
			}
			string text2 = dateTime2.ToString((string)obj15);
			string _10 = text2.ToUpperInvariant();
			_0024MyzbnF((string)_9, _10);
			stringBuilder4 = _0024MPcdBZ;
			object obj20 = obj & 1;
			bool flag15 = obj20 == null;
			// not recovered: Unmanaged memory load: [3CDAF88]
			value4 = 0;
			object obj21 = !flag15;
			object obj22 = ~obj21;
			if (obj22 != null)
			{
				// not recovered: Unmanaged memory load: [3CDAFA0]
				value4 = 0;
			}
		}
		StringBuilder stringBuilder5 = stringBuilder4.Append((string)value4);
		// not recovered: Unmanaged memory load: [3CDAFD0]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [3CD85E0]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [3CDAF80]
		object _11 = 0;
		string text3 = _0024CCyOOM._0024ZMneaX;
		string _12 = (string)obj23 + text3 + (string)obj24;
		_0024MyzbnF((string)_11, _12);
		if (_3 != null && _3._0024fLLWRq != 0)
		{
			string text4 = _0024CCyOOM._0024OlOFte(_3._0024fLLWRq);
			string _13 = (string)obj23 + text4 + (string)obj24;
			// not recovered: Unmanaged memory load: [3CDAFC8]
			object _14 = 0;
			_0024MyzbnF((string)_14, _13);
			// not recovered: Unmanaged memory load: [3CDAF78]
			object value5 = 0;
			StringBuilder stringBuilder6 = _0024MPcdBZ.Append((string)value5);
		}
	}

	[Token(Token = "0x6000797")]
	[Address(RVA = "0x1AF9A2C", Offset = "0x1AF5A2C", Length = "0x1C0")]
	private static string _0024ChooSc(int _1)
	{
		object obj = _1 * 2290649225L;
		object obj2 = obj >> 32;
		object obj3 = obj2 + _1;
		object obj4 = obj3 >> 5;
		object obj5 = obj4 + obj3;
		object obj6 = obj5 * 715827883;
		object obj7 = obj6 >> 63;
		object obj8 = obj6 >> 34;
		object obj9 = obj8 + obj7;
		object obj10 = obj9 * 24;
		int num = obj5 - obj10;
		object obj11 = obj5 * 60;
		int num2 = _1 - obj11;
		string text;
		int num4 = default;
		string text3;
		string text4;
		string text5;
		if (_1 > 1439)
		{
			// not recovered: Unmanaged memory load: [3CDB020]
			object obj12 = 0;
			int num3 = default;
			text = num3.ToString();
			object obj13;
			if (num3 == 1)
			{
				// not recovered: Unmanaged memory load: [3CDB028]
				obj13 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDB018]
				obj13 = 0;
			}
			string text2 = num4.ToString();
			text3 = (string)obj12;
			text4 = text2;
			text5 = (string)obj13;
		}
		else
		{
			if (num <= 0)
			{
				object obj14 = num2 - 1;
				bool flag = (nint)obj14 < 0;
				bool flag2 = obj14 == null;
				int num5 = num2 ^ 1;
				int num6 = num2 ^ obj14;
				int num7 = num5 & num6;
				bool flag3 = num7 < 0;
				bool flag4 = flag == flag3;
				object obj15 = !flag2;
				object obj16 = flag4 & obj15;
				object obj17 = ~obj16;
				if (obj17 == null)
				{
				}
				int num8 = default;
				string text6 = num8.ToString();
				// not recovered: Unmanaged memory load: [3CDB030]
				object obj18 = 0;
				return text6 + (string)obj18;
			}
			text = num4.ToString();
			int num9 = default;
			string text7 = num9.ToString();
			// not recovered: Unmanaged memory load: [3CD9F08]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [3CD9F00]
			object obj20 = 0;
			text5 = (string)obj19;
			text3 = (string)obj20;
			text4 = text7;
		}
		return text + text5 + text4 + text3;
	}

	[Token(Token = "0x6000798")]
	[Address(RVA = "0x1AF7178", Offset = "0x1AF3178", Length = "0x2A8")]
	private void _0024QyvyRF()
	{
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
		object obj3 = 0;
		int num;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v116 @ X0_v36+98]
			object obj5 = 0;
			object obj6 = obj5;
			if (obj5 == null)
			{
				goto IL_035f;
			}
			// not recovered: Unmanaged memory load: [v120 @ X8_v35+40]
			num = 0;
		}
		else
		{
			num = 8;
		}
		string value = _0024qypdej(num);
		if (_0024MPcdBZ != null)
		{
			// not recovered: Unmanaged memory load: [3CDAC88]
			object value2 = 0;
			StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value2);
			if (stringBuilder != null)
			{
				StringBuilder stringBuilder2 = stringBuilder.Append(value);
				if (stringBuilder2 != null)
				{
					// not recovered: Unmanaged memory load: [3CDAC70]
					object value3 = 0;
					StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
					if (stringBuilder3 != null)
					{
						StringBuilder stringBuilder4 = stringBuilder3.Append(value);
						if (stringBuilder4 != null)
						{
							// not recovered: Unmanaged memory load: [3CDAC90]
							object value4 = 0;
							StringBuilder stringBuilder5 = stringBuilder4.Append((string)value4);
							if (_0024MPcdBZ != null)
							{
								// not recovered: Unmanaged memory load: [3CDACA0]
								object value5 = 0;
								StringBuilder stringBuilder6 = _0024MPcdBZ.Append((string)value5);
								object obj7 = obj;
								// not recovered: Unmanaged memory load: [v274 @ X8_v19+98]
								object obj8 = 0;
								// not recovered: Unmanaged memory load: [v275 @ X8_v20+10]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v275 @ X8_v20+10]
								if ((nint)0 != 0)
								{
									int num2 = num;
									// not recovered: Unmanaged memory load: [v216 @ X8_v21+18]
									bool flag = (nint)num2 < (nint)0;
									object obj10 = !flag;
									if (obj10 != null)
									{
										goto IL_036d;
									}
									if (stringBuilder6 != null)
									{
										// not recovered: Unmanaged memory load: [v275 @ X8_v20+10]
										object obj11 = (nint)0 + (nint)num;
										// not recovered: Unmanaged memory load: [v217 @ X8_v22+20]
										StringBuilder stringBuilder7 = stringBuilder6.Append((string)0);
										if (stringBuilder7 != null)
										{
											// not recovered: Unmanaged memory load: [3CDAC78]
											object value6 = 0;
											StringBuilder stringBuilder8 = stringBuilder7.Append((string)value6);
											if (_0024MPcdBZ != null)
											{
												// not recovered: Unmanaged memory load: [3CDAC98]
												object value7 = 0;
												StringBuilder stringBuilder9 = _0024MPcdBZ.Append((string)value7);
												if (_0024MPcdBZ != null)
												{
													// not recovered: Unmanaged memory load: [3CDAC80]
													object value8 = 0;
													StringBuilder stringBuilder10 = _0024MPcdBZ.Append((string)value8);
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_035f;
		IL_036d:
		throw new IndexOutOfRangeException();
		IL_035f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_036d;
	}

	[Token(Token = "0x6000799")]
	[Address(RVA = "0x1AF9BEC", Offset = "0x1AF5BEC", Length = "0xA8")]
	private static string _0024qypdej(int _1)
	{
		if (_1 == 8)
		{
			goto IL_00cc;
		}
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v5+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v5+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v90 @ X8_v6+18]
			bool flag = (nint)0 < (nint)_1;
			object obj5 = !flag;
			// not recovered: Unmanaged memory load: [v90 @ X8_v6+18]
			object obj6 = -_1;
			bool flag2 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag2;
			if (obj8 == null)
			{
				goto IL_00cc;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		return (string)(object)new IndexOutOfRangeException();
		IL_00cc:
		Color color = default;
		return ColorUtility.ToHtmlStringRGB(in color);
	}

	[Token(Token = "0x600079A")]
	[Address(RVA = "0x1AF5B50", Offset = "0x1AF1B50", Length = "0x168")]
	private static void _0024yUYurn(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD5158]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CDAB00]
		object obj5 = 0;
		if (obj3 != null)
		{
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v164 @ X8_v11+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v166 @ X8_v12+8]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v75 @ X20_v3 (UnityEngine.Object)+40]
			int num2 = Array.IndexOf((int[])num, 0);
			object obj8 = obj5;
			// not recovered: Unmanaged memory load: [v180 @ X8_v13+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v181 @ X8_v14+8]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v181 @ X8_v14+8]
			if ((nint)0 != 0)
			{
				int num3 = ~num2;
				int num4 = num2 & num3;
				// not recovered: Unmanaged memory load: [v178 @ X8_v15+18]
				object obj11 = (nint)_1 + (nint)0;
				object obj12 = num4 + obj11;
				// not recovered: Unmanaged memory load: [v178 @ X8_v15+18]
				object obj13 = obj12 / 0;
				// not recovered: Unmanaged memory load: [v178 @ X8_v15+18]
				object obj14 = obj13 * 0;
				object obj15 = obj12 - obj14;
				// not recovered: Unmanaged memory load: [v178 @ X8_v15+18]
				bool flag = (nint)obj15 < 0;
				object obj16 = !flag;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [v181 @ X8_v14+8]
					object obj17 = 0 + obj15;
					// not recovered: Unmanaged memory load: [v156 @ X8_v16+20]
					((PlayerColor)obj3)._0024CakPcz(0);
					return;
				}
				goto IL_01d5;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01d5;
		IL_01d5:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600079B")]
	[Address(RVA = "0x1AF672C", Offset = "0x1AF272C", Length = "0x274")]
	private void _0024GUtEga(char _1)
	{
		int num = _1 & 0xFFFF;
		bool flag = num < 67;
		object obj = !flag;
		object obj2 = num - 67;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		float _2;
		int _3;
		if (obj4 == null)
		{
			Turning.Mode _4;
			if (num != 49)
			{
				if (num != 50)
				{
					if (num != 51)
					{
						int num2 = _1 & 0xFFFF;
						if (num2 != 65)
						{
							if (num2 == 67)
							{
								_2 = 1f;
								goto IL_04bb;
							}
							return;
						}
						_3 = -1;
						goto IL_04b1;
					}
					_4 = Turning.Mode.Off;
				}
				else
				{
					_4 = Turning.Mode.Smooth;
				}
			}
			else
			{
				_4 = Turning.Mode.Snap;
			}
			Turning._0024ZMneaX = _4;
			return;
		}
		if (num != 83)
		{
			double num11;
			float num10;
			float num7 = default;
			double num5;
			float num6;
			double num8;
			object obj5;
			bool flag3;
			object obj6;
			double num9;
			object obj7;
			bool flag4;
			object obj8;
			float num12;
			double num13;
			switch (num)
			{
			case 90:
			{
				float num14 = RemotePlayer._0024ZMneaX;
				float num15 = num14 * 4f;
				// not recovered: Method not found @3AE3D50
				if (num15 < 0f)
				{
					if ((double)num15 == -0.5)
					{
						num11 = -1.0;
						num10 = num7;
						goto IL_0427;
					}
					num10 = num15 + -0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				}
				else
				{
					if ((double)num15 == 0.5)
					{
						num11 = 1.0;
						num10 = num7;
						goto IL_0427;
					}
					num10 = num15 + 0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				}
				goto IL_04f5;
			}
			case 88:
			{
				float num3 = RemotePlayer._0024ZMneaX;
				float num4 = num3 * 4f;
				// not recovered: Method not found @3AE3D50
				if (num4 < 0f)
				{
					if ((double)num4 == -0.5)
					{
						num5 = -1.0;
						num6 = num7;
						goto IL_046c;
					}
					num6 = num4 + -0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				}
				else
				{
					if ((double)num4 == 0.5)
					{
						num5 = 1.0;
						num6 = num7;
						goto IL_046c;
					}
					num6 = num4 + 0.5f;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				}
				goto IL_04cf;
			}
			default:
				return;
				IL_046c:
				num8 = (double)num6 + num5;
				obj5 = num6 & 1;
				flag3 = obj5 == null;
				obj6 = !flag3;
				if (obj6 != null)
				{
					num6 = (float)num8;
				}
				goto IL_04cf;
				IL_0427:
				num9 = (double)num10 + num11;
				obj7 = num10 & 1;
				flag4 = obj7 == null;
				obj8 = !flag4;
				if (obj8 != null)
				{
					num10 = (float)num9;
				}
				goto IL_04f5;
				IL_04cf:
				num12 = num6 * 0.25f;
				num13 = 0.25;
				break;
				IL_04f5:
				num12 = num10 * 0.25f;
				num13 = -0.25;
				break;
			}
			_2 = num12 + (float)num13;
			goto IL_04bb;
		}
		_3 = 1;
		goto IL_04b1;
		IL_04bb:
		RemotePlayer._0024ZMneaX = _2;
		return;
		IL_04b1:
		Turning._0024BcfdfY(_3);
	}

	[Token(Token = "0x600079C")]
	[Address(RVA = "0x1AF7420", Offset = "0x1AF3420", Length = "0x3E8")]
	private void _0024UYaZaH()
	{
		Turning.Mode mode = Turning._0024ZMneaX;
		// not recovered: Unmanaged memory load: [3CDACE8]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		string value2 = Turning._0024TENVPB();
		StringBuilder stringBuilder2 = stringBuilder.Append(value2);
		// not recovered: Unmanaged memory load: [3CDAC78]
		object value3 = 0;
		// not recovered: Unmanaged memory load: [3CDACE0]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CDACD0]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CDACB8]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CDACD8]
		object _4 = 0;
		// not recovered: Unmanaged memory load: [3CDACB0]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD4C40]
		object _6 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
		bool _7 = mode == Turning.Mode.Snap;
		_0024VkOXao((string)_, (string)_2, _7);
		object obj = mode - 1;
		bool _8 = obj == null;
		_0024VkOXao((string)_3, (string)_4, _8);
		object obj2 = mode - 2;
		bool _9 = obj2 == null;
		_0024VkOXao((string)_5, (string)_6, _9);
		StringBuilder stringBuilder4 = _0024MPcdBZ.Append('\n');
		// not recovered: Unmanaged memory load: [3CDACC8]
		object value4 = 0;
		StringBuilder stringBuilder5 = _0024MPcdBZ.Append((string)value4);
		float num = Turning._0024TuhcKq;
		// not recovered: Method not found @3AE3D50
		float num2;
		double num3;
		float num4 = default;
		if (num < 0f)
		{
			if ((double)num != -0.5)
			{
				num2 = num + -0.5f;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				goto IL_02a4;
			}
			num3 = -1.0;
			num2 = num4;
		}
		else
		{
			if ((double)num != 0.5)
			{
				num2 = num + 0.5f;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				goto IL_02a4;
			}
			num3 = 1.0;
			num2 = num4;
		}
		double num5 = (double)num2 + num3;
		object obj3 = num2 & 1;
		bool flag = obj3 == null;
		object obj4 = !flag;
		if (obj4 != null)
		{
			num2 = (float)num5;
		}
		goto IL_02a4;
		IL_0425:
		StringBuilder stringBuilder7;
		float num6;
		StringBuilder stringBuilder6 = stringBuilder7.Append((int)num6);
		// not recovered: Unmanaged memory load: [3CDACC0]
		object value5 = 0;
		StringBuilder stringBuilder8 = stringBuilder6.Append((string)value5);
		return;
		IL_02a4:
		StringBuilder stringBuilder9 = stringBuilder5.Append((int)num2);
		// not recovered: Unmanaged memory load: [3CD7278]
		object value6 = 0;
		StringBuilder stringBuilder10 = stringBuilder9.Append((string)value6);
		// not recovered: Unmanaged memory load: [3CDACA8]
		object value7 = 0;
		stringBuilder7 = _0024MPcdBZ.Append((string)value7);
		float num7 = RemotePlayer._0024ZMneaX;
		float num8 = num7 * 1.1204035E+09f;
		// not recovered: Method not found @3AE3D50
		double num9;
		if (num8 < 0f)
		{
			if ((double)num8 != -0.5)
			{
				num6 = num8 + -0.5f;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				goto IL_0425;
			}
			num9 = -1.0;
			num6 = num4;
		}
		else
		{
			if ((double)num8 != 0.5)
			{
				num6 = num8 + 0.5f;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				goto IL_0425;
			}
			num9 = 1.0;
			num6 = num4;
		}
		double num10 = (double)num6 + num9;
		object obj5 = num6 & 1;
		bool flag2 = obj5 == null;
		object obj6 = !flag2;
		if (obj6 != null)
		{
			num6 = (float)num10;
		}
		goto IL_0425;
	}

	[Token(Token = "0x600079D")]
	[Address(RVA = "0x1AF9C94", Offset = "0x1AF5C94", Length = "0x1A0")]
	private void _0024VkOXao(string _1, string _2, bool _3)
	{
		bool flag = !_3;
		// not recovered: Unmanaged memory load: [3CDB040]
		object value = 0;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4BD8]
			value = 0;
		}
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		// not recovered: Unmanaged memory load: [3CDAD30]
		object value2 = 0;
		StringBuilder stringBuilder2 = stringBuilder.Append((string)value2);
		StringBuilder stringBuilder3 = stringBuilder2.Append(_1);
		// not recovered: Unmanaged memory load: [3CD62E8]
		object value3 = 0;
		StringBuilder stringBuilder4 = stringBuilder3.Append((string)value3);
		bool flag2 = !_3;
		// not recovered: Unmanaged memory load: [3CDAC18]
		object value4 = 0;
		object obj3 = !flag2;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [3CDB038]
			value4 = 0;
		}
		StringBuilder stringBuilder5 = stringBuilder4.Append((string)value4);
		StringBuilder stringBuilder6 = stringBuilder5.Append(_2);
		// not recovered: Unmanaged memory load: [3CD7290]
		object value5 = 0;
		StringBuilder stringBuilder7 = stringBuilder6.Append((string)value5);
		bool flag3 = !_3;
		// not recovered: Unmanaged memory load: [3CDAC28]
		object value6 = 0;
		object obj5 = !flag3;
		object obj6 = ~obj5;
		if (obj6 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			value6 = 0;
		}
		StringBuilder stringBuilder8 = stringBuilder7.Append((string)value6);
		StringBuilder stringBuilder9 = stringBuilder8.Append('\n');
	}

	[Token(Token = "0x600079E")]
	[Address(RVA = "0x1AF5CB8", Offset = "0x1AF1CB8", Length = "0x104")]
	private string _0024SehLLw()
	{
		object obj = this + 168;
		string result = (string)obj;
		bool flag = obj == null;
		object obj2 = !flag;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v79 @ X9_v2+98]
			object obj5 = 0;
			object obj6;
			if (!(UnityEngine.Object)obj5)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				obj6 = 0;
			}
			else
			{
				object obj7 = obj3;
				// not recovered: Unmanaged memory load: [v115 @ X8_v14+98]
				object obj8 = 0;
				if (obj8 == null)
				{
					return (string)(object)new NullReferenceException();
				}
				obj6 = obj8 + 96;
			}
			obj = obj6;
			// not recovered: Method not found @1833880
			result = (string)obj;
		}
		return result;
	}

	[Token(Token = "0x600079F")]
	[Address(RVA = "0x1AF6178", Offset = "0x1AF2178", Length = "0x214")]
	private void _0024iFLoyJ(RoomManager _1)
	{
		string _2 = _0024SehLLw();
		string text = _0024JiuSZU._0024bENowp(_2);
		object obj9;
		if (text._stringLength > 1)
		{
			if (_0024JiuSZU._0024szMEvd(text))
			{
				object obj = this + 168;
				obj = text;
				// not recovered: Method not found @1833880
				PlayerStats._0024AGbrAn(text);
				if ((bool)_1)
				{
					bool flag = string.IsNullOrEmpty(text);
					bool flag2 = !flag;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = _1 + 96;
						obj3 = text;
						// not recovered: Method not found @1833880
					}
				}
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v216 @ X0_v27+98]
				object obj6 = 0;
				if ((bool)(UnityEngine.Object)obj6)
				{
					object obj7 = obj4;
					// not recovered: Unmanaged memory load: [v240 @ X0_v33+98]
					object obj8 = 0;
					((PlayerNetwork)obj8)._0024fquoLd();
				}
				// not recovered: Unmanaged memory load: [3CDABD8]
				obj9 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDABE8]
				obj9 = 0;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDABE0]
			obj9 = 0;
		}
		object obj10 = this + 176;
		obj10 = obj9;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60007A0")]
	[Address(RVA = "0x1AF7808", Offset = "0x1AF3808", Length = "0x290")]
	private void _0024TeAxne(RoomManager _1)
	{
		// not recovered: Unmanaged memory load: [3CDACF0]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		string value2;
		if ((bool)_1)
		{
			value2 = _1._0024LvZsCC;
		}
		else
		{
			string text = PlayerStats._0024JjvyOM();
			value2 = text;
		}
		StringBuilder stringBuilder2 = stringBuilder.Append(value2);
		// not recovered: Unmanaged memory load: [3CDAD00]
		object value3 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
		// not recovered: Unmanaged memory load: [3CDACA0]
		object value4 = 0;
		StringBuilder stringBuilder4 = _0024MPcdBZ.Append((string)value4);
		string value5 = _0024SehLLw();
		StringBuilder stringBuilder5 = stringBuilder4.Append(value5);
		float time = Time.time;
		float num = time + time;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		object obj = num & 1;
		bool flag = obj == null;
		object obj2 = !flag;
		object value6;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CDA9F0]
			value6 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4F78]
			value6 = 0;
		}
		StringBuilder stringBuilder6 = stringBuilder5.Append((string)value6);
		// not recovered: Unmanaged memory load: [3CDAD10]
		object value7 = 0;
		StringBuilder stringBuilder7 = stringBuilder6.Append((string)value7);
		// not recovered: Unmanaged memory load: [3CDACF8]
		object value8 = 0;
		StringBuilder stringBuilder8 = _0024MPcdBZ.Append((string)value8);
		StringBuilder stringBuilder9 = stringBuilder8.Append(12);
		// not recovered: Unmanaged memory load: [3CDAD08]
		object value9 = 0;
		StringBuilder stringBuilder10 = stringBuilder9.Append((string)value9);
		string text2 = _0024BHarYW;
		if (text2._stringLength >= 1)
		{
			StringBuilder stringBuilder11 = _0024MPcdBZ.Append(text2);
			StringBuilder stringBuilder12 = stringBuilder11.Append('\n');
		}
	}

	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x1AF8B34", Offset = "0x1AF4B34", Length = "0x7E4")]
	private unsafe void _0024vgxdLO(RoomManager _1)
	{
		PlayerStats.Record record = PlayerStats._0024TuhcKq;
		// not recovered: Unmanaged memory load: [3CDAEC8]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		string value2;
		if ((bool)_1)
		{
			value2 = _1._0024LvZsCC;
		}
		else
		{
			string text = PlayerStats._0024JjvyOM();
			value2 = text;
		}
		StringBuilder stringBuilder2 = stringBuilder.Append(value2);
		// not recovered: Unmanaged memory load: [3CDAEC0]
		object value3 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
		string value4 = _0024CCyOOM._0024ZMneaX;
		StringBuilder stringBuilder4 = stringBuilder3.Append(value4);
		// not recovered: Unmanaged memory load: [3CDAD60]
		object value5 = 0;
		StringBuilder stringBuilder5 = stringBuilder4.Append((string)value5);
		// not recovered: Unmanaged memory load: [3CD9638]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CDAF18]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD5F90]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDAF50]
		object _4 = 0;
		int num = record + 28;
		// not recovered: Unmanaged memory load: [3CDAEF8]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CDAF30]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CDAF38]
		object _7 = 0;
		// not recovered: Unmanaged memory load: [3CDAED8]
		object _8 = 0;
		if (((int*)num)->m_value >= 1)
		{
		}
		int num2 = record + 24;
		string _9 = ((int*)num2)->ToString();
		_0024QyniRi((string)_2, _9);
		string _10 = ((int*)num)->ToString();
		_0024QyniRi((string)_3, _10);
		float num3 = default;
		string _11 = num3.ToString((string)obj);
		_0024QyniRi((string)_4, _11);
		int num4 = record + 32;
		string _12 = ((int*)num4)->ToString();
		_0024QyniRi((string)_5, _12);
		int num5 = record + 36;
		string _13 = ((int*)num5)->ToString();
		_0024QyniRi((string)_6, _13);
		int num6 = record + 40;
		string _14 = ((int*)num6)->ToString();
		_0024QyniRi((string)_7, _14);
		string _15 = PlayerStats._0024PHcpQz(record.seconds);
		_0024QyniRi((string)_8, _15);
		string text2 = _0024GyEXZV._0024ZMneaX;
		if (text2._stringLength >= 1)
		{
			// not recovered: Unmanaged memory load: [3CDAED0]
			object _16 = 0;
			string _17 = _0024GyEXZV._0024ZMneaX;
			_0024QyniRi((string)_16, _17);
		}
		// not recovered: Unmanaged memory load: [3CDADD0]
		object value6 = 0;
		StringBuilder stringBuilder6 = _0024MPcdBZ.Append((string)value6);
		bool flag = PlayerStats._0024rBVOZE;
		bool flag2 = !flag;
		// not recovered: Unmanaged memory load: [3CDAF10]
		object value7 = 0;
		object obj2 = !flag2;
		object obj3 = ~obj2;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAEB8]
			value7 = 0;
		}
		StringBuilder stringBuilder7 = stringBuilder6.Append((string)value7);
		// not recovered: Unmanaged memory load: [3CDAE28]
		object value8 = 0;
		// not recovered: Unmanaged memory load: [3CD9520]
		object obj4 = 0;
		StringBuilder stringBuilder8 = stringBuilder7.Append((string)value8);
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v654 @ X0_v56+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v656 @ X8_v22+10]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [3CDAF20]
			object value9 = 0;
			StringBuilder stringBuilder9 = _0024MPcdBZ.Append((string)value9);
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v290 @ X0_v99+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v352 @ X8_v73+10]
			StringBuilder stringBuilder10 = stringBuilder9.Append(0);
			// not recovered: Unmanaged memory load: [3CDAF08]
			object value10 = 0;
			StringBuilder stringBuilder11 = stringBuilder10.Append((string)value10);
		}
		// not recovered: Unmanaged memory load: [3CD98B8]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v683 @ X8_v29+98]
		object obj11 = 0;
		UnityEngine.Object obj12 = (UnityEngine.Object)obj11;
		if (!(UnityEngine.Object)obj11)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CDAF58]
		object value11 = 0;
		StringBuilder stringBuilder12 = _0024MPcdBZ.Append((string)value11);
		// not recovered: Unmanaged memory load: [v379 @ X20_v8 (UnityEngine.Object)+28]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v355 @ X8_v34+10]
		StringBuilder stringBuilder16;
		object value14;
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [3CDAEF0]
			object value12 = 0;
			StringBuilder stringBuilder13 = _0024MPcdBZ.Append((string)value12);
			// not recovered: Unmanaged memory load: [v379 @ X20_v8 (UnityEngine.Object)+28]
			StringBuilder stringBuilder14 = stringBuilder13.Append((string)0);
			// not recovered: Unmanaged memory load: [3CDAF48]
			object value13 = 0;
			StringBuilder stringBuilder15 = stringBuilder14.Append((string)value13);
			float num7 = ((MoveCode)obj11)._0024rBVOZE;
			float num8 = num7 / 1.1146363E+09f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			stringBuilder16 = stringBuilder15.Append((int)num8);
			// not recovered: Unmanaged memory load: [3CDAF40]
			value14 = 0;
		}
		else
		{
			string text3 = _0024ugcctD;
			stringBuilder16 = _0024MPcdBZ;
			if (text3._stringLength >= 1)
			{
				// not recovered: Unmanaged memory load: [3CDAEE0]
				object value15 = 0;
				StringBuilder stringBuilder17 = _0024MPcdBZ.Append((string)value15);
				StringBuilder stringBuilder18 = stringBuilder17.Append(_0024ugcctD);
				float time = Time.time;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				object obj14 = default;
				float num9 = time - (float)obj14;
				bool flag3 = num9 < 0f;
				double num10 = 0.0;
				if (!flag3)
				{
					bool flag4 = !((double)num9 > 1.0);
					num10 = num9;
					if (!flag4)
					{
						num10 = 1.0;
					}
				}
				// not recovered: Unmanaged memory load: [3CDA9F0]
				object value16 = 0;
				if (!(num10 < 0.5))
				{
					// not recovered: Unmanaged memory load: [3CD4F78]
					value16 = 0;
				}
				stringBuilder16 = stringBuilder18.Append((string)value16);
				// not recovered: Unmanaged memory load: [3CDAF28]
				value14 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDAF00]
				value14 = 0;
			}
		}
		StringBuilder stringBuilder19 = stringBuilder16.Append((string)value14);
		StringBuilder stringBuilder20 = _0024MPcdBZ.Append((string)value8);
		// not recovered: Unmanaged memory load: [v379 @ X20_v8 (UnityEngine.Object)+30]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v365 @ X8_v37+10]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [3CDAEE8]
			object value17 = 0;
			StringBuilder stringBuilder21 = _0024MPcdBZ.Append((string)value17);
			// not recovered: Unmanaged memory load: [v379 @ X20_v8 (UnityEngine.Object)+30]
			StringBuilder stringBuilder22 = stringBuilder21.Append((string)0);
			StringBuilder stringBuilder23 = stringBuilder22.Append((string)value8);
		}
	}

	[Token(Token = "0x60007A2")]
	[Address(RVA = "0x1AF9E34", Offset = "0x1AF5E34", Length = "0xCC")]
	private void _0024QyniRi(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CDAD30]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		StringBuilder stringBuilder2 = stringBuilder.Append(_1);
		// not recovered: Unmanaged memory load: [3CDB048]
		object value2 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value2);
		StringBuilder stringBuilder4 = stringBuilder3.Append(_2);
		// not recovered: Unmanaged memory load: [3CD7278]
		object value3 = 0;
		StringBuilder stringBuilder5 = stringBuilder4.Append((string)value3);
	}

	[Token(Token = "0x60007A3")]
	[Address(RVA = "0x1AF809C", Offset = "0x1AF409C", Length = "0xA98")]
	private unsafe void _0024Yvaqdv(SessionRules _1)
	{
		// not recovered: Unmanaged memory load: [3F8FEFC]
		int num = 0;
		bool flag = _0024MPcdBZ == null;
		int num2 = 0;
		StringBuilder stringBuilder = (StringBuilder)66646016;
		StringBuilder stringBuilder2;
		int num3;
		string value;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDAE00]
			num = 0;
			stringBuilder2 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
			bool flag2 = (object)_1 == null;
			num2 = 0;
			stringBuilder = (StringBuilder)66646016;
			if (!flag2)
			{
				num3 = _1._0024isYYhB;
				int num4 = (int)(_1._0024isYYhB & 0x80000000L);
				bool flag3 = num4 == 0;
				object obj = !flag3;
				if (obj == null)
				{
					string text = num2.ToString();
					bool flag4 = stringBuilder2 == null;
					object obj2 = !flag4;
					num2 = num3;
					value = text;
					if (obj2 != null)
					{
						goto IL_016b;
					}
					num = num3;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDAEB0]
					num3 = 0;
					bool flag5 = stringBuilder2 == null;
					num2 = 0;
					value = (string)((int*)num3)->m_value;
					num2 = 0;
					num = num3;
					stringBuilder = stringBuilder2;
					if (!flag5)
					{
						goto IL_016b;
					}
				}
			}
		}
		goto IL_170a;
		IL_18dd:
		bool flag13;
		if (_0024MPcdBZ != null)
		{
			// not recovered: Unmanaged memory load: [3CD6268]
			num = 0;
			StringBuilder stringBuilder3 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
			if (_0024MPcdBZ != null)
			{
				// not recovered: Unmanaged memory load: [3CDAE18]
				num = 0;
				StringBuilder stringBuilder4 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
				bool flag6 = _1._0024RDPaOs;
				if (stringBuilder4 != null)
				{
					bool flag7 = (flag6 ? 1 : 0) < (false ? 1 : 0);
					bool flag8 = !flag6;
					// not recovered: Unmanaged memory load: [3CDADA8]
					num = 0;
					// not recovered: Unmanaged memory load: [3CDADD8]
					int num5 = 0;
					if (flag8)
					{
						// not recovered: Unmanaged memory load: [3CDADD8]
						num = 0;
					}
					StringBuilder stringBuilder5 = stringBuilder4.Append((string)((int*)num)->m_value);
					bool flag9 = _1._0024jOehAC;
					bool flag10 = stringBuilder5 == null;
					bool flag11 = false;
					object obj3 = 0;
					if (!flag10)
					{
						flag7 = (flag9 ? 1 : 0) < (false ? 1 : 0);
						flag8 = !flag9;
						// not recovered: Unmanaged memory load: [3CDAEA8]
						int num6 = 0;
						// not recovered: Unmanaged memory load: [3CDADA0]
						num5 = 0;
						bool flag12 = !flag8;
						flag13 = !flag12;
						if (flag13)
						{
							// not recovered: Unmanaged memory load: [3CDADA0]
							num6 = 0;
						}
						StringBuilder stringBuilder6 = stringBuilder5.Append((string)((int*)num6)->m_value);
						bool flag14 = (byte)(~(_1._0024baHOvT ? 1u : 0u)) != 0;
						object obj4 = !flag14;
						int num7;
						int num8;
						bool flag16;
						bool flag17;
						bool flag18;
						bool flag19;
						if (obj4 == null && _1._0024HjHnKL)
						{
							if (_1._0024OzKTqy)
							{
								// not recovered: Unmanaged memory load: [3CDADC8]
								num7 = 0;
								bool flag15 = stringBuilder6 == null;
								object obj5 = !flag15;
								num8 = num5;
								flag16 = flag13;
								flag17 = flag12;
								flag18 = flag8;
								flag19 = flag7;
								if (obj5 == null)
								{
									flag11 = false;
									obj3 = 0;
									num = num7;
									goto IL_170a;
								}
							}
							else
							{
								bool flag20 = _1._0024RDPaOs;
								flag19 = (flag20 ? 1 : 0) < (false ? 1 : 0);
								flag18 = !flag20;
								// not recovered: Unmanaged memory load: [3CDADC0]
								num7 = 0;
								// not recovered: Unmanaged memory load: [3CDAE68]
								num8 = 0;
								flag17 = !flag18;
								flag16 = !flag17;
								if (!flag16)
								{
									// not recovered: Unmanaged memory load: [3CDAE68]
									num7 = 0;
								}
								bool flag21 = stringBuilder6 == null;
								object obj6 = !flag21;
								if (obj6 == null)
								{
									num5 = num8;
									flag13 = flag16;
									flag12 = flag17;
									flag11 = false;
									flag8 = flag18;
									flag7 = flag19;
									obj3 = 0;
									num = num7;
									goto IL_170a;
								}
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							num = 0;
							bool flag22 = stringBuilder6 == null;
							flag11 = false;
							obj3 = 0;
							num8 = num5;
							flag16 = flag13;
							flag17 = flag12;
							flag18 = flag8;
							flag19 = flag7;
							// not recovered: Unmanaged memory load: [3CD4A78]
							num7 = 0;
							if (flag22)
							{
								goto IL_170a;
							}
						}
						StringBuilder stringBuilder7 = stringBuilder6.Append((string)((int*)num7)->m_value);
						bool flag23 = stringBuilder7 == null;
						num5 = num8;
						flag13 = flag16;
						flag12 = flag17;
						flag8 = flag18;
						flag7 = flag19;
						num = num7;
						if (!flag23)
						{
							// not recovered: Unmanaged memory load: [3CDAE20]
							num5 = 0;
							bool flag24 = (_1._0024baHOvT ? 1 : 0) < (false ? 1 : 0);
							obj3 = !flag24;
							flag7 = (_1._0024baHOvT ? 1 : 0) < (false ? 1 : 0);
							flag8 = !_1._0024baHOvT;
							int num9 = ((_1._0024baHOvT ^ _1._0024baHOvT) ? 1 : 0);
							int num10 = (_1._0024baHOvT ? 1 : 0) & num9;
							flag11 = num10 < 0;
							if (!_1._0024baHOvT)
							{
								// not recovered: Unmanaged memory load: [3CDAE20]
								num = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CDAE60]
								num = 0;
							}
							StringBuilder stringBuilder8 = stringBuilder7.Append((string)((int*)num)->m_value);
							bool flag25 = stringBuilder8 == null;
							flag13 = _1._0024baHOvT;
							flag12 = flag17;
							int num11 = (_1._0024baHOvT ? 1 : 0);
							float num12 = (_1._0024baHOvT ? 1 : 0);
							if (!flag25)
							{
								// not recovered: Unmanaged memory load: [3CDADB0]
								num = 0;
								StringBuilder stringBuilder9 = stringBuilder8.Append((string)((int*)num)->m_value);
								string text2 = _1._0024OrCBuW;
								bool flag26 = text2 == null;
								flag13 = _1._0024baHOvT;
								flag12 = flag17;
								num11 = (_1._0024baHOvT ? 1 : 0);
								num12 = (_1._0024baHOvT ? 1 : 0);
								if (!flag26)
								{
									num = text2._stringLength;
									bool flag27 = text2._stringLength < 1;
									obj3 = !flag27;
									num12 = (float)text2._stringLength - 1f;
									flag7 = num12 < 0f;
									flag8 = num12 == 0f;
									num11 = text2._stringLength ^ 1;
									num9 = text2._stringLength ^ num12;
									num10 = num11 & num9;
									flag11 = num10 < 0;
									if (text2._stringLength < 1)
									{
										goto IL_1f5e;
									}
									bool flag28 = _0024MPcdBZ == null;
									flag13 = _1._0024baHOvT;
									if (!flag28)
									{
										// not recovered: Unmanaged memory load: [3CDADB8]
										num = 0;
										StringBuilder stringBuilder10 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
										string value2 = _1._0024OrCBuW;
										bool flag29 = stringBuilder10 == null;
										flag13 = _1._0024baHOvT;
										if (!flag29)
										{
											StringBuilder stringBuilder11 = stringBuilder10.Append(value2);
											bool flag30 = stringBuilder11 == null;
											flag13 = _1._0024baHOvT;
											if (!flag30)
											{
												// not recovered: Unmanaged memory load: [3CDAE58]
												num = 0;
												StringBuilder stringBuilder12 = stringBuilder11.Append((string)((int*)num)->m_value);
												goto IL_1f5e;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_170a;
		IL_170a:
		throw new NullReferenceException();
		IL_2410:
		StringBuilder stringBuilder14;
		string value3;
		StringBuilder stringBuilder13 = stringBuilder14.Append(value3);
		if (stringBuilder13 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAE28]
			object value4 = 0;
			StringBuilder stringBuilder15 = stringBuilder13.Append((string)value4);
			return;
		}
		goto IL_170a;
		IL_1f5e:
		string text3 = _1._0024cXcAKT();
		bool flag31 = text3 == null;
		flag13 = _1._0024baHOvT;
		string text4;
		if (!flag31)
		{
			num = text3._stringLength;
			bool flag32 = text3._stringLength == 0;
			object obj7 = !flag32;
			text4 = text3;
			object obj3;
			float num12;
			bool flag7;
			bool flag8;
			int num11;
			int num9;
			int num10;
			bool flag11;
			if (obj7 == null)
			{
				num = (int)_1._0024VPdItf;
				bool flag33 = _1._0024VPdItf < SessionRules.Tab.Reports;
				obj3 = !flag33;
				num12 = (float)_1._0024VPdItf - 1f;
				flag7 = num12 < 0f;
				flag8 = num12 == 0f;
				num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Reports);
				num9 = _1._0024VPdItf ^ num12;
				num10 = num11 & num9;
				flag11 = num10 < 0;
				if (_1._0024VPdItf != SessionRules.Tab.Reports)
				{
					return;
				}
				string text5 = _0024WicZmy._0024TuhcKq;
				bool flag34 = text5 == null;
				flag13 = _1._0024baHOvT;
				if (flag34)
				{
					goto IL_170a;
				}
				num = text5._stringLength;
				text4 = text5;
			}
			bool flag35 = num < 1;
			obj3 = !flag35;
			num12 = (float)num - 1f;
			flag7 = num12 < 0f;
			flag8 = num12 == 0f;
			num11 = num ^ 1;
			num9 = num ^ num12;
			num10 = num11 & num9;
			flag11 = num10 < 0;
			if (num < 1)
			{
				return;
			}
			bool flag36 = _0024MPcdBZ == null;
			flag13 = _1._0024baHOvT;
			if (!flag36)
			{
				// not recovered: Unmanaged memory load: [3CDADD0]
				num = 0;
				stringBuilder14 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
				bool flag37 = stringBuilder14 == null;
				flag13 = _1._0024baHOvT;
				if (!flag37)
				{
					flag13 = _1._0024baHOvT;
					value3 = text4;
					goto IL_2410;
				}
			}
		}
		goto IL_170a;
		IL_016b:
		StringBuilder stringBuilder16 = stringBuilder2.Append(value);
		bool flag38 = stringBuilder16 == null;
		num = num3;
		stringBuilder = stringBuilder2;
		if (!flag38)
		{
			// not recovered: Unmanaged memory load: [3CDAE80]
			object value5 = 0;
			// not recovered: Unmanaged memory load: [3CDAE88]
			System.__Canon _2 = (System.__Canon)0;
			// not recovered: Unmanaged memory load: [3CDAE48]
			StringBuilder stringBuilder17 = (StringBuilder)0;
			// not recovered: Unmanaged memory load: [3CDADF8]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [3CDAE38]
			object obj8 = 0;
			StringBuilder stringBuilder18 = stringBuilder16.Append((string)value5);
			bool _4 = _1._0024VPdItf == SessionRules.Tab.Players;
			_0024PMhzxd((string)(object)_2, _4);
			int num13 = _1._0024FWzkhM;
			string text6 = num2.ToString();
			string _5 = (string)(object)stringBuilder17 + text6;
			object obj9 = _1._0024VPdItf - 1;
			bool _6 = obj9 == null;
			_0024PMhzxd(_5, _6);
			object obj10 = _1._0024VPdItf - 2;
			bool _7 = obj10 == null;
			_0024PMhzxd((string)_3, _7);
			int num14 = _1._0024GIXhmU;
			text4 = (string)obj8;
			string text9;
			if (num14 > 0)
			{
				// not recovered: Unmanaged memory load: [3CD4F78]
				_2 = (System.__Canon)0;
				int num15 = _1._0024GIXhmU;
				string text7 = num2.ToString();
				string text8 = (string)(object)_2 + text7;
				text9 = text8;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj11 = 0;
				text9 = (string)obj11;
			}
			string _8 = text4 + text9;
			num = (int)_1._0024VPdItf;
			bool flag39 = _1._0024VPdItf < SessionRules.Tab.Mods;
			object obj3 = !flag39;
			float num12 = (float)_1._0024VPdItf - 3f;
			bool flag7 = num12 < 0f;
			bool flag8 = num12 == 0f;
			int num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Mods);
			int num9 = _1._0024VPdItf ^ num12;
			int num10 = num11 & num9;
			bool flag11 = num10 < 0;
			_0024PMhzxd(_8, flag8);
			bool flag40 = _0024MPcdBZ == null;
			stringBuilder = (StringBuilder)(object)text4;
			if (!flag40)
			{
				StringBuilder stringBuilder19 = _0024MPcdBZ.Append('\n');
				num = (int)_1._0024VPdItf;
				bool flag41 = _1._0024VPdItf < SessionRules.Tab.Look;
				obj3 = !flag41;
				num12 = (float)_1._0024VPdItf - 4f;
				flag7 = num12 < 0f;
				flag8 = num12 == 0f;
				num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Look);
				num9 = _1._0024VPdItf ^ num12;
				num10 = num11 & num9;
				flag11 = num10 < 0;
				if (_1._0024VPdItf != SessionRules.Tab.Look)
				{
					goto IL_076a;
				}
				bool flag42 = _0024MPcdBZ == null;
				stringBuilder = (StringBuilder)(object)text4;
				if (!flag42)
				{
					// not recovered: Unmanaged memory load: [3CDAE70]
					num = 0;
					StringBuilder stringBuilder20 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
					bool flag43 = stringBuilder20 == null;
					stringBuilder = (StringBuilder)(object)text4;
					if (!flag43)
					{
						StringBuilder stringBuilder21 = stringBuilder20.Append(_1._0024TeAxne);
						// not recovered: Unmanaged memory load: [3CD4A78]
						_2 = (System.__Canon)0;
						if (~(_1._0024SehLLw ? 1u : 0u) == 0)
						{
							float time = Time.time;
							// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
							// not recovered: Unmanaged memory load: [3CDA9F0]
							num = 0;
							double num17 = default;
							float num16 = time - (float)num17;
							bool flag44 = num16 < 0f;
							obj3 = !flag44;
							flag7 = num16 < 0f;
							flag8 = num16 == 0f;
							num9 = num16 ^ num16;
							num10 = num16 & num9;
							flag11 = num10 < 0;
							num11 = (int)num16;
							num12 = num16;
							if (!flag7)
							{
								num12 = num16 - 0.5f;
								num11 = (double)num16 ^ 0.5;
								num9 = num16 ^ num12;
								num10 = num11 & num9;
								if ((double)num16 < 0.5)
								{
									bool flag45 = (double)num16 < 1.0;
									obj3 = !flag45;
									num12 = num16 - 1f;
									flag7 = num12 < 0f;
									flag8 = num12 == 0f;
									num11 = (double)num16 ^ 1.0;
									num9 = num16 ^ num12;
									num10 = num11 & num9;
									flag11 = num10 < 0;
								}
								else
								{
									flag11 = false;
									flag8 = false;
									flag7 = false;
									obj3 = 0;
								}
								bool flag46 = flag7 == flag11;
								object obj12 = !flag46;
								if (((obj12 | flag8) ? 1 : 0) == 0)
								{
									num = (int)_2;
								}
								num17 = 1.0;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							num = 0;
						}
						bool flag47 = stringBuilder21 == null;
						stringBuilder = stringBuilder21;
						if (!flag47)
						{
							StringBuilder stringBuilder22 = stringBuilder21.Append((string)((int*)num)->m_value);
							bool flag48 = stringBuilder22 == null;
							stringBuilder = stringBuilder21;
							if (!flag48)
							{
								// not recovered: Unmanaged memory load: [3CD7278]
								object value6 = 0;
								StringBuilder stringBuilder23 = stringBuilder22.Append((string)value6);
								text4 = (string)(object)stringBuilder21;
								goto IL_076a;
							}
						}
					}
				}
			}
		}
		goto IL_170a;
		IL_076a:
		num = (_1._0024SehLLw ? 1 : 0);
		if (_1._0024SehLLw)
		{
			if (_0024MPcdBZ != null)
			{
				// not recovered: Unmanaged memory load: [3CDAE50]
				object value7 = 0;
				StringBuilder stringBuilder24 = _0024MPcdBZ.Append((string)value7);
				num = (int)_1._0024QCzkNK;
				if (_1._0024QCzkNK != null)
				{
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					num = 0;
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					bool flag49 = (nint)0 < (nint)1;
					object obj3 = !flag49;
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					float num12 = 0f - 1f;
					bool flag7 = num12 < 0f;
					bool flag8 = num12 == 0f;
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					int num11 = (int)((nint)0 ^ (nint)1);
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					int num9 = 0 ^ num12;
					int num10 = num11 & num9;
					bool flag11 = num10 < 0;
					// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
					if ((nint)0 < (nint)1)
					{
						return;
					}
					if (_0024MPcdBZ != null)
					{
						// not recovered: Unmanaged memory load: [3CDADD0]
						num = 0;
						stringBuilder14 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
						if (stringBuilder14 != null)
						{
							value3 = _1._0024QCzkNK;
							goto IL_2410;
						}
					}
				}
			}
		}
		else
		{
			List<System.__Canon> listed = (List<System.__Canon>)(object)_1.Listed;
			float num12 = (float)_1._0024VPdItf - 1f;
			bool flag50 = num12 == 0f;
			int num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Reports);
			int num9 = _1._0024VPdItf ^ num12;
			int num10 = num11 & num9;
			bool flag12 = !flag50;
			flag13 = !flag12;
			bool flag52;
			if (!flag13)
			{
				bool flag51 = _1._0024VPdItf < SessionRules.Tab.Look;
				object obj3 = !flag51;
				num12 = (float)_1._0024VPdItf - 4f;
				bool flag7 = num12 < 0f;
				flag52 = num12 == 0f;
				num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Look);
				num9 = _1._0024VPdItf ^ num12;
				num10 = num11 & num9;
				bool flag11 = num10 < 0;
			}
			else
			{
				bool flag11 = false;
				flag52 = true;
				bool flag7 = false;
				object obj3 = 0;
			}
			bool flag53 = listed == null;
			bool flag8 = flag52;
			stringBuilder = (StringBuilder)(object)text4;
			if (!flag53)
			{
				// not recovered: Unmanaged memory load: [3CD4BD8]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CD4B90]
				object oldValue = 0;
				// not recovered: Unmanaged memory load: [3CDAE40]
				object _3 = 0;
				// not recovered: Unmanaged memory load: [3CDAEA0]
				object newValue = 0;
				int num5 = default;
				int num18 = num5;
				bool flag54 = flag13;
				int num19 = 0;
				while (true)
				{
					num = listed._size;
					bool flag55 = num19 < listed._size;
					object obj3 = !flag55;
					num12 = (float)num19 - (float)listed._size;
					bool flag7 = num12 < 0f;
					flag8 = num12 == 0f;
					num11 = num19 ^ listed._size;
					num9 = num19 ^ num12;
					num10 = num11 & num9;
					bool flag11 = num10 < 0;
					flag12 = num19 >= listed._size;
					num5 = num18;
					flag13 = flag54;
					stringBuilder = (StringBuilder)num19;
					if (flag12)
					{
						break;
					}
					System.__Canon _Canon = listed[num19];
					int num20 = _1._0024nlBMfZ;
					bool flag56 = num19 < num20;
					obj3 = !flag56;
					num12 = (float)num19 - (float)num20;
					flag7 = num12 < 0f;
					flag8 = num12 == 0f;
					num11 = num19 ^ num20;
					num9 = num19 ^ num12;
					num10 = num11 & num9;
					flag11 = num10 < 0;
					if (num19 == num20)
					{
						bool flag57 = _0024MPcdBZ == null;
						num5 = num18;
						flag13 = flag54;
						stringBuilder = (StringBuilder)num19;
						if (flag57)
						{
							goto IL_170a;
						}
						// not recovered: Unmanaged memory load: [3CDADF0]
						object value8 = 0;
						StringBuilder stringBuilder25 = _0024MPcdBZ.Append((string)value8);
					}
					// not recovered: Unmanaged memory load: [3CDAE30]
					num = 0;
					bool flag58 = ((int*)num)->m_value == 0;
					num5 = num18;
					flag13 = flag54;
					stringBuilder = (StringBuilder)num19;
					bool flag72;
					bool flag73;
					int num22;
					int num23;
					int num24;
					bool flag74;
					bool flag75;
					float num25;
					object obj14;
					if (!flag58)
					{
						char value9 = ((string)((int*)num)->m_value)[num19];
						bool flag59 = _0024MPcdBZ == null;
						num5 = num18;
						flag13 = flag54;
						stringBuilder = (StringBuilder)num19;
						if (!flag59)
						{
							StringBuilder stringBuilder26 = _0024MPcdBZ.Append(value9);
							bool flag60 = stringBuilder26 == null;
							num5 = num18;
							flag13 = flag54;
							stringBuilder = (StringBuilder)num19;
							if (!flag60)
							{
								StringBuilder stringBuilder27 = stringBuilder26.Append((string)obj13);
								bool flag61 = _Canon == null;
								num5 = num18;
								flag13 = flag54;
								stringBuilder = (StringBuilder)num19;
								if (!flag61)
								{
									bool flag62 = stringBuilder27 == null;
									num5 = num18;
									flag13 = flag54;
									stringBuilder = (StringBuilder)num19;
									if (!flag62)
									{
										// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+20]
										StringBuilder stringBuilder28 = stringBuilder27.Append((string)0);
										bool flag63 = stringBuilder28 == null;
										num5 = num18;
										flag13 = flag54;
										stringBuilder = (StringBuilder)num19;
										if (!flag63)
										{
											// not recovered: Unmanaged memory load: [3CDAE08]
											num = 0;
											StringBuilder stringBuilder29 = stringBuilder28.Append((string)((int*)num)->m_value);
											bool flag64 = stringBuilder29 == null;
											num5 = num18;
											flag13 = flag54;
											stringBuilder = (StringBuilder)num19;
											if (!flag64)
											{
												// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+28]
												StringBuilder stringBuilder30 = stringBuilder29.Append((string)0);
												bool flag65 = stringBuilder30 == null;
												num5 = num18;
												flag13 = flag54;
												stringBuilder = (StringBuilder)num19;
												if (!flag65)
												{
													bool flag66 = (flag52 ? 1 : 0) < (false ? 1 : 0);
													obj3 = !flag66;
													flag7 = (flag52 ? 1 : 0) < (false ? 1 : 0);
													flag8 = !flag52;
													num9 = ((flag52 ^ flag52) ? 1 : 0);
													num10 = (flag52 ? 1 : 0) & num9;
													flag11 = num10 < 0;
													// not recovered: Unmanaged memory load: [3CDAE98]
													int num21 = 0;
													// not recovered: Unmanaged memory load: [3CDADE0]
													num5 = 0;
													flag12 = !flag8;
													flag13 = !flag12;
													if (flag13)
													{
														// not recovered: Unmanaged memory load: [3CDADE0]
														num21 = 0;
													}
													StringBuilder stringBuilder31 = stringBuilder30.Append((string)((int*)num21)->m_value);
													// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
													bool flag67 = (nint)0 == 0;
													num11 = (flag52 ? 1 : 0);
													num12 = (flag52 ? 1 : 0);
													// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
													num = 0;
													stringBuilder = (StringBuilder)num19;
													if (!flag67)
													{
														// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
														string text10 = ((string)0).Replace((string)oldValue, (string)obj13);
														bool flag68 = text10 == null;
														num11 = (flag52 ? 1 : 0);
														num12 = (flag52 ? 1 : 0);
														// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
														num = 0;
														stringBuilder = (StringBuilder)num19;
														if (!flag68)
														{
															string value10 = text10.Replace((string)_3, (string)newValue);
															bool flag69 = stringBuilder31 == null;
															num11 = (flag52 ? 1 : 0);
															num12 = (flag52 ? 1 : 0);
															// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
															num = 0;
															stringBuilder = (StringBuilder)num19;
															if (!flag69)
															{
																StringBuilder stringBuilder32 = stringBuilder31.Append(value10);
																bool flag70 = _1._0024VPdItf < SessionRules.Tab.Look;
																obj3 = !flag70;
																num12 = (float)_1._0024VPdItf - 4f;
																flag7 = num12 < 0f;
																flag8 = _1._0024VPdItf == SessionRules.Tab.Look;
																num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Look);
																num9 = _1._0024VPdItf ^ num12;
																num10 = num11 & num9;
																flag11 = num10 < 0;
																if (!flag8)
																{
																	bool flag71 = _1._0024VPdItf < SessionRules.Tab.Reports;
																	obj3 = !flag71;
																	num12 = (float)_1._0024VPdItf - 1f;
																	flag7 = num12 < 0f;
																	flag8 = num12 == 0f;
																	num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Reports);
																	num9 = _1._0024VPdItf ^ num12;
																	num10 = num11 & num9;
																	flag11 = num10 < 0;
																	flag12 = _1._0024VPdItf != SessionRules.Tab.Reports;
																	flag72 = flag12;
																	flag73 = flag11;
																	num22 = num10;
																	num23 = num9;
																	num24 = num11;
																	flag74 = flag8;
																	flag75 = flag7;
																	num25 = num12;
																	obj14 = obj3;
																	if (flag12)
																	{
																		goto IL_1261;
																	}
																}
																bool flag76 = _0024MPcdBZ == null;
																// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+30]
																num = 0;
																stringBuilder = (StringBuilder)num19;
																if (!flag76)
																{
																	// not recovered: Unmanaged memory load: [3CD6268]
																	object value11 = 0;
																	StringBuilder stringBuilder33 = _0024MPcdBZ.Append((string)value11);
																	flag72 = flag12;
																	flag73 = flag11;
																	num22 = num10;
																	num23 = num9;
																	num24 = num11;
																	flag74 = flag8;
																	flag75 = flag7;
																	num25 = num12;
																	obj14 = obj3;
																	goto IL_1261;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					goto IL_170a;
					IL_1566:
					int num26 = _1._0024nlBMfZ;
					bool flag77 = num19 < num26;
					obj3 = !flag77;
					num12 = (float)num19 - (float)num26;
					flag7 = num12 < 0f;
					flag8 = num12 == 0f;
					num11 = num19 ^ num26;
					num9 = num19 ^ num12;
					num10 = num11 & num9;
					flag11 = num10 < 0;
					if (num19 == num26)
					{
						bool flag78 = _0024MPcdBZ == null;
						stringBuilder = (StringBuilder)num19;
						if (flag78)
						{
							goto IL_170a;
						}
						// not recovered: Unmanaged memory load: [3CDAE78]
						num = 0;
						StringBuilder stringBuilder34 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
					}
					bool flag79 = _0024MPcdBZ == null;
					stringBuilder = (StringBuilder)num19;
					if (!flag79)
					{
						StringBuilder stringBuilder35 = _0024MPcdBZ.Append('\n');
						listed = (List<System.__Canon>)(object)_1.Listed;
						stringBuilder = (StringBuilder)(num19 + 1);
						bool flag80 = _1.Listed == null;
						object obj15 = !flag80;
						num18 = num5;
						flag54 = flag13;
						num19 = (int)stringBuilder;
						if (obj15 != null)
						{
							continue;
						}
					}
					goto IL_170a;
					IL_1261:
					// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+38]
					num = 0;
					// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+38]
					bool flag81 = (nint)0 == 0;
					flag12 = flag72;
					flag11 = flag73;
					num10 = num22;
					num9 = num23;
					num11 = num24;
					flag8 = flag74;
					flag7 = flag75;
					num12 = num25;
					obj3 = obj14;
					stringBuilder = (StringBuilder)num19;
					if (!flag81)
					{
						// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
						num = 0;
						// not recovered: Unmanaged memory load: [v1073 @ X8_v123 (System.Int32)+10]
						if ((nint)0 >= (nint)1)
						{
							bool flag82 = _1._0024VPdItf < SessionRules.Tab.Reports;
							obj3 = !flag82;
							num12 = (float)_1._0024VPdItf - 1f;
							flag7 = num12 < 0f;
							flag8 = _1._0024VPdItf == SessionRules.Tab.Reports;
							num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Reports);
							num9 = _1._0024VPdItf ^ num12;
							num10 = num11 & num9;
							flag11 = num10 < 0;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+41]
								num = 0;
								// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+41]
								bool flag83 = (nint)0 == 0;
								object obj16 = !flag83;
								if (obj16 == null)
								{
									bool flag84 = _0024MPcdBZ == null;
									stringBuilder = (StringBuilder)num19;
									if (!flag84)
									{
										bool flag85 = (flag52 ? 1 : 0) < (false ? 1 : 0);
										obj3 = !flag85;
										flag7 = (flag52 ? 1 : 0) < (false ? 1 : 0);
										flag8 = !flag52;
										num9 = ((flag52 ^ flag52) ? 1 : 0);
										num10 = (flag52 ? 1 : 0) & num9;
										flag11 = num10 < 0;
										// not recovered: Unmanaged memory load: [3CDAE10]
										num = 0;
										// not recovered: Unmanaged memory load: [3CDADE8]
										num5 = 0;
										flag12 = !flag8;
										flag13 = !flag12;
										if (flag13)
										{
											// not recovered: Unmanaged memory load: [3CDADE8]
											num = 0;
										}
										StringBuilder stringBuilder36 = _0024MPcdBZ.Append((string)((int*)num)->m_value);
										bool flag86 = stringBuilder36 == null;
										num11 = (flag52 ? 1 : 0);
										num12 = (flag52 ? 1 : 0);
										stringBuilder = (StringBuilder)num19;
										if (!flag86)
										{
											// not recovered: Unmanaged memory load: [v1076 @ X0_v85 (System.__Canon)+38]
											StringBuilder stringBuilder37 = stringBuilder36.Append((string)0);
											bool flag87 = stringBuilder37 == null;
											num11 = (flag52 ? 1 : 0);
											num12 = (flag52 ? 1 : 0);
											stringBuilder = (StringBuilder)num19;
											if (!flag87)
											{
												// not recovered: Unmanaged memory load: [3CD6F08]
												num = 0;
												StringBuilder stringBuilder38 = stringBuilder37.Append((string)((int*)num)->m_value);
												goto IL_1566;
											}
										}
									}
									goto IL_170a;
								}
							}
						}
						goto IL_1566;
					}
					goto IL_170a;
				}
				bool flag88 = num == 0;
				object obj17 = !flag88;
				if (obj17 != null)
				{
					goto IL_18dd;
				}
				if (_0024MPcdBZ != null)
				{
					// not recovered: Unmanaged memory load: [3CDAB08]
					object value12 = 0;
					StringBuilder stringBuilder39 = _0024MPcdBZ.Append((string)value12);
					bool flag89 = _1._0024VPdItf < SessionRules.Tab.Look;
					object obj3 = !flag89;
					num12 = (float)_1._0024VPdItf - 4f;
					bool flag7 = num12 < 0f;
					flag8 = num12 == 0f;
					num11 = (int)(_1._0024VPdItf ^ SessionRules.Tab.Look);
					num9 = _1._0024VPdItf ^ num12;
					num10 = num11 & num9;
					bool flag11 = num10 < 0;
					string value13;
					if (_1._0024VPdItf == SessionRules.Tab.Look)
					{
						string text11 = _1._0024JUAOow;
						value13 = text11;
						num = (int)_1._0024VPdItf;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CDAE90]
						num = 0;
						value13 = (string)((int*)num)->m_value;
					}
					if (stringBuilder39 != null)
					{
						StringBuilder stringBuilder40 = stringBuilder39.Append(value13);
						if (stringBuilder40 != null)
						{
							// not recovered: Unmanaged memory load: [3CD95D0]
							num = 0;
							StringBuilder stringBuilder41 = stringBuilder40.Append((string)((int*)num)->m_value);
							goto IL_18dd;
						}
					}
				}
			}
		}
		goto IL_170a;
	}

	[Token(Token = "0x60007A4")]
	[Address(RVA = "0x1AF9F00", Offset = "0x1AF5F00", Length = "0xD0")]
	private void _0024PMhzxd(string _1, bool _2)
	{
		bool flag = !_2;
		// not recovered: Unmanaged memory load: [3CD6240]
		object value = 0;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CDAB08]
			value = 0;
		}
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		StringBuilder stringBuilder2 = stringBuilder.Append(_1);
		bool flag2 = !_2;
		// not recovered: Unmanaged memory load: [3CDAE80]
		object value2 = 0;
		object obj3 = !flag2;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [3CDB050]
			value2 = 0;
		}
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value2);
	}

	[Token(Token = "0x60007A5")]
	[Address(RVA = "0x1AF457C", Offset = "0x1AF057C", Length = "0x87C")]
	private unsafe void _0024QTYMNT()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v64 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [3CD48B0]
		UnityEngine.Object obj7 = (UnityEngine.Object)0;
		nint num = (nint)obj7;
		// not recovered: Unmanaged memory load: [v98 @ X0_v7+98]
		int num2 = 0;
		// not recovered: Unmanaged memory load: [v100 @ X8_v12 (Il2CppClass<UnityEngine.Object>)+DC]
		int num3 = 0;
		UnityEngine.Object obj8 = (UnityEngine.Object)((int*)num2)->m_value;
		nint num4 = (nint)obj7;
		bool flag = _0024MPcdBZ == null;
		object obj9 = 0;
		uint num5 = 0u;
		int num6 = 0;
		StringBuilder stringBuilder = (StringBuilder)66646016;
		nint num7 = default;
		bool flag4;
		object obj14 = default;
		int num11;
		int num10;
		int num8;
		int num9;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v133 @ X0_v11 (Il2CppClass<UnityEngine.Object>)+98]
			num2 = 0;
			// not recovered: Unmanaged memory load: [3CD47C0]
			stringBuilder = (StringBuilder)0;
			obj7 = (UnityEngine.Object)((int*)num2)->m_value;
			StringBuilder stringBuilder2 = _0024MPcdBZ.Clear();
			if ((bool)(UnityEngine.Object)obj4)
			{
				bool flag2 = obj4 == null;
				obj9 = 0;
				num5 = 0u;
				num6 = 0;
				num7 = unchecked((nint)null);
				if (flag2)
				{
					goto IL_1236;
				}
				// not recovered: Unmanaged memory load: [v67 @ X21_v2 (UnityEngine.Object)+A0]
				bool flag3 = string.IsNullOrEmpty((string)0);
				flag4 = flag3;
				num7 = unchecked((nint)null);
			}
			else
			{
				flag4 = true;
				num7 = unchecked((nint)null);
			}
			bool flag5 = _0024MPcdBZ == null;
			obj9 = 0;
			num5 = 0u;
			num6 = 0;
			num8 = (flag4 ? 1 : 0);
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [3CDAB80]
				object obj10 = 0;
				StringBuilder stringBuilder3 = _0024MPcdBZ.Append((string)obj10);
				stringBuilder = _0024MPcdBZ;
				string text;
				if (flag4)
				{
					// not recovered: Unmanaged memory load: [3CDAB70]
					object obj11 = 0;
					text = (string)obj11;
					num5 = 0u;
					num6 = 0;
					num9 = 0;
				}
				else
				{
					bool flag6 = obj4 == null;
					obj9 = 0;
					num5 = 0u;
					num6 = 0;
					num9 = 0;
					num8 = (flag4 ? 1 : 0);
					num7 = (nint)obj10;
					if (flag6)
					{
						goto IL_1236;
					}
					string text2 = num6.ToString();
					// not recovered: Unmanaged memory load: [v67 @ X21_v2 (UnityEngine.Object)+69]
					if ((nint)0 == 0)
					{
					}
					string text3 = num5.ToString();
					// not recovered: Unmanaged memory load: [3CDAB78]
					object obj12 = 0;
					string text4 = text2 + (string)obj12 + text3;
					num10 = 0;
					num9 = (int)text3;
					flag4 = (byte)(int)text2 != 0;
					text = text4;
					num2 = 40;
				}
				bool flag7 = stringBuilder == null;
				obj9 = 0;
				num8 = (flag4 ? 1 : 0);
				num7 = (nint)text;
				if (!flag7)
				{
					StringBuilder stringBuilder4 = stringBuilder.Append(text);
					bool flag8 = stringBuilder4 == null;
					obj9 = 0;
					num9 = 0;
					num8 = (flag4 ? 1 : 0);
					num7 = (nint)text;
					if (!flag8)
					{
						// not recovered: Unmanaged memory load: [3CD95D0]
						object obj13 = 0;
						StringBuilder stringBuilder5 = stringBuilder4.Append((string)obj13);
						bool flag9 = _0024MPcdBZ == null;
						obj9 = 0;
						num9 = 0;
						num8 = (flag4 ? 1 : 0);
						num7 = (nint)obj13;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [3CDAB88]
							object value = 0;
							StringBuilder stringBuilder6 = _0024MPcdBZ.Append((string)value);
							if (!(UnityEngine.Object)((int*)num2)->m_value)
							{
								num9 = 0;
								num7 = unchecked((nint)null);
								obj14 = 0;
								num11 = 2;
								goto IL_148e;
							}
							bool flag10 = ((int*)num2)->m_value == 0;
							obj9 = 0;
							num9 = 0;
							num8 = (flag4 ? 1 : 0);
							num7 = unchecked((nint)null);
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [v103 @ X20_v4 (UnityEngine.Object)+50]
								stringBuilder = (StringBuilder)0;
								// not recovered: Unmanaged memory load: [v103 @ X20_v4 (UnityEngine.Object)+50]
								bool flag11 = (nint)0 == 0;
								obj9 = 0;
								num9 = 0;
								num8 = (flag4 ? 1 : 0);
								num7 = unchecked((nint)null);
								if (!flag11)
								{
									nint num12 = (nint)stringBuilder;
									// not recovered: Unmanaged memory load: [3CD4E90]
									num3 = 0;
									// not recovered: Unmanaged memory load: [v1001 @ X8_v83 (Il2CppClass<System.Text.StringBuilder>)+126]
									num2 = 0;
									// not recovered: Unmanaged memory load: [v1001 @ X8_v83 (Il2CppClass<System.Text.StringBuilder>)+126]
									if ((nint)0 == 0)
									{
										goto IL_0458;
									}
									// not recovered: Unmanaged memory load: [v1001 @ X8_v83 (Il2CppClass<System.Text.StringBuilder>)+90]
									int num13 = (int)((nint)0 + (nint)8);
									while (true)
									{
										// not recovered: Unmanaged memory load: [v1048 @ X10_v50 (System.Int32)-8]
										if ((nint)0 == ((int*)num3)->m_value)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v1001 @ X8_v83 (Il2CppClass<System.Text.StringBuilder>)+126]
										num2 = (int)(-1);
										num3 = num13 + 16;
										bool flag12 = num2 != 1;
										num13 = num3;
										if (flag12)
										{
											continue;
										}
										goto IL_0458;
									}
									num2 = ((int*)num13)->m_value;
									object obj15 = num12 + ((int*)num13)->m_value;
									object obj16 = obj15 + 304;
									num3 = num13;
									num9 = 0;
									goto IL_1449;
								}
							}
						}
					}
				}
			}
		}
		goto IL_1236;
		IL_1ad8:
		object obj18 = default;
		object obj17 = obj18;
		if (obj18 == null)
		{
			goto IL_1a44;
		}
		object obj19 = obj17;
		// not recovered: Unmanaged memory load: [3CD4D08]
		num3 = 0;
		// not recovered: Unmanaged memory load: [v756 @ X8_v21+126]
		num2 = 0;
		// not recovered: Unmanaged memory load: [v756 @ X8_v21+126]
		if ((nint)0 == 0)
		{
			goto IL_0fc6;
		}
		// not recovered: Unmanaged memory load: [v756 @ X8_v21+90]
		int num14 = (int)((nint)0 + (nint)8);
		while (true)
		{
			// not recovered: Unmanaged memory load: [v894 @ X10_v10 (System.Int32)-8]
			if ((nint)0 == ((int*)num3)->m_value)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v756 @ X8_v21+126]
			num2 = (int)(-1);
			num3 = num14 + 16;
			bool flag13 = num2 != 1;
			num14 = num3;
			if (flag13)
			{
				continue;
			}
			goto IL_0fc6;
		}
		num2 = ((int*)num14)->m_value;
		object obj20 = obj19 + ((int*)num14)->m_value;
		object obj21 = obj20 + 304;
		num3 = num14;
		goto IL_1a95;
		IL_108d:
		num2 = _0024HlcEnV;
		int _ = default;
		num3 = _ / _0024HlcEnV;
		object obj22 = num3 * _0024HlcEnV;
		if (_ != (nint)obj22)
		{
			if (_0024MPcdBZ == null)
			{
				goto IL_1236;
			}
			StringBuilder stringBuilder7 = _0024MPcdBZ.Append('\n');
			num9 = 0;
			num7 = 10;
		}
		StringBuilder stringBuilder8 = _0024MPcdBZ;
		if (_0024MPcdBZ != null)
		{
			nint num15 = (nint)stringBuilder8;
			// not recovered: Unmanaged memory load: [v417 @ X8_v36 (Il2CppClass<System.Text.StringBuilder>)+160]
			num2 = 0;
			// not recovered: Indirect call: [v417 @ X8_v36 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
			object obj23 = this + 144;
			string text5 = default;
			if (!(text5 != (string)obj23))
			{
				return;
			}
			_0024kqStwL = text5;
			// not recovered: Method not found @1833880
			TextMeshPro textMeshPro = playersScreen;
			bool flag14 = (object)playersScreen == null;
			num9 = 0;
			num7 = (nint)text5;
			if (!flag14)
			{
				nint num16 = (nint)textMeshPro;
				// not recovered: Indirect call: [v955 @ X8_v37 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				return;
			}
		}
		goto IL_1236;
		IL_1260:
		// not recovered: Method not found @186C100
		object obj24 = default;
		OutOfMemoryException ex = default;
		if (num7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj24 = 1;
		}
		else
		{
			if (num7 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj25 = default;
			ex = (OutOfMemoryException)obj25;
		}
		object obj26 = 0;
		goto IL_1ad8;
		IL_17c3:
		// not recovered: Unmanaged memory load: [v1215 @ X0_v86+8]
		num7 = 0;
		// not recovered: Indirect call: [v1215 @ X0_v86] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj7 = (UnityEngine.Object)0;
		// not recovered: Unmanaged memory load: [3CDAB60]
		stringBuilder = (StringBuilder)0;
		bool flag15 = true;
		object obj28 = (object)(&_);
		num10 = num8;
		object obj29 = default;
		bool flag17;
		object obj35 = default;
		UnityEngine.Object obj39 = default;
		int _2;
		object obj31;
		bool flag18;
		bool flag19;
		int num18;
		int num19;
		int num20;
		bool flag20;
		while (true)
		{
			if (obj29 != null)
			{
				object obj30 = obj29;
				// not recovered: Unmanaged memory load: [v1264 @ X8_v59+126]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1264 @ X8_v59+126]
				if ((nint)0 == 0)
				{
					goto IL_0bd3;
				}
				// not recovered: Unmanaged memory load: [v1264 @ X8_v59+90]
				int num17 = (int)((nint)0 + (nint)8);
				bool flag16 = flag17;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1303 @ X10_v36 (System.Int32)-8]
					obj31 = 0 - obj27;
					flag18 = (nint)obj31 < 0;
					// not recovered: Unmanaged memory load: [v1303 @ X10_v36 (System.Int32)-8]
					flag19 = 0 == (nint)obj27;
					// not recovered: Unmanaged memory load: [v1303 @ X10_v36 (System.Int32)-8]
					num18 = 0 ^ obj27;
					// not recovered: Unmanaged memory load: [v1303 @ X10_v36 (System.Int32)-8]
					num19 = 0 ^ obj31;
					num20 = num18 & num19;
					flag20 = num20 < 0;
					if (flag19)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1264 @ X8_v59+126]
					num2 = (int)(-1);
					obj31 = num2 - 1;
					flag18 = (nint)obj31 < 0;
					flag19 = obj31 == null;
					num18 = num2 ^ 1;
					num19 = num2 ^ obj31;
					num20 = num18 & num19;
					flag20 = num20 < 0;
					num3 = num17 + 16;
					flag17 = num2 != 1;
					flag16 = flag17;
					num17 = num3;
					if (flag17)
					{
						continue;
					}
					goto IL_0bd3;
				}
				num2 = ((int*)num17)->m_value;
				object obj32 = obj30 + ((int*)num17)->m_value;
				object obj33 = obj32 + 304;
				flag17 = flag16;
				num3 = num17;
				goto IL_18bc;
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_1212;
			IL_18bc:
			// not recovered: Unmanaged memory load: [v1326 @ X0_v93+8]
			num7 = 0;
			// not recovered: Indirect call: [v1326 @ X0_v93] (should have been resolved before IL gen)
			object obj34 = obj35 & 1;
			if (obj34 == null)
			{
				break;
			}
			if (obj29 == null)
			{
				goto IL_1212;
			}
			object obj36 = obj29;
			// not recovered: Unmanaged memory load: [v1330 @ X8_v62+126]
			num2 = 0;
			// not recovered: Unmanaged memory load: [v1330 @ X8_v62+126]
			if ((nint)0 == 0)
			{
				goto IL_0d63;
			}
			// not recovered: Unmanaged memory load: [v1330 @ X8_v62+90]
			int num21 = (int)((nint)0 + (nint)8);
			bool flag21 = flag17;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1365 @ X10_v31 (System.Int32)-8]
				obj31 = 0 - obj7;
				flag18 = (nint)obj31 < 0;
				// not recovered: Unmanaged memory load: [v1365 @ X10_v31 (System.Int32)-8]
				flag19 = 0 == (nint)obj7;
				// not recovered: Unmanaged memory load: [v1365 @ X10_v31 (System.Int32)-8]
				num18 = 0 ^ obj7;
				// not recovered: Unmanaged memory load: [v1365 @ X10_v31 (System.Int32)-8]
				num19 = 0 ^ obj31;
				num20 = num18 & num19;
				flag20 = num20 < 0;
				if (flag19)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1330 @ X8_v62+126]
				num2 = (int)(-1);
				obj31 = num2 - 1;
				flag18 = (nint)obj31 < 0;
				flag19 = obj31 == null;
				num18 = num2 ^ 1;
				num19 = num2 ^ obj31;
				num20 = num18 & num19;
				flag20 = num20 < 0;
				num3 = num21 + 16;
				flag17 = num2 != 1;
				flag21 = flag17;
				num21 = num3;
				if (flag17)
				{
					continue;
				}
				goto IL_0d63;
			}
			num2 = ((int*)num21)->m_value;
			object obj37 = obj36 + ((int*)num21)->m_value;
			object obj38 = obj37 + 304;
			flag17 = flag21;
			num3 = num21;
			goto IL_1991;
			IL_0d63:
			// not recovered: Method not found @186D9C8
			num9 = 0;
			goto IL_1991;
			IL_1991:
			// not recovered: Indirect call: [v1388 @ X0_v96] (should have been resolved before IL gen)
			bool flag22 = obj39;
			bool flag23 = !flag22;
			num7 = unchecked((nint)null);
			if (flag23)
			{
				continue;
			}
			bool flag24 = (object)obj39 == null;
			obj18 = (object)(&obj9);
			obj9 = obj29;
			ex = null;
			obj24 = 0;
			num7 = unchecked((nint)null);
			if (!flag24)
			{
				num2 = obj39 + 40;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+110]
				_2 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+10C]
				num10 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+100]
				num9 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				flag18 = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				flag19 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				nint num22 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				num19 = (int)(num22 ^ 0);
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				num20 = (int)((nint)0 & (nint)num19);
				flag20 = num20 < 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				StringBuilder stringBuilder9 = (((nint)0 != 0) ? ((StringBuilder)num2) : stringBuilder);
				_0024yJzsMi((string)(object)stringBuilder9, num9, num10, _2, _5: false, ref _);
				flag15 = false;
				obj28 = (object)(&_);
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				num18 = 0;
				// not recovered: Unmanaged memory load: [v1392 @ X0_v98 (UnityEngine.Object)+B8]
				obj31 = 0;
				num7 = (nint)stringBuilder9;
				continue;
			}
			goto IL_1244;
			IL_1212:
			NullReferenceException ex3 = new NullReferenceException();
			obj18 = (object)(&obj9);
			ex = null;
			obj24 = 0;
			goto IL_1236;
			IL_0bd3:
			// not recovered: Method not found @186D9C8
			num9 = 0;
			goto IL_18bc;
		}
		obj18 = (object)(&obj9);
		ex = null;
		obj24 = 0;
		obj26 = 19;
		goto IL_1ad8;
		IL_1236:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1244;
		IL_1244:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1252;
		IL_1449:
		// not recovered: Unmanaged memory load: [v1073 @ X0_v121+8]
		num7 = 0;
		// not recovered: Indirect call: [v1073 @ X0_v121] (should have been resolved before IL gen)
		bool flag25 = (object)this == null;
		obj9 = 0;
		num8 = (flag4 ? 1 : 0);
		if (flag25)
		{
			goto IL_1236;
		}
		object obj40 = obj14 + 1;
		object obj41 = obj40 - 26;
		bool flag26 = (nint)obj41 < 0;
		bool flag27 = obj41 == null;
		object obj42 = obj40 ^ 0x1A;
		object obj43 = obj40 ^ obj41;
		object obj44 = obj42 & obj43;
		bool flag28 = (nint)obj44 < 0;
		bool flag29 = flag26 == flag28;
		object obj45 = !flag27;
		object obj46 = flag29 & obj45;
		num11 = (((int)(~obj46) != 0) ? 2 : (2 + 1));
		goto IL_148e;
		IL_1a44:
		bool flag30 = ex == null;
		object obj47 = !flag30;
		if (obj47 != null)
		{
			goto IL_1252;
		}
		bool flag31 = obj24 == null;
		object obj48 = !flag31;
		OutOfMemoryException ex6 = ex;
		if (obj48 == null)
		{
			if ((nint)obj26 != 19)
			{
				bool flag32 = obj26 == null;
				object obj49 = !flag32;
				if (obj49 != null)
				{
					return;
				}
			}
			goto IL_108d;
		}
		goto IL_1260;
		IL_06d8:
		object obj50;
		if ((bool)(UnityEngine.Object)obj4)
		{
			bool flag33 = obj4 == null;
			obj9 = 0;
			_ = 0;
			num8 = (flag4 ? 1 : 0);
			num7 = unchecked((nint)null);
			if (flag33)
			{
				goto IL_1236;
			}
			obj50 = obj4 + 96;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD99D0]
			obj50 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj51 = 0;
		object obj52 = obj51;
		// not recovered: Unmanaged memory load: [v1094 @ X0_v74+DC]
		num2 = 0;
		object obj53 = obj51;
		// not recovered: Unmanaged memory load: [v1123 @ X0_v78+98]
		object obj54 = 0;
		if ((bool)obj7)
		{
			bool flag34 = (object)obj7 == null;
			obj9 = 0;
			_ = 0;
			num8 = 66646016;
			num7 = unchecked((nint)null);
			// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
			stringBuilder = (StringBuilder)0;
			if (flag34)
			{
				goto IL_1236;
			}
			// not recovered: Unmanaged memory load: [v361 @ X22_v11 (UnityEngine.Object)+12C]
			num8 = 0;
		}
		else
		{
			num8 = 0;
		}
		if ((bool)obj7)
		{
			bool flag35 = (object)obj7 == null;
			obj9 = 0;
			_ = 0;
			num7 = unchecked((nint)null);
			// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
			stringBuilder = (StringBuilder)0;
			if (flag35)
			{
				goto IL_1236;
			}
			// not recovered: Unmanaged memory load: [v361 @ X22_v11 (UnityEngine.Object)+130]
			_2 = 0;
		}
		else
		{
			_2 = 0;
		}
		object _3 = obj50;
		// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
		_0024yJzsMi((string)_3, 0, num8, _2, _5: true, ref _);
		bool flag36 = (UnityEngine.Object)((int*)num2)->m_value;
		bool flag37 = !flag36;
		flag15 = true;
		obj28 = (object)(&_);
		obj9 = 0;
		num10 = num8;
		// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
		num9 = 0;
		num7 = unchecked((nint)null);
		// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
		stringBuilder = (StringBuilder)0;
		if (flag37)
		{
			goto IL_108d;
		}
		bool flag38 = ((int*)num2)->m_value == 0;
		flag15 = true;
		obj28 = (object)(&_);
		obj9 = 0;
		num10 = num8;
		// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
		num9 = 0;
		num7 = unchecked((nint)null);
		// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
		stringBuilder = (StringBuilder)0;
		if (!flag38)
		{
			// not recovered: Unmanaged memory load: [v103 @ X20_v4 (UnityEngine.Object)+50]
			object obj55 = 0;
			// not recovered: Unmanaged memory load: [v103 @ X20_v4 (UnityEngine.Object)+50]
			bool flag39 = (nint)0 == 0;
			flag15 = true;
			obj28 = (object)(&_);
			obj9 = 0;
			num10 = num8;
			// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
			num9 = 0;
			num7 = unchecked((nint)null);
			// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
			stringBuilder = (StringBuilder)0;
			if (!flag39)
			{
				object obj56 = obj55;
				// not recovered: Unmanaged memory load: [3CD5130]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v1143 @ X8_v53+126]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1143 @ X8_v53+126]
				if ((nint)0 == 0)
				{
					goto IL_0a50;
				}
				// not recovered: Unmanaged memory load: [v1143 @ X8_v53+90]
				int num23 = (int)((nint)0 + (nint)8);
				bool flag40 = flag17;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1179 @ X10_v41 (System.Int32)-8]
					obj31 = -((int*)num3)->m_value;
					flag18 = (nint)obj31 < 0;
					// not recovered: Unmanaged memory load: [v1179 @ X10_v41 (System.Int32)-8]
					flag19 = (nint)0 == ((int*)num3)->m_value;
					// not recovered: Unmanaged memory load: [v1179 @ X10_v41 (System.Int32)-8]
					num18 = (int)((nint)0 ^ (nint)((int*)num3)->m_value);
					// not recovered: Unmanaged memory load: [v1179 @ X10_v41 (System.Int32)-8]
					num19 = 0 ^ obj31;
					num20 = num18 & num19;
					flag20 = num20 < 0;
					if (flag19)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1143 @ X8_v53+126]
					num2 = (int)(-1);
					obj31 = num2 - 1;
					flag18 = (nint)obj31 < 0;
					flag19 = obj31 == null;
					num18 = num2 ^ 1;
					num19 = num2 ^ obj31;
					num20 = num18 & num19;
					flag20 = num20 < 0;
					num3 = num23 + 16;
					flag17 = num2 != 1;
					flag40 = flag17;
					num23 = num3;
					if (flag17)
					{
						continue;
					}
					goto IL_0a50;
				}
				num2 = ((int*)num23)->m_value;
				object obj57 = obj56 + ((int*)num23)->m_value;
				object obj58 = obj57 + 304;
				flag17 = flag40;
				num3 = num23;
				// not recovered: Unmanaged memory load: [v415 @ X8_v52+10]
				num9 = 0;
				goto IL_17c3;
			}
		}
		goto IL_1236;
		IL_0458:
		// not recovered: Method not found @186D9C8
		num9 = 0;
		goto IL_1449;
		IL_1252:
		ex6 = new OutOfMemoryException();
		goto IL_1260;
		IL_0a50:
		// not recovered: Method not found @186D9C8
		num9 = 0;
		goto IL_17c3;
		IL_148e:
		num2 = obj14 + num11;
		_0024HlcEnV = num11;
		stringBuilder = (StringBuilder)(num2 / num11);
		obj31 = stringBuilder - 6;
		flag18 = (nint)obj31 < 0;
		flag19 = obj31 == null;
		num18 = stringBuilder ^ 6;
		num19 = (object)stringBuilder ^ obj31;
		num20 = num18 & num19;
		flag20 = num20 < 0;
		flag17 = (nint)stringBuilder < 6;
		if (flag17)
		{
			goto IL_06d8;
		}
		bool flag41 = _0024MPcdBZ == null;
		obj9 = 0;
		num8 = (flag4 ? 1 : 0);
		if (!flag41)
		{
			// not recovered: Unmanaged memory load: [3CDAB68]
			object obj59 = 0;
			StringBuilder stringBuilder10 = _0024MPcdBZ.Append((string)obj59);
			bool flag42 = stringBuilder10 == null;
			obj9 = 0;
			num9 = 0;
			num8 = (flag4 ? 1 : 0);
			num7 = (nint)obj59;
			if (!flag42)
			{
				int num24 = 780 / stringBuilder;
				num2 = ((_0024HlcEnV != 3) ? 94 : 52);
				obj31 = num2 - num24;
				flag18 = (nint)obj31 < 0;
				flag19 = obj31 == null;
				num18 = num2 ^ num24;
				num19 = num2 ^ obj31;
				num20 = num18 & num19;
				flag20 = num20 < 0;
				bool flag43 = flag18 == flag20;
				flag17 = !flag43;
				int num25 = ((!flag17) ? num24 : num2);
				StringBuilder stringBuilder11 = stringBuilder10.Append(num25);
				bool flag44 = stringBuilder11 == null;
				obj9 = 0;
				num3 = 52;
				num9 = 0;
				num8 = (flag4 ? 1 : 0);
				num7 = num25;
				if (!flag44)
				{
					// not recovered: Unmanaged memory load: [3CDAB58]
					object value2 = 0;
					StringBuilder stringBuilder12 = stringBuilder11.Append((string)value2);
					num3 = 52;
					num9 = 0;
					goto IL_06d8;
				}
			}
		}
		goto IL_1236;
		IL_1a95:
		// not recovered: Unmanaged memory load: [v929 @ X0_v15+8]
		num7 = 0;
		// not recovered: Indirect call: [v929 @ X0_v15] (should have been resolved before IL gen)
		goto IL_1a44;
		IL_0fc6:
		// not recovered: Method not found @186D9C8
		num9 = 0;
		goto IL_1a95;
	}

	[Token(Token = "0x60007A6")]
	[Address(RVA = "0x1AF9FD0", Offset = "0x1AF5FD0", Length = "0x2E4")]
	private void _0024yJzsMi(string _1, int _2, int _3, int _4, bool _5, ref int _6)
	{
		int num = _6.m_value / _0024HlcEnV;
		object obj = num * _0024HlcEnV;
		object obj2 = _6.m_value - obj;
		if ((nint)obj2 >= 1)
		{
			// not recovered: Unmanaged memory load: [3CDB068]
			object value = 0;
			StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
			object obj3 = obj2 * 100;
			int value2 = obj3 / _0024HlcEnV;
			StringBuilder stringBuilder2 = stringBuilder.Append(value2);
			// not recovered: Unmanaged memory load: [3CDAB58]
			object value3 = 0;
			StringBuilder stringBuilder3 = stringBuilder2.Append((string)value3);
		}
		int num2 = (int)(_2 & 0x80000000L);
		bool flag = num2 == 0;
		object obj4 = !flag;
		string value4;
		if (obj4 == null)
		{
			Color color = Teams._0024puazkm(_2);
			Color color2 = default;
			string text = ColorUtility.ToHtmlStringRGB(in color2);
			value4 = text;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDB060]
			object obj5 = 0;
			value4 = (string)obj5;
		}
		// not recovered: Unmanaged memory load: [3CD62A8]
		object value5 = 0;
		StringBuilder stringBuilder4 = _0024MPcdBZ.Append((string)value5);
		StringBuilder stringBuilder5 = stringBuilder4.Append(value4);
		// not recovered: Unmanaged memory load: [3CD62F0]
		object value6 = 0;
		StringBuilder stringBuilder6 = stringBuilder5.Append((string)value6);
		bool flag2 = !_5;
		// not recovered: Unmanaged memory load: [3CD6240]
		object value7 = 0;
		object obj6 = !flag2;
		object obj7 = ~obj6;
		if (obj7 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			value7 = 0;
		}
		StringBuilder stringBuilder7 = stringBuilder6.Append((string)value7);
		StringBuilder stringBuilder8 = stringBuilder7.Append(_1);
		bool flag3 = !_5;
		// not recovered: Unmanaged memory load: [3CDAC28]
		object value8 = 0;
		object obj8 = !flag3;
		object obj9 = ~obj8;
		if (obj9 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			value8 = 0;
		}
		StringBuilder stringBuilder9 = stringBuilder8.Append((string)value8);
		// not recovered: Unmanaged memory load: [3CD7290]
		object value9 = 0;
		StringBuilder stringBuilder10 = stringBuilder9.Append((string)value9);
		// not recovered: Unmanaged memory load: [3CDB058]
		object value10 = 0;
		StringBuilder stringBuilder11 = _0024MPcdBZ.Append((string)value10);
		StringBuilder stringBuilder12 = stringBuilder11.Append(_3);
		StringBuilder stringBuilder13 = stringBuilder12.Append('/');
		StringBuilder stringBuilder14 = stringBuilder13.Append(_4);
		StringBuilder stringBuilder15 = stringBuilder14.Append((string)value9);
		object obj10 = _0024HlcEnV - 1;
		if (obj2 == obj10)
		{
			StringBuilder stringBuilder16 = _0024MPcdBZ.Append('\n');
		}
		int value11 = _6.m_value + 1;
		_6.m_value = value11;
	}

	[Token(Token = "0x60007A7")]
	[Address(RVA = "0x1AF97A8", Offset = "0x1AF57A8", Length = "0xB8")]
	private void _0024MyzbnF(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CDAD30]
		object value = 0;
		StringBuilder stringBuilder = _0024MPcdBZ.Append((string)value);
		StringBuilder stringBuilder2 = stringBuilder.Append(_1);
		// not recovered: Unmanaged memory load: [3CDAFE8]
		object value2 = 0;
		StringBuilder stringBuilder3 = stringBuilder2.Append((string)value2);
		StringBuilder stringBuilder4 = stringBuilder3.Append(_2);
		StringBuilder stringBuilder5 = stringBuilder4.Append('\n');
	}

	[Token(Token = "0x60007A8")]
	[Address(RVA = "0x1AF3A04", Offset = "0x1AEFA04", Length = "0x194")]
	private AudioClip _0024aDkhel()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		System.Random random = new System.Random(7);
		if (random != null)
		{
			// not recovered: Unmanaged memory load: [3CDAAF8]
			object obj3 = 0;
			object obj4 = 0;
			System.Random random2 = random;
			float[] array = default;
			while (true)
			{
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [A1DAA8]
				object obj6 = obj5 / 0;
				object obj7 = obj6 * 3274964992L;
				// not recovered: Method not found @3AE3DA0
				// not recovered: Unmanaged memory load: [A1DEF4]
				object obj8 = obj6 * 0;
				// not recovered: Method not found @3AE3DE0
				nint num = (nint)random;
				// not recovered: Indirect call: [v158 @ X8_v9 (Il2CppClass<System.Random>)+1B0] (should have been resolved before IL gen)
				if (array == null)
				{
					break;
				}
				bool flag = (nint)obj4 < array.Length;
				object obj9 = !flag;
				if (obj9 == null)
				{
					object obj10 = obj8 + obj8;
					double num2 = (double)obj8 * 0.5;
					object obj11 = (object)array + obj4;
					obj4++;
					double num3 = (double)obj10 + -1.0;
					double num4 = num3 * 0.5;
					double num5 = num2 + num4;
					double num6 = (double)obj7 * num5;
					if ((nint)obj4 == 1470)
					{
						AudioClip audioClip = AudioClip.Create((string)obj3, 1470, 1, 44100, stream: false);
						if ((object)audioClip == null)
						{
							break;
						}
						bool flag2 = audioClip.SetData(array, 0);
						return audioClip;
					}
					continue;
				}
				goto IL_019f;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_019f;
		IL_019f:
		return (AudioClip)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60007A9")]
	[Address(RVA = "0x1AFA2B4", Offset = "0x1AF62B4", Length = "0xE4")]
	public RoomComputer()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		flashTime = 0.12f;
		maxCodeLength = 10;
		// not recovered: Unmanaged memory load: [A1C668]
		keyCooldown = 0f;
		// not recovered: Unmanaged memory load: [A1C458]
		clickVolume = 0f;
		hapticTime = 0.04f;
		object obj2 = this + 152;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 160;
		obj3 = obj;
		// not recovered: Method not found @1833880
		object obj4 = this + 176;
		obj4 = obj;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj5 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		object obj6 = this + 200;
		obj6 = stringBuilder;
		// not recovered: Method not found @1833880
		_0024HlcEnV = 2;
		base._002Ector();
	}

	[Token(Token = "0x60007AA")]
	[Address(RVA = "0x1AFA398", Offset = "0x1AF6398", Length = "0x25C")]
	static RoomComputer()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = 6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+18]
			bool flag2 = (nint)0 == 0;
			obj3 = 6;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD49D0]
				object obj4 = 0;
				obj3 = obj4;
				object obj5 = obj2 + 32;
				obj5 = obj4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v97 @ X20_v8-8]
				object obj6 = 0 & 0xFFFFFFFEL;
				if (obj6 != null)
				{
					// not recovered: Unmanaged memory load: [3CDB088]
					object obj7 = 0;
					obj3 = obj7;
					object obj8 = obj2 + 40;
					obj8 = obj7;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v151 @ X20_v10-10]
					bool flag3 = (nint)0 < (nint)2;
					object obj9 = !flag3;
					// not recovered: Unmanaged memory load: [v151 @ X20_v10-10]
					object obj10 = -2;
					bool flag4 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag4;
					if (obj12 == null)
					{
						// not recovered: Unmanaged memory load: [3CDB098]
						object obj13 = 0;
						obj3 = obj13;
						object obj14 = obj2 + 48;
						obj14 = obj13;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v152 @ X20_v12-18]
						object obj15 = 0 & 0xFFFFFFFCL;
						if (obj15 != null)
						{
							// not recovered: Unmanaged memory load: [3CDB090]
							object obj16 = 0;
							obj3 = obj16;
							object obj17 = obj2 + 56;
							obj17 = obj16;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v153 @ X20_v14-20]
							bool flag5 = (nint)0 < (nint)4;
							object obj18 = !flag5;
							// not recovered: Unmanaged memory load: [v153 @ X20_v14-20]
							object obj19 = -4;
							bool flag6 = obj19 == null;
							object obj20 = ~obj18;
							object obj21 = obj20 | flag6;
							if (obj21 == null)
							{
								// not recovered: Unmanaged memory load: [3CDB078]
								object obj22 = 0;
								obj3 = obj22;
								object obj23 = obj2 + 64;
								obj23 = obj22;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v154 @ X20_v16-28]
								bool flag7 = (nint)0 < (nint)5;
								object obj24 = !flag7;
								// not recovered: Unmanaged memory load: [v154 @ X20_v16-28]
								object obj25 = -5;
								bool flag8 = obj25 == null;
								object obj26 = ~obj24;
								object obj27 = obj26 | flag8;
								if (obj27 == null)
								{
									// not recovered: Unmanaged memory load: [3CDB080]
									object obj28 = 0;
									// not recovered: Unmanaged memory load: [3CDAB00]
									object obj29 = 0;
									// not recovered: Unmanaged memory load: [3CD4B30]
									object obj30 = 0;
									object obj31 = obj2 + 72;
									obj31 = obj28;
									// not recovered: Method not found @1833880
									object obj32 = obj29;
									// not recovered: Unmanaged memory load: [v289 @ X8_v25+98]
									object obj33 = 0;
									obj33 = obj2;
									object obj34 = obj29;
									// not recovered: Method not found @1833880
									// not recovered: Unknown call target operand: "SzArrayNew"
									object obj35 = default;
									bool flag9 = obj35 == null;
									obj3 = 16;
									if (!flag9)
									{
										object obj36 = obj35;
										// not recovered: Unmanaged memory load: [v169 @ X0_v30+18]
										nint num = 0;
										// not recovered: Unmanaged memory load: [v295 @ X8_v28+FC]
										object obj37 = num * 0;
										bool flag10 = (nint)obj37 < 65;
										object obj38 = !flag10;
										if (obj38 == null)
										{
											object obj39 = obj35 + 32;
											// not recovered: Unmanaged memory load: [3CDB070]
											object obj40 = 0;
											// not recovered: Method not found @3AE3D60
											object obj41 = obj29;
											// not recovered: Unmanaged memory load: [v305 @ X8_v32+98]
											object obj42 = 0;
											// not recovered: Unmanaged memory load: [v305 @ X8_v32+98]
											object obj43 = (nint)0 + (nint)8;
											// not recovered: Method not found @1833880
											return;
										}
										object obj44 = 10653696 + 1401;
										object obj45 = 10645504 + 675;
										// not recovered: Method not found @1833D84
									}
									else
									{
										object obj46 = 10809344 + 1;
										// not recovered: Method not found @1833D88
									}
									throw new ArgumentNullException();
								}
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		throw new NullReferenceException();
	}
}
