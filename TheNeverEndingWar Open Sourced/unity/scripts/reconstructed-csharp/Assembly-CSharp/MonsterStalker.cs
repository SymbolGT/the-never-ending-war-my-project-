using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

[Token(Token = "0x2000027")]
public class MonsterStalker : MonoBehaviour
{
	[Token(Token = "0x200002B")]
	public class _0024I
	{
	}

	[Token(Token = "0x200002C")]
	public class _0024j
	{
	}

	[Token(Token = "0x200002D")]
	public class _0024i
	{
	}

	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x20")]
	public Transform head;

	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x28")]
	public Transform model;

	[Token(Token = "0x4000238")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip psstClip;

	[Token(Token = "0x4000239")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip screamClip;

	[Token(Token = "0x400023A")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip stareClip;

	[Range(0f, 1f)]
	[Token(Token = "0x400023B")]
	[FieldOffset(Offset = "0x48")]
	public float stareVolume = 0.7f;

	[Token(Token = "0x400023C")]
	[FieldOffset(Offset = "0x50")]
	public Material flashMaterial;

	[Token(Token = "0x400023D")]
	[FieldOffset(Offset = "0x58")]
	public Material vignetteMaterial;

	[Token(Token = "0x400023E")]
	[FieldOffset(Offset = "0x60")]
	public float spawnMinDistance;

	[Token(Token = "0x400023F")]
	[FieldOffset(Offset = "0x64")]
	public float spawnMaxDistance;

	[Token(Token = "0x4000240")]
	[FieldOffset(Offset = "0x68")]
	public Vector2 respawnDelay;

	[Token(Token = "0x4000241")]
	[FieldOffset(Offset = "0x70")]
	public Vector2 firstSpawnDelay;

	[Range(0f, 1f)]
	[Token(Token = "0x4000242")]
	[FieldOffset(Offset = "0x78")]
	public float spawnChance;

	[Token(Token = "0x4000243")]
	[FieldOffset(Offset = "0x7C")]
	public float retryDelay;

	[Token(Token = "0x4000244")]
	[FieldOffset(Offset = "0x80")]
	public float psstInterval;

	[Token(Token = "0x4000245")]
	[FieldOffset(Offset = "0x84")]
	public float giveUpTime;

	[Token(Token = "0x4000246")]
	[FieldOffset(Offset = "0x88")]
	public float lookAngle;

	[Token(Token = "0x4000247")]
	[FieldOffset(Offset = "0x8C")]
	public LayerMask groundLayers;

	[Token(Token = "0x4000248")]
	[FieldOffset(Offset = "0x90")]
	public Vector3 areaCenter;

	[Token(Token = "0x4000249")]
	[FieldOffset(Offset = "0x9C")]
	public Vector2 areaSize;

	[Token(Token = "0x400024A")]
	[FieldOffset(Offset = "0xA8")]
	public Transform rareArea;

	[Token(Token = "0x400024B")]
	[FieldOffset(Offset = "0xB0")]
	public Transform[] otherRareAreas;

	[Range(0f, 1f)]
	[Token(Token = "0x400024C")]
	[FieldOffset(Offset = "0xB8")]
	public float rareAreaChance;

	[Token(Token = "0x400024D")]
	[FieldOffset(Offset = "0xBC")]
	public float navSampleRadius;

	[Token(Token = "0x400024E")]
	[FieldOffset(Offset = "0xC0")]
	public float eyeHeight;

	[Token(Token = "0x400024F")]
	[FieldOffset(Offset = "0xC4")]
	public float silenceDelay;

	[Token(Token = "0x4000250")]
	[FieldOffset(Offset = "0xC8")]
	public float silenceFadeTime;

	[Token(Token = "0x4000251")]
	[FieldOffset(Offset = "0xCC")]
	public float soundReturnTime;

	[Token(Token = "0x4000252")]
	[FieldOffset(Offset = "0xD0")]
	public float chargeTime;

	[Token(Token = "0x4000253")]
	[FieldOffset(Offset = "0xD4")]
	public float faceDistance;

	[Token(Token = "0x4000254")]
	[FieldOffset(Offset = "0xD8")]
	public float twitchAngle;

	[Token(Token = "0x4000255")]
	[FieldOffset(Offset = "0xDC")]
	public float twitchSpeed;

	[Range(0f, 2f)]
	[Token(Token = "0x4000256")]
	[FieldOffset(Offset = "0xE0")]
	public float screamVolume;

	[Token(Token = "0x4000257")]
	[FieldOffset(Offset = "0xE4")]
	public float flashHold;

	[Token(Token = "0x4000258")]
	[FieldOffset(Offset = "0xE8")]
	public float flashFade;

	[Token(Token = "0x4000259")]
	[FieldOffset(Offset = "0xEC")]
	public float muffleTime;

	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0xF0")]
	public float muffledCutoff;

	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0xF4")]
	public float vignetteBuildTime;

	[Range(0f, 1f)]
	[Token(Token = "0x400025C")]
	[FieldOffset(Offset = "0xF8")]
	public float vignetteMax;

	[Token(Token = "0x400025D")]
	[FieldOffset(Offset = "0xFC")]
	public float vignetteFadeOut;

	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0x100")]
	private Transform[] _0024iFndCq;

	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x108")]
	private Quaternion[] _0024ZjkLSd;

	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x110")]
	private AudioSource _0024RMFgac;

	[Token(Token = "0x4000261")]
	[FieldOffset(Offset = "0x118")]
	private AudioSource _0024cHbPZU;

	[Token(Token = "0x4000262")]
	[FieldOffset(Offset = "0x120")]
	private AudioSource _0024sVOzGM;

	[Token(Token = "0x4000263")]
	[FieldOffset(Offset = "0x128")]
	private float _0024HPLRVl;

	[Token(Token = "0x4000264")]
	[FieldOffset(Offset = "0x130")]
	private Renderer[] _0024vvgFqO;

	[Token(Token = "0x4000265")]
	[FieldOffset(Offset = "0x138")]
	private GameObject _0024wUupvt;

	[Token(Token = "0x4000266")]
	[FieldOffset(Offset = "0x140")]
	private Material _0024mRFGXG;

	[Token(Token = "0x4000267")]
	[FieldOffset(Offset = "0x148")]
	private GameObject _0024poKoKs;

	[Token(Token = "0x4000268")]
	[FieldOffset(Offset = "0x150")]
	private Material _0024iCaFUo;

	[Token(Token = "0x4000269")]
	[FieldOffset(Offset = "0x158")]
	private float _0024IjIKnw;

	[Token(Token = "0x400026A")]
	[FieldOffset(Offset = "0x160")]
	private AudioLowPassFilter _0024LHJIxW;

	[Token(Token = "0x400026B")]
	[FieldOffset(Offset = "0x168")]
	private bool _0024DfnXFu;

	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0x16C")]
	private float _0024nKayjP;

	[Token(Token = "0x400026D")]
	[FieldOffset(Offset = "0x170")]
	private float _0024sCPCHx;

	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0x178")]
	private NavMeshPath _0024KqNCMT;

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x19477AC", Offset = "0x19437AC", Length = "0x578")]
	private unsafe void Start()
	{
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		object obj2 = obj;
		UnityEngine.Object obj3 = (UnityEngine.Object)(this + 32);
		UnityEngine.Object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v55 @ X0_v2+DC]
		float num = 0f;
		bool flag = obj3;
		bool flag2 = !flag;
		object obj5 = !flag2;
		Transform transform;
		if (obj5 == null)
		{
			Camera main = Camera.main;
			if ((bool)main)
			{
				Camera main2 = Camera.main;
				bool flag3 = (object)main2 == null;
				transform = null;
				if (flag3)
				{
					goto IL_067b;
				}
				Transform transform2 = main2.transform;
				obj3 = transform2;
				// not recovered: Method not found @1833880
			}
		}
		obj4 = (UnityEngine.Object)(this + 40);
		bool flag4 = obj4;
		bool flag5 = !flag4;
		object obj6 = !flag5;
		transform = null;
		if (obj6 == null)
		{
			Transform transform3 = (model = base.transform);
			// not recovered: Method not found @1833880
			transform = transform3;
		}
		UnityEngine.Object obj7 = default;
		Transform[] bones = default;
		UnityEngine.Object obj8;
		if ((object)obj4 != null)
		{
			// not recovered: Unmanaged memory load: [3CD51E0]
			num = 0f;
			// not recovered: Method not found @1E45A58
			if ((bool)obj7)
			{
				bool flag6 = (object)obj7 == null;
				obj8 = obj7;
				transform = null;
				if (!flag6)
				{
					bones = ((SkinnedMeshRenderer)obj7).bones;
					goto IL_022c;
				}
			}
			else
			{
				bool flag7 = (object)obj4 == null;
				obj8 = obj7;
				transform = null;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [3CD51F8]
					object obj9 = 0;
					// not recovered: Method not found @1E46204
					goto IL_022c;
				}
			}
		}
		goto IL_067b;
		IL_067b:
		throw new NullReferenceException();
		IL_022c:
		_0024iFndCq = bones;
		object obj10 = this + 256;
		// not recovered: Method not found @1833880
		num = (float)_0024iFndCq;
		bool flag8 = _0024iFndCq == null;
		obj8 = obj7;
		transform = (Transform)(object)bones;
		if (!flag8)
		{
			// not recovered: Unmanaged memory load: [3CD4D30]
			object obj11 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Transform transform4 = default;
			_0024ZjkLSd = (Quaternion[])(object)transform4;
			object obj12 = this + 264;
			// not recovered: Method not found @1833880
			num = (float)_0024iFndCq;
			bool flag9 = _0024iFndCq == null;
			obj8 = obj7;
			transform = transform4;
			if (!flag9)
			{
				// not recovered: Unmanaged memory load: [3CD51F0]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [3CD50D8]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [3CD4D50]
				object obj16 = 0;
				object obj18 = default;
				object obj17 = obj18;
				object obj20 = default;
				object obj19 = obj20;
				object obj22 = default;
				object obj21 = obj22;
				double num3 = default;
				double num2 = num3;
				object obj23 = 4;
				object obj24 = 0;
				UnityEngine.Object obj25 = obj7;
				Transform transform5 = transform4;
				float num4 = (float)_0024iFndCq;
				Renderer[] array = default;
				Transform transform6 = default;
				Transform transform7 = default;
				Transform transform8 = default;
				UnityEngine.Object obj39 = default;
				AudioLowPassFilter audioLowPassFilter = default;
				Transform transform9 = default;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v381 @ X8_v21 (System.Single)+18]
					obj11 = 0;
					object obj26 = obj23 - 4;
					// not recovered: Unmanaged memory load: [v381 @ X8_v21 (System.Single)+18]
					bool flag10 = (nint)obj26 < 0;
					object obj27 = !flag10;
					// not recovered: Unmanaged memory load: [v381 @ X8_v21 (System.Single)+18]
					bool flag11 = (nint)obj26 >= 0;
					obj18 = obj17;
					obj20 = obj19;
					obj22 = obj21;
					num3 = num2;
					object obj28 = obj23;
					object obj29 = obj24;
					obj8 = obj25;
					transform = transform5;
					num = num4;
					if (!flag11)
					{
						// not recovered: Unmanaged memory load: [v381 @ X8_v21 (System.Single)+18]
						bool flag12 = (nint)obj26 < 0;
						obj27 = !flag12;
						if (obj27 == null)
						{
							obj8 = (UnityEngine.Object)(object)_0024ZjkLSd;
							// not recovered: Unmanaged memory load: [v381 @ X8_v21 (System.Single)+v222 @ X28_v5*8]
							if ((bool)(UnityEngine.Object)0)
							{
								num = (float)_0024iFndCq;
								bool flag13 = _0024iFndCq == null;
								obj18 = obj17;
								obj20 = obj19;
								obj22 = obj21;
								num3 = num2;
								obj28 = obj23;
								obj29 = obj24;
								transform = null;
								if (flag13)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+18]
								bool flag14 = (nint)obj26 < 0;
								obj27 = !flag14;
								if (obj27 != null)
								{
									goto IL_100e;
								}
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+v222 @ X28_v5*8]
								bool flag15 = (nint)0 == 0;
								obj18 = obj17;
								obj20 = obj19;
								obj22 = obj21;
								num3 = num2;
								obj28 = obj23;
								obj29 = obj24;
								transform = null;
								if (flag15)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+v222 @ X28_v5*8]
								Quaternion localRotation = ((Transform)0).localRotation;
								obj18 = obj17;
								obj20 = obj19;
								obj22 = obj21;
								num3 = num2;
								transform = null;
							}
							else
							{
								object obj30 = obj16;
								// not recovered: Unmanaged memory load: [v467 @ X8_v27+98]
								num = 0f;
								num3 = ((float*)(nint)num)->m_value;
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+4]
								obj22 = 0;
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+8]
								obj20 = 0;
								// not recovered: Unmanaged memory load: [v351 @ X8_v4 (System.Single)+C]
								obj18 = 0;
								transform = null;
							}
							bool flag16 = (object)obj8 == null;
							obj28 = obj23;
							obj29 = obj24;
							if (flag16)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v250 @ X22_v1 (UnityEngine.Object)+18]
							bool flag17 = (nint)obj26 < 0;
							obj27 = !flag17;
							if (obj27 == null)
							{
								object obj31 = (object)obj8 + obj24;
								obj28 = obj23 + 1;
								obj29 = obj24 + 16;
								num = (float)_0024iFndCq;
								bool flag18 = _0024iFndCq == null;
								object obj32 = !flag18;
								obj17 = obj18;
								obj19 = obj20;
								obj21 = obj22;
								num2 = num3;
								obj23 = obj28;
								obj24 = obj29;
								obj25 = obj8;
								transform5 = transform;
								num4 = (float)_0024iFndCq;
								if (obj32 == null)
								{
									break;
								}
								continue;
							}
						}
						goto IL_100e;
					}
					if ((object)obj4 == null)
					{
						break;
					}
					// not recovered: Method not found @1E46204
					_0024vvgFqO = array;
					object obj33 = this + 304;
					// not recovered: Method not found @1833880
					NavMeshPath navMeshPath = new NavMeshPath();
					object obj34 = this + 376;
					_0024KqNCMT = navMeshPath;
					// not recovered: Method not found @1833880
					GameObject gameObject = base.gameObject;
					bool flag19 = (object)gameObject == null;
					transform = null;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag19)
					{
						break;
					}
					// not recovered: Method not found @1E8AC94
					_0024RMFgac = (AudioSource)(object)transform6;
					object obj35 = this + 272;
					// not recovered: Method not found @1833880
					bool flag20 = (object)_0024RMFgac == null;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag20)
					{
						break;
					}
					_0024RMFgac.spatialBlend = 1f;
					bool flag21 = (object)_0024RMFgac == null;
					num3 = 1.0;
					transform = null;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag21)
					{
						break;
					}
					_0024RMFgac.rolloffMode = AudioRolloffMode.Linear;
					bool flag22 = (object)_0024RMFgac == null;
					object obj36 = 0;
					num3 = 1.0;
					transform = (Transform)1;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag22)
					{
						break;
					}
					_0024RMFgac.minDistance = 2f;
					bool flag23 = (object)_0024RMFgac == null;
					obj36 = 0;
					num3 = 2.0;
					transform = null;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag23)
					{
						break;
					}
					_0024RMFgac.maxDistance = 45f;
					bool flag24 = (object)_0024RMFgac == null;
					obj36 = 0;
					num3 = 1110704128.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag24)
					{
						break;
					}
					_0024RMFgac.playOnAwake = false;
					bool flag25 = (object)_0024RMFgac == null;
					obj36 = 0;
					num3 = 1110704128.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag25)
					{
						break;
					}
					_0024RMFgac.ignoreListenerVolume = true;
					bool flag26 = (object)obj3 == null;
					obj36 = 0;
					num3 = 1110704128.0;
					transform = (Transform)1;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag26)
					{
						break;
					}
					GameObject gameObject2 = ((Component)obj3).gameObject;
					bool flag27 = (object)gameObject2 == null;
					obj36 = 0;
					num3 = 1110704128.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag27)
					{
						break;
					}
					// not recovered: Method not found @1E8AC94
					_0024cHbPZU = (AudioSource)(object)transform7;
					object obj37 = this + 280;
					// not recovered: Method not found @1833880
					bool flag28 = (object)_0024cHbPZU == null;
					obj36 = 0;
					num3 = 1110704128.0;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag28)
					{
						break;
					}
					_0024cHbPZU.spatialBlend = 0f;
					bool flag29 = (object)_0024cHbPZU == null;
					obj36 = 0;
					num3 = 0.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag29)
					{
						break;
					}
					_0024cHbPZU.playOnAwake = false;
					bool flag30 = (object)_0024cHbPZU == null;
					obj36 = 0;
					num3 = 0.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag30)
					{
						break;
					}
					_0024cHbPZU.ignoreListenerVolume = true;
					bool flag31 = (object)obj3 == null;
					obj36 = 0;
					num3 = 0.0;
					transform = (Transform)1;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag31)
					{
						break;
					}
					GameObject gameObject3 = ((Component)obj3).gameObject;
					bool flag32 = (object)gameObject3 == null;
					obj36 = 0;
					num3 = 0.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag32)
					{
						break;
					}
					// not recovered: Method not found @1E8AC94
					_0024sVOzGM = (AudioSource)(object)transform8;
					object obj38 = this + 288;
					// not recovered: Method not found @1833880
					bool flag33 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag33)
					{
						break;
					}
					_0024sVOzGM.clip = stareClip;
					bool flag34 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag34)
					{
						break;
					}
					_0024sVOzGM.spatialBlend = 0f;
					bool flag35 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag35)
					{
						break;
					}
					_0024sVOzGM.loop = true;
					bool flag36 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					transform = (Transform)1;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag36)
					{
						break;
					}
					_0024sVOzGM.playOnAwake = false;
					bool flag37 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					transform = null;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag37)
					{
						break;
					}
					_0024sVOzGM.ignoreListenerVolume = true;
					bool flag38 = (object)_0024sVOzGM == null;
					obj36 = 0;
					num3 = 0.0;
					transform = (Transform)1;
					num = 1.1107041E+09f;
					obj4 = (UnityEngine.Object)(object)navMeshPath;
					if (flag38)
					{
						break;
					}
					_0024sVOzGM.volume = 0f;
					// not recovered: Unmanaged memory load: [3CD47D8]
					num = 0f;
					// not recovered: Method not found @1F3A69C
					if ((bool)obj39)
					{
						bool flag39 = (object)obj39 == null;
						obj36 = 0;
						num3 = 0.0;
						transform = null;
						obj3 = obj39;
						obj4 = (UnityEngine.Object)(object)navMeshPath;
						if (flag39)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD51E8]
						num = 0f;
						// not recovered: Method not found @1E45870
						_0024LHJIxW = audioLowPassFilter;
						object obj40 = this + 352;
						// not recovered: Method not found @1833880
						bool flag40 = _0024LHJIxW;
						bool flag41 = !flag40;
						object obj41 = !flag41;
						transform = null;
						if (obj41 == null)
						{
							GameObject gameObject4 = ((Component)obj39).gameObject;
							bool flag42 = (object)gameObject4 == null;
							obj36 = 0;
							num3 = 0.0;
							transform = null;
							obj3 = obj39;
							obj4 = (UnityEngine.Object)(object)navMeshPath;
							if (flag42)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [3CD5200]
							num = 0f;
							// not recovered: Method not found @1E8AC94
							_0024LHJIxW = (AudioLowPassFilter)(object)transform9;
							object obj42 = this + 352;
							// not recovered: Method not found @1833880
						}
						bool flag43 = (object)_0024LHJIxW == null;
						obj36 = 0;
						num3 = 0.0;
						obj3 = obj39;
						obj4 = (UnityEngine.Object)(object)navMeshPath;
						if (flag43)
						{
							break;
						}
						AudioLowPassFilter audioLowPassFilter2 = _0024LHJIxW;
						// not recovered: Unmanaged memory load: [A1D96C]
						audioLowPassFilter2.cutoffFrequency = 0f;
					}
					_0024mgCcIH();
					_0024uCNmnq();
					_0024PBlnvp(_1: false);
					IEnumerator routine = _0024xXbGZI();
					Coroutine coroutine = StartCoroutine(routine);
					return;
					IL_100e:
					throw new IndexOutOfRangeException();
				}
			}
		}
		goto IL_067b;
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1947D24", Offset = "0x1943D24", Length = "0x214")]
	private void _0024mgCcIH()
	{
		if ((bool)flashMaterial)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			_0024wUupvt = gameObject;
			object obj = this + 312;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj2 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj3 = default;
			UnityEngine.Object.Destroy(obj3);
			// not recovered: Unmanaged memory load: [3CD5208]
			object obj4 = 0;
			_0024wUupvt.name = (string)obj4;
			Transform transform = _0024wUupvt.transform;
			transform.SetParent(head, worldPositionStays: false);
			Transform transform2 = _0024wUupvt.transform;
			transform2.localPosition = (Vector3)0;
			Transform transform3 = _0024wUupvt.transform;
			// not recovered: Unmanaged memory load: [A1D90C]
			transform3.localScale = (Vector3)0;
			// not recovered: Unmanaged memory load: [3CD48E8]
			object obj5 = 0;
			// not recovered: Method not found @1E8AD04
			// not recovered: Unmanaged memory load: [3CD4810]
			object obj6 = 0;
			Material material = new Material(flashMaterial);
			object obj7 = this + 320;
			_0024mRFGXG = material;
			// not recovered: Method not found @1833880
			Renderer renderer = default;
			renderer.sharedMaterial = _0024mRFGXG;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			_0024aVlRVl(0f);
		}
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1947F38", Offset = "0x1943F38", Length = "0x210")]
	private void _0024uCNmnq()
	{
		if ((bool)vignetteMaterial)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			_0024poKoKs = gameObject;
			object obj = this + 328;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj2 = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj3 = default;
			UnityEngine.Object.Destroy(obj3);
			// not recovered: Unmanaged memory load: [3CD5210]
			object obj4 = 0;
			_0024poKoKs.name = (string)obj4;
			Transform transform = _0024poKoKs.transform;
			transform.SetParent(head, worldPositionStays: false);
			Transform transform2 = _0024poKoKs.transform;
			transform2.localPosition = (Vector3)0;
			Transform transform3 = _0024poKoKs.transform;
			transform3.localScale = (Vector3)0.75;
			// not recovered: Unmanaged memory load: [3CD48E8]
			object obj5 = 0;
			// not recovered: Method not found @1E8AD04
			// not recovered: Unmanaged memory load: [3CD4810]
			object obj6 = 0;
			Material material = new Material(vignetteMaterial);
			object obj7 = this + 336;
			_0024iCaFUo = material;
			// not recovered: Method not found @1833880
			Renderer renderer = default;
			renderer.sharedMaterial = _0024iCaFUo;
			renderer.shadowCastingMode = ShadowCastingMode.Off;
			renderer.receiveShadows = false;
			_0024fUYgWA(0f);
		}
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x194835C", Offset = "0x194435C", Length = "0x104")]
	private void _0024fUYgWA(float _1)
	{
		bool flag = _1 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		_0024IjIKnw = (float)num;
		if ((bool)_0024iCaFUo && (bool)_0024poKoKs)
		{
			// not recovered: Unmanaged memory load: [3CD5220]
			object obj = 0;
			_0024iCaFUo.SetFloat((string)obj, _0024IjIKnw);
			float num2 = _0024IjIKnw;
			// not recovered: Unmanaged memory load: [A1DFD4]
			float num3 = num2 - 0f;
			bool flag3 = num3 < 0f;
			bool flag4 = num3 == 0f;
			float num4 = _0024IjIKnw;
			// not recovered: Unmanaged memory load: [A1DFD4]
			object obj2 = num4 ^ 0;
			object obj3 = _0024IjIKnw ^ num3;
			object obj4 = obj2 & obj3;
			bool flag5 = (nint)obj4 < 0;
			bool flag6 = flag3 == flag5;
			object obj5 = !flag4;
			bool active = (byte)((flag6 & obj5) ? 1 : 0) != 0;
			_0024poKoKs.SetActive(active);
		}
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1948460", Offset = "0x1944460", Length = "0x9C")]
	private void _0024naeHCR(float _1)
	{
		bool flag = _1 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		_0024sCPCHx = (float)num;
		double num2 = num + num;
		double num3 = num * num;
		double num4 = 3.0 - num2;
		double num5 = num3 * num4;
		float _2 = 1f - (float)num5;
		Loudness._0024TuhcKq = _2;
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x19484FC", Offset = "0x19444FC", Length = "0x198")]
	private void _0024tHLwgH(float _1)
	{
		bool flag = _1 < 0f;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				num = 1.0;
			}
		}
		_0024HPLRVl = (float)num;
		if (!_0024sVOzGM)
		{
			return;
		}
		AudioClip clip = _0024sVOzGM.clip;
		if (!clip)
		{
			return;
		}
		float num2 = _0024HPLRVl;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (num2 > 0f)
		{
			bool isPlaying = _0024sVOzGM.isPlaying;
			bool flag3 = !isPlaying;
			object obj = !flag3;
			if (obj == null)
			{
				AudioClip clip2 = _0024sVOzGM.clip;
				float length = clip2.length;
				float num3 = length;
				// not recovered: Unmanaged memory load: [A1D960]
				float maxInclusive = num3 * 0f;
				float time = UnityEngine.Random.Range(0f, maxInclusive);
				_0024sVOzGM.time = time;
				_0024sVOzGM.Play();
			}
			float num4 = _0024HPLRVl * stareVolume;
			float num5 = _0024HPLRVl + _0024HPLRVl;
			float num6 = _0024HPLRVl * num4;
			double num7 = 3.0 - (double)num5;
			float volume = (float)num7 * num6;
			_0024sVOzGM.volume = volume;
		}
		else if (_0024sVOzGM.isPlaying)
		{
			_0024sVOzGM.Stop();
		}
	}

	[IteratorStateMachine(typeof(_0024I))]
	[Token(Token = "0x6000122")]
	[Address(RVA = "0x1948694", Offset = "0x1944694", Length = "0x7C")]
	private IEnumerator _0024iFdIET(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD5228]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x194828C", Offset = "0x194428C", Length = "0xD0")]
	private void _0024aVlRVl(float _1)
	{
		if ((bool)_0024mRFGXG && (bool)_0024wUupvt)
		{
			_0024mRFGXG.color = (Color)0;
			float num = _1;
			// not recovered: Unmanaged memory load: [A1DFD4]
			float num2 = num - 0f;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			// not recovered: Unmanaged memory load: [A1DFD4]
			object obj = _1 ^ 0;
			object obj2 = _1 ^ num2;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			object obj4 = !flag2;
			bool active = (byte)((flag4 & obj4) ? 1 : 0) != 0;
			_0024wUupvt.SetActive(active);
		}
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1948148", Offset = "0x1944148", Length = "0xD8")]
	private void _0024PBlnvp(bool _1)
	{
		Renderer[] array = _0024vvgFqO;
		if (array.Length < 1)
		{
			return;
		}
		object obj = array.Length & 0xFFFFFFFFL;
		object obj2 = array + 32;
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			bool flag2 = obj4 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj4 = 1;
			}
			// not recovered: Unmanaged memory load: [v65 @ X24_v4+v67 @ X22_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v65 @ X24_v4+v67 @ X22_v5*8]
				((Renderer)0).enabled = _1;
			}
			obj = array.Length;
			obj3++;
			if ((nint)obj3 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[IteratorStateMachine(typeof(_0024j))]
	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1948220", Offset = "0x1944220", Length = "0x6C")]
	private IEnumerator _0024xXbGZI()
	{
		// not recovered: Unmanaged memory load: [3CD5218]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1948760", Offset = "0x1944760", Length = "0x42C")]
	private bool _0024laaQvz()
	{
		if ((object)head != null)
		{
			Vector3 forward = head.forward;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v246 @ X8_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4860]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+18]
			object obj5 = num * 0;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+1C]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+1C]
			object obj6 = num2 * 0;
			object obj7 = obj4;
			// not recovered: Unmanaged memory load: [v254 @ X8_v8+98]
			object obj8 = 0;
			object obj9 = obj5 + obj6;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+20]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v247 @ X8_v5+20]
			object obj10 = num3 * 0;
			object obj11 = obj10 + obj9;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
			float num5 = default;
			float num4 = num5;
			float num7 = default;
			float num6 = num7;
			NavMeshHit navMeshHit = (NavMeshHit)0;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+18]
				object obj12 = (nint)0 * (nint)0;
				float num8 = num7;
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+1C]
				float num9 = num8 * 0f;
				float num10 = num5;
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+20]
				float num11 = num10 * 0f;
				float num12 = (float)obj12 + num9;
				float num13 = num11 + num12;
				float num14 = num13 / (float)obj11;
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+18]
				float num15 = 0f * num14;
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+1C]
				float num16 = 0f * num14;
				// not recovered: Unmanaged memory load: [v247 @ X8_v5+20]
				float num17 = 0f * num14;
				navMeshHit = (NavMeshHit)(0 - num15);
				num6 = num7 - num16;
				num4 = num5 - num17;
				num5 = num17;
			}
			object obj13 = navMeshHit * navMeshHit;
			float num18 = num6 * num6;
			float num19 = (float)obj13 + num18;
			float num20 = num4 * num4;
			float num21 = num19 + num20;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 vector;
			float num22;
			float num23;
			if (num21 > 0f)
			{
				vector = (Vector3)(navMeshHit / num21);
				num22 = num6 / num21;
				num23 = num4 / num21;
			}
			else
			{
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v406 @ X8_v24+98]
				object obj15 = 0;
				vector = (Vector3)obj15;
				// not recovered: Unmanaged memory load: [v407 @ X8_v25+4]
				num22 = 0f;
				// not recovered: Unmanaged memory load: [v407 @ X8_v25+8]
				num23 = 0f;
			}
			object obj16 = vector * vector;
			float num24 = num22 * num22;
			float num25 = (float)obj16 + num24;
			float num26 = num23 * num23;
			Vector3 vector2 = (Vector3)(num25 + num26);
			// not recovered: Unmanaged memory load: [A1DFD4]
			if (vector2 < (object)0)
			{
				object obj17 = obj;
				// not recovered: Unmanaged memory load: [v421 @ X8_v22+98]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v422 @ X8_v23+48]
				vector = (Vector3)0;
				// not recovered: Unmanaged memory load: [v422 @ X8_v23+4C]
				num22 = 0f;
				// not recovered: Unmanaged memory load: [v422 @ X8_v23+50]
				num23 = 0f;
			}
			if ((object)head != null)
			{
				Vector3 position = head.position;
				bool flag2 = _0024TBfJHR(vector2);
				if ((object)head != null)
				{
					Vector3 position2 = head.position;
					bool flag3 = NavMesh.SamplePosition(vector2, out var hit, 2.5f, -1);
					NavMeshHit hit2 = (NavMeshHit)0;
					object obj19 = 1;
					object obj20 = 0;
					Vector3 euler = default;
					object obj23 = default;
					float num37 = default;
					float num38 = default;
					while (true)
					{
						float num27 = UnityEngine.Random.Range(110f, 250f);
						// not recovered: Unmanaged memory load: [A1DFD0]
						Quaternion quaternion = (Quaternion)(num27 * 0);
						Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
						Vector3 vector3 = quaternion * vector;
						if ((object)head == null)
						{
							break;
						}
						Vector3 position3 = head.position;
						float num28 = UnityEngine.Random.Range(spawnMinDistance, spawnMaxDistance);
						float num29 = (float)quaternion * num28;
						float num30 = num5 * num28;
						float num31 = (float)quaternion + num29;
						float num32 = num5 + num30;
						object obj22;
						if (flag2)
						{
							bool flag4 = _0024TBfJHR((Vector3)num31);
							bool flag5 = !flag4;
							object obj21 = !flag5;
							if (obj21 != null)
							{
								goto IL_05e5;
							}
							obj22 = obj23;
							num5 = num32;
						}
						else
						{
							if (areaSize <= (object)0)
							{
								goto IL_05e5;
							}
							// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
							double num33 = (double)areaSize * 0.5;
							double num34 = (double)areaCenter - num33;
							bool flag6 = num34 == 0.0;
							obj22 = !flag6;
							bool flag7 = areaCenter > (object)num33;
							num5 = 0.5f;
							if (!flag7)
							{
								// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
								// not recovered: Unmanaged memory load: [this @ X0 (MonsterStalker)+A0]
								double num35 = 0.0 * 0.5;
								// not recovered: Unmanaged memory load: [this @ X0 (MonsterStalker)+98]
								double num36 = 0.0 - num35;
								bool flag8 = num36 == 0.0;
								obj23 = !flag8;
								// not recovered: Unmanaged memory load: [this @ X0 (MonsterStalker)+98]
								bool flag9 = 0.0 > num35;
								obj22 = obj23;
								num5 = 0.5f;
								if (!flag9)
								{
									goto IL_05e5;
								}
							}
						}
						goto IL_0750;
						IL_070a:
						bool flag10 = _0024ZrpFxo((Vector3)hit2);
						bool flag11 = !flag10;
						object obj24 = !flag11;
						obj22 = obj23;
						num5 = num37;
						if (obj24 == null)
						{
							goto IL_0750;
						}
						Transform transform = base.transform;
						if ((object)transform == null)
						{
							break;
						}
						transform.position = (Vector3)hit2;
						_0024yWrfOn();
						_0024EQedPe();
						_0024PBlnvp(_1: true);
						object obj25 = obj19;
						goto IL_07c2;
						IL_0750:
						bool flag12 = (nint)obj20 < 39;
						object obj26 = !flag12;
						obj20++;
						object obj27 = ~obj26;
						bool flag13 = (nint)obj20 != 40;
						obj25 = obj27;
						obj23 = obj22;
						euler = (Vector3)0;
						obj19 = obj27;
						if (flag13)
						{
							continue;
						}
						goto IL_07c2;
						IL_07c2:
						return (byte)(obj25 & 1) != 0;
						IL_05e5:
						bool flag14 = NavMesh.SamplePosition((Vector3)num31, out hit2, navSampleRadius, -1);
						bool flag15 = !flag14;
						obj22 = obj23;
						num5 = num32;
						if (!flag15)
						{
							if (!flag3)
							{
								goto IL_070a;
							}
							bool flag16 = NavMesh.CalculatePath((Vector3)hit, (Vector3)hit2, -1, _0024KqNCMT);
							bool flag17 = !flag16;
							obj22 = obj23;
							num5 = num38;
							if (!flag17)
							{
								if (_0024KqNCMT == null)
								{
									break;
								}
								NavMeshPathStatus status = _0024KqNCMT.status;
								bool flag18 = status == NavMeshPathStatus.PathComplete;
								object obj28 = !flag18;
								obj22 = obj23;
								num5 = num38;
								if (obj28 == null)
								{
									goto IL_070a;
								}
							}
						}
						goto IL_0750;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1948B8C", Offset = "0x1944B8C", Length = "0xA4")]
	private bool _0024TBfJHR(Vector3 _1)
	{
		bool result;
		if (_0024MwWfoP(rareArea, _1))
		{
			result = true;
		}
		else
		{
			Transform[] array = otherRareAreas;
			if (otherRareAreas != null)
			{
				object obj = 0;
				while (true)
				{
					object obj2 = obj - array.Length;
					bool flag = (nint)obj2 < 0;
					object obj3 = obj ^ array.Length;
					object obj4 = obj ^ obj2;
					object obj5 = obj3 & obj4;
					bool flag2 = (nint)obj5 < 0;
					bool flag3 = flag == flag2;
					bool flag4 = !flag3;
					bool flag5 = (nint)obj >= array.Length;
					result = flag4;
					if (flag5)
					{
						break;
					}
					bool flag6 = (nint)obj < array.Length;
					object obj6 = !flag6;
					if (obj6 == null)
					{
						object obj7 = (object)array + obj;
						// not recovered: Unmanaged memory load: [v97 @ X8_v5+20]
						bool flag7 = _0024MwWfoP((Transform)0, _1);
						bool flag8 = !flag7;
						object obj8 = !flag8;
						result = flag4;
						if (obj8 != null)
						{
							break;
						}
						array = otherRareAreas;
						obj++;
						bool flag9 = otherRareAreas == null;
						object obj9 = !flag9;
						if (obj9 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (byte)(int)ex != 0;
				}
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1949080", Offset = "0x1945080", Length = "0xD4")]
	private static bool _0024MwWfoP(Transform _1, Vector3 _2)
	{
		bool result;
		if ((bool)_1)
		{
			if ((object)_1 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Vector3 vector = _1.InverseTransformPoint(_2);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			object obj = default;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
			object obj2 = !flag;
			double num = (double)obj - 0.5;
			bool flag2 = num == 0.0;
			object obj3 = !flag2;
			object obj4 = obj2 & obj3;
			result = false;
			if (obj4 == null)
			{
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj5 = default;
				bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.5);
				object obj6 = !flag3;
				double num2 = (double)obj5 - 0.5;
				bool flag4 = num2 == 0.0;
				object obj7 = !flag4;
				object obj8 = obj6 & obj7;
				result = false;
				if (obj8 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					bool flag5 = 0.5 < 0.5;
					object obj9 = !flag5;
					double num3 = 0.5 - 0.5;
					bool flag6 = num3 == 0.0;
					object obj10 = ~obj9;
					bool flag7 = (byte)((obj10 | flag6) ? 1 : 0) != 0;
					result = flag7;
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1948C30", Offset = "0x1944C30", Length = "0x1F0")]
	private bool _0024ZrpFxo(Vector3 _1)
	{
		if ((object)head == null)
		{
			goto IL_0158;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v6+98]
		object obj3 = 0;
		float num = eyeHeight;
		// not recovered: Unmanaged memory load: [v64 @ X8_v7+18]
		float num2 = num * 0f;
		Vector3 vector = _1 + num2;
		Vector3 position = head.position;
		float num3 = num2 - (float)vector;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DBB4]
		bool result;
		if (num2 < 0f)
		{
			result = true;
		}
		else
		{
			Vector3 direction = (Vector3)(num3 / num2);
			bool flag = Physics.Raycast(vector, direction, out var hitInfo, num2, (int)groundLayers, QueryTriggerInteraction.Ignore);
			bool flag2 = !flag;
			result = true;
			if (!flag2)
			{
				Collider collider = hitInfo.collider;
				if ((object)collider != null)
				{
					Transform transform = collider.transform;
					if ((object)head != null)
					{
						Transform root = head.root;
						if ((object)transform != null)
						{
							bool flag3 = transform.IsChildOf(root);
							result = flag3;
							goto IL_0199;
						}
					}
				}
				goto IL_0158;
			}
		}
		goto IL_0199;
		IL_0158:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0199:
		return result;
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1948F24", Offset = "0x1944F24", Length = "0x15C")]
	private void _0024EQedPe()
	{
		Vector3 position = head.position;
		Transform transform = base.transform;
		Vector3 position2 = transform.position;
		object obj2 = default;
		object obj = obj2 - obj2;
		object obj4 = default;
		object obj3 = obj4 - obj4;
		object obj5 = obj * obj;
		object obj6 = obj3 * obj3;
		object obj7 = obj5 + obj6;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if ((nint)obj7 > 0)
		{
			Transform transform2 = base.transform;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DFD4]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DF8C]
			if (num > 0)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v218 @ X8_v17+98]
				object obj10 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj11 = 0;
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v223 @ X8_v13+98]
				object obj10 = 0;
			}
			Vector3 forward = default;
			Vector3 upwards = default;
			Quaternion quaternion = Quaternion.Internal_LookRotation(in forward, in upwards);
			// not recovered: Unmanaged memory load: [v74 @ X8_v10+20]
			transform2.rotation = (Quaternion)0;
		}
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1949154", Offset = "0x1945154", Length = "0x190")]
	private Vector3 _0024rJxfMx()
	{
		Renderer[] array = _0024vvgFqO;
		Vector3 result;
		if (_0024vvgFqO != null)
		{
			if (array.Length == 0)
			{
				goto IL_023f;
			}
			if ((object)array[0] != null)
			{
				Bounds bounds = array[0].bounds;
				Renderer[] array2 = _0024vvgFqO;
				if (_0024vvgFqO != null)
				{
					object obj = array2.Length;
					bool flag = array2.Length < 1;
					result = (Vector3)bounds;
					if (flag)
					{
						goto IL_022c;
					}
					object obj2 = _0024vvgFqO + 32;
					object obj3 = 0;
					double num2 = default;
					double num = num2;
					double num4 = default;
					double num3 = num4;
					double num6 = default;
					double num5 = num6;
					double num8 = default;
					double num7 = num8;
					object obj11 = default;
					while (true)
					{
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						object obj4 = !flag2;
						if (obj4 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v60 @ X21_v5+v62 @ X20_v6*8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v60 @ X21_v5+v62 @ X20_v6*8]
							Bounds bounds2 = ((Renderer)0).bounds;
							double num9 = num7 - num;
							double num10 = num + num7;
							double num11 = num8 - num2;
							double num12 = num8 + num2;
							obj = array2.Length;
							double num13 = num5 - num3;
							obj3++;
							// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
							if (!(num9 < num11))
							{
								num9 = num11;
							}
							double num14 = num10 - num11;
							bool flag3 = num14 < 0.0;
							bool flag4 = num14 == 0.0;
							object obj5 = num10 ^ num11;
							object obj6 = num10 ^ num14;
							object obj7 = obj5 & obj6;
							bool flag5 = (nint)obj7 < 0;
							bool flag6 = flag3 == flag5;
							object obj8 = !flag4;
							object obj9 = flag6 & obj8;
							object obj10 = ~obj9;
							if (obj10 == null)
							{
								num11 = num10;
							}
							// not recovered: Not implemented instruction: "Instruction BIF not yet implemented."
							// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
							double num15 = num11 - num9;
							double num16 = (double)obj11 - num13;
							double num17 = num15 * 0.5;
							double num18 = num16 * 63.0;
							double num19 = num9 + num17;
							double num20 = num19 - num17;
							double num21 = num17 + num19;
							// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction FCMGT not yet implemented."
							if (!(num20 < num12))
							{
								num20 = num12;
							}
							double num22 = num21 - num12;
							bool flag7 = num22 < 0.0;
							bool flag8 = num22 == 0.0;
							object obj12 = num21 ^ num12;
							object obj13 = num21 ^ num22;
							object obj14 = obj12 & obj13;
							bool flag9 = (nint)obj14 < 0;
							bool flag10 = flag7 == flag9;
							object obj15 = !flag8;
							object obj16 = flag10 & obj15;
							object obj17 = ~obj16;
							if (obj17 == null)
							{
								num12 = num21;
							}
							// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
							// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
							double num23 = num12 - num20;
							double num24 = num18 - num19;
							num = num23 * 0.5;
							num3 = num24 * 63.0;
							num7 = num20 + num;
							num5 = num19 + num3;
							bool flag11 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							result = (Vector3)bounds2;
							if (flag11)
							{
								continue;
							}
							goto IL_022c;
						}
						goto IL_0231;
					}
					goto IL_023f;
				}
			}
		}
		goto IL_0231;
		IL_022c:
		return result;
		IL_0231:
		NullReferenceException ex = new NullReferenceException();
		goto IL_023f;
		IL_023f:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Vector3)ex2;
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x19492E4", Offset = "0x19452E4", Length = "0x2F4")]
	private bool _0024InyAsa()
	{
		Vector3 vector = _0024rJxfMx();
		if ((object)head != null)
		{
			Vector3 position = head.position;
			object obj2 = default;
			object obj = obj2 - obj2;
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj3 = 0;
			object obj5 = default;
			object obj4 = obj5 - obj5;
			object obj6 = obj4 * obj4;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DBB4]
			object obj7 = default;
			if ((nint)obj7 < 0)
			{
				goto IL_0057;
			}
			if ((object)head != null)
			{
				Vector3 forward = head.forward;
				// not recovered: Unmanaged memory load: [A1DBB4]
				nint num = 0;
				// not recovered: Unmanaged memory load: [A1DBB4]
				object obj8 = num * 0;
				object obj9 = obj6 * obj6;
				object obj10 = obj8 + obj9;
				object obj11 = obj5 * obj5;
				object obj12 = obj11 + obj10;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1D700]
				bool flag = (nint)obj12 < 0;
				double num2 = 0.0;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [A1DBB4]
					object obj13 = (nint)0 * (nint)0;
					object obj14 = obj * obj6;
					object obj15 = obj13 + obj14;
					object obj16 = obj4 * obj5;
					object obj17 = obj16 + obj15;
					double num3 = (double)obj17 / (double)obj12;
					bool flag2 = num3 < -1.0;
					double num4 = -1.0;
					if (!flag2)
					{
						bool flag3 = !(num3 > 1.0);
						num4 = num3;
						if (!flag3)
						{
							num4 = 1.0;
						}
					}
					// not recovered: Method not found @3AE3DF0
					double num5 = num4;
					// not recovered: Unmanaged memory load: [A1DB54]
					num2 = num5 * 0.0;
				}
				if (num2 > (double)lookAngle)
				{
					goto IL_0383;
				}
				if ((object)head != null)
				{
					Vector3 position2 = head.position;
					Vector3 direction = (Vector3)(0 / obj7);
					float maxDistance = (float)obj7 + -0.5f;
					if (!Physics.Raycast((Vector3)lookAngle, direction, out var hitInfo, maxDistance, (int)groundLayers, QueryTriggerInteraction.Ignore))
					{
						goto IL_0057;
					}
					Collider collider = hitInfo.collider;
					if ((object)collider != null)
					{
						Transform transform = collider.transform;
						if ((object)head != null)
						{
							Transform root = head.root;
							if ((object)transform != null)
							{
								bool flag4 = transform.IsChildOf(root);
								bool flag5 = !flag4;
								object obj18 = !flag5;
								if (obj18 != null)
								{
									goto IL_0057;
								}
								Collider collider2 = hitInfo.collider;
								if ((object)collider2 != null)
								{
									Transform transform2 = collider2.transform;
									Transform parent = base.transform;
									if ((object)transform2 != null)
									{
										bool flag6 = transform2.IsChildOf(parent);
										bool flag7 = !flag6;
										object obj19 = !flag7;
										if (obj19 != null)
										{
											goto IL_0057;
										}
										goto IL_0383;
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0057:
		return true;
		IL_0383:
		return false;
	}

	[IteratorStateMachine(typeof(_0024i))]
	[Token(Token = "0x600012D")]
	[Address(RVA = "0x19495D8", Offset = "0x19455D8", Length = "0x6C")]
	private IEnumerator _0024gjPVIx()
	{
		// not recovered: Unmanaged memory load: [3CD5230]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1948E20", Offset = "0x1944E20", Length = "0x104")]
	private void _0024yWrfOn()
	{
		Transform[] array = _0024iFndCq;
		object obj = 4;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj - 4;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj4 < array.Length;
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			bool flag2 = obj2 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v168 @ X8_v6 (UnityEngine.Transform[])+v131 @ X23_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				Transform[] array2 = _0024iFndCq;
				bool flag3 = (nint)obj4 < array2.Length;
				object obj7 = !flag3;
				if (obj7 != null)
				{
					break;
				}
				Quaternion[] array3 = _0024ZjkLSd;
				bool flag4 = (nint)obj4 < array3.Length;
				object obj8 = !flag4;
				if (obj8 != null)
				{
					break;
				}
				object obj9 = (object)array3 + obj3;
				// not recovered: Unmanaged memory load: [v149 @ X8_v11 (UnityEngine.Transform[])+v131 @ X23_v5*8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v280 @ X8_v12+20]
				((Transform)num).localRotation = (Quaternion)0;
			}
			array = _0024iFndCq;
			obj++;
			obj3 += 16;
			bool flag5 = _0024iFndCq == null;
			object obj10 = !flag5;
			if (obj10 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x194966C", Offset = "0x194566C", Length = "0x2B0")]
	private void LateUpdate()
	{
		if (~(_0024DfnXFu ? 1u : 0u) != 0)
		{
			return;
		}
		float time = Time.time;
		Transform[] array = _0024iFndCq;
		float num = time * twitchSpeed;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		float y = num + 10f;
		float y2 = num + 20f;
		object obj = 5;
		object obj2 = 0;
		object obj3 = 0;
		object obj13 = default;
		object obj14 = default;
		Vector3 euler = default;
		float num17 = default;
		while (true)
		{
			object obj4 = obj - 4;
			if ((nint)obj4 >= array.Length)
			{
				return;
			}
			bool flag = (nint)obj4 < array.Length;
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			bool flag2 = obj2 == null;
			object obj6 = !flag2;
			if (obj6 == null)
			{
				obj2 = 1;
			}
			// not recovered: Unmanaged memory load: [v235 @ X8_v7 (UnityEngine.Transform[])+v187 @ X24_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				object obj7 = obj - 4;
				// not recovered: Unmanaged memory load: [A1DA90]
				object obj8 = obj7 * 0;
				float x = (float)obj8 + _0024nKayjP;
				float num2 = Mathf.PerlinNoise(x, num);
				float num3 = (float)obj7;
				// not recovered: Unmanaged memory load: [A1DC28]
				float num4 = num3 * 0f;
				float x2 = num4 + _0024nKayjP;
				float num5 = Mathf.PerlinNoise(x2, y);
				// not recovered: Unmanaged memory load: [A1D74C]
				object obj9 = obj7 * 0;
				float x3 = (float)obj9 + _0024nKayjP;
				float num6 = Mathf.PerlinNoise(x3, y2);
				Transform[] array2 = _0024iFndCq;
				bool flag3 = (nint)obj4 < array2.Length;
				object obj10 = !flag3;
				if (obj10 != null)
				{
					break;
				}
				Quaternion[] array3 = _0024ZjkLSd;
				bool flag4 = (nint)obj4 < array3.Length;
				object obj11 = !flag4;
				if (obj11 != null)
				{
					break;
				}
				object obj12 = (object)array3 + obj3;
				float num7 = num2 + 191f;
				float num8 = num6 + -0.5f;
				float num9 = num7 + num7;
				float num10 = num8 + num8;
				float num11 = num9 * (float)obj13;
				float num12 = num10 * twitchAngle;
				float num13 = num11 * (float)obj14;
				float num14 = num12;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num15 = num14 * 0f;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+3C]
				float num16 = 0f * num17;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+30]
				float num18 = 0f * num15;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+3C]
				float num19 = 0f * num15;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+30]
				float num20 = 0f * num17;
				float num21 = num16 - num18;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+34]
				float num22 = 0f * num13;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+38]
				float num23 = 0f * num13;
				float num24 = num19 + num20;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+34]
				float num25 = 0f * twitchAngle;
				// not recovered: Unmanaged memory load: [v423 @ X9_v13+38]
				float num26 = 0f * twitchAngle;
				float num27 = num21 - num22;
				float num28 = num25 + num24;
				num17 = num27 - num26;
				Quaternion localRotation = (Quaternion)(num28 - num23);
				// not recovered: Unmanaged memory load: [v439 @ X8_v13 (UnityEngine.Transform[])+v187 @ X24_v5*8]
				((Transform)0).localRotation = localRotation;
				euler = (Vector3)num13;
			}
			array = _0024iFndCq;
			obj++;
			obj3 += 16;
			bool flag5 = _0024iFndCq == null;
			object obj15 = !flag5;
			if (obj15 == null)
			{
				throw new NullReferenceException();
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x194991C", Offset = "0x194591C", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5238]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x194999C", Offset = "0x194599C", Length = "0x14C")]
	private void _0024GRyfRf()
	{
		if (_0024iFndCq != null)
		{
			StopAllCoroutines();
			_0024DfnXFu = false;
			_0024yWrfOn();
			_0024PBlnvp(_1: false);
			if ((bool)_0024RMFgac)
			{
				_0024RMFgac.Stop();
			}
			if ((bool)_0024cHbPZU)
			{
				_0024cHbPZU.Stop();
			}
			if ((bool)_0024LHJIxW)
			{
				AudioLowPassFilter audioLowPassFilter = _0024LHJIxW;
				// not recovered: Unmanaged memory load: [A1D96C]
				audioLowPassFilter.cutoffFrequency = 0f;
			}
			_0024aVlRVl(0f);
			_0024fUYgWA(0f);
			_0024naeHCR(0f);
			_0024tHLwgH(0f);
			if (isActiveAndEnabled)
			{
				IEnumerator routine = _0024xXbGZI();
				Coroutine coroutine = StartCoroutine(routine);
			}
		}
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1949AE8", Offset = "0x1945AE8", Length = "0x14C")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5238]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
		if ((bool)_0024LHJIxW)
		{
			AudioLowPassFilter audioLowPassFilter = _0024LHJIxW;
			// not recovered: Unmanaged memory load: [A1D96C]
			audioLowPassFilter.cutoffFrequency = 0f;
		}
		_0024aVlRVl(0f);
		_0024fUYgWA(0f);
		Loudness._0024TuhcKq = 1f;
		_0024sCPCHx = 0f;
		if ((bool)_0024sVOzGM)
		{
			_0024sVOzGM.Stop();
		}
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1949C34", Offset = "0x1945C34", Length = "0xA8")]
	public MonsterStalker()
	{
		// not recovered: Unmanaged memory load: [A1CB08]
		spawnMinDistance = 0f;
		// not recovered: Unmanaged memory load: [A21340]
		respawnDelay = (Vector2)0;
		// not recovered: Unmanaged memory load: [A20A40]
		spawnChance = 0f;
		lookAngle = 9f;
		LayerMask layerMask = -261;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		groundLayers = layerMask;
		// not recovered: Unmanaged memory load: [A1F5E0]
		rareAreaChance = 0f;
		// not recovered: Unmanaged memory load: [A1EFF0]
		silenceFadeTime = 0f;
		// not recovered: Unmanaged memory load: [A1F1E0]
		twitchAngle = 0f;
		// not recovered: Unmanaged memory load: [A1E3C0]
		flashFade = 0f;
		// not recovered: Unmanaged memory load: [A21340]
		areaSize = (Vector2)0;
		// not recovered: Unmanaged memory load: [A1CF68]
		vignetteMax = 0f;
		base._002Ector();
	}
}
