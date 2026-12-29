using System.Collections;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.AI;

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
	public float stareVolume;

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
	private void Start()
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1947D24", Offset = "0x1943D24", Length = "0x214")]
	private void _0024mgCcIH()
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1947F38", Offset = "0x1943F38", Length = "0x210")]
	private void _0024uCNmnq()
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x194835C", Offset = "0x194435C", Length = "0x104")]
	private void _0024fUYgWA(float _1)
	{
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1948460", Offset = "0x1944460", Length = "0x9C")]
	private void _0024naeHCR(float _1)
	{
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x19484FC", Offset = "0x19444FC", Length = "0x198")]
	private void _0024tHLwgH(float _1)
	{
	}

	[IteratorStateMachine(typeof(_0024I))]
	[Token(Token = "0x6000122")]
	[Address(RVA = "0x1948694", Offset = "0x1944694", Length = "0x7C")]
	private IEnumerator _0024iFdIET(float _1)
	{
		return null;
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x194828C", Offset = "0x194428C", Length = "0xD0")]
	private void _0024aVlRVl(float _1)
	{
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1948148", Offset = "0x1944148", Length = "0xD8")]
	private void _0024PBlnvp(bool _1)
	{
	}

	[IteratorStateMachine(typeof(_0024j))]
	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1948220", Offset = "0x1944220", Length = "0x6C")]
	private IEnumerator _0024xXbGZI()
	{
		return null;
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1948760", Offset = "0x1944760", Length = "0x42C")]
	private bool _0024laaQvz()
	{
		return false;
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1948B8C", Offset = "0x1944B8C", Length = "0xA4")]
	private bool _0024TBfJHR(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1949080", Offset = "0x1945080", Length = "0xD4")]
	private static bool _0024MwWfoP(Transform _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1948C30", Offset = "0x1944C30", Length = "0x1F0")]
	private bool _0024ZrpFxo(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1948F24", Offset = "0x1944F24", Length = "0x15C")]
	private void _0024EQedPe()
	{
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1949154", Offset = "0x1945154", Length = "0x190")]
	private Vector3 _0024rJxfMx()
	{
		return default;
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x19492E4", Offset = "0x19452E4", Length = "0x2F4")]
	private bool _0024InyAsa()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_0024i))]
	[Token(Token = "0x600012D")]
	[Address(RVA = "0x19495D8", Offset = "0x19455D8", Length = "0x6C")]
	private IEnumerator _0024gjPVIx()
	{
		return null;
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1948E20", Offset = "0x1944E20", Length = "0x104")]
	private void _0024yWrfOn()
	{
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x194966C", Offset = "0x194566C", Length = "0x2B0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x194991C", Offset = "0x194591C", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x194999C", Offset = "0x194599C", Length = "0x14C")]
	private void _0024GRyfRf()
	{
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1949AE8", Offset = "0x1945AE8", Length = "0x14C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1949C34", Offset = "0x1945C34", Length = "0xA8")]
	public MonsterStalker()
	{
	}
}
