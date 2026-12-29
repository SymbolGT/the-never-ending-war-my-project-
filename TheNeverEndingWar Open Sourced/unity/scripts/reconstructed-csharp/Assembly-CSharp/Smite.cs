using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x20001F6")]
public class Smite : MonoBehaviour
{
	[Token(Token = "0x20001F9")]
	public class _0024hC
	{
	}

	[Token(Token = "0x20001FA")]
	public class _0024GC
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x400150D")]
	private static Smite _0024dVgGKQ;

	[Token(Token = "0x400150E")]
	public const byte _0024lYTvJH = 58;

	[Token(Token = "0x400150F")]
	[FieldOffset(Offset = "0x20")]
	public float height;

	[Token(Token = "0x4001510")]
	[FieldOffset(Offset = "0x24")]
	public float lasts;

	[Token(Token = "0x4001511")]
	[FieldOffset(Offset = "0x28")]
	public float redraw;

	[Token(Token = "0x4001512")]
	[FieldOffset(Offset = "0x2C")]
	public float boltWidth;

	[Token(Token = "0x4001513")]
	[FieldOffset(Offset = "0x30")]
	public float glowWidth;

	[Token(Token = "0x4001514")]
	[FieldOffset(Offset = "0x34")]
	public float leaveAfter;

	[Token(Token = "0x4001515")]
	[FieldOffset(Offset = "0x38")]
	public float again = 20f;

	[Token(Token = "0x4001516")]
	private static readonly Dictionary<string, float> _0024qrRiNd;

	[Token(Token = "0x4001517")]
	private static bool _0024gHUqjk;

	[Token(Token = "0x1700022E")]
	public static Smite _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001072")]
		[Address(RVA = "0x1A0E52C", Offset = "0x1A0A52C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD77F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (Smite)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001073")]
		[Address(RVA = "0x1A0E584", Offset = "0x1A0A584", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD77F0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700022F")]
	private static string _0024TuhcKq
	{
		[Token(Token = "0x6001076")]
		[Address(RVA = "0x1A0E73C", Offset = "0x1A0A73C", Length = "0x8")]
		get
		{
			return SessionRules._0024ticQTo();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6001074")]
	[Address(RVA = "0x1A0E5EC", Offset = "0x1A0A5EC", Length = "0xB8")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v8+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v78 @ X0_v8+98]
		object obj6 = 0;
		obj6 = 0;
		object obj7 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001075")]
	[Address(RVA = "0x1A0E6A4", Offset = "0x1A0A6A4", Length = "0x98")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001077")]
	[Address(RVA = "0x1A0E744", Offset = "0x1A0A744", Length = "0x224")]
	private static void _0024BbnnJD(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v73 @ X0_v6+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		Encoding aSCII = Encoding.ASCII;
		if (aSCII != null)
		{
			nint num = (nint)aSCII;
			// not recovered: Indirect call: [v151 @ X8_v10 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			Array array = default;
			if (array != null)
			{
				// not recovered: Unmanaged memory load: [3CD48C8]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v155 @ X0_v16 (System.Array)+18]
				object obj5 = (nint)0 + (nint)1;
				// not recovered: Unknown call target operand: "SzArrayNew"
				Array array2 = default;
				if (array2 != null)
				{
					_ = 58;
					// not recovered: Unmanaged memory load: [v155 @ X0_v16 (System.Array)+18]
					Buffer.BlockCopy(array, 0, array2, 1, 0);
					string text = SessionRules._0024ticQTo();
					bool flag = _1 == text;
					bool flag2 = !flag;
					object obj6 = !flag2;
					if (obj6 == null && _0024bBlagq._0024WGppCI)
					{
						_0024bBlagq._0024lUeiTJ(_1);
						if (obj3 != null)
						{
							// not recovered: Unmanaged memory load: [v172 @ X0_v18 (System.Array)+18]
							((PlayerNetwork)obj3)._0024QVlDOa(_1, (byte[])array2, 0, true);
							return;
						}
					}
					else if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v172 @ X0_v18 (System.Array)+18]
						((PlayerNetwork)obj3)._0024JyIUcS((byte[])array2, 0, true);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001078")]
	[Address(RVA = "0x1A0E968", Offset = "0x1A0A968", Length = "0x138")]
	public static void _0024pXhzsS(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = 66646016;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4 && !string.IsNullOrEmpty(_1))
		{
			_0024BbnnJD(_1);
			// not recovered: Unmanaged memory load: [v49 @ X22_v1+79D]
			bool flag = (nint)0 == 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				_ = 1;
			}
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v129 @ X0_v16+98]
			object obj7 = 0;
			((Smite)obj7)._0024zeHlFm(_1);
		}
	}

	[Token(Token = "0x6001079")]
	[Address(RVA = "0x1A0F038", Offset = "0x1A0B038", Length = "0x22C")]
	public static void _0024oIvOLo(string _1, byte[] _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3;
		object obj4 = _3 - 9;
		bool flag2 = (nint)obj4 < 56;
		object obj5 = !flag2;
		object obj6 = obj4 - 56;
		bool flag3 = obj6 == null;
		object obj7 = !flag3;
		object obj8 = obj5 & obj7;
		if (obj8 != null || !flag)
		{
			return;
		}
		Encoding aSCII = Encoding.ASCII;
		nint num = (nint)aSCII;
		object obj9 = _3 - 1;
		// not recovered: Indirect call: [v176 @ X8_v11 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
		string text = default;
		if (text != _1)
		{
			Badge _4 = _0024bBlagq._0024YSajSS(_1);
			string text2 = SessionRules._0024ticQTo();
			Badge _5 = ((!(text == text2)) ? _0024bBlagq._0024YSajSS(text) : _0024bBlagq._0024ZMneaX);
			_0024wpUROy._0024VBvPCo(_1);
			if (!_0024bBlagq._0024KLHpAo(_4, _5))
			{
				return;
			}
		}
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v219 @ X0_v20+98]
		object obj11 = 0;
		((Smite)obj11)._0024zeHlFm(text);
	}

	[Token(Token = "0x600107A")]
	[Address(RVA = "0x1A0F264", Offset = "0x1A0B264", Length = "0x248")]
	public static void _0024WbJoML()
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+10]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v88 @ X8_v11+98]
		object obj7 = 0;
		if (!(UnityEngine.Object)obj7)
		{
			return;
		}
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v150 @ X0_v12+98]
		object obj9 = 0;
		if ((bool)(UnityEngine.Object)obj9 && ((RoomManager)obj7)._0024WGppCI)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v177 @ X0_v25+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v209 @ X8_v23+10]
			object obj13 = 0 & 0x80000000L;
			bool flag2 = obj13 == null;
			object obj14 = !flag2;
			if (obj14 == null)
			{
				// not recovered: Unmanaged memory load: [3CD48B8]
				object obj15 = 0;
				object obj16 = obj15;
				// not recovered: Unmanaged memory load: [v223 @ X8_v29+98]
				object obj17 = 0;
				if ((bool)(UnityEngine.Object)obj17)
				{
					bool flag3 = TeleportFade._0024ZMneaX;
					bool flag4 = !flag3;
					object obj18 = !flag4;
					if (obj18 == null)
					{
						object obj19 = obj;
						// not recovered: Unmanaged memory load: [v229 @ X8_v31+98]
						object obj20 = 0;
						_ = 1;
						// not recovered: Method not found @1A18E34
						// not recovered: Method not found @1A18E34
						Smite smite = default;
						IEnumerator routine = smite._0024jlIxeM((RoomManager)obj7);
						MonoBehaviour monoBehaviour = default;
						Coroutine coroutine = monoBehaviour.StartCoroutine(routine);
						return;
					}
				}
			}
		}
		((RoomManager)obj7)._0024pZoXJh();
	}

	[IteratorStateMachine(typeof(_0024hC))]
	[Token(Token = "0x600107B")]
	[Address(RVA = "0x1A0F4AC", Offset = "0x1A0B4AC", Length = "0x88")]
	private IEnumerator _0024jlIxeM(RoomManager _1)
	{
		// not recovered: Unmanaged memory load: [3CD77F8]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600107C")]
	[Address(RVA = "0x1A0EAA0", Offset = "0x1A0AAA0", Length = "0x598")]
	private void _0024zeHlFm(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v4+8]
		UnityEngine.Object obj7;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v65 @ X8_v4+8]
			if (((Dictionary<System.__Canon, float>)0).TryGetValue((System.__Canon)(object)_1, out var value))
			{
				float time = Time.time;
				float num = time - value;
				if (num < again)
				{
					return;
				}
			}
			string text = SessionRules._0024ticQTo();
			if (_1 == text)
			{
				// not recovered: Unmanaged memory load: [3CD48B8]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v415 @ X9_v6+98]
				object obj6 = 0;
				bool flag = (UnityEngine.Object)obj6;
				bool flag2 = !flag;
				obj7 = null;
				if (flag2)
				{
					goto IL_0252;
				}
				object obj8 = obj4;
				// not recovered: Unmanaged memory load: [v475 @ X8_v78+98]
				object obj9 = 0;
				object obj10 = obj9;
				if (obj9 != null)
				{
					// not recovered: Unmanaged memory load: [v213 @ X8_v80+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v213 @ X8_v80+20]
						Transform transform = ((Component)0).transform;
						obj7 = transform;
						goto IL_0252;
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj11 = 0;
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v443 @ X0_v79+98]
				object obj13 = 0;
				if (!(UnityEngine.Object)obj13)
				{
					bool flag3 = (UnityEngine.Object)null;
					bool flag4 = !flag3;
					object obj14 = !flag4;
					obj7 = null;
					if (obj14 == null)
					{
						goto IL_0252;
					}
				}
				else
				{
					object obj15 = obj11;
					// not recovered: Unmanaged memory load: [v501 @ X0_v87+98]
					object obj16 = 0;
					if (obj16 != null)
					{
						RemotePlayer remotePlayer = ((PlayerNetwork)obj16)._0024AynqvE(_1);
						bool flag5 = remotePlayer;
						bool flag6 = !flag5;
						obj7 = null;
						if (!flag6)
						{
							if ((object)remotePlayer == null)
							{
								goto IL_0533;
							}
							obj7 = ((~(remotePlayer._0024wvutya ? 1u : 0u) != 0) ? null : remotePlayer.head);
						}
						goto IL_0252;
					}
				}
			}
		}
		goto IL_0533;
		IL_0541:
		throw new IndexOutOfRangeException();
		IL_0533:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0541;
		IL_0252:
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v464 @ X8_v11+98]
		object obj18 = 0;
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [v216 @ X8_v12+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v216 @ X8_v12+8]
			((Dictionary<System.__Canon, float>)0)[(System.__Canon)(object)_1] = time2;
			if (!obj7)
			{
				return;
			}
			if ((object)obj7 != null)
			{
				Vector3 position = ((Transform)obj7).position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj19 = 0;
				object obj20 = obj19;
				// not recovered: Unmanaged memory load: [v511 @ X8_v17+98]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v218 @ X8_v18+24]
				double num2 = 0.0 * 0.25;
				float num3 = time2 + (float)num2;
				IEnumerator routine = _0024lsMoPP((Vector3)num3);
				if ((object)this != null)
				{
					Coroutine coroutine = StartCoroutine(routine);
					// not recovered: Unmanaged memory load: [3CD72B8]
					object obj22 = 0;
					object obj23 = obj22;
					// not recovered: Unmanaged memory load: [v530 @ X8_v23+98]
					object obj24 = 0;
					UnityEngine.Object obj25 = (UnityEngine.Object)obj24;
					if ((bool)(UnityEngine.Object)obj24)
					{
						if (obj24 == null)
						{
							goto IL_0533;
						}
						// not recovered: Unmanaged memory load: [v209 @ X20_v7 (UnityEngine.Object)+48]
						object obj26 = 0;
						// not recovered: Unmanaged memory load: [v209 @ X20_v7 (UnityEngine.Object)+48]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v278 @ X20_v12+18]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v278 @ X20_v12+18]
								int num4 = UnityEngine.Random.Range(0, 0);
								// not recovered: Unmanaged memory load: [v278 @ X20_v12+18]
								bool flag7 = (nint)num4 < (nint)0;
								object obj27 = !flag7;
								if (obj27 != null)
								{
									goto IL_0541;
								}
								// not recovered: Unmanaged memory load: [v209 @ X20_v7 (UnityEngine.Object)+48]
								object obj28 = (nint)0 + (nint)num4;
								// not recovered: Unmanaged memory load: [A1D998]
								float _2 = UnityEngine.Random.Range(1f, 0f);
								// not recovered: Unmanaged memory load: [v601 @ X8_v50+20]
								GunFX._0024kVGREa((AudioClip)0, (Vector3)num3, 1f, _2, 25f, 450f);
							}
						}
					}
					// not recovered: Unmanaged memory load: [3CD5418]
					object obj29 = 0;
					object obj30 = obj29;
					// not recovered: Unmanaged memory load: [v563 @ X8_v28+98]
					object obj31 = 0;
					if ((bool)(UnityEngine.Object)obj31)
					{
						object obj32 = obj29;
						// not recovered: Unmanaged memory load: [v595 @ X8_v44+98]
						object obj33 = 0;
						if (obj33 == null)
						{
							goto IL_0533;
						}
						// not recovered: Unmanaged memory load: [A1DEC0]
						((Grenades)obj33)._0024GaJVSw((Vector3)num3, 0f);
					}
					// not recovered: Unmanaged memory load: [3CD48B0]
					object obj34 = 0;
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [v623 @ X0_v39+98]
					object obj36 = 0;
					if (!(UnityEngine.Object)obj36)
					{
						return;
					}
					object obj37 = obj34;
					// not recovered: Unmanaged memory load: [v643 @ X0_v44+98]
					object obj38 = 0;
					if (obj38 != null)
					{
						((WarNet)obj38)._0024UdBgjv(_1, (Vector3)num3);
						return;
					}
				}
			}
		}
		goto IL_0533;
	}

	[IteratorStateMachine(typeof(_0024GC))]
	[Token(Token = "0x600107D")]
	[Address(RVA = "0x1A0F55C", Offset = "0x1A0B55C", Length = "0x90")]
	private IEnumerator _0024lsMoPP(Vector3 _1)
	{
		// not recovered: Unmanaged memory load: [3CD7800]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 48;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600107E")]
	[Address(RVA = "0x1A0F614", Offset = "0x1A0B614", Length = "0x158")]
	private LineRenderer _0024HlSBQS(Material _1, int _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7808]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		if ((object)gameObject != null)
		{
			gameObject.layer = 2;
			Transform transform = gameObject.transform;
			if ((object)this != null)
			{
				Transform parent = base.transform;
				if ((object)transform != null)
				{
					// not recovered: Unmanaged memory load: [3CD6098]
					object obj3 = 0;
					transform.SetParent(parent, worldPositionStays: false);
					// not recovered: Method not found @1E8AC94
					LineRenderer lineRenderer = default;
					if ((object)lineRenderer != null)
					{
						lineRenderer.positionCount = _2;
						lineRenderer.sharedMaterial = _1;
						lineRenderer.widthMultiplier = _3;
						lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
						lineRenderer.receiveShadows = false;
						return lineRenderer;
					}
				}
			}
		}
		return (LineRenderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x600107F")]
	[Address(RVA = "0x1A0F76C", Offset = "0x1A0B76C", Length = "0x33C")]
	private static void _0024xTzoCe(LineRenderer[] _1, Vector3 _2, Vector3 _3)
	{
		if (_1.Length != 0)
		{
			int positionCount = _1[0].positionCount;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v414 @ X8_v8+98]
			object obj3 = 0;
			float num = (float)obj3;
			// not recovered: Unmanaged memory load: [v415 @ X8_v9+8]
			float num2 = 0f;
			int num3 = UnityEngine.Random.Range(24, 31);
			int num4 = UnityEngine.Random.Range(33, 40);
			if (positionCount < 1)
			{
				return;
			}
			object obj4 = default;
			float num6 = default;
			float num5 = (float)obj4 - num6;
			double num7 = (double)positionCount + -1.0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj5 = _3 - _2;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj6 = 0;
			int num8 = 0;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num9 = 0f;
			Vector3 vector = _2;
			Vector3 vector2 = _3;
			// not recovered: Unmanaged memory load: [A1D7FC]
			float num10 = 0f;
			object obj7 = 0;
			int num11 = 40;
			object obj8 = default;
			object obj10 = default;
			object obj12 = default;
			while (true)
			{
				double num12 = (double)num8 / num7;
				float num13 = UnityEngine.Random.Range(-1f, 1f);
				// not recovered: Unmanaged memory load: [A1D7FC]
				nint num14 = 0;
				// not recovered: Unmanaged memory load: [A1DF3C]
				float num15 = UnityEngine.Random.Range(num14, 0f);
				float num16 = UnityEngine.Random.Range(-1f, 1f);
				bool flag = num12 < 0.0;
				double num17 = num16;
				double num18 = 0.0;
				if (!flag)
				{
					bool flag2 = !(num12 > 1.0);
					num17 = 1.0;
					num18 = num12;
					if (!flag2)
					{
						num17 = 1.0;
						num18 = 1.0;
					}
				}
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				double num19 = num12;
				// not recovered: Unmanaged memory load: [A1DE50]
				double num20 = num19 * 0.0;
				// not recovered: Method not found @3AE3DE0
				if (_1.Length == 0)
				{
					break;
				}
				double num21 = (double)num5 * num18;
				float num22 = num13;
				// not recovered: Unmanaged memory load: [A1D7FC]
				float num23 = num22 * 0f;
				float num24 = num16;
				// not recovered: Unmanaged memory load: [A1DE3C]
				float num25 = num24 * 0f;
				num += num23;
				double num26 = num17 * (double)obj8;
				num2 += num25;
				float num27 = num10;
				// not recovered: Unmanaged memory load: [A1DD40]
				float num28 = num27 * 0f;
				object obj9 = obj5 * obj10;
				float num29 = num + (float)num26;
				float num30 = num2 + num28;
				object obj11 = _2 + obj9;
				float num31 = num29 * (float)obj12;
				vector2 = (Vector3)((double)num6 + num21);
				vector = (Vector3)(num20 * (double)num30);
				Vector3 vector3 = (Vector3)(obj11 + num31);
				float num32 = (float)vector2 + (float)vector;
				_1[0].SetPosition(num8, vector3);
				object obj13 = _1.Length & 0xFFFFFFFEL;
				if (obj13 == null)
				{
					break;
				}
				_1[1].SetPosition(num8, vector3);
				LineRenderer _4;
				LineRenderer lineRenderer;
				if (num3 == num8)
				{
					bool flag3 = _1.Length < 2;
					object obj14 = !flag3;
					object obj15 = _1.Length - 2;
					bool flag4 = obj15 == null;
					object obj16 = ~obj14;
					object obj17 = obj16 | flag4;
					if (obj17 != null)
					{
						break;
					}
					_4 = _1[2];
					bool flag5 = obj6 == null;
					object obj18 = !flag5;
					if (obj18 == null)
					{
						lineRenderer = _1[2];
						goto IL_04c4;
					}
				}
				else
				{
					bool flag6 = num4 != num8;
					num10 = num32;
					if (flag6)
					{
						goto IL_04da;
					}
					object obj19 = _1.Length & 0xFFFFFFFCL;
					if (obj19 == null)
					{
						break;
					}
					lineRenderer = _1[3];
					bool flag7 = obj6 == null;
					object obj20 = !flag7;
					_4 = _1[3];
					if (obj20 == null)
					{
						goto IL_04c4;
					}
				}
				goto IL_057f;
				IL_04c4:
				_4 = lineRenderer;
				obj6 = 1;
				goto IL_057f;
				IL_057f:
				_0024ZKvJqo(_4, vector3);
				num10 = num32;
				goto IL_04da;
				IL_04da:
				num8++;
				bool flag8 = positionCount != num8;
				num9 = num6;
				obj7 = 0;
				num11 = num8;
				if (!flag8)
				{
					return;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001080")]
	[Address(RVA = "0x1A0FAA8", Offset = "0x1A0BAA8", Length = "0x10C")]
	private static void _0024ZKvJqo(LineRenderer _1, Vector3 _2)
	{
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		Vector2 value = default;
		Vector2 vector = Vector2.Normalize(in value);
		int positionCount = _1.positionCount;
		if (positionCount >= 1)
		{
			// not recovered: Unmanaged memory load: [A1D998]
			object obj = _2 * 0;
			// not recovered: Unmanaged memory load: [A1D998]
			object obj3 = default;
			object obj2 = obj3 * 0;
			int num = 0;
			Vector3 vector2 = _2;
			object obj4 = obj3;
			object obj6 = default;
			object obj5 = obj6;
			int positionCount2;
			do
			{
				_1.SetPosition(num, vector2);
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				Vector3 vector3 = vector2;
				// not recovered: Unmanaged memory load: [A1D790]
				object obj7 = vector3 * 0;
				object obj8 = obj4;
				// not recovered: Unmanaged memory load: [A1D790]
				object obj9 = obj8 * 0;
				object obj10 = obj5;
				// not recovered: Unmanaged memory load: [A1D790]
				object obj11 = obj10 * 0;
				num++;
				object obj12 = obj + obj7;
				// not recovered: Unmanaged memory load: [A1DF70]
				object obj13 = obj9 + 0;
				object obj14 = obj2 + obj11;
				vector2 += obj12;
				obj4 += obj13;
				obj5 += obj14;
				positionCount2 = _1.positionCount;
			}
			while (num < positionCount2);
		}
	}

	[Token(Token = "0x6001081")]
	[Address(RVA = "0x1A0FBB4", Offset = "0x1A0BBB4", Length = "0x28")]
	public Smite()
	{
		// not recovered: Unmanaged memory load: [A211C0]
		height = 0f;
		// not recovered: Unmanaged memory load: [A1D020]
		glowWidth = 0f;
		base._002Ector();
	}

	[Token(Token = "0x6001082")]
	[Address(RVA = "0x1A0FBDC", Offset = "0x1A0BBDC", Length = "0x98")]
	static Smite()
	{
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD77F0]
		object obj2 = 0;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
