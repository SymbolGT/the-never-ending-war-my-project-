using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x2000016")]
public class HandTapSounds : MonoBehaviour
{
	[Token(Token = "0x2000017")]
	private class _0024AtAoBZ
	{
		[Token(Token = "0x4000177")]
		[FieldOffset(Offset = "0x10")]
		public Transform _0024iyNxQo;

		[Token(Token = "0x4000178")]
		[FieldOffset(Offset = "0x18")]
		public XRNode _0024gdjjzY;

		[Token(Token = "0x4000179")]
		[FieldOffset(Offset = "0x20")]
		public AudioSource _0024NEPPsh;

		[Token(Token = "0x400017A")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024pauImA = true;

		[Token(Token = "0x400017B")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024lYtFlL;

		[Token(Token = "0x400017C")]
		[FieldOffset(Offset = "0x30")]
		public float _0024odvgcx = -10f;

		[Token(Token = "0x400017D")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 _0024jjHKCa;

		[Token(Token = "0x400017E")]
		[FieldOffset(Offset = "0x40")]
		public float _0024sWkvlz;

		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x193B244", Offset = "0x1937244", Length = "0x18")]
		public _0024AtAoBZ()
		{
		}
	}

	[Token(Token = "0x2000018")]
	private class _0024YypZth
	{
		[Token(Token = "0x400017F")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024tQSdSv;

		[Token(Token = "0x4000180")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024uXIFMp;

		[Token(Token = "0x4000181")]
		[FieldOffset(Offset = "0x20")]
		public float _0024VhTJQx;

		[Token(Token = "0x4000182")]
		[FieldOffset(Offset = "0x24")]
		public float _0024jpRXfD;

		[Token(Token = "0x4000183")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024dOzMMq;

		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x193BD94", Offset = "0x1937D94", Length = "0x8")]
		public _0024YypZth()
		{
		}
	}

	[Token(Token = "0x4000154")]
	[FieldOffset(Offset = "0x20")]
	public Player player;

	[Token(Token = "0x4000155")]
	[FieldOffset(Offset = "0x28")]
	public AudioClip[] tapClips;

	[Token(Token = "0x4000156")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip[] woodClips;

	[Token(Token = "0x4000157")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip[] clothClips;

	[Token(Token = "0x4000158")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] concreteClips;

	[Token(Token = "0x4000159")]
	[FieldOffset(Offset = "0x48")]
	public float woodVolume;

	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x4C")]
	public float clothVolume;

	[Token(Token = "0x400015B")]
	[FieldOffset(Offset = "0x50")]
	public float concreteVolume;

	[Range(0f, 2f)]
	[Token(Token = "0x400015C")]
	[FieldOffset(Offset = "0x54")]
	public float volume;

	[Token(Token = "0x400015D")]
	[FieldOffset(Offset = "0x58")]
	public float pitchVariation;

	[Token(Token = "0x400015E")]
	[FieldOffset(Offset = "0x5C")]
	public float liftTimeToRearm;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x60")]
	public float minTimeBetweenTaps;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x64")]
	public float maxHearingDistance;

	[Token(Token = "0x4000161")]
	[FieldOffset(Offset = "0x68")]
	public float surfaceCheckRadius;

	[Range(0f, 1f)]
	[Token(Token = "0x4000162")]
	[FieldOffset(Offset = "0x6C")]
	public float hapticStrength;

	[Token(Token = "0x4000163")]
	[FieldOffset(Offset = "0x70")]
	public float hapticDuration;

	[Token(Token = "0x4000164")]
	[FieldOffset(Offset = "0x74")]
	public float hardSurfaceHaptics;

	[Token(Token = "0x4000165")]
	[FieldOffset(Offset = "0x78")]
	public float softTapSpeed;

	[Token(Token = "0x4000166")]
	[FieldOffset(Offset = "0x7C")]
	public float hardTapSpeed;

	[Range(0f, 1f)]
	[Token(Token = "0x4000167")]
	[FieldOffset(Offset = "0x80")]
	public float softTap;

	[Token(Token = "0x4000168")]
	[FieldOffset(Offset = "0x84")]
	public float hardTap;

	[Token(Token = "0x4000169")]
	[FieldOffset(Offset = "0x88")]
	public float peerRange;

	[Token(Token = "0x400016A")]
	[FieldOffset(Offset = "0x8C")]
	public float peerVolume;

	[Token(Token = "0x400016B")]
	[FieldOffset(Offset = "0x90")]
	public float peerReach;

	[Token(Token = "0x400016C")]
	[FieldOffset(Offset = "0x94")]
	public float peerTapSpeed;

	[Token(Token = "0x400016D")]
	[FieldOffset(Offset = "0x98")]
	private readonly Dictionary<RemotePlayer, _0024YypZth[]> _0024YpJxXB;

	[Token(Token = "0x400016E")]
	[FieldOffset(Offset = "0xA0")]
	private readonly List<RemotePlayer> _0024uUODvO;

	[Token(Token = "0x400016F")]
	[FieldOffset(Offset = "0xA8")]
	private readonly AudioSource[] _0024oFommr;

	[Token(Token = "0x4000170")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024FMPHtS;

	[Token(Token = "0x4000171")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024tojShP;

	[Token(Token = "0x4000172")]
	[FieldOffset(Offset = "0xB8")]
	private _0024AtAoBZ _0024lFyytD;

	[Token(Token = "0x4000173")]
	[FieldOffset(Offset = "0xC0")]
	private _0024AtAoBZ _0024yHERCl;

	[Token(Token = "0x4000174")]
	[FieldOffset(Offset = "0xC8")]
	private readonly Collider[] _0024SUcMTm;

	[Token(Token = "0x4000175")]
	private static readonly Vector3[] _0024CiqyPf;

	[Token(Token = "0x4000176")]
	[FieldOffset(Offset = "0xD0")]
	private TapSurface _0024nEdceE;

	[Token(Token = "0x60000B3")]
	[Address(RVA = "0x193B09C", Offset = "0x193709C", Length = "0x1A8")]
	private void Start()
	{
		object obj = this + 32;
		// not recovered: Unmanaged memory load: [3CD4E68]
		object obj2 = 0;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4E60]
			object obj4 = 0;
			// not recovered: Method not found @1E45870
			Player player = default;
			this.player = player;
			// not recovered: Method not found @1833880
		}
		object obj5 = new object();
		_ = 1;
		_ = 3240099840L;
		_ = 4;
		object obj6 = obj;
		object obj7 = obj5 + 16;
		// not recovered: Unmanaged memory load: [v83 @ X8_v7+30]
		obj7 = 0;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v104 @ X8_v9+30]
		AudioSource audioSource = _0024xpKlfq((Transform)0);
		object obj9 = obj5 + 32;
		obj9 = audioSource;
		// not recovered: Method not found @1833880
		object obj10 = this + 184;
		obj10 = obj5;
		// not recovered: Method not found @1833880
		object obj11 = new object();
		_ = 1;
		_ = 3240099840L;
		_ = 5;
		// not recovered: Unmanaged memory load: [v90 @ X22_v3-98]
		object obj12 = 0;
		object obj13 = obj11 + 16;
		// not recovered: Unmanaged memory load: [v105 @ X8_v12+38]
		obj13 = 0;
		// not recovered: Method not found @1833880
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v106 @ X8_v13+38]
		AudioSource audioSource2 = _0024xpKlfq((Transform)0);
		object obj15 = obj11 + 32;
		obj15 = audioSource2;
		// not recovered: Method not found @1833880
		object obj16 = this + 192;
		obj16 = obj11;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000B4")]
	[Address(RVA = "0x193B25C", Offset = "0x193725C", Length = "0xE8")]
	private AudioSource _0024xpKlfq(Transform _1)
	{
		if ((object)_1 != null)
		{
			GameObject gameObject = _1.gameObject;
			if ((object)gameObject != null)
			{
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj = 0;
				// not recovered: Method not found @1E8AC94
				AudioSource audioSource = default;
				if ((object)audioSource != null)
				{
					audioSource.playOnAwake = false;
					Loudness._0024bXEbpR(audioSource);
					audioSource.spatialBlend = 1f;
					audioSource.rolloffMode = AudioRolloffMode.Linear;
					audioSource.minDistance = 0.5f;
					audioSource.maxDistance = maxHearingDistance;
					return audioSource;
				}
			}
		}
		return (AudioSource)(object)new NullReferenceException();
	}

	[Token(Token = "0x60000B5")]
	[Address(RVA = "0x193B444", Offset = "0x1937444", Length = "0x44")]
	private void LateUpdate()
	{
		Player player = this.player;
		_0024sZxrVT(player.wasLeftHandTouching, _0024lFyytD);
		Player player2 = this.player;
		_0024sZxrVT(player2.wasRightHandTouching, _0024yHERCl);
		_0024ZSgHMv();
	}

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x193B62C", Offset = "0x193762C", Length = "0x768")]
	private unsafe void _0024ZSgHMv()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v101 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Camera main = Camera.main;
		if (!(UnityEngine.Object)obj3 || !main)
		{
			return;
		}
		float time = Time.time;
		bool flag = time < _0024tojShP;
		System.__Canon value = null;
		System.__Canon _Canon = null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj5 = 0;
		double num = 0.0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		double num2 = _0024tojShP;
		_0024YypZth obj6 = null;
		Camera camera = main;
		double num6;
		nint num8 = default;
		Dictionary<System.__Canon, System.__Canon> dictionary = default;
		double num10;
		int num13 = default;
		object obj10 = default;
		System.__Canon _Canon2;
		double num14;
		object obj16;
		double num15;
		object obj17;
		object obj19;
		Camera camera2;
		float num4 = default;
		object obj20 = default;
		object obj21 = default;
		System.__Canon _Canon3 = default;
		object obj22 = default;
		float num18 = default;
		double num19 = default;
		float num20 = default;
		object obj28 = default;
		object obj31 = default;
		object obj33 = default;
		object obj35;
		object obj36;
		object obj37;
		float num29;
		double num30;
		float num31;
		object obj38;
		System.__Canon _Canon5;
		object obj39;
		object obj40;
		object obj41;
		int num32;
		Dictionary<System.__Canon, System.__Canon> dictionary2;
		IntPtr intPtr;
		int num33;
		UnityEngine.Object obj42;
		int num7 = default;
		double num9 = default;
		object obj9 = default;
		IndexOutOfRangeException ex = default;
		IndexOutOfRangeException ex2;
		_0024YypZth obj18;
		if (!flag)
		{
			float time2 = Time.time;
			List<RemotePlayer> list = _0024uUODvO;
			float num3 = time2 + 10f;
			_0024tojShP = num3;
			bool flag2 = _0024uUODvO == null;
			value = null;
			float num5 = default;
			num4 = num5;
			_Canon = null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			obj5 = 0;
			num = 0.0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num6 = 10.0;
			obj6 = null;
			camera = main;
			if (!flag2)
			{
				num7 = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag3 = list._size < 1;
				obj6 = null;
				if (!flag3)
				{
					Array.Clear(list._items, 0, list._size);
					num8 = unchecked((nint)null);
					obj6 = null;
				}
				bool flag4 = _0024YpJxXB == null;
				value = null;
				num4 = num5;
				_Canon = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj5 = 0;
				num = 0.0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num6 = 10.0;
				camera = main;
				if (!flag4)
				{
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024YpJxXB).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4EA0]
					dictionary = (Dictionary<System.__Canon, System.__Canon>)0;
					object obj8 = default;
					float num11 = default;
					while (enumerator2.MoveNext())
					{
						bool flag5 = (UnityEngine.Object)num9;
						bool flag6 = !flag5;
						object obj7 = !flag6;
						if (obj7 != null)
						{
							continue;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024uUODvO;
						bool flag7 = _0024uUODvO == null;
						value = null;
						num4 = num5;
						_Canon = null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						num10 = 0.0;
						obj5 = obj8;
						num = num9;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
						obj9 = 0;
						ex = (IndexOutOfRangeException)(&enumerator2);
						num6 = num9;
						num3 = num11;
						obj6 = null;
						camera = main;
						if (!flag7)
						{
							System.__Canon[] items = list2._items;
							nint num12 = (nint)dictionary;
							num13 = ++list2._version;
							bool flag8 = list2._items == null;
							value = null;
							num4 = num5;
							_Canon = null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num10 = 0.0;
							obj5 = obj8;
							num = num9;
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
							obj9 = 0;
							ex = (IndexOutOfRangeException)(&enumerator2);
							num6 = num9;
							num3 = num11;
							obj6 = null;
							camera = main;
							if (!flag8)
							{
								num13 = list2._size;
								obj10 = items.Length;
								bool flag9 = list2._size < items.Length;
								object obj11 = !flag9;
								if (obj11 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									bool flag10 = list2._size < items.Length;
									object obj12 = !flag10;
									value = null;
									num4 = num5;
									_Canon = null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									num10 = 0.0;
									obj5 = obj8;
									num = num9;
									enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
									obj9 = 0;
									ex = (IndexOutOfRangeException)(&enumerator2);
									num6 = num9;
									num3 = num11;
									obj6 = null;
									camera = main;
									if (obj12 == null)
									{
										object obj13 = list2._items + list2._size;
										object obj14 = obj13 + 32;
										obj14 = num9;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_144e;
								}
								// not recovered: Unmanaged memory load: [v685 @ X9_v33 (Il2CppClass<System.Collections.Generic.Dictionary`2<System.__Canon, System.__Canon>>)+38]
								object obj15 = 0;
								// not recovered: Unmanaged memory load: [v886 @ X8_v49+58]
								num7 = 0;
								((List<System.__Canon>)(object)_0024uUODvO).AddWithResize((System.__Canon)num9);
								continue;
							}
						}
						goto IL_1432;
					}
					// not recovered: Method not found @27AFA94
					value = null;
					_Canon2 = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num14 = 0.0;
					obj16 = obj8;
					num15 = num9;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num11;
					obj17 = 0;
					ex = (IndexOutOfRangeException)(&enumerator2);
					num6 = num9;
					num3 = num11;
					obj18 = null;
					ex2 = (IndexOutOfRangeException)(&enumerator2);
					obj19 = 7;
					camera2 = main;
					goto IL_189f;
				}
			}
		}
		else
		{
			bool flag11 = (object)camera == null;
			num4 = num4;
			num6 = num2;
			float num3 = time;
			if (!flag11)
			{
				Transform transform = camera.transform;
				bool flag12 = (object)transform == null;
				num4 = num4;
				num6 = num2;
				num3 = time;
				obj6 = null;
				if (!flag12)
				{
					Vector3 position = transform.position;
					bool flag13 = (object)obj4 == null;
					num4 = num4;
					num6 = num2;
					num3 = time;
					obj6 = null;
					if (!flag13)
					{
						// not recovered: Unmanaged memory load: [v278 @ X20_v6 (UnityEngine.Object)+50]
						obj4 = (UnityEngine.Object)0;
						// not recovered: Unmanaged memory load: [v278 @ X20_v6 (UnityEngine.Object)+50]
						bool flag14 = (nint)0 == 0;
						num4 = num4;
						num6 = num2;
						num3 = time;
						obj6 = null;
						if (!flag14)
						{
							// not recovered: Unmanaged memory load: [3CD4E90]
							obj20 = 0;
							// not recovered: Unmanaged memory load: [3CD4E98]
							obj21 = 0;
							// not recovered: Unmanaged memory load: [3CD4E80]
							dictionary = (Dictionary<System.__Canon, System.__Canon>)0;
							// not recovered: Unmanaged memory load: [3CD4EA8]
							_Canon3 = (System.__Canon)0;
							// not recovered: Unmanaged memory load: [3CD4EB0]
							obj22 = 0;
							num4 = num4;
							num6 = num2;
							num3 = time;
							camera = null;
							UnityEngine.Object obj26 = default;
							System.__Canon _Canon4 = default;
							object obj44 = default;
							while (true)
							{
								nint num16 = (nint)obj4;
								// not recovered: Unmanaged memory load: [v969 @ X8_v26 (Il2CppClass<UnityEngine.Object>)+126]
								object obj23 = 0;
								// not recovered: Unmanaged memory load: [v969 @ X8_v26 (Il2CppClass<UnityEngine.Object>)+126]
								if ((nint)0 == 0)
								{
									goto IL_0a7e;
								}
								// not recovered: Unmanaged memory load: [v969 @ X8_v26 (Il2CppClass<UnityEngine.Object>)+90]
								int num17 = (int)((nint)0 + (nint)8);
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1019 @ X10_v21 (System.Int32)-8]
									obj10 = 0;
									// not recovered: Unmanaged memory load: [v1019 @ X10_v21 (System.Int32)-8]
									if (0 == (nint)obj20)
									{
										break;
									}
									obj23--;
									num13 = num17 + 16;
									bool flag15 = (nint)obj23 != 1;
									num17 = num13;
									if (flag15)
									{
										continue;
									}
									goto IL_0a7e;
								}
								object obj24 = num16 + ((int*)num17)->m_value;
								object obj25 = obj24 + 304;
								num13 = num17;
								goto IL_1759;
								IL_1408:
								camera = (Camera)(camera + 1);
								continue;
								IL_0b5f:
								// not recovered: Method not found @186D9C8
								goto IL_17b6;
								IL_17b6:
								// not recovered: Unmanaged memory load: [v1179 @ X0_v61+8]
								num7 = 0;
								// not recovered: Indirect call: [v1179 @ X0_v61] (should have been resolved before IL gen)
								if (!obj26)
								{
									goto IL_1408;
								}
								bool flag16 = (object)obj26 == null;
								num18 = num4;
								num19 = num2;
								num20 = time;
								obj6 = null;
								if (flag16)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+B8]
								if ((nint)0 == 0)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+F8]
								bool flag17 = (nint)0 == 0;
								object obj27 = !flag17;
								if (obj27 != null)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+40]
								if (!(UnityEngine.Object)0)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+48]
								if (!(UnityEngine.Object)0)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+60]
								if (!(UnityEngine.Object)0)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+60]
								bool flag18 = (nint)0 == 0;
								num18 = num4;
								num19 = num2;
								num20 = time;
								obj6 = null;
								if (flag18)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+60]
								GameObject gameObject = ((Component)0).gameObject;
								bool flag19 = (object)gameObject == null;
								num18 = num4;
								num19 = num2;
								num20 = time;
								obj6 = null;
								if (flag19)
								{
									break;
								}
								if (!gameObject.activeInHierarchy)
								{
									goto IL_1408;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+38]
								bool flag20 = (nint)0 == 0;
								num18 = num4;
								num19 = num2;
								num20 = time;
								obj6 = null;
								if (flag20)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+38]
								Vector3 position2 = ((Transform)0).position;
								float num21 = num3 - time;
								double num22 = num6 - num2;
								float num23 = num4 - num4;
								float num24 = num21 * num21;
								double num25 = num22 * num22;
								float num26 = num24 + (float)num25;
								float num27 = num23 * num23;
								num4 = peerRange;
								Vector3 vector = (Vector3)(num27 + num26);
								num6 = (double)peerRange * (double)peerRange;
								double num28 = (double)vector - num6;
								bool flag21 = num28 == 0.0;
								obj28 = !flag21;
								bool flag22 = vector > (object)num6;
								num3 = (float)vector;
								if (flag22)
								{
									goto IL_1408;
								}
								bool flag23 = _0024YpJxXB == null;
								num18 = peerRange;
								num19 = num2;
								num20 = time;
								num3 = (float)vector;
								obj6 = null;
								if (flag23)
								{
									break;
								}
								num8 = (nint)dictionary;
								bool flag24 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024YpJxXB).TryGetValue((System.__Canon)(object)obj26, out value);
								bool flag25 = !flag24;
								object obj29 = !flag25;
								num7 = (int)(&value);
								obj6 = (_0024YypZth)(object)obj26;
								if (obj29 == null)
								{
									dictionary = (Dictionary<System.__Canon, System.__Canon>)(object)_0024YpJxXB;
									// not recovered: Unknown call target operand: "SzArrayNew"
									object obj30 = new object();
									bool flag26 = _Canon4 == null;
									obj31 = obj30;
									num18 = peerRange;
									num19 = num2;
									num20 = time;
									_Canon3 = _Canon4;
									num7 = (int)(&value);
									num3 = (float)vector;
									obj6 = null;
									if (flag26)
									{
										break;
									}
									// not recovered: Method not found @15D4A90
									// not recovered: Method not found @15D4AC4
									object obj32 = new object();
									// not recovered: Method not found @15D4A90
									// not recovered: Method not found @15D4AC4
									bool flag27 = dictionary == null;
									obj33 = obj22;
									obj31 = obj32;
									value = _Canon4;
									num18 = peerRange;
									num19 = num2;
									num20 = time;
									_Canon3 = _Canon4;
									num7 = (int)obj32;
									num3 = (float)vector;
									obj6 = (_0024YypZth)1;
									if (flag27)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [3CD4E88]
									object obj34 = 0;
									num8 = (nint)obj34;
									dictionary[(System.__Canon)(object)obj26] = _Canon4;
									// not recovered: Unmanaged memory load: [3CD4EA8]
									_Canon3 = (System.__Canon)0;
									// not recovered: Unmanaged memory load: [3CD4E80]
									dictionary = (Dictionary<System.__Canon, System.__Canon>)0;
									obj33 = obj22;
									obj31 = obj32;
									value = _Canon4;
									num7 = (int)_Canon4;
									obj6 = (_0024YypZth)(object)obj26;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+40]
								bool flag28 = (nint)0 == 0;
								num18 = num4;
								num19 = num2;
								num20 = time;
								num3 = (float)vector;
								if (flag28)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+40]
								Vector3 position3 = ((Transform)0).position;
								bool flag29 = value == null;
								num18 = num4;
								num19 = num2;
								num20 = time;
								num3 = (float)vector;
								obj6 = null;
								if (flag29)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v412 @ stack_-78_v10 (System.__Canon)+18]
								bool flag30 = (nint)0 == 0;
								obj35 = obj33;
								obj36 = obj31;
								obj37 = obj28;
								num29 = num4;
								num30 = num2;
								num31 = time;
								obj38 = obj22;
								_Canon5 = _Canon3;
								obj39 = obj21;
								obj40 = obj20;
								_Canon2 = _Canon;
								obj41 = obj10;
								num32 = num13;
								num10 = num9;
								obj16 = obj5;
								num15 = num;
								dictionary2 = dictionary;
								obj17 = obj9;
								intPtr = num8;
								num33 = num7;
								num3 = (float)vector;
								obj18 = null;
								obj42 = obj4;
								camera2 = camera;
								if (!flag30)
								{
									// not recovered: Unmanaged memory load: [v412 @ stack_-78_v10 (System.__Canon)+20]
									obj6 = (_0024YypZth)0;
									// not recovered: Unmanaged memory load: [v412 @ stack_-78_v10 (System.__Canon)+20]
									_0024CLWpzp(vector, (_0024YypZth)0);
									// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+48]
									bool flag31 = (nint)0 == 0;
									num18 = num4;
									num19 = num2;
									num20 = time;
									num3 = (float)vector;
									if (flag31)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v1183 @ X0_v63 (UnityEngine.Object)+48]
									Vector3 position4 = ((Transform)0).position;
									bool flag32 = value == null;
									num18 = num4;
									num19 = num2;
									num20 = time;
									num3 = (float)vector;
									obj6 = null;
									if (flag32)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v412 @ stack_-78_v10 (System.__Canon)+18]
									object obj43 = 0 & 0xFFFFFFFEL;
									bool flag33 = obj43 == null;
									obj35 = obj33;
									obj36 = obj31;
									obj37 = obj28;
									num29 = num4;
									num30 = num2;
									num31 = time;
									obj38 = obj22;
									_Canon5 = _Canon3;
									obj39 = obj21;
									obj40 = obj20;
									_Canon2 = _Canon;
									obj41 = obj10;
									num32 = num13;
									num10 = num9;
									obj16 = obj5;
									num15 = num;
									dictionary2 = dictionary;
									obj17 = obj9;
									intPtr = num8;
									num33 = num7;
									num3 = (float)vector;
									obj18 = null;
									obj42 = obj4;
									camera2 = camera;
									if (!flag33)
									{
										// not recovered: Unmanaged memory load: [v412 @ stack_-78_v10 (System.__Canon)+28]
										_0024CLWpzp(vector, (_0024YypZth)0);
										num3 = (float)vector;
										goto IL_1408;
									}
								}
								goto IL_151b;
								IL_0a7e:
								// not recovered: Method not found @186D9C8
								num7 = 0;
								goto IL_1759;
								IL_1759:
								// not recovered: Indirect call: [v1083 @ X0_v58] (should have been resolved before IL gen)
								if (System.Runtime.CompilerServices.Unsafe.As<Camera, UIntPtr>(ref camera) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj44))
								{
									return;
								}
								nint num34 = (nint)obj4;
								// not recovered: Unmanaged memory load: [v1100 @ X8_v29 (Il2CppClass<UnityEngine.Object>)+126]
								object obj45 = 0;
								// not recovered: Unmanaged memory load: [v1100 @ X8_v29 (Il2CppClass<UnityEngine.Object>)+126]
								if ((nint)0 == 0)
								{
									goto IL_0b5f;
								}
								// not recovered: Unmanaged memory load: [v1100 @ X8_v29 (Il2CppClass<UnityEngine.Object>)+90]
								int num35 = (int)((nint)0 + (nint)8);
								while (true)
								{
									// not recovered: Unmanaged memory load: [v1150 @ X10_v16 (System.Int32)-8]
									obj10 = 0;
									// not recovered: Unmanaged memory load: [v1150 @ X10_v16 (System.Int32)-8]
									if (0 == (nint)obj21)
									{
										break;
									}
									obj45--;
									num13 = num35 + 16;
									bool flag34 = (nint)obj45 != 1;
									num35 = num13;
									if (flag34)
									{
										continue;
									}
									goto IL_0b5f;
								}
								object obj46 = num34 + ((int*)num35)->m_value;
								object obj47 = obj46 + 304;
								num13 = num35;
								goto IL_17b6;
							}
						}
					}
				}
			}
		}
		goto IL_141c;
		IL_189f:
		bool flag35 = num14 == 0.0;
		object obj48 = !flag35;
		obj35 = obj33;
		obj36 = obj31;
		obj37 = obj28;
		num4 = num4;
		num29 = num18;
		num30 = num19;
		num31 = num20;
		obj38 = obj22;
		_Canon5 = _Canon3;
		obj39 = obj21;
		obj40 = obj20;
		obj41 = obj10;
		num32 = num13;
		num10 = num14;
		dictionary2 = dictionary;
		intPtr = num8;
		num33 = num7;
		obj42 = obj4;
		if (obj48 == null)
		{
			if ((nint)obj19 != 7)
			{
				bool flag36 = obj19 == null;
				object obj49 = !flag36;
				if (obj49 != null)
				{
					return;
				}
			}
			bool flag37 = _0024uUODvO == null;
			num4 = num4;
			_Canon = _Canon2;
			num9 = num14;
			obj5 = obj16;
			num = num15;
			obj9 = obj17;
			obj6 = obj18;
			camera = camera2;
			if (flag37)
			{
				goto IL_141c;
			}
			List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)_0024uUODvO).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD4E78]
			object obj50 = 0;
			float num36 = default;
			float num3;
			while (enumerator.MoveNext())
			{
				bool flag38 = _0024YpJxXB == null;
				num4 = num4;
				_Canon = (System.__Canon)num14;
				enumerator = (List<System.__Canon>.Enumerator)num36;
				num10 = 0.0;
				obj5 = obj16;
				num = num15;
				obj9 = 0;
				ex = (IndexOutOfRangeException)(&enumerator);
				num3 = num36;
				obj6 = null;
				camera = camera2;
				if (!flag38)
				{
					num7 = (int)obj50;
					bool flag39 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024YpJxXB).Remove((System.__Canon)num14);
					continue;
				}
				goto IL_1440;
			}
			// not recovered: Method not found @277284C
			_Canon = (System.__Canon)num14;
			enumerator = (List<System.__Canon>.Enumerator)num36;
			num9 = 0.0;
			obj5 = obj16;
			num = num15;
			obj9 = 0;
			ex = (IndexOutOfRangeException)(&enumerator);
			num2 = num6;
			time = num36;
			obj6 = null;
			camera = camera2;
			obj35 = obj33;
			obj36 = obj31;
			obj37 = obj28;
			num4 = num4;
			num29 = num18;
			num30 = num19;
			num31 = num20;
			obj38 = obj22;
			_Canon5 = _Canon3;
			obj39 = obj21;
			obj40 = obj20;
			_Canon2 = (System.__Canon)num14;
			enumerator = (List<System.__Canon>.Enumerator)num36;
			obj41 = obj10;
			num32 = num13;
			num10 = 0.0;
			dictionary2 = dictionary;
			obj17 = 0;
			ex = (IndexOutOfRangeException)(&enumerator);
			intPtr = num8;
			num33 = num7;
			num3 = num36;
			obj18 = null;
			ex2 = (IndexOutOfRangeException)(&enumerator);
			obj42 = obj4;
		}
		goto IL_150c;
		IL_1432:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_1440;
		IL_141c:
		NullReferenceException ex4 = new NullReferenceException();
		num10 = num9;
		goto IL_1432;
		IL_1440:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_144e;
		IL_150c:
		// not recovered: Method not found @186C100
		goto IL_151b;
		IL_187c:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_144e:
		ex2 = new IndexOutOfRangeException();
		obj35 = obj33;
		obj36 = obj31;
		obj37 = obj28;
		num29 = num18;
		num30 = num19;
		num31 = num20;
		obj38 = obj22;
		_Canon5 = _Canon3;
		obj39 = obj21;
		obj40 = obj20;
		_Canon2 = _Canon;
		obj41 = obj10;
		num32 = num13;
		obj16 = obj5;
		num15 = num;
		dictionary2 = dictionary;
		obj17 = obj9;
		intPtr = num8;
		num33 = num7;
		obj18 = obj6;
		obj42 = obj4;
		camera2 = camera;
		goto IL_150c;
		IL_151b:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		object obj51;
		IndexOutOfRangeException ex7;
		if ((nint)obj18 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj51 = obj17;
			num10 = 1.0;
		}
		else
		{
			bool flag40 = (nint)obj18 != 1;
			ex7 = ex6;
			if (flag40)
			{
				goto IL_187c;
			}
			// not recovered: Method not found @3AE3D70
			object obj52 = default;
			obj51 = obj52;
			// not recovered: Method not found @3AE3D80
			obj17 = obj52;
		}
		// not recovered: Method not found @27AFA94
		bool flag41 = obj51 == null;
		object obj53 = !flag41;
		if (obj53 == null)
		{
			obj33 = obj35;
			obj31 = obj36;
			obj28 = obj37;
			num18 = num29;
			num19 = num30;
			num20 = num31;
			obj22 = obj38;
			_Canon3 = _Canon5;
			obj21 = obj39;
			obj20 = obj40;
			obj10 = obj41;
			num13 = num32;
			num14 = num10;
			dictionary = dictionary2;
			num8 = intPtr;
			num7 = num33;
			obj18 = null;
			ex2 = ex;
			obj19 = 0;
			obj4 = obj42;
			goto IL_189f;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		ex7 = (IndexOutOfRangeException)(object)ex8;
		obj18 = null;
		goto IL_187c;
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x193BD9C", Offset = "0x1937D9C", Length = "0x424")]
	private void _0024CLWpzp(Vector3 _1, _0024YypZth _2)
	{
		float time = Time.time;
		if (_2 != null)
		{
			float num = time - _2._0024VhTJQx;
			float time2 = Time.time;
			bool flag = num < 0f;
			object obj = !flag;
			bool flag2 = num == 0f;
			_2._0024VhTJQx = time2;
			object obj2 = ~obj;
			object obj3 = obj2 | flag2;
			float num2 = 0f;
			object obj4 = 0;
			object obj6 = default;
			object obj5 = obj6;
			object obj8 = default;
			object obj7 = obj8;
			float num3 = default;
			if (obj3 == null)
			{
				// not recovered: Unmanaged memory load: [A1DE08]
				bool flag3 = num > 0f;
				num2 = 0f;
				obj4 = 0;
				obj5 = obj6;
				obj7 = obj8;
				if (!flag3)
				{
					num3 = (float)_1 - (float)_2._0024tQSdSv;
					// not recovered: Unmanaged memory load: [_2 @ X1 (HandTapSounds+$YypZth)+14]
					object obj9 = obj6 - 0;
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [_2 @ X1 (HandTapSounds+$YypZth)+18]
					object obj11 = obj8 - 0;
					obj4 = obj10;
					float num4 = num3 * num3;
					object obj12 = obj9 * obj9;
					object obj13 = obj11 * obj11;
					float num5 = num4 + (float)obj12;
					float num6 = num5 + (float)obj13;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					num2 = num6 / num;
					obj5 = obj6;
					obj7 = obj8;
				}
			}
			_2._0024tQSdSv = _1;
			// not recovered: Unmanaged memory load: [A1DE08]
			bool flag4 = num > 0f;
			float num7 = 0f;
			if (!flag4)
			{
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				float num8 = num * -10f;
				// not recovered: Method not found @3AE3DA0
				float num9 = num8 * _2._0024uXIFMp;
				float num10 = num3 - num9;
				bool flag5 = num10 < 0f;
				bool flag6 = num10 == 0f;
				object obj14 = num3 ^ num9;
				object obj15 = num3 ^ num10;
				object obj16 = obj14 & obj15;
				bool flag7 = (nint)obj16 < 0;
				bool flag8 = flag5 == flag7;
				object obj17 = !flag6;
				object obj18 = flag8 & obj17;
				object obj19 = ~obj18;
				num7 = ((obj19 != null) ? num9 : num3);
			}
			_2._0024uXIFMp = num7;
			int num11 = Physics.OverlapSphereNonAlloc(_1, peerReach, _0024SUcMTm, 1, QueryTriggerInteraction.Ignore);
			UnityEngine.Object obj22;
			if (num11 >= 1)
			{
				object obj20 = 0;
				object obj21 = 0;
				obj22 = null;
				while (true)
				{
					bool flag9 = obj20 == null;
					object obj23 = !flag9;
					if (obj23 == null)
					{
						obj20 = 1;
					}
					bool flag10 = obj22;
					bool flag11 = !flag10;
					object obj24 = !flag11;
					if (obj24 != null)
					{
						break;
					}
					Collider[] array = _0024SUcMTm;
					if (_0024SUcMTm != null)
					{
						bool flag12 = (nint)obj21 < array.Length;
						object obj25 = !flag12;
						if (obj25 != null)
						{
							goto IL_0712;
						}
						object obj26 = (object)_0024SUcMTm + obj21;
						// not recovered: Unmanaged memory load: [v198 @ X8_v16+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v198 @ X8_v16+20]
							Rigidbody attachedRigidbody = ((Collider)0).attachedRigidbody;
							bool flag13 = attachedRigidbody;
							bool flag14 = !flag13;
							object obj27 = !flag14;
							if (obj27 == null)
							{
								Collider[] array2 = _0024SUcMTm;
								if (_0024SUcMTm == null)
								{
									goto IL_0704;
								}
								bool flag15 = (nint)obj21 < array2.Length;
								object obj28 = !flag15;
								if (obj28 != null)
								{
									goto IL_0712;
								}
								object obj29 = (object)_0024SUcMTm + obj21;
								// not recovered: Unmanaged memory load: [v672 @ X8_v19+20]
								obj22 = (UnityEngine.Object)0;
							}
							obj21++;
							if (num11 == (nint)obj21)
							{
								if (num11 > 0)
								{
								}
								break;
							}
							continue;
						}
					}
					goto IL_0704;
				}
			}
			else
			{
				obj22 = null;
			}
			bool flag16 = obj22;
			if (!flag16 || ~(_2._0024dOzMMq ? 1u : 0u) == 0)
			{
				_2._0024dOzMMq = flag16;
				return;
			}
			_2._0024dOzMMq = flag16;
			// not recovered: Unmanaged memory load: [A1DE08]
			if (num > 0f || _2._0024uXIFMp < peerTapSpeed)
			{
				return;
			}
			float time3 = Time.time;
			float num12 = time3 - _2._0024jpRXfD;
			// not recovered: Unmanaged memory load: [A1DD3C]
			if (num12 < 0f)
			{
				return;
			}
			float time4 = Time.time;
			_2._0024jpRXfD = time4;
			Feel _3 = _0024bqWrbD(_1, 1, _3: true);
			AudioClip audioClip = _0024GinKPI(_3, out var _4);
			if (!audioClip)
			{
				return;
			}
			AudioSource audioSource = _0024IhoVJJ();
			if ((object)audioSource != null)
			{
				Transform transform = audioSource.transform;
				if ((object)transform != null)
				{
					transform.position = _1;
					float minInclusive = 0f - pitchVariation;
					float num13 = UnityEngine.Random.Range(minInclusive, pitchVariation);
					float pitch = num13 + 1f;
					audioSource.pitch = pitch;
					bool flag17 = softTapSpeed == hardTapSpeed;
					double num14 = 0.0;
					if (!flag17)
					{
						float num15 = _2._0024uXIFMp - softTapSpeed;
						float num16 = hardTapSpeed - softTapSpeed;
						double num17 = (double)num15 / (double)num16;
						bool flag18 = num17 < 0.0;
						num14 = 0.0;
						if (!flag18)
						{
							bool flag19 = num17 > 1.0;
							num14 = 1.0;
							if (!flag19)
							{
								num14 = num17;
							}
						}
					}
					float num18 = hardTap - softTap;
					float num19 = _4 * peerVolume;
					double num20 = (double)num18 * num14;
					double num21 = (double)softTap + num20;
					float volumeScale = num19 * (float)num21;
					audioSource.PlayOneShot(audioClip, volumeScale);
					return;
				}
			}
		}
		goto IL_0704;
		IL_0712:
		throw new IndexOutOfRangeException();
		IL_0704:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0712;
	}

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x193C784", Offset = "0x1938784", Length = "0x1E0")]
	private AudioSource _0024IhoVJJ()
	{
		AudioSource[] array = _0024oFommr;
		if (_0024oFommr != null)
		{
			object obj = _0024FMPHtS + 1;
			object obj2 = obj / array.Length;
			object obj3 = obj2 * array.Length;
			int num = (_0024FMPHtS = obj - obj3);
			bool flag = num < array.Length;
			object obj4 = !flag;
			if (obj4 != null)
			{
				goto IL_02d9;
			}
			object obj5 = _0024oFommr + num;
			// not recovered: Unmanaged memory load: [v114 @ X8_v6+20]
			if ((bool)(UnityEngine.Object)0)
			{
				AudioSource[] array2 = _0024oFommr;
				if (_0024oFommr != null)
				{
					bool flag2 = _0024FMPHtS < array2.Length;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						object obj7 = _0024oFommr + _0024FMPHtS;
						// not recovered: Unmanaged memory load: [v211 @ X8_v19+20]
						return (AudioSource)0;
					}
					goto IL_02d9;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj8 = 0;
				object obj9 = default;
				GameObject gameObject = new GameObject((string)obj9);
				// not recovered: Unmanaged memory load: [3CD4ED0]
				obj9 = 0;
				if ((object)gameObject != null)
				{
					// not recovered: Unmanaged memory load: [3CD4888]
					object obj10 = 0;
					// not recovered: Method not found @1E8AC94
					AudioSource audioSource = default;
					if ((object)audioSource != null)
					{
						audioSource.playOnAwake = false;
						Loudness._0024bXEbpR(audioSource);
						audioSource.spatialBlend = 1f;
						audioSource.rolloffMode = AudioRolloffMode.Linear;
						audioSource.minDistance = 1.5f;
						audioSource.maxDistance = peerRange;
						audioSource.dopplerLevel = 0f;
						AudioSource[] array3 = _0024oFommr;
						if (_0024oFommr != null)
						{
							bool flag3 = _0024FMPHtS < array3.Length;
							object obj11 = !flag3;
							if (obj11 == null)
							{
								object obj12 = _0024oFommr + _0024FMPHtS;
								object obj13 = obj12 + 32;
								obj13 = audioSource;
								// not recovered: Method not found @1833880
								return audioSource;
							}
							goto IL_02d9;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02d9;
		IL_02d9:
		return (AudioSource)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x193C964", Offset = "0x1938964", Length = "0x48")]
	private float _0024bLpSOb(float _1)
	{
		bool flag = softTapSpeed == hardTapSpeed;
		double num = 0.0;
		if (!flag)
		{
			float num2 = _1 - softTapSpeed;
			float num3 = hardTapSpeed - softTapSpeed;
			float num4 = num2 / num3;
			bool flag2 = num4 < 0f;
			num = 0.0;
			if (!flag2)
			{
				bool flag3 = (double)num4 > 1.0;
				num = 1.0;
				if (!flag3)
				{
					num = num4;
				}
			}
		}
		float num5 = hardTap - softTap;
		float num6 = num5 * (float)num;
		return softTap + num6;
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x193B488", Offset = "0x1937488", Length = "0x1A4")]
	private void _0024sZxrVT(bool _1, _0024AtAoBZ _2)
	{
		float deltaTime = Time.deltaTime;
		Vector3 position = _2._0024iyNxQo.position;
		float num = deltaTime - (float)_2._0024jjHKCa;
		// not recovered: Unmanaged memory load: [_2 @ X2 (HandTapSounds+$AtAoBZ)+38]
		object obj2 = default;
		object obj = obj2 - 0;
		// not recovered: Unmanaged memory load: [_2 @ X2 (HandTapSounds+$AtAoBZ)+3C]
		object obj4 = default;
		object obj3 = obj4 - 0;
		float num2 = num * num;
		object obj5 = obj * obj;
		object obj6 = obj3 * obj3;
		float num3 = num2 + (float)obj5;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		float num4 = num3 + (float)obj6;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num5 = num4 / deltaTime;
		Vector3 position2 = _2._0024iyNxQo.position;
		_2._0024jjHKCa = (Vector3)num4;
		// not recovered: Unmanaged memory load: [A1DF14]
		_ = 0;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num6 = deltaTime * -14f;
		// not recovered: Method not found @3AE3DA0
		float num7 = num6 * _2._0024sWkvlz;
		float num8 = num5 - num7;
		bool flag = num8 < 0f;
		bool flag2 = num8 == 0f;
		object obj7 = num5 ^ num7;
		object obj8 = num5 ^ num8;
		object obj9 = obj7 & obj8;
		bool flag3 = (nint)obj9 < 0;
		bool flag4 = flag == flag3;
		object obj10 = !flag2;
		object obj11 = flag4 & obj10;
		object obj12 = ~obj11;
		if (obj12 == null)
		{
			num7 = num5;
		}
		_2._0024sWkvlz = num7;
		if (_1)
		{
			_2._0024lYtFlL = 0f;
			if (~(_2._0024pauImA ? 1u : 0u) == 0)
			{
				float time = Time.time;
				float num9 = time - _2._0024odvgcx;
				if (num9 > minTimeBetweenTaps)
				{
					_0024pCheiJ(_2);
					float time2 = Time.time;
					_2._0024pauImA = false;
					_2._0024odvgcx = time2;
				}
			}
		}
		else
		{
			float deltaTime2 = Time.deltaTime;
			if (!((_2._0024lYtFlL += deltaTime2) < liftTimeToRearm))
			{
				_2._0024pauImA = true;
			}
		}
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x193C1C0", Offset = "0x19381C0", Length = "0x490")]
	private unsafe Feel _0024bqWrbD(Vector3 _1, int _2, bool _3)
	{
		// not recovered: Unmanaged memory load: [3CD4EC0]
		object obj = 0;
		float num = surfaceCheckRadius;
		float maxDistance = surfaceCheckRadius + surfaceCheckRadius;
		Vector3 vector = (Vector3)2139095039;
		object obj2 = 0;
		object obj3 = 0;
		object obj4 = 0;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		Vector3 vector4 = (Vector3)0;
		bool flag = _3;
		object obj5 = 0;
		object obj6 = 0;
		Vector3 vector5 = default;
		RaycastHit raycastHit = default;
		RaycastHit raycastHit2 = default;
		object obj23 = default;
		object obj24 = default;
		object obj33 = default;
		float num3 = default;
		while (true)
		{
			object obj7 = obj;
			bool flag2 = obj2 == null;
			object obj8 = !flag2;
			if (obj8 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v192 @ X0_v90+98]
			object obj9 = 0;
			object obj10 = obj9;
			QueryTriggerInteraction queryTriggerInteraction;
			Vector3 vector6;
			if (obj9 != null)
			{
				object obj11 = obj4;
				// not recovered: Unmanaged memory load: [v196 @ X8_v7+18]
				if ((nint)obj11 < 0)
				{
					object obj12 = obj4;
					// not recovered: Unmanaged memory load: [v196 @ X8_v7+18]
					bool flag3 = (nint)obj12 < 0;
					object obj13 = !flag3;
					if (obj13 != null)
					{
						break;
					}
					object obj14 = obj9 + obj3;
					bool flag4 = obj6 == null;
					object obj15 = !flag4;
					if (obj15 == null)
					{
						obj6 = 1;
					}
					// not recovered: Unmanaged memory load: [v375 @ X8_v37+20]
					bool flag5 = Physics.Raycast(_1, (Vector3)0, out var hitInfo, maxDistance, _2, QueryTriggerInteraction.Ignore);
					bool flag6 = !flag5;
					queryTriggerInteraction = QueryTriggerInteraction.Ignore;
					if (flag6)
					{
						goto IL_026b;
					}
					bool flag7 = !_3;
					object obj16 = obj5;
					if (!flag7)
					{
						Rigidbody rigidbody = hitInfo.rigidbody;
						bool flag8 = obj5 == null;
						object obj17 = !flag8;
						if (obj17 == null)
						{
							obj5 = 1;
						}
						bool flag9 = rigidbody;
						bool flag10 = !flag9;
						object obj18 = !flag10;
						obj16 = obj5;
						queryTriggerInteraction = QueryTriggerInteraction.Ignore;
						if (obj18 != null)
						{
							goto IL_026b;
						}
					}
					Collider collider = hitInfo.collider;
					if ((object)collider != null)
					{
						Transform transform = collider.transform;
						if ((object)this != null)
						{
							Transform transform2 = base.transform;
							if ((object)transform2 != null)
							{
								Transform root = transform2.root;
								if ((object)transform != null)
								{
									bool flag11 = transform.IsChildOf(root);
									bool flag12 = !flag11;
									object obj19 = !flag12;
									queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
									obj5 = obj16;
									if (obj19 == null)
									{
										bool flag13 = vector5 >= vector;
										queryTriggerInteraction = QueryTriggerInteraction.UseGlobal;
										obj5 = obj16;
										if (!flag13)
										{
											vector6 = (Vector3)0;
											vector2 = (Vector3)0;
											num = (float)hitInfo;
											vector4 = vector5;
											flag = false;
											obj5 = obj16;
											goto IL_0745;
										}
									}
									goto IL_026b;
								}
							}
						}
					}
				}
				else
				{
					Collider collider2 = raycastHit.collider;
					bool flag14 = obj5 == null;
					object obj20 = !flag14;
					if (obj20 == null)
					{
						obj5 = 1;
					}
					if ((bool)collider2)
					{
						Collider collider3 = raycastHit2.collider;
						if ((object)collider3 != null)
						{
							// not recovered: Unmanaged memory load: [3CD4EB8]
							object obj21 = 0;
							// not recovered: Method not found @1E45D68
							object obj22 = this + 208;
							obj22 = obj23;
							// not recovered: Method not found @1833880
							return _0024vVOYcM._0024hLRzML((RaycastHit)(&obj24));
						}
					}
					else
					{
						bool flag15 = obj6 == null;
						object obj25 = !flag15;
						if (obj25 == null)
						{
						}
						int num2 = Physics.OverlapSphereNonAlloc(_1, surfaceCheckRadius, _0024SUcMTm, _2, QueryTriggerInteraction.Ignore);
						object obj26 = this + 208;
						obj26 = 0;
						// not recovered: Method not found @1833880
						if (num2 < 1)
						{
							goto IL_059d;
						}
						object obj27 = 0;
						while (true)
						{
							Collider[] array = _0024SUcMTm;
							if (_0024SUcMTm == null)
							{
								break;
							}
							bool flag16 = (nint)obj27 < array.Length;
							object obj28 = !flag16;
							if (obj28 != null)
							{
								goto end_IL_0820;
							}
							object obj29 = (object)_0024SUcMTm + obj27;
							// not recovered: Unmanaged memory load: [v325 @ X8_v16+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v325 @ X8_v16+20]
							Transform transform3 = ((Component)0).transform;
							Transform transform4 = base.transform;
							if ((object)transform4 == null)
							{
								break;
							}
							Transform root2 = transform4.root;
							if ((object)transform3 == null)
							{
								break;
							}
							bool flag17 = transform3.IsChildOf(root2);
							bool flag18 = !flag17;
							object obj30 = !flag18;
							if (obj30 == null)
							{
								if (_3)
								{
									// not recovered: Unmanaged memory load: [v325 @ X8_v16+20]
									Rigidbody attachedRigidbody = ((Collider)0).attachedRigidbody;
									bool flag19 = obj5 == null;
									object obj31 = !flag19;
									if (obj31 == null)
									{
										obj5 = 1;
									}
									if ((bool)attachedRigidbody)
									{
										goto IL_0570;
									}
								}
								// not recovered: Unmanaged memory load: [3CD4EB8]
								object obj32 = 0;
								// not recovered: Method not found @1E45D68
								obj26 = obj33;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v325 @ X8_v16+20]
								return _0024vVOYcM._0024viGKRG((Collider)0);
							}
							goto IL_0570;
							IL_0570:
							obj27++;
							if (num2 != (nint)obj27)
							{
								continue;
							}
							goto IL_059d;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
			IL_059d:
			return Feel.Grass;
			IL_026b:
			// not recovered: Unmanaged memory load: [v375 @ X8_v37+20]
			vector6 = (Vector3)0;
			vector2 = vector3;
			num = num3;
			vector4 = vector;
			flag = (byte)queryTriggerInteraction != 0;
			goto IL_0745;
			IL_0745:
			obj4++;
			obj3 += 12;
			vector = vector4;
			continue;
			end_IL_0820:
			break;
		}
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Feel)ex2;
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x193CB3C", Offset = "0x1938B3C", Length = "0x88")]
	private void _0024qIKhyp(_0024AtAoBZ _1, float _2)
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(_1._0024gdjjzY);
		InputDevice inputDevice = default;
		if (!inputDevice.isValid)
		{
			return;
		}
		float num = hapticStrength * _2;
		bool flag = num < 0f;
		float amplitude = 0f;
		if (!flag)
		{
			bool flag2 = !((double)num > 1.0);
			amplitude = num;
			if (!flag2)
			{
				amplitude = 1f;
			}
		}
		bool flag3 = inputDevice.SendHapticImpulse(0u, amplitude, hapticDuration);
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x193C9AC", Offset = "0x19389AC", Length = "0x190")]
	private void _0024pCheiJ(_0024AtAoBZ _1)
	{
		Vector3 position = _1._0024iyNxQo.position;
		Vector3 _2 = default;
		Feel feel = _0024bqWrbD(_2, -1, _3: false);
		bool flag = softTapSpeed == hardTapSpeed;
		double num = 0.0;
		if (!flag)
		{
			float num2 = _1._0024sWkvlz - softTapSpeed;
			float num3 = hardTapSpeed - softTapSpeed;
			double num4 = (double)num2 / (double)num3;
			bool flag2 = num4 < 0.0;
			num = 0.0;
			if (!flag2)
			{
				bool flag3 = num4 > 1.0;
				num = 1.0;
				if (!flag3)
				{
					num = num4;
				}
			}
		}
		float num5 = hardTap - softTap;
		object obj = feel | Feel.Cloth;
		double num6 = (double)num5 * num;
		double num7 = (double)softTap + num6;
		double num8 = (((nint)obj != 3) ? 1.0 : ((double)hardSurfaceHaptics));
		float _3 = (float)num7 * (float)num8;
		_0024qIKhyp(_1, _3);
		AudioClip audioClip = _0024GinKPI(feel, out var _4);
		if ((bool)audioClip)
		{
			float minInclusive = 0f - pitchVariation;
			float num9 = UnityEngine.Random.Range(minInclusive, pitchVariation);
			float pitch = num9 + 1f;
			_1._0024NEPPsh.pitch = pitch;
			float volumeScale = (float)num7 * _4;
			_1._0024NEPPsh.PlayOneShot(audioClip, volumeScale);
		}
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x193C650", Offset = "0x1938650", Length = "0x134")]
	private AudioClip _0024GinKPI(Feel _1, out float _2)
	{
		bool flag = _1 == Feel.Concrete;
		AudioClip[] array = tapClips;
		_2.m_value = volume;
		object obj;
		object obj2;
		if (!flag)
		{
			if (_1 != Feel.Cloth)
			{
				if (_1 != Feel.Wood)
				{
					goto IL_0093;
				}
				obj = this + 48;
				obj2 = this + 72;
			}
			else
			{
				obj = this + 56;
				obj2 = this + 76;
			}
		}
		else
		{
			obj = this + 64;
			obj2 = this + 80;
		}
		array = (AudioClip[])obj;
		float value = volume * (float)obj2;
		_2.m_value = value;
		goto IL_0093;
		IL_0093:
		if ((bool)_0024nEdceE)
		{
			TapSurface tapSurface = _0024nEdceE;
			if ((object)_0024nEdceE == null)
			{
				NullReferenceException ex = new NullReferenceException();
				goto IL_021e;
			}
			AudioClip[] array2 = tapSurface.tapClips;
			if (tapSurface.tapClips != null && array2.Length != 0)
			{
				float value2 = volume * tapSurface.volume;
				_2.m_value = value2;
				array = tapSurface.tapClips;
				goto IL_0188;
			}
		}
		if (array != null)
		{
			goto IL_0188;
		}
		goto IL_0206;
		IL_021e:
		return (AudioClip)(object)new IndexOutOfRangeException();
		IL_0188:
		if (array.Length == 0)
		{
			goto IL_0206;
		}
		int num = UnityEngine.Random.Range(0, array.Length);
		bool flag2 = num < array.Length;
		object obj3 = !flag2;
		if (obj3 == null)
		{
			object obj4 = array + num;
			// not recovered: Unmanaged memory load: [v203 @ X8_v11+20]
			return (AudioClip)0;
		}
		goto IL_021e;
		IL_0206:
		return null;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x193CBC4", Offset = "0x1938BC4", Length = "0x180")]
	public HandTapSounds()
	{
		// not recovered: Unmanaged memory load: [3CD4ED8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4EE8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4EF8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4F00]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [A1E960]
		woodVolume = 0f;
		// not recovered: Unmanaged memory load: [A20330]
		pitchVariation = 0f;
		// not recovered: Unmanaged memory load: [A1FB60]
		surfaceCheckRadius = 0f;
		// not recovered: Unmanaged memory load: [A1FB70]
		softTapSpeed = 0f;
		// not recovered: Unmanaged memory load: [A21500]
		peerRange = 0f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = this + 152;
		obj5 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = this + 160;
		obj6 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = this + 168;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj9 = this + 200;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x193CD44", Offset = "0x1938D44", Length = "0x148")]
	static HandTapSounds()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
			bool flag = (nint)0 == 1;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v99 @ X10_v3+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v100 @ X10_v4+24]
			_ = 0;
			// not recovered: Unmanaged memory load: [v100 @ X10_v4+2C]
			_ = 0;
			if (!flag)
			{
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
				bool flag2 = (nint)0 < (nint)2;
				object obj6 = !flag2;
				// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
				object obj7 = -2;
				bool flag3 = obj7 == null;
				// not recovered: Unmanaged memory load: [v149 @ X10_v5+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v113 @ X10_v6+48]
				_ = 0;
				// not recovered: Unmanaged memory load: [v113 @ X10_v6+50]
				_ = 0;
				object obj9 = ~obj6;
				object obj10 = obj9 | flag3;
				if (obj10 == null)
				{
					object obj11 = obj2;
					// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
					bool flag4 = (nint)0 == 3;
					// not recovered: Unmanaged memory load: [v180 @ X10_v7+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v114 @ X10_v8+54]
					_ = 0;
					// not recovered: Unmanaged memory load: [v114 @ X10_v8+5C]
					_ = 0;
					if (!flag4)
					{
						object obj13 = obj2;
						// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
						bool flag5 = (nint)0 < (nint)4;
						object obj14 = !flag5;
						// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
						object obj15 = -4;
						bool flag6 = obj15 == null;
						// not recovered: Unmanaged memory load: [v182 @ X10_v9+98]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [v115 @ X10_v10+30]
						_ = 0;
						// not recovered: Unmanaged memory load: [v115 @ X10_v10+38]
						_ = 0;
						object obj17 = ~obj14;
						object obj18 = obj17 | flag6;
						if (obj18 == null)
						{
							object obj19 = obj2;
							// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
							bool flag7 = (nint)0 == 5;
							// not recovered: Unmanaged memory load: [v185 @ X10_v11+98]
							object obj20 = 0;
							// not recovered: Unmanaged memory load: [v116 @ X10_v12+3C]
							_ = 0;
							// not recovered: Unmanaged memory load: [v116 @ X10_v12+44]
							_ = 0;
							if (!flag7)
							{
								object obj21 = obj2;
								// not recovered: Unmanaged memory load: [v187 @ X8_v7+98]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [3CD4EC0]
								object obj23 = 0;
								// not recovered: Unmanaged memory load: [v188 @ X8_v8+18]
								_ = 0;
								// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
								_ = 0;
								object obj24 = obj23;
								// not recovered: Unmanaged memory load: [v191 @ X9_v3+98]
								object obj25 = 0;
								object obj26 = default;
								obj25 = obj26;
								object obj27 = obj23;
								// not recovered: Method not found @1833880
								return;
							}
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
