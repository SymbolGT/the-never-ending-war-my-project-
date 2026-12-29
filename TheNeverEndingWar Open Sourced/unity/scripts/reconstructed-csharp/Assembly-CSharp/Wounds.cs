using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000223")]
public class Wounds : MonoBehaviour
{
	[Token(Token = "0x2000224")]
	private class _0024lNcuhp
	{
		[Token(Token = "0x400171C")]
		[FieldOffset(Offset = "0x10")]
		public Vector3[] _0024qcxWKI;

		[Token(Token = "0x400171D")]
		[FieldOffset(Offset = "0x18")]
		public BoneWeight[] _0024rFJIXT;

		[Token(Token = "0x400171E")]
		[FieldOffset(Offset = "0x20")]
		public Matrix4x4[] _0024QRnGiS;

		[Token(Token = "0x400171F")]
		[FieldOffset(Offset = "0x28")]
		public int[] _0024NgWTqG;

		[Token(Token = "0x600126A")]
		[Address(RVA = "0x1A5E2A0", Offset = "0x1A5A2A0", Length = "0x8")]
		public _0024lNcuhp()
		{
		}
	}

	[Token(Token = "0x2000225")]
	private class _0024lbyfDt
	{
		[Token(Token = "0x4001720")]
		[FieldOffset(Offset = "0x10")]
		public SkinnedMeshRenderer _0024IldKZj;

		[Token(Token = "0x4001721")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] _0024KGQMhA;

		[Token(Token = "0x4001722")]
		[FieldOffset(Offset = "0x20")]
		public _0024lNcuhp _0024XlHJle;

		[Token(Token = "0x600126B")]
		[Address(RVA = "0x1A5E298", Offset = "0x1A5A298", Length = "0x8")]
		public _0024lbyfDt()
		{
		}
	}

	[Token(Token = "0x2000226")]
	private class _0024NyiUvf
	{
		[Token(Token = "0x4001723")]
		[FieldOffset(Offset = "0x10")]
		public readonly List<_0024lbyfDt> _0024EYyDqn;

		[Token(Token = "0x4001724")]
		[FieldOffset(Offset = "0x18")]
		public int _0024haLraz;

		[Token(Token = "0x4001725")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024QpDPLS;

		[Token(Token = "0x600126C")]
		[Address(RVA = "0x1A5E210", Offset = "0x1A5A210", Length = "0x88")]
		public _0024NyiUvf()
		{
			// not recovered: Unmanaged memory load: [3CD84E8]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 16;
			obj2 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x2000227")]
	private class _0024gRULNK
	{
		[Token(Token = "0x4001726")]
		[FieldOffset(Offset = "0x10")]
		public GameObject _0024hgvwjd;

		[Token(Token = "0x4001727")]
		[FieldOffset(Offset = "0x18")]
		public Mesh _0024hgizRw;

		[Token(Token = "0x4001728")]
		[FieldOffset(Offset = "0x20")]
		public Renderer _0024HSfTqn;

		[Token(Token = "0x4001729")]
		[FieldOffset(Offset = "0x28")]
		public GorillaBodyRig _0024OOmyxl;

		[Token(Token = "0x400172A")]
		[FieldOffset(Offset = "0x30")]
		public Color _0024jdgnMi;

		[Token(Token = "0x400172B")]
		[FieldOffset(Offset = "0x40")]
		public float _0024tebaPq;

		[Token(Token = "0x400172C")]
		[FieldOffset(Offset = "0x44")]
		public float _0024MFvjez;

		[Token(Token = "0x400172D")]
		[FieldOffset(Offset = "0x48")]
		public float _0024LuFAee;

		[Token(Token = "0x400172E")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024kxLEzN;

		[Token(Token = "0x400172F")]
		[FieldOffset(Offset = "0x50")]
		public float _0024OdRhQN;

		[Token(Token = "0x4001730")]
		[FieldOffset(Offset = "0x54")]
		public Vector3 _0024nwlXSC;

		[Token(Token = "0x4001731")]
		[FieldOffset(Offset = "0x60")]
		public Transform _0024XUqxHq;

		[Token(Token = "0x4001732")]
		[FieldOffset(Offset = "0x68")]
		public Vector3 _0024VlNFpc;

		[Token(Token = "0x600126D")]
		[Address(RVA = "0x1A5F580", Offset = "0x1A5B580", Length = "0x8")]
		public _0024gRULNK()
		{
		}
	}

	[Token(Token = "0x2000228")]
	private struct _0024VYqxdt
	{
		[Token(Token = "0x4001733")]
		[FieldOffset(Offset = "0x0")]
		public Vector3 _0024liRaSG;

		[Token(Token = "0x4001734")]
		[FieldOffset(Offset = "0xC")]
		public Vector2 _0024NjEaaa;
	}

	[CompilerGenerated]
	[Token(Token = "0x4001705")]
	private static Wounds _0024olEyqA;

	[Token(Token = "0x4001706")]
	[FieldOffset(Offset = "0x20")]
	public float entrySize;

	[Token(Token = "0x4001707")]
	[FieldOffset(Offset = "0x24")]
	public float exitSize;

	[Token(Token = "0x4001708")]
	[FieldOffset(Offset = "0x28")]
	public float lastTime;

	[Token(Token = "0x4001709")]
	[FieldOffset(Offset = "0x2C")]
	public float fadeTime;

	[Token(Token = "0x400170A")]
	[FieldOffset(Offset = "0x30")]
	public float bleedTime;

	[Token(Token = "0x400170B")]
	[FieldOffset(Offset = "0x34")]
	public int perBody;

	[Token(Token = "0x400170C")]
	[FieldOffset(Offset = "0x38")]
	public float flinch;

	[Token(Token = "0x400170D")]
	private const string _0024GbqHKy = "Blood Patch";

	[Token(Token = "0x400170E")]
	[FieldOffset(Offset = "0x40")]
	private readonly Dictionary<Mesh, _0024lNcuhp> _0024BqXinv;

	[Token(Token = "0x400170F")]
	[FieldOffset(Offset = "0x48")]
	private readonly Dictionary<GorillaBodyRig, _0024NyiUvf> _0024jQibPp;

	[Token(Token = "0x4001710")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<_0024gRULNK> _0024ByZffg;

	[Token(Token = "0x4001711")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<Vector3> _0024CvwuRy;

	[Token(Token = "0x4001712")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<Vector2> _0024wBuCAc;

	[Token(Token = "0x4001713")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<int> _0024zUyHZe;

	[Token(Token = "0x4001714")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<int> _0024WzUvbw;

	[Token(Token = "0x4001715")]
	[FieldOffset(Offset = "0x78")]
	private List<_0024VYqxdt> _0024qsIvSJ;

	[Token(Token = "0x4001716")]
	[FieldOffset(Offset = "0x80")]
	private List<_0024VYqxdt> _0024dTAdqy;

	[Token(Token = "0x4001717")]
	[FieldOffset(Offset = "0x88")]
	private Matrix4x4[] _0024vlvajy;

	[Token(Token = "0x4001718")]
	[FieldOffset(Offset = "0x90")]
	private Vector3[] _0024wxonmI;

	[Token(Token = "0x4001719")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024KGprax;

	[Token(Token = "0x400171A")]
	[FieldOffset(Offset = "0xA0")]
	public int gashes;

	[Token(Token = "0x400171B")]
	private static Material _0024oxtOsR;

	[Token(Token = "0x1700026E")]
	public static Wounds _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x1A5B9BC", Offset = "0x1A579BC", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8458]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Wounds)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x1A5BA04", Offset = "0x1A57A04", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8458]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001253")]
	[Address(RVA = "0x1A5BA5C", Offset = "0x1A57A5C", Length = "0xA4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+98]
		object obj4 = 0;
		obj4 = this;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj6 = this + 152;
		obj6 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0x1A5BB00", Offset = "0x1A57B00", Length = "0x194")]
	public static void _0024Zejkzw(GameObject _1)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3 || !_1)
		{
			return;
		}
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8460]
			object obj4 = 0;
			// not recovered: Method not found @1E8B618
			object obj5 = default;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [v129 @ X0_v15+18]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v129 @ X0_v15+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				object obj7 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj8 = !flag;
					if (obj8 != null)
					{
						break;
					}
					object obj9 = obj5 + obj7;
					// not recovered: Unmanaged memory load: [v232 @ X8_v14+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v232 @ X8_v14+20]
						Mesh sharedMesh = ((SkinnedMeshRenderer)0).sharedMesh;
						if ((bool)sharedMesh)
						{
							// not recovered: Unmanaged memory load: [v232 @ X8_v14+20]
							Mesh sharedMesh2 = ((SkinnedMeshRenderer)0).sharedMesh;
							if ((object)sharedMesh2 == null)
							{
								goto IL_0220;
							}
							if (sharedMesh2.isReadable)
							{
								object obj10 = obj;
								// not recovered: Unmanaged memory load: [v275 @ X8_v18+98]
								object obj11 = 0;
								// not recovered: Unmanaged memory load: [v232 @ X8_v14+20]
								Mesh sharedMesh3 = ((SkinnedMeshRenderer)0).sharedMesh;
								if (obj11 == null)
								{
									goto IL_0220;
								}
								_0024lNcuhp obj12 = ((Wounds)obj11)._0024ewyfCY(sharedMesh3);
							}
						}
						// not recovered: Unmanaged memory load: [v129 @ X0_v15+18]
						obj6 = 0;
						obj7++;
						object obj13 = obj7;
						// not recovered: Unmanaged memory load: [v129 @ X0_v15+18]
						if ((nint)obj13 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_0220;
				}
				goto IL_022e;
			}
		}
		goto IL_0220;
		IL_022e:
		throw new IndexOutOfRangeException();
		IL_0220:
		NullReferenceException ex = new NullReferenceException();
		goto IL_022e;
	}

	[Token(Token = "0x6001255")]
	[Address(RVA = "0x1A5BDD8", Offset = "0x1A57DD8", Length = "0x1C8")]
	public static void _0024qRwTSV(GorillaBodyRig _1, Vector3 _2, Vector3 _3)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v74 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1)
		{
			bool flag = (byte)(~(_1.readControllers ? 1u : 0u)) != 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v199 @ X8_v21+98]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v176 @ X8_v23+38]
				_1._0024QvGCRo(_3, 0f);
			}
			if (WarCorpse._0024RDPaOs)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v214 @ X8_v16+98]
				object obj9 = 0;
				((Wounds)obj9)._0024RZoPHV(_1, _2, _3);
			}
		}
	}

	[Token(Token = "0x6001256")]
	[Address(RVA = "0x1A5C39C", Offset = "0x1A5839C", Length = "0x110")]
	public static void _0024CxyTrM(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v114 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v100 @ X8_v11+48]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
		}
	}

	[Token(Token = "0x6001257")]
	[Address(RVA = "0x1A5C4AC", Offset = "0x1A584AC", Length = "0x110")]
	public static void _0024VImxqn(Mesh _1)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v114 @ X8_v9+98]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v100 @ X8_v11+40]
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
		}
	}

	[Token(Token = "0x6001258")]
	[Address(RVA = "0x1A5C5BC", Offset = "0x1A585BC", Length = "0x22C")]
	public static void _0024CYwoNA(GorillaBodyRig _1, Transform _2, Vector3 _3, Vector3 _4, Vector3 _5, float _6, float _7)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3 && (bool)_1 && WarCorpse._0024RDPaOs)
		{
			bool flag = (byte)(~(_1.readControllers ? 1u : 0u)) != 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v270 @ X8_v22+98]
				object obj6 = 0;
				object obj7 = obj6;
				Vector3 _8 = 0 - _5;
				// not recovered: Unmanaged memory load: [v247 @ X8_v24+38]
				_1._0024QvGCRo(_8, 0f);
			}
			object obj8 = obj;
			object obj9 = default;
			bool flag2 = (nint)obj9 < 0;
			// not recovered: Unmanaged memory load: [v278 @ X8_v16+98]
			object obj10 = 0;
			if (flag2 || System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0))
			{
			}
			((Wounds)obj10)._0024OMLJpc(_1, _3, _4, _5, _6, _7);
		}
	}

	[Token(Token = "0x6001259")]
	[Address(RVA = "0x1A5C7E8", Offset = "0x1A587E8", Length = "0x564")]
	private unsafe void _0024OMLJpc(GorillaBodyRig _1, Vector3 _2, Vector3 _3, Vector3 _4, float _5, float _6)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v78 @ X8_v3+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X0_v2+DC]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v4+8]
		UnityEngine.Object obj7 = (UnityEngine.Object)0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v4+8]
		bool flag = (UnityEngine.Object)0;
		bool flag2 = !flag;
		object obj8 = !flag2;
		if (obj8 == null)
		{
			// not recovered: Unmanaged memory load: [3CD8498]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [3CD63B8]
			object obj10 = 0;
			// not recovered: Method not found @1FC30BC
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v127 @ X8_v39+98]
			obj6 = 0;
			// not recovered: Unmanaged memory load: [v127 @ X8_v39+98]
			object obj12 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
		}
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v120 @ X8_v6+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v7+8]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		bool flag3 = _0024ByZffg == null;
		_0024gRULNK obj16 = default;
		_0024gRULNK obj15 = obj16;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Vector3 vector = _2;
		bool flag4 = false;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		object obj18 = default;
		object obj17 = obj18;
		float num2 = default;
		float num = num2;
		object obj20;
		object obj21 = default;
		object obj22 = default;
		float num3;
		object obj27 = default;
		float _7 = default;
		Vector3 vector4 = default;
		NullReferenceException ex = default;
		float num6 = default;
		Vector3 vector8;
		object obj32;
		float num9;
		Vector3 vector12;
		object obj46;
		NullReferenceException ex2;
		if (!flag3)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024ByZffg).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj19 = 0;
			obj20 = obj21;
			obj22 = 0;
			List<System.__Canon>.Enumerator enumerator3 = default;
			vector = (Vector3)enumerator3;
			num3 = _5;
			obj7 = null;
			vector2 = vector3;
			obj17 = obj18;
			num = num2;
			object obj41 = default;
			while (true)
			{
				if (enumerator.MoveNext())
				{
					if (obj16 == null)
					{
						break;
					}
					bool flag5 = obj16._0024OOmyxl != _1;
					bool flag6 = !flag5;
					object obj23 = !flag6;
					nint num4 = unchecked((nint)null);
					if (obj23 != null)
					{
						continue;
					}
					vector = (Vector3)obj16._0024OdRhQN;
					bool flag7 = obj16._0024OdRhQN < 0f;
					object obj24 = !flag7;
					bool flag8 = obj16._0024OdRhQN == 0f;
					object obj25 = ~obj24;
					object obj26 = obj25 | flag8;
					num4 = unchecked((nint)null);
					if (obj26 != null)
					{
						continue;
					}
					bool flag9 = obj16._0024XUqxHq;
					bool flag10 = !flag9;
					num4 = unchecked((nint)null);
					if (flag10)
					{
						continue;
					}
					obj22++;
					if ((object)obj7 == null)
					{
						obj7 = (UnityEngine.Object)(object)obj16;
					}
					bool flag11 = (object)obj16._0024XUqxHq == null;
					num4 = unchecked((nint)null);
					obj15 = null;
					enumerator = enumerator3;
					obj27 = 0;
					_7 = _6;
					vector4 = _4;
					ex = (NullReferenceException)(&enumerator);
					obj6 = 10604544;
					flag4 = false;
					if (flag11)
					{
						goto IL_08b7;
					}
					Vector3 vector5 = obj16._0024XUqxHq.TransformPoint(obj16._0024VlNFpc);
					// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+6C]
					float num5 = 0f - num6;
					// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+70]
					obj20 = 0 - obj21;
					object obj28 = obj16._0024VlNFpc - _2;
					float num7 = num5 * num5;
					object obj29 = obj28 * obj28;
					float num8 = (float)obj29 + num7;
					num3 = (float)obj20 * (float)obj20;
					vector = (Vector3)(num3 + num8);
					Vector3 vector6 = vector;
					// not recovered: Unmanaged memory load: [A1DEAC]
					object obj30 = vector6 - 0;
					bool flag12 = obj30 == null;
					object obj31 = !flag12;
					Vector3 vector7 = vector;
					// not recovered: Unmanaged memory load: [A1DEAC]
					bool flag13 = vector7 > (object)0;
					vector3 = _2;
					num4 = unchecked((nint)null);
					if (flag13)
					{
						continue;
					}
					bool flag14 = (object)obj16._0024XUqxHq == null;
					vector8 = vector2;
					obj32 = obj17;
					num9 = num;
					vector3 = _2;
					num4 = unchecked((nint)null);
					obj15 = null;
					enumerator = enumerator3;
					obj27 = 0;
					_7 = _6;
					vector4 = _4;
					ex = (NullReferenceException)(&enumerator);
					obj6 = 10604544;
					flag4 = false;
					if (flag14)
					{
						goto IL_08dd;
					}
					Vector3 vector9 = obj16._0024XUqxHq.TransformDirection(obj16._0024nwlXSC);
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+5C]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [A1DF8C]
					object obj33;
					object obj34;
					if (num10 > 0)
					{
						Vector3 vector10 = obj16._0024nwlXSC;
						// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+5C]
						obj33 = vector10 / 0;
						// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+58]
						nint num11 = 0;
						// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+5C]
						obj34 = num11 / 0;
						// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+5C]
						nint num12 = 0;
						// not recovered: Unmanaged memory load: [v216 @ stack_-C8 (Wounds+$gRULNK)+5C]
						obj20 = num12 / 0;
					}
					else
					{
						object obj35 = obj19;
						// not recovered: Unmanaged memory load: [v952 @ X8_v34+98]
						object obj36 = 0;
						obj33 = obj36;
						// not recovered: Unmanaged memory load: [v953 @ X8_v35+4]
						obj34 = 0;
						// not recovered: Unmanaged memory load: [v953 @ X8_v35+8]
						obj20 = 0;
					}
					object obj37 = vector2 * obj33;
					object obj38 = obj17 * obj34;
					object obj39 = obj37 + obj38;
					num3 = num * (float)obj20;
					vector = (Vector3)(num3 + obj39);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					Vector3 vector11 = vector;
					// not recovered: Unmanaged memory load: [A1D960]
					bool flag15 = vector11 < (object)0;
					vector3 = _2;
					num4 = unchecked((nint)null);
					if (flag15)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [A1D90C]
					object obj40 = obj41 * 0;
					float num13 = (float)obj40 + obj16._0024OdRhQN;
					double num14 = (double)num13 - 1.0;
					bool flag16 = num14 < 0.0;
					bool flag17 = num14 == 0.0;
					object obj42 = (double)num13 ^ 1.0;
					object obj43 = (double)num13 ^ num14;
					object obj44 = obj42 & obj43;
					bool flag18 = (nint)obj44 < 0;
					bool flag19 = flag16 == flag18;
					obj31 = !flag17;
					object obj45 = flag19 & obj31;
					double num15 = (((int)(~obj45) != 0) ? ((double)num13) : 1.0);
					obj16._0024OdRhQN = (float)num15;
					float time = Time.time;
					obj16._0024tebaPq = time;
					float time2 = Time.time;
					num3 = bleedTime + bleedTime;
					float num16 = time2 + num3;
					obj16._0024MFvjez = num16;
					_0024xwvARl(obj16, 1f);
					vector3 = _2;
					num4 = unchecked((nint)null);
					vector = (Vector3)1.0;
					vector12 = _2;
					obj46 = 7;
				}
				else
				{
					vector12 = _2;
					obj46 = 8;
				}
				// not recovered: Method not found @277284C
				obj15 = null;
				enumerator = enumerator3;
				obj27 = 0;
				_7 = _6;
				vector4 = _4;
				ex = (NullReferenceException)(&enumerator);
				obj6 = 10604544;
				flag4 = false;
				ex2 = (NullReferenceException)(&enumerator);
				goto IL_06ca;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj21 = obj20;
			obj15 = null;
			enumerator = enumerator3;
			obj27 = 0;
			_7 = _6;
			vector4 = _4;
			ex = (NullReferenceException)(&enumerator);
			num6 = num3;
			obj6 = 10604544;
			flag4 = false;
		}
		goto IL_088a;
		IL_0898:
		// not recovered: Method not found @186C100
		obj20 = obj21;
		num3 = num6;
		goto IL_08b7;
		IL_08b7:
		NullReferenceException ex4 = new NullReferenceException();
		vector8 = vector2;
		obj32 = obj17;
		num9 = num;
		goto IL_08dd;
		IL_088a:
		ex2 = new NullReferenceException();
		goto IL_0898;
		IL_08dd:
		NullReferenceException ex5 = new NullReferenceException();
		NullReferenceException ex6;
		if ((flag4 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj15 = (_0024gRULNK)1;
			obj46 = obj27;
		}
		else
		{
			bool flag20 = !flag4;
			ex6 = ex5;
			if (flag20)
			{
				goto IL_0c3f;
			}
			// not recovered: Method not found @3AE3D70
			object obj47 = default;
			obj46 = obj47;
			// not recovered: Method not found @3AE3D80
			obj27 = obj47;
		}
		// not recovered: Method not found @277284C
		bool flag21 = obj46 == null;
		object obj48 = !flag21;
		if (obj48 == null)
		{
			flag4 = false;
			ex2 = ex;
			vector12 = _2;
			vector2 = vector8;
			obj17 = obj32;
			num = num9;
			goto IL_06ca;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		flag4 = false;
		ex6 = (NullReferenceException)(object)ex7;
		goto IL_0c3f;
		IL_0c3f:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_06ca:
		bool flag22 = obj15 == null;
		object obj49 = !flag22;
		obj21 = obj20;
		num6 = num3;
		if (obj49 == null)
		{
			object obj50 = obj46 | 8;
			if ((nint)obj50 != 8)
			{
				return;
			}
			if ((nint)obj22 >= gashes)
			{
				_0024fFHhqz((_0024gRULNK)(object)obj7, _2: true);
				bool flag23 = _0024ByZffg == null;
				obj21 = obj20;
				num6 = num3;
				flag4 = true;
				if (flag23)
				{
					goto IL_088a;
				}
				// not recovered: Unmanaged memory load: [3CD8490]
				object obj51 = 0;
				nint num4 = (nint)obj51;
				bool flag24 = ((List<System.__Canon>)(object)_0024ByZffg).Remove((System.__Canon)(object)obj7);
			}
			_0024NyiUvf _8 = _0024FuyXKO(_1);
			Vector3 vector13 = vector4;
			// not recovered: Unmanaged memory load: [A1D9F8]
			object obj52 = vector13 * 0;
			Vector3 _9 = vector12 + obj52;
			Vector3 _10 = 0 - vector4;
			_0024cHVJBh(_1, _8, _9, _10, _7, _6: true, vector2, num);
			return;
		}
		goto IL_0898;
	}

	[Token(Token = "0x600125A")]
	[Address(RVA = "0x1A5BFA0", Offset = "0x1A57FA0", Length = "0x3FC")]
	private unsafe void _0024RZoPHV(GorillaBodyRig _1, Vector3 _2, Vector3 _3)
	{
		_0024NyiUvf obj = _0024FuyXKO(_1);
		bool flag = obj == null;
		Vector3 vector2 = default;
		Vector3 vector = vector2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		GorillaBodyRig gorillaBodyRig = _1;
		Vector3 vector4 = default;
		Vector3 vector3 = vector4;
		object obj3 = default;
		object obj2 = obj3;
		Vector3 vector6 = default;
		Vector3 vector5 = vector6;
		_0024NyiUvf obj4 = (_0024NyiUvf)66646016;
		object obj6 = default;
		object obj5 = obj6;
		object obj8 = default;
		object obj7 = obj8;
		object obj9 = default;
		object obj10;
		object obj11 = default;
		object obj13;
		object obj14 = default;
		NullReferenceException ex = default;
		Vector3 vector9;
		object obj16;
		object obj17;
		Vector3 vector8;
		NullReferenceException ex2;
		if (!flag)
		{
			int frameCount = Time.frameCount;
			if (obj._0024haLraz != frameCount)
			{
				obj._0024QpDPLS = 0;
			}
			int frameCount2 = Time.frameCount;
			int num = obj._0024QpDPLS + 1;
			obj._0024haLraz = frameCount2;
			obj._0024QpDPLS = num;
			if (num > 2)
			{
				return;
			}
			bool flag2 = _0024ByZffg == null;
			vector = vector2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			gorillaBodyRig = _1;
			vector3 = vector4;
			obj2 = obj3;
			vector5 = vector6;
			obj4 = obj;
			obj5 = obj6;
			obj7 = obj8;
			if (!flag2)
			{
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024ByZffg).GetEnumerator();
				// not recovered: Unmanaged memory load: [3CD47C0]
				obj9 = 0;
				obj10 = 0;
				Vector3 vector7 = default;
				while (enumerator.MoveNext())
				{
					bool flag3 = obj11 == null;
					vector = vector2;
					object obj12 = obj11;
					obj13 = 0;
					enumerator = (List<System.__Canon>.Enumerator)vector7;
					obj14 = 0;
					vector8 = vector7;
					gorillaBodyRig = null;
					ex = (NullReferenceException)(&enumerator);
					vector3 = vector4;
					obj2 = obj3;
					vector5 = vector6;
					obj4 = obj;
					obj5 = obj6;
					obj7 = obj8;
					if (!flag3)
					{
						bool flag4 = obj10 == null;
						object obj15 = !flag4;
						if (obj15 == null)
						{
							obj10 = 1;
						}
						// not recovered: Unmanaged memory load: [v122 @ stack_-A8_v7+28]
						bool flag5 = (UnityEngine.Object)0 == _1;
						bool flag6 = !flag5;
						nint num2 = unchecked((nint)null);
						obj12 = obj11;
						if (!flag6)
						{
							_ = 0;
							num2 = unchecked((nint)null);
							obj12 = obj11;
						}
						continue;
					}
					goto IL_0857;
				}
				// not recovered: Method not found @277284C
				vector = vector2;
				obj13 = 0;
				enumerator = (List<System.__Canon>.Enumerator)vector7;
				obj14 = 0;
				vector8 = vector7;
				gorillaBodyRig = null;
				ex = (NullReferenceException)(&enumerator);
				ex2 = (NullReferenceException)(&enumerator);
				vector9 = vector4;
				obj16 = obj3;
				obj17 = 6;
				vector5 = vector6;
				obj4 = obj;
				obj5 = obj6;
				obj7 = obj8;
				goto IL_0ba8;
			}
		}
		goto IL_0839;
		IL_0ba8:
		bool flag7 = obj13 == null;
		object obj18 = !flag7;
		vector3 = vector9;
		obj2 = obj16;
		if (obj18 == null)
		{
			if ((nint)obj17 != 6)
			{
				bool flag8 = obj17 == null;
				object obj19 = !flag8;
				if (obj19 != null)
				{
					return;
				}
			}
			Vector3 vector10 = vector5;
			// not recovered: Unmanaged memory load: [A1DE08]
			object obj20 = vector10 * 0;
			Vector3 _4 = vector9 - obj20;
			// not recovered: Unmanaged memory load: [A1D990]
			float num3 = UnityEngine.Random.Range(0f, 1.25f);
			float _5 = entrySize * num3;
			_0024cHVJBh(_1, obj4, _4, vector5, _5, _6: true, (Vector3)0);
			Vector3 vector11 = vector5;
			// not recovered: Unmanaged memory load: [A1DF48]
			object obj21 = vector11 * 0;
			object obj22 = obj5;
			// not recovered: Unmanaged memory load: [A1DF48]
			object obj23 = obj22 * 0;
			vector5 = 0 - vector5;
			object obj24 = obj7;
			// not recovered: Unmanaged memory load: [A1DF48]
			object obj25 = obj24 * 0;
			obj5 = 0 - obj5;
			obj7 = 0 - obj7;
			Vector3 vector12 = vector9 + obj21;
			vector3 = vector2 + obj25;
			obj2 = obj16 + obj23;
			// not recovered: Unmanaged memory load: [A1D960]
			float num4 = UnityEngine.Random.Range(0f, 1.25f);
			float _6 = exitSize * num4;
			_0024cHVJBh(_1, obj4, vector12, vector5, _6, _6: false, (Vector3)0);
			List<_0024gRULNK> list = _0024ByZffg;
			bool flag9 = _0024ByZffg == null;
			bool flag10 = false;
			nint num2 = (nint)obj4;
			obj8 = obj7;
			obj6 = obj5;
			vector6 = vector5;
			vector = vector3;
			obj3 = obj2;
			obj11 = obj13;
			vector4 = vector12;
			gorillaBodyRig = _1;
			if (!flag9)
			{
				_0024NyiUvf obj26 = (_0024NyiUvf)list._size;
				if (list._size < 1)
				{
					return;
				}
				num2 = (nint)obj4;
				object obj12 = 0;
				vector4 = vector12;
				gorillaBodyRig = _1;
				while (true)
				{
					bool flag11 = _0024ByZffg == null;
					flag10 = false;
					obj8 = obj7;
					obj6 = obj5;
					vector6 = vector5;
					vector = vector3;
					obj3 = obj2;
					obj11 = obj13;
					obj4 = obj26;
					if (flag11)
					{
						break;
					}
					obj4 = (_0024NyiUvf)(obj26 - 1);
					System.__Canon _Canon = ((List<System.__Canon>)(object)_0024ByZffg)[(int)obj4];
					bool flag12 = _Canon == null;
					flag10 = false;
					num2 = unchecked((nint)null);
					obj8 = obj7;
					obj6 = obj5;
					vector6 = vector5;
					vector = vector3;
					obj3 = obj2;
					obj11 = obj13;
					gorillaBodyRig = (GorillaBodyRig)(object)obj4;
					if (flag12)
					{
						break;
					}
					bool flag13 = obj10 == null;
					object obj27 = !flag13;
					if (obj27 == null)
					{
						object obj28 = obj9;
						// not recovered: Unmanaged memory load: [v719 @ X0_v21+DC]
						list = (List<_0024gRULNK>)0;
						obj10 = 1;
					}
					// not recovered: Unmanaged memory load: [v223 @ X0_v11 (System.__Canon)+28]
					bool flag14 = (UnityEngine.Object)0 != _1;
					bool flag15 = !flag14;
					object obj29 = !flag15;
					num2 = unchecked((nint)null);
					gorillaBodyRig = _1;
					if (obj29 == null)
					{
						bool flag16 = _0024ByZffg == null;
						flag10 = false;
						num2 = unchecked((nint)null);
						obj8 = obj7;
						obj6 = obj5;
						vector6 = vector5;
						vector = vector3;
						obj3 = obj2;
						obj11 = obj13;
						gorillaBodyRig = _1;
						if (flag16)
						{
							break;
						}
						System.__Canon _Canon2 = ((List<System.__Canon>)(object)_0024ByZffg)[(int)obj4];
						bool flag17 = _Canon2 == null;
						flag10 = false;
						num2 = unchecked((nint)null);
						obj8 = obj7;
						obj6 = obj5;
						vector6 = vector5;
						vector = vector3;
						obj3 = obj2;
						obj11 = obj13;
						gorillaBodyRig = (GorillaBodyRig)(object)obj4;
						if (flag17)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v225 @ X0_v17 (System.__Canon)+50]
						vector4 = (Vector3)0;
						// not recovered: Unmanaged memory load: [v225 @ X0_v17 (System.__Canon)+50]
						bool flag18 = (nint)0 > (nint)0;
						num2 = unchecked((nint)null);
						gorillaBodyRig = (GorillaBodyRig)(object)obj4;
						if (!flag18)
						{
							list = (List<_0024gRULNK>)perBody;
							obj12++;
							bool flag19 = (nint)obj12 <= perBody;
							num2 = unchecked((nint)null);
							gorillaBodyRig = (GorillaBodyRig)(object)obj4;
							if (!flag19)
							{
								bool flag20 = _0024ByZffg == null;
								flag10 = false;
								num2 = unchecked((nint)null);
								obj8 = obj7;
								obj6 = obj5;
								vector6 = vector5;
								vector = vector3;
								obj3 = obj2;
								obj11 = obj13;
								gorillaBodyRig = (GorillaBodyRig)(object)obj4;
								if (flag20)
								{
									break;
								}
								System.__Canon _7 = ((List<System.__Canon>)(object)_0024ByZffg)[(int)obj4];
								_0024fFHhqz((_0024gRULNK)(object)_7, _2: true);
								bool flag21 = _0024ByZffg == null;
								flag10 = false;
								num2 = unchecked((nint)null);
								obj8 = obj7;
								obj6 = obj5;
								vector6 = vector5;
								vector = vector3;
								obj3 = obj2;
								obj11 = obj13;
								gorillaBodyRig = (GorillaBodyRig)1;
								if (flag21)
								{
									break;
								}
								((List<System.__Canon>)(object)_0024ByZffg).RemoveAt((int)obj4);
								num2 = unchecked((nint)null);
								gorillaBodyRig = (GorillaBodyRig)(object)obj4;
							}
						}
					}
					bool flag22 = (nint)obj4 > 0;
					obj26 = obj4;
					if (!flag22)
					{
						return;
					}
				}
			}
			goto IL_0839;
		}
		goto IL_0865;
		IL_0839:
		NullReferenceException ex3 = new NullReferenceException();
		obj13 = obj11;
		vector8 = vector4;
		goto IL_0857;
		IL_0b85:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0857:
		ex2 = new NullReferenceException();
		goto IL_0865;
		IL_0865:
		// not recovered: Method not found @186C100
		object obj30;
		OutOfMemoryException ex4;
		if ((nint)gorillaBodyRig == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = 1;
			obj30 = obj14;
		}
		else
		{
			bool flag23 = (nint)gorillaBodyRig != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag23)
			{
				goto IL_0b85;
			}
			// not recovered: Method not found @3AE3D70
			object obj31 = default;
			obj30 = obj31;
			// not recovered: Method not found @3AE3D80
			obj14 = obj31;
		}
		// not recovered: Method not found @277284C
		bool flag24 = obj30 == null;
		object obj32 = !flag24;
		if (obj32 == null)
		{
			obj10 = 0;
			gorillaBodyRig = null;
			ex2 = ex;
			vector9 = vector3;
			obj16 = obj2;
			obj17 = 0;
			goto IL_0ba8;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		gorillaBodyRig = null;
		ex4 = ex6;
		goto IL_0b85;
	}

	[Token(Token = "0x600125B")]
	[Address(RVA = "0x1A5CEEC", Offset = "0x1A58EEC", Length = "0x300")]
	private _0024NyiUvf _0024FuyXKO(GorillaBodyRig _1)
	{
		_0024NyiUvf obj4 = default;
		if (_0024jQibPp != null)
		{
			// not recovered: Unmanaged memory load: [3CD84A8]
			object obj = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024jQibPp).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				goto IL_0599;
			}
			// not recovered: Unmanaged memory load: [3CD84C0]
			object obj3 = 0;
			obj4 = new _0024NyiUvf();
			if ((object)_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD5618]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Method not found @1E46280
				object obj7 = default;
				if (obj7 != null)
				{
					// not recovered: Unmanaged memory load: [v162 @ X0_v13+18]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v162 @ X0_v13+18]
					if ((nint)0 < (nint)1)
					{
						goto IL_0561;
					}
					// not recovered: Unmanaged memory load: [3CD5610]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD84B8]
					object obj10 = 0;
					object obj11 = 0;
					object obj12 = 0;
					UnityEngine.Object obj16 = default;
					while (true)
					{
						bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
						object obj13 = !flag3;
						if (obj13 != null)
						{
							break;
						}
						object obj14 = obj7 + obj11;
						// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
							if (((Renderer)0).enabled)
							{
								// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
								Mesh sharedMesh = ((SkinnedMeshRenderer)0).sharedMesh;
								bool flag4 = obj12 == null;
								object obj15 = !flag4;
								if (obj15 == null)
								{
									obj12 = 1;
								}
								if ((bool)sharedMesh)
								{
									// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
									Mesh sharedMesh2 = ((SkinnedMeshRenderer)0).sharedMesh;
									if ((object)sharedMesh2 == null)
									{
										goto IL_059e;
									}
									if (sharedMesh2.isReadable)
									{
										// not recovered: Method not found @1E45870
										bool flag5 = obj16;
										bool flag6 = !flag5;
										object obj17 = !flag6;
										if (obj17 == null)
										{
											if (obj4 != null)
											{
												// not recovered: Unmanaged memory load: [v161 @ X0_v11 (Wounds+$NyiUvf)+10]
												List<System.__Canon> list = (List<System.__Canon>)0;
												// not recovered: Unmanaged memory load: [3CD84C8]
												object obj18 = 0;
												object obj19 = new object();
												if (obj19 != null)
												{
													object obj20 = obj19 + 16;
													// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
													obj20 = 0;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
													Transform[] bones = ((SkinnedMeshRenderer)0).bones;
													object obj21 = obj19 + 24;
													obj21 = bones;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v182 @ X8_v17+20]
													Mesh sharedMesh3 = ((SkinnedMeshRenderer)0).sharedMesh;
													_0024lNcuhp obj22 = _0024ewyfCY(sharedMesh3);
													object obj23 = obj19 + 32;
													obj23 = obj22;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v161 @ X0_v11 (Wounds+$NyiUvf)+10]
													if ((nint)0 != 0)
													{
														System.__Canon[] items = list._items;
														object obj24 = obj10;
														int version = list._version + 1;
														list._version = version;
														if (list._items != null)
														{
															bool flag7 = list._size < items.Length;
															object obj25 = !flag7;
															if (obj25 == null)
															{
																int size = list._size + 1;
																list._size = size;
																obj24 = items.Length;
																bool flag8 = list._size < items.Length;
																object obj26 = !flag8;
																if (obj26 != null)
																{
																	break;
																}
																object obj27 = list._items + list._size;
																object obj28 = obj27 + 32;
																obj28 = obj19;
																// not recovered: Method not found @1833880
															}
															else
															{
																// not recovered: Unmanaged memory load: [v353 @ X9_v6+38]
																object obj29 = 0;
																// not recovered: Unmanaged memory load: [v422 @ X8_v25+58]
																obj6 = 0;
																// not recovered: Unmanaged memory load: [v161 @ X0_v11 (Wounds+$NyiUvf)+10]
																((List<System.__Canon>)0).AddWithResize((System.__Canon)obj19);
															}
															goto IL_051f;
														}
													}
												}
											}
											goto IL_059e;
										}
									}
								}
							}
							goto IL_051f;
						}
						goto IL_059e;
						IL_051f:
						// not recovered: Unmanaged memory load: [v162 @ X0_v13+18]
						obj8 = 0;
						obj11++;
						object obj30 = obj11;
						// not recovered: Unmanaged memory load: [v162 @ X0_v13+18]
						if ((nint)obj30 < 0)
						{
							continue;
						}
						goto IL_0561;
					}
					goto IL_05ac;
				}
			}
		}
		goto IL_059e;
		IL_05ac:
		return (_0024NyiUvf)(object)new IndexOutOfRangeException();
		IL_059e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05ac;
		IL_0599:
		return obj4;
		IL_0561:
		if (_0024jQibPp != null)
		{
			((Dictionary<System.__Canon, System.__Canon>)(object)_0024jQibPp)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj4;
			goto IL_0599;
		}
		goto IL_059e;
	}

	[Token(Token = "0x600125C")]
	[Address(RVA = "0x1A5BC94", Offset = "0x1A57C94", Length = "0x144")]
	private _0024lNcuhp _0024ewyfCY(Mesh _1)
	{
		object obj4 = default;
		if (_0024BqXinv != null)
		{
			// not recovered: Unmanaged memory load: [3CD8468]
			object obj = 0;
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024BqXinv).TryGetValue((System.__Canon)(object)_1, out System.__Canon _);
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 != null)
			{
				goto IL_01a8;
			}
			// not recovered: Unmanaged memory load: [3CD8478]
			object obj3 = 0;
			obj4 = new object();
			if ((object)_1 != null)
			{
				Vector3[] vertices = _1.vertices;
				if (obj4 != null)
				{
					object obj5 = obj4 + 16;
					obj5 = vertices;
					// not recovered: Method not found @1833880
					BoneWeight[] boneWeights = _1.boneWeights;
					object obj6 = obj4 + 24;
					obj6 = boneWeights;
					// not recovered: Method not found @1833880
					Matrix4x4[] bindposes = _1.bindposes;
					object obj7 = obj4 + 32;
					obj7 = bindposes;
					// not recovered: Method not found @1833880
					int[] triangles = _1.triangles;
					object obj8 = obj4 + 40;
					obj8 = triangles;
					// not recovered: Method not found @1833880
					if (_0024BqXinv != null)
					{
						((Dictionary<System.__Canon, System.__Canon>)(object)_0024BqXinv)[(System.__Canon)(object)_1] = (System.__Canon)obj4;
						goto IL_01a8;
					}
				}
			}
		}
		return (_0024lNcuhp)(object)new NullReferenceException();
		IL_01a8:
		return (_0024lNcuhp)obj4;
	}

	[Token(Token = "0x600125D")]
	[Address(RVA = "0x1A5E2A8", Offset = "0x1A5A2A8", Length = "0x4B8")]
	private void _0024NykFWn(_0024lbyfDt _1)
	{
		object obj = this + 136;
		object obj2 = obj;
		Transform[] array = _1._0024KGQMhA;
		_0024lNcuhp obj3 = _1._0024XlHJle;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+18]
		if ((nint)0 < (nint)array.Length)
		{
			// not recovered: Unmanaged memory load: [3CD4E30]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj5 = default;
			obj = obj5;
			// not recovered: Method not found @1833880
		}
		object obj6 = this + 144;
		object obj7 = obj6;
		Vector3[] array2 = obj3._0024qcxWKI;
		// not recovered: Unmanaged memory load: [v406 @ X8_v8+18]
		if ((nint)0 < (nint)array2.Length)
		{
			// not recovered: Unmanaged memory load: [3CD4930]
			object obj8 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj9 = default;
			obj6 = obj9;
			// not recovered: Method not found @1833880
		}
		Transform[] array3 = _1._0024KGQMhA;
		// not recovered: Unmanaged memory load: [3CD5758]
		object obj10 = 0;
		object obj11 = 0;
		object obj12 = 0;
		object obj13 = 0;
		object obj14 = 32;
		object obj15 = 4;
		object obj16 = 0;
		object obj25 = default;
		object obj42 = default;
		object obj44 = default;
		object obj49 = default;
		object obj57 = default;
		object obj74 = default;
		object obj108 = default;
		while (true)
		{
			object obj17 = obj15 - 4;
			if ((nint)obj17 < array3.Length)
			{
				bool flag = (nint)obj17 < array3.Length;
				object obj18 = !flag;
				if (obj18 != null)
				{
					break;
				}
				object obj19 = obj;
				bool flag2 = obj16 == null;
				object obj20 = !flag2;
				if (obj20 == null)
				{
					obj16 = 1;
				}
				// not recovered: Unmanaged memory load: [v411 @ X8_v12 (UnityEngine.Transform[])+v245 @ X27_v5*8]
				object obj24;
				if ((bool)(UnityEngine.Object)0)
				{
					Transform[] array4 = _1._0024KGQMhA;
					bool flag3 = (nint)obj17 < array4.Length;
					object obj21 = !flag3;
					if (obj21 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v408 @ X8_v24 (UnityEngine.Transform[])+v245 @ X27_v5*8]
					Matrix4x4 localToWorldMatrix = ((Transform)0).localToWorldMatrix;
					Matrix4x4[] array5 = obj3._0024QRnGiS;
					bool flag4 = (nint)obj17 < array5.Length;
					object obj22 = !flag4;
					if (obj22 != null)
					{
						break;
					}
					object obj23 = (object)array5 + obj14;
					// not recovered: Method not found @198C7C0
					nint num = unchecked((nint)null);
					obj24 = obj25;
				}
				else
				{
					object obj26 = obj10;
					// not recovered: Unmanaged memory load: [v770 @ X8_v22+98]
					object obj27 = 0;
					// not recovered: Unmanaged memory load: [v771 @ X8_v23+70]
					obj11 = 0;
					// not recovered: Unmanaged memory load: [v771 @ X8_v23+60]
					obj12 = 0;
					// not recovered: Unmanaged memory load: [v771 @ X8_v23+50]
					obj13 = 0;
					// not recovered: Unmanaged memory load: [v771 @ X8_v23+40]
					obj24 = 0;
				}
				// not recovered: Unmanaged memory load: [v240 @ X24_v6+18]
				bool flag5 = (nint)obj17 < 0;
				object obj28 = !flag5;
				if (obj28 != null)
				{
					break;
				}
				object obj29 = obj19 + obj14;
				obj15++;
				obj14 += 64;
				obj29 = obj24;
				array3 = _1._0024KGQMhA;
				bool flag6 = _1._0024KGQMhA == null;
				object obj30 = !flag6;
				if (obj30 != null)
				{
					continue;
				}
				goto IL_0b18;
			}
			Vector3[] array6 = obj3._0024qcxWKI;
			object obj31 = 0;
			while (true)
			{
				if ((nint)obj31 >= array6.Length)
				{
					return;
				}
				BoneWeight[] array7 = obj3._0024rFJIXT;
				bool flag7 = (nint)obj31 < array7.Length;
				object obj32 = !flag7;
				if (obj32 != null)
				{
					break;
				}
				bool flag8 = (nint)obj31 < array6.Length;
				object obj33 = !flag8;
				if (obj33 != null)
				{
					break;
				}
				object obj34 = obj;
				object obj35 = (object)array7 + obj31;
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+30]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v117 @ X13_v6+18]
				bool flag9 = num2 < 0;
				object obj36 = !flag9;
				if (obj36 != null)
				{
					break;
				}
				object obj37 = obj31 * 12;
				object obj38 = (object)array6 + obj37;
				object obj39 = obj34 + 32;
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+30]
				object obj40 = obj39 + 0;
				object obj41 = obj40 * obj42;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+10]
				object obj43 = 0 * obj44;
				// not recovered: Unmanaged memory load: [v97 @ X16_v5+20]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+8]
				object obj45 = num3 * 0;
				// not recovered: Unmanaged memory load: [v97 @ X16_v5+24]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+18]
				object obj46 = num4 * 0;
				object obj47 = obj41 + obj43;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+20]
				object obj48 = 0 * obj49;
				object obj50 = obj45 + obj46;
				// not recovered: Unmanaged memory load: [v97 @ X16_v5+28]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+28]
				object obj51 = num5 * 0;
				object obj52 = obj47 + obj48;
				object obj53 = obj50 + obj51;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+30]
				object obj54 = 0 + obj52;
				// not recovered: Unmanaged memory load: [v813 @ X13_v7+38]
				object obj55 = 0 + obj53;
				object obj56 = obj54 * obj57;
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+20]
				object obj58 = 0 * obj55;
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+24]
				if ((nint)0 > (nint)0)
				{
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+34]
					nint num6 = 0;
					// not recovered: Unmanaged memory load: [v117 @ X13_v6+18]
					bool flag10 = num6 < 0;
					object obj59 = !flag10;
					if (obj59 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+34]
					object obj60 = obj39 + 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+20]
					nint num7 = 0;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+8]
					object obj61 = num7 * 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+24]
					nint num8 = 0;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+18]
					object obj62 = num8 * 0;
					object obj63 = obj60 * obj42;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+10]
					object obj64 = 0 * obj44;
					object obj65 = obj61 + obj62;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+28]
					nint num9 = 0;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+28]
					object obj66 = num9 * 0;
					object obj67 = obj63 + obj64;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+20]
					object obj68 = 0 * obj49;
					object obj69 = obj65 + obj66;
					object obj70 = obj67 + obj68;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+38]
					object obj71 = 0 + obj69;
					// not recovered: Unmanaged memory load: [v858 @ X14_v10+30]
					object obj72 = 0 + obj70;
					object obj73 = obj72 * obj74;
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+24]
					object obj75 = 0 * obj71;
					obj56 += obj73;
					obj58 += obj75;
				}
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+28]
				if ((nint)0 > (nint)0)
				{
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+38]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [v117 @ X13_v6+18]
					bool flag11 = num10 < 0;
					object obj76 = !flag11;
					if (obj76 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+38]
					object obj77 = obj39 + 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+20]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+8]
					object obj78 = num11 * 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+24]
					nint num12 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+18]
					object obj79 = num12 * 0;
					object obj80 = obj77 * obj42;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+10]
					object obj81 = 0 * obj44;
					object obj82 = obj78 + obj79;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+28]
					nint num13 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+28]
					object obj83 = num13 * 0;
					object obj84 = obj80 + obj81;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+20]
					object obj85 = 0 * obj49;
					object obj86 = obj82 + obj83;
					object obj87 = obj84 + obj85;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+38]
					object obj73 = 0;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+38]
					object obj88 = 0 + obj86;
					// not recovered: Unmanaged memory load: [v909 @ X14_v8+30]
					object obj89 = 0 + obj87;
					object obj90 = obj89 * obj57;
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+28]
					object obj91 = 0 * obj88;
					obj56 += obj90;
					obj58 += obj91;
				}
				// not recovered: Unmanaged memory load: [v672 @ X14_v5+2C]
				if ((nint)0 > (nint)0)
				{
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+40]
					nint num14 = 0;
					// not recovered: Unmanaged memory load: [v117 @ X13_v6+18]
					bool flag12 = num14 < 0;
					object obj92 = !flag12;
					if (obj92 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+40]
					object obj93 = obj39 + 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+20]
					nint num15 = 0;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+8]
					object obj94 = num15 * 0;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+24]
					nint num16 = 0;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+18]
					object obj95 = num16 * 0;
					object obj96 = obj93 * obj42;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+10]
					object obj97 = 0 * obj44;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+20]
					object obj73 = 0;
					object obj98 = obj94 + obj95;
					// not recovered: Unmanaged memory load: [v97 @ X16_v5+28]
					nint num17 = 0;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+28]
					object obj99 = num17 * 0;
					object obj100 = obj96 + obj97;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+20]
					object obj101 = 0 * obj49;
					object obj102 = obj98 + obj99;
					object obj103 = obj100 + obj101;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+38]
					object obj104 = 0 + obj102;
					// not recovered: Unmanaged memory load: [v952 @ X11_v9+30]
					object obj105 = 0 + obj103;
					// not recovered: Unmanaged memory load: [v672 @ X14_v5+2C]
					object obj106 = 0 * obj104;
					object obj107 = obj105 * obj108;
					obj58 += obj106;
					obj56 += obj107;
				}
				object obj109 = obj6;
				object obj110 = obj31;
				// not recovered: Unmanaged memory load: [v119 @ X11_v8+18]
				bool flag13 = (nint)obj110 < 0;
				object obj111 = !flag13;
				if (obj111 != null)
				{
					break;
				}
				object obj112 = obj31 * 12;
				object obj113 = obj109 + obj112;
				obj31++;
				array6 = obj3._0024qcxWKI;
				bool flag14 = obj3._0024qcxWKI == null;
				object obj114 = !flag14;
				if (obj114 != null)
				{
					continue;
				}
				goto IL_0b18;
			}
			break;
			IL_0b18:
			throw new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600125E")]
	[Address(RVA = "0x1A5D1EC", Offset = "0x1A591EC", Length = "0x1024")]
	private unsafe void _0024cHVJBh(GorillaBodyRig _1, _0024NyiUvf _2, Vector3 _3, Vector3 _4, float _5, bool _6, Vector3 _7 = default(Vector3), float _8 = 0f)
	{
		bool flag = _2 == null;
		bool flag2 = _6;
		_0024NyiUvf obj = _2;
		Vector3 vector = _4;
		float num = _5;
		float num3 = default;
		float num2 = num3;
		float num5 = default;
		float num4 = num5;
		_0024NyiUvf obj3 = default;
		_0024NyiUvf obj2 = obj3;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		GorillaBodyRig gorillaBodyRig = _1;
		float num7 = default;
		float num6 = num7;
		Vector3 vector2 = _3;
		GorillaBodyRig gorillaBodyRig2 = _1;
		_0024NyiUvf obj4 = _2;
		Vector3 vector3 = _3;
		int num8 = 66646016;
		float num9 = num7;
		float num10 = num5;
		bool flag4 = default;
		GorillaBodyRig gorillaBodyRig3 = default;
		object obj5 = default;
		float num19 = default;
		float num15 = default;
		float num11 = default;
		float num41 = default;
		Vector3 vector9 = default;
		float num43 = default;
		Vector3 vector10 = default;
		Vector3 vector12 = default;
		NullReferenceException ex7;
		if (!flag)
		{
			bool flag3 = _2._0024EYyDqn == null;
			flag2 = _6;
			obj = _2;
			vector = _4;
			num = _5;
			num2 = num3;
			num4 = num5;
			obj2 = obj3;
			enumerator = (List<System.__Canon>.Enumerator)0;
			gorillaBodyRig = _1;
			num6 = num7;
			vector2 = _3;
			flag4 = _6;
			gorillaBodyRig3 = _1;
			gorillaBodyRig2 = _1;
			obj4 = _2;
			vector3 = _3;
			num8 = 66646016;
			num9 = num7;
			num10 = num5;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD47C0]
				obj5 = 0;
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_2._0024EYyDqn).GetEnumerator();
				num4 = num5;
				num11 = 2.139095E+09f;
				int num12 = -1;
				object obj6 = 0;
				Vector3 vector4 = _7;
				// not recovered: Unmanaged memory load: [A1DAD4]
				vector2 = (Vector3)0;
				gorillaBodyRig2 = null;
				obj4 = _2;
				num8 = 66646016;
				float num17 = default;
				Vector3 vector6 = default;
				bool flag15 = default;
				object obj11 = default;
				List<System.__Canon>.Enumerator enumerator3 = default;
				float num44 = default;
				Vector3 vector11 = default;
				float num40;
				float num42;
				while (true)
				{
					IL_3292:
					bool flag5 = enumerator.MoveNext();
					bool flag6 = !flag5;
					num6 = (float)vector4;
					if (flag6)
					{
						break;
					}
					_0024lbyfDt obj8;
					if (obj3 != null)
					{
						bool flag7 = obj6 == null;
						object obj7 = !flag7;
						if (obj7 == null)
						{
							obj6 = 1;
						}
						bool flag8 = (UnityEngine.Object)(object)obj3._0024EYyDqn;
						bool flag9 = !flag8;
						obj4 = obj3;
						if (flag9)
						{
							continue;
						}
						bool flag10 = obj3._0024EYyDqn == null;
						obj8 = null;
						if (!flag10)
						{
							GameObject gameObject = ((Component)(object)obj3._0024EYyDqn).gameObject;
							bool flag11 = (object)gameObject == null;
							obj8 = null;
							if (flag11)
							{
								goto IL_2f56;
							}
							bool activeInHierarchy = gameObject.activeInHierarchy;
							bool flag12 = !activeInHierarchy;
							obj4 = obj3;
							if (flag12)
							{
								continue;
							}
							_0024NykFWn((_0024lbyfDt)(object)obj3);
							// not recovered: Unmanaged memory load: [v486 @ stack_-D8 (Wounds+$NyiUvf)+20]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [v486 @ stack_-D8 (Wounds+$NyiUvf)+20]
							bool flag13 = (nint)0 == 0;
							num6 = (float)vector4;
							if (flag13)
							{
								goto IL_0745;
							}
							object obj10 = obj11;
							float num13 = num4;
							bool flag14 = flag15;
							float num14 = num15;
							float num16 = num17;
							float num18 = num19;
							object obj12 = 0;
							float num20 = num11;
							int num21 = num12;
							Vector3 vector5 = vector2;
							GorillaBodyRig gorillaBodyRig4 = gorillaBodyRig2;
							int num22 = 0;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v2003 @ X8_v107+10]
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [v2003 @ X8_v107+10]
								bool flag16 = (nint)0 == 0;
								obj11 = obj10;
								num4 = num13;
								flag15 = flag14;
								num15 = num14;
								num17 = num16;
								num19 = num18;
								num11 = num20;
								obj8 = (_0024lbyfDt)(object)obj3;
								vector2 = vector5;
								gorillaBodyRig2 = gorillaBodyRig4;
								num8 = num22;
								if (flag16)
								{
									break;
								}
								int num23 = num22;
								// not recovered: Unmanaged memory load: [v1603 @ X8_v108+18]
								bool flag17 = (nint)num23 >= (nint)0;
								obj11 = obj10;
								num4 = num13;
								flag15 = flag14;
								num15 = num14;
								num17 = num16;
								num19 = num18;
								num11 = num20;
								num12 = num21;
								vector2 = vector5;
								gorillaBodyRig2 = gorillaBodyRig4;
								obj4 = obj3;
								num8 = num22;
								if (flag17)
								{
									goto IL_3292;
								}
								Vector3[] array = _0024wxonmI;
								bool flag18 = _0024wxonmI == null;
								obj11 = obj10;
								num4 = num13;
								flag15 = flag14;
								num15 = num14;
								num17 = num16;
								num19 = num18;
								num11 = num20;
								gorillaBodyRig = (GorillaBodyRig)(object)obj3;
								num6 = (float)vector4;
								vector2 = vector5;
								gorillaBodyRig2 = gorillaBodyRig4;
								num8 = num22;
								if (!flag18)
								{
									bool flag19 = num22 < array.Length;
									object obj14 = !flag19;
									obj11 = obj10;
									num4 = num13;
									flag15 = flag14;
									num15 = num14;
									num17 = num16;
									num19 = num18;
									num11 = num20;
									obj8 = (_0024lbyfDt)(object)obj3;
									vector2 = vector5;
									gorillaBodyRig2 = gorillaBodyRig4;
									num8 = num22;
									if (obj14 == null)
									{
										object obj15 = (object)_0024wxonmI + obj12;
										// not recovered: Unmanaged memory load: [v2022 @ X8_v111+20]
										num19 = 0f - (float)_3;
										// not recovered: Unmanaged memory load: [v2022 @ X8_v111+24]
										float num24 = 0f - num7;
										// not recovered: Unmanaged memory load: [v2022 @ X8_v111+28]
										num17 = 0f - num5;
										float num25 = (float)_4 * num19;
										float num26 = (float)vector6 * num24;
										float num27 = num25 + num26;
										num6 = num3 * num17;
										num15 = num6 + num27;
										bool flag20 = num15 < 0f;
										object obj16 = !flag20;
										flag15 = (byte)(int)(~obj16) != 0;
										bool flag21;
										bool flag22;
										bool flag23;
										if (!flag15)
										{
											double num28 = (double)num15 - 1.0;
											flag21 = num28 < 0.0;
											flag22 = num28 == 0.0;
											object obj17 = (double)num15 ^ 1.0;
											object obj18 = (double)num15 ^ num28;
											object obj19 = obj17 & obj18;
											flag23 = (nint)obj19 < 0;
										}
										else
										{
											flag23 = false;
											flag22 = false;
											flag21 = false;
										}
										bool flag24 = flag21 == flag23;
										obj11 = !flag22;
										object obj20 = flag24 & obj11;
										num11 = num20;
										vector2 = (Vector3)1.0;
										if (obj20 == null)
										{
											float num29 = num3 * num15;
											float num30 = (float)_4 * num15;
											float num31 = (float)vector6 * num15;
											num13 = num17 - num29;
											float num32 = num19 - num30;
											float num33 = num24 - num31;
											float num34 = num32 * num32;
											float num35 = num33 * num33;
											float num36 = num34 + num35;
											num6 = num13 * num13;
											vector2 = (Vector3)(num6 + num36);
											// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
											Vector3 vector7 = vector2;
											// not recovered: Unmanaged memory load: [A1DB10]
											object obj21 = vector7 - 0;
											bool flag25 = obj21 == null;
											obj11 = !flag25;
											Vector3 vector8 = vector2;
											// not recovered: Unmanaged memory load: [A1DB10]
											bool flag26 = vector8 > (object)0;
											num11 = num20;
											if (!flag26)
											{
												float num37 = (float)vector2;
												// not recovered: Unmanaged memory load: [A1DAD4]
												float num38 = num37 + 0f;
												flag15 = !(num38 < 0f);
												if (!flag15)
												{
													num38 = 0f;
												}
												double num39 = (double)num38 * 6.0;
												vector2 = (Vector3)((double)num15 + num39);
												bool flag27 = vector2 >= (object)num20;
												num11 = num20;
												num6 = num20;
												if (!flag27)
												{
													num11 = (float)vector2;
													num21 = num22;
													num6 = num20;
													gorillaBodyRig4 = (GorillaBodyRig)(object)obj3;
												}
											}
										}
										// not recovered: Unmanaged memory load: [v486 @ stack_-D8 (Wounds+$NyiUvf)+20]
										obj9 = 0;
										num8 = num22 + 1;
										obj12 += 12;
										// not recovered: Unmanaged memory load: [v486 @ stack_-D8 (Wounds+$NyiUvf)+20]
										bool flag28 = (nint)0 == 0;
										object obj22 = !flag28;
										num4 = num13;
										num12 = num21;
										gorillaBodyRig2 = gorillaBodyRig4;
										obj10 = obj11;
										flag14 = flag15;
										num14 = num15;
										num16 = num17;
										num18 = num19;
										num20 = num11;
										vector4 = (Vector3)num6;
										vector5 = vector2;
										num22 = num8;
										if (obj22 != null)
										{
											continue;
										}
										goto IL_0745;
									}
									goto IL_2f72;
								}
								goto IL_2f90;
							}
							goto IL_2f64;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
						obj8 = null;
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_2f56;
					IL_2f56:
					NullReferenceException ex3 = new NullReferenceException();
					goto IL_2f64;
					IL_2f64:
					NullReferenceException ex4 = new NullReferenceException();
					goto IL_2f72;
					IL_0745:
					obj4 = obj3;
					throw new NullReferenceException();
					IL_2f90:
					NullReferenceException ex5 = new NullReferenceException();
					flag2 = _6;
					obj = _2;
					vector = _4;
					num = _5;
					num2 = num3;
					// not recovered: Unmanaged memory load: [A1DAD4]
					num40 = 0f;
					obj2 = null;
					enumerator = enumerator3;
					num41 = 0f;
					num42 = _8;
					vector9 = _7;
					num43 = num44;
					vector10 = vector11;
					vector12 = (Vector3)(&enumerator);
					flag4 = _6;
					gorillaBodyRig3 = _1;
					obj4 = obj3;
					goto IL_302e;
					IL_2f72:
					IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
					gorillaBodyRig = (GorillaBodyRig)(object)obj8;
					num6 = (float)vector4;
					goto IL_2f90;
				}
				// not recovered: Method not found @277284C
				flag2 = _6;
				obj = _2;
				vector = _4;
				num = _5;
				num2 = num3;
				// not recovered: Unmanaged memory load: [A1DAD4]
				num40 = 0f;
				obj2 = null;
				enumerator = enumerator3;
				num41 = 0f;
				num42 = _8;
				vector9 = _7;
				num43 = num44;
				vector10 = vector11;
				gorillaBodyRig = null;
				vector12 = (Vector3)(&enumerator);
				flag4 = _6;
				gorillaBodyRig3 = _1;
				ex7 = (NullReferenceException)(&enumerator);
				vector3 = _3;
				num9 = num7;
				num10 = num5;
				goto IL_3058;
			}
		}
		goto IL_302e;
		IL_27d5:
		Mesh mesh;
		Vector3[] array2 = default;
		mesh.normals = array2;
		Vector4[] array3 = default;
		mesh.tangents = array3;
		Vector3 vector13;
		vector = vector13;
		float num45 = default;
		num4 = num45;
		Vector3 vector14;
		num15 = (float)vector14;
		float num47 = default;
		float num46 = num47;
		float num48;
		Vector3 vector15 = (Vector3)num48;
		float num49 = default;
		num6 = num49;
		Quaternion quaternion;
		vector2 = (Vector3)quaternion;
		Vector3 direction = vector9;
		goto IL_367e;
		IL_367e:
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj23 = 0;
		GameObject gameObject2 = new GameObject((string)((int*)num8)->m_value);
		bool flag29 = ((UnityEngine.Object)gorillaBodyRig2).m_CachedPtr == (IntPtr)0;
		flag2 = false;
		obj = null;
		float num50 = (float)vector13;
		Vector3 vector16;
		float num51 = (float)vector16;
		float num52 = (float)quaternion;
		num19 = (float)vector15;
		gorillaBodyRig = (GorillaBodyRig)((int*)num8)->m_value;
		if (!flag29)
		{
			GameObject gameObject3 = ((Component)(nint)((UnityEngine.Object)gorillaBodyRig2).m_CachedPtr).gameObject;
			bool flag30 = (object)gameObject3 == null;
			flag2 = false;
			obj = null;
			num50 = (float)vector13;
			num51 = (float)vector16;
			num52 = (float)quaternion;
			num19 = (float)vector15;
			gorillaBodyRig = null;
			if (!flag30)
			{
				int layer = gameObject3.layer;
				bool flag31 = (object)gameObject2 == null;
				flag2 = false;
				obj = null;
				num50 = (float)vector13;
				num51 = (float)vector16;
				num52 = (float)quaternion;
				num19 = (float)vector15;
				gorillaBodyRig = null;
				if (!flag31)
				{
					gameObject2.layer = layer;
					Transform transform = gameObject2.transform;
					bool flag32 = (object)transform == null;
					flag2 = false;
					obj = null;
					num50 = (float)vector13;
					num51 = (float)vector16;
					num52 = (float)quaternion;
					num19 = (float)vector15;
					gorillaBodyRig = null;
					if (!flag32)
					{
						transform.SetParent((Transform)(object)obj4, worldPositionStays: false);
						// not recovered: Unmanaged memory load: [3CD4948]
						object obj24 = 0;
						gorillaBodyRig = (GorillaBodyRig)obj24;
						// not recovered: Method not found @1E8AC94
						MeshFilter meshFilter = default;
						bool flag33 = (object)meshFilter == null;
						flag2 = false;
						obj = null;
						num50 = (float)vector13;
						num51 = (float)vector16;
						num52 = (float)quaternion;
						num19 = (float)vector15;
						if (!flag33)
						{
							meshFilter.sharedMesh = mesh;
							// not recovered: Unmanaged memory load: [3CD4950]
							object obj25 = 0;
							// not recovered: Method not found @1E8AC94
							Material material;
							if (vector10 > (object)0)
							{
								// not recovered: Unmanaged memory load: [3CD8458]
								object obj26 = 0;
								object obj27 = obj26;
								// not recovered: Unmanaged memory load: [v2569 @ X8_v40+98]
								object obj28 = 0;
								// not recovered: Unmanaged memory load: [v2570 @ X8_v41+8]
								material = (Material)0;
							}
							else
							{
								Material material2 = GunFX._0024TuhcKq;
								material = material2;
							}
							Renderer renderer = default;
							bool flag34 = (object)renderer == null;
							flag2 = false;
							obj = null;
							num50 = (float)vector13;
							num51 = (float)vector16;
							num52 = (float)quaternion;
							num19 = (float)vector15;
							gorillaBodyRig = (GorillaBodyRig)(object)material;
							vector2 = vector10;
							if (!flag34)
							{
								renderer.sharedMaterial = material;
								renderer.shadowCastingMode = ShadowCastingMode.Off;
								renderer.receiveShadows = false;
								// not recovered: Unmanaged memory load: [A1E02C]
								num6 = 0f;
								// not recovered: Unmanaged memory load: [A1D960]
								nint num53 = 0;
								// not recovered: Unmanaged memory load: [A1E02C]
								float num54 = UnityEngine.Random.Range(num53, 0f);
								// not recovered: Unmanaged memory load: [3CD84D8]
								object obj29 = 0;
								object obj30 = new object();
								bool flag35 = obj30 == null;
								flag2 = false;
								obj = null;
								num50 = (float)vector13;
								num51 = (float)vector16;
								num52 = (float)quaternion;
								num19 = (float)vector15;
								gorillaBodyRig = null;
								vector2 = (Vector3)num54;
								gorillaBodyRig2 = (GorillaBodyRig)obj30;
								if (!flag35)
								{
									object obj31 = obj30 + 16;
									obj31 = gameObject2;
									// not recovered: Method not found @1833880
									object obj32 = obj30 + 24;
									obj32 = mesh;
									// not recovered: Method not found @1833880
									object obj33 = obj30 + 32;
									obj33 = renderer;
									// not recovered: Method not found @1833880
									object obj34 = obj30 + 40;
									obj34 = gorillaBodyRig3;
									// not recovered: Method not found @1833880
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									_ = 0;
									float time = Time.time;
									bool flag36 = !flag4;
									float num55 = 0f;
									if (!flag36)
									{
										float time2 = Time.time;
										num55 = time2 + bleedTime;
									}
									float time3 = Time.time;
									// not recovered: Unmanaged memory load: [A1DF3C]
									num6 = 0f;
									object obj35 = obj30 + 96;
									obj35 = obj4;
									float num56 = time3;
									// not recovered: Unmanaged memory load: [A1DF3C]
									float num57 = num56 + 0f;
									// not recovered: Method not found @1833880
									bool flag37 = obj4 == null;
									flag2 = false;
									obj = null;
									num50 = (float)vector13;
									num51 = (float)vector16;
									num52 = (float)quaternion;
									num19 = (float)vector15;
									gorillaBodyRig = (GorillaBodyRig)(object)obj4;
									vector2 = vector10;
									gorillaBodyRig2 = (GorillaBodyRig)obj30;
									if (!flag37)
									{
										Vector3 vector17 = ((Transform)(object)obj4).InverseTransformDirection(direction);
										((GorillaBodyRig)obj30).leftLower = (Transform)num43;
										Vector3 vector18 = ((Transform)(object)obj4).InverseTransformPoint(vector15);
										((GorillaBodyRig)obj30).rightUpper = (Transform)vector15;
										((GorillaBodyRig)obj30).rightLower = (Transform)num46;
										_0024xwvARl((_0024gRULNK)obj30, 1f);
										List<System.__Canon> list = (List<System.__Canon>)(object)_0024ByZffg;
										bool flag38 = _0024ByZffg == null;
										flag2 = false;
										obj = null;
										num50 = (float)vector13;
										num51 = (float)vector16;
										num52 = (float)quaternion;
										num4 = num46;
										num19 = (float)vector15;
										gorillaBodyRig = (GorillaBodyRig)obj30;
										num6 = num15;
										vector2 = (Vector3)1.0;
										gorillaBodyRig2 = (GorillaBodyRig)obj30;
										if (!flag38)
										{
											System.__Canon[] items = list._items;
											int version = list._version + 1;
											list._version = version;
											bool flag39 = list._items == null;
											flag2 = false;
											obj = null;
											num50 = (float)vector13;
											num51 = (float)vector16;
											num52 = (float)quaternion;
											num4 = num46;
											num19 = (float)vector15;
											gorillaBodyRig = (GorillaBodyRig)obj30;
											num6 = num15;
											vector2 = (Vector3)1.0;
											gorillaBodyRig2 = (GorillaBodyRig)obj30;
											if (!flag39)
											{
												version = list._size;
												bool flag40 = list._size < items.Length;
												object obj36 = !flag40;
												if (obj36 == null)
												{
													int size = list._size + 1;
													list._size = size;
													bool flag41 = list._size < items.Length;
													object obj37 = !flag41;
													flag2 = false;
													obj = null;
													num50 = (float)vector13;
													num51 = (float)vector16;
													num52 = (float)quaternion;
													num4 = num46;
													num19 = (float)vector15;
													gorillaBodyRig = (GorillaBodyRig)obj30;
													num6 = num15;
													vector2 = (Vector3)1.0;
													gorillaBodyRig2 = (GorillaBodyRig)obj30;
													if (obj37 == null)
													{
														object obj38 = list._items + list._size;
														object obj39 = obj38 + 32;
														obj39 = obj30;
														// not recovered: Method not found @1833880
														return;
													}
													goto IL_303c;
												}
												((List<System.__Canon>)(object)_0024ByZffg).AddWithResize((System.__Canon)obj30);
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
		goto IL_302e;
		IL_3058:
		object obj40 = default;
		object obj42;
		while (true)
		{
			// not recovered: Method not found @186C100
			NullReferenceException ex8 = new NullReferenceException();
			NullReferenceException ex9 = new NullReferenceException();
			float num58;
			NullReferenceException ex10;
			if ((nint)gorillaBodyRig == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				num58 = num41;
				obj2 = (_0024NyiUvf)1;
			}
			else
			{
				bool flag42 = (nint)gorillaBodyRig != 1;
				ex10 = ex9;
				if (flag42)
				{
					goto IL_38a2;
				}
				// not recovered: Method not found @3AE3D70
				num58 = (float)obj40;
				// not recovered: Method not found @3AE3D80
				num41 = (float)obj40;
			}
			// not recovered: Method not found @277284C
			bool flag43 = num58 == 0f;
			object obj41 = !flag43;
			if (obj41 == null)
			{
				num46 = num47;
				gorillaBodyRig = null;
				ex7 = (NullReferenceException)vector12;
				obj42 = 0;
				bool flag44 = obj2 == null;
				object obj43 = !flag44;
				if (obj43 == null)
				{
					break;
				}
				continue;
			}
			OutOfMemoryException ex11 = new OutOfMemoryException();
			ex10 = (NullReferenceException)(object)ex11;
			gorillaBodyRig = null;
			goto IL_38a2;
			IL_38a2:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		bool flag45 = (nint)obj42 == 13;
		vector13 = (Vector3)num50;
		vector16 = (Vector3)num51;
		quaternion = (Quaternion)num52;
		vector14 = (Vector3)num15;
		num48 = num19;
		if (!flag45)
		{
			bool flag46 = obj42 == null;
			object obj44 = !flag46;
			vector13 = (Vector3)num50;
			vector16 = (Vector3)num51;
			quaternion = (Quaternion)num52;
			vector14 = (Vector3)num15;
			num48 = num19;
			if (obj44 != null)
			{
				return;
			}
		}
		List<int> list2 = _0024zUyHZe;
		bool flag47 = _0024zUyHZe == null;
		num50 = (float)vector13;
		num51 = (float)vector16;
		num52 = (float)quaternion;
		num15 = (float)vector14;
		num19 = num48;
		if (!flag47)
		{
			// not recovered: Unmanaged memory load: [v695 @ X8_v16 (System.Collections.Generic.List`1<System.Int32>)+18]
			if ((nint)0 == 0)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4B38]
			object obj45 = 0;
			mesh = new Mesh();
			bool flag48 = (object)mesh == null;
			num50 = (float)vector13;
			num51 = (float)vector16;
			num52 = (float)quaternion;
			num15 = (float)vector14;
			num19 = num48;
			gorillaBodyRig = null;
			if (!flag48)
			{
				// not recovered: Unmanaged memory load: [3CD84E0]
				num8 = 0;
				mesh.name = (string)((int*)num8)->m_value;
				mesh.SetVertices(_0024CvwuRy);
				mesh.SetUVs(0, _0024wBuCAc);
				mesh.SetTriangles(_0024zUyHZe, 0);
				mesh.RecalculateBounds();
				bool flag49 = vector10 <= (object)0;
				num15 = (float)vector14;
				vector15 = (Vector3)num48;
				vector2 = vector10;
				direction = vector9;
				if (flag49)
				{
					goto IL_367e;
				}
				bool flag50 = obj4 == null;
				flag2 = false;
				obj = null;
				num50 = (float)vector13;
				num51 = (float)vector16;
				num52 = (float)quaternion;
				num15 = (float)vector14;
				num19 = num48;
				gorillaBodyRig = null;
				vector2 = vector10;
				if (!flag50)
				{
					Vector3 vector19 = ((Transform)(object)obj4).InverseTransformDirection(vector16);
					object obj46 = obj5;
					// not recovered: Unmanaged memory load: [v2275 @ X8_v42+98]
					object obj47 = 0;
					// not recovered: Unmanaged memory load: [v2276 @ X8_v43+3C]
					Vector3 vector6 = (Vector3)0;
					// not recovered: Unmanaged memory load: [v2276 @ X8_v43+40]
					num2 = 0f;
					// not recovered: Unmanaged memory load: [v2276 @ X8_v43+44]
					num = 0f;
					Quaternion quaternion2 = quaternion;
					// not recovered: Unmanaged memory load: [v2276 @ X8_v43+3C]
					Vector3 vector20 = quaternion2 * (Vector3)0;
					Vector3 vector21 = ((Transform)(object)obj4).InverseTransformDirection((Vector3)quaternion);
					List<Vector3> list3 = _0024CvwuRy;
					bool flag51 = _0024CvwuRy == null;
					flag2 = false;
					obj = null;
					num50 = (float)vector13;
					num51 = (float)vector16;
					num52 = (float)quaternion;
					vector = vector13;
					num4 = num45;
					num15 = (float)vector14;
					num19 = num48;
					gorillaBodyRig = null;
					num6 = num49;
					vector2 = (Vector3)quaternion;
					if (!flag51)
					{
						// not recovered: Unmanaged memory load: [3CD4930]
						object obj48 = 0;
						// not recovered: Unmanaged memory load: [v697 @ X8_v44 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						gorillaBodyRig = (GorillaBodyRig)0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						List<Vector3> list4 = _0024CvwuRy;
						bool flag52 = _0024CvwuRy == null;
						flag2 = false;
						obj = null;
						num50 = (float)vector13;
						num51 = (float)vector16;
						num52 = (float)quaternion;
						vector = vector13;
						num4 = num45;
						num15 = num49;
						num19 = num45;
						num6 = num49;
						vector2 = (Vector3)quaternion;
						if (!flag52)
						{
							// not recovered: Unmanaged memory load: [3CD4E10]
							object obj49 = 0;
							// not recovered: Unmanaged memory load: [v698 @ X8_v45 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
							gorillaBodyRig = (GorillaBodyRig)0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							bool flag53 = array2 == null;
							flag2 = false;
							obj = null;
							num50 = (float)vector13;
							num51 = (float)vector16;
							num52 = (float)quaternion;
							vector = vector13;
							num4 = num45;
							num15 = num49;
							num19 = num45;
							num6 = num49;
							vector2 = (Vector3)quaternion;
							if (!flag53)
							{
								if (array2.Length < 1)
								{
									goto IL_27d5;
								}
								System.Threading.SparselyPopulatedArray<System.Threading.CancellationCallbackInfo>[] array4 = (System.Threading.SparselyPopulatedArray<System.Threading.CancellationCallbackInfo>[])(array2.Length & 0xFFFFFFFFL);
								object obj50 = array2 + 40;
								int num59 = array3 + 44;
								object obj51 = 0;
								while (true)
								{
									bool flag54 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj51) < System.Runtime.CompilerServices.Unsafe.As<System.Threading.SparselyPopulatedArray<System.Threading.CancellationCallbackInfo>[], UIntPtr>(ref array4);
									object obj52 = !flag54;
									flag2 = false;
									obj = null;
									num50 = (float)vector13;
									num51 = (float)vector16;
									num52 = (float)quaternion;
									vector = vector13;
									int version = num59;
									num4 = num45;
									num15 = num49;
									num19 = num45;
									num6 = num49;
									vector2 = (Vector3)quaternion;
									if (obj52 != null)
									{
										break;
									}
									obj50 = num11;
									bool flag55 = array3 == null;
									flag2 = false;
									obj = null;
									num50 = (float)vector13;
									num51 = (float)vector16;
									num52 = (float)quaternion;
									vector = vector13;
									version = num59;
									num4 = num45;
									num15 = num49;
									num19 = num45;
									num6 = num49;
									vector2 = (Vector3)quaternion;
									if (!flag55)
									{
										bool flag56 = (nint)obj51 < array3.Length;
										object obj53 = !flag56;
										flag2 = false;
										obj = null;
										num50 = (float)vector13;
										num51 = (float)vector16;
										num52 = (float)quaternion;
										vector = vector13;
										version = num59;
										num4 = num45;
										num15 = num49;
										num19 = num45;
										num6 = num49;
										vector2 = (Vector3)quaternion;
										if (obj53 != null)
										{
											break;
										}
										obj51++;
										obj50 += 12;
										((int*)num59)->m_value = 1065353216;
										version = num59 + 16;
										bool flag57 = (nint)obj51 < array2.Length;
										array4 = (System.Threading.SparselyPopulatedArray<System.Threading.CancellationCallbackInfo>[])array2.Length;
										num59 = version;
										if (flag57)
										{
											continue;
										}
										goto IL_27d5;
									}
									goto IL_302e;
								}
								goto IL_303c;
							}
						}
					}
				}
			}
		}
		goto IL_302e;
		IL_303c:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		ex7 = new NullReferenceException();
		goto IL_3058;
		IL_302e:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_303c;
	}

	[Token(Token = "0x600125F")]
	[Address(RVA = "0x1A5E760", Offset = "0x1A5A760", Length = "0x2B0")]
	private Vector3 _0024ueIhQd(_0024lNcuhp _1, Vector3 _2, float _3, Vector3 _4)
	{
		List<int> list = _0024WzUvbw;
		Vector3 result;
		if (_0024WzUvbw != null)
		{
			// not recovered: Unmanaged memory load: [v68 @ X8_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]
			object obj = (nint)0 + (nint)1;
			_ = 0;
			if (_1 != null)
			{
				int[] array = _1._0024NgWTqG;
				if (_1._0024NgWTqG != null)
				{
					object obj3 = default;
					object obj2 = obj3;
					object obj5 = default;
					object obj4 = obj5;
					result = (Vector3)this;
					int num = 0;
					object obj24 = default;
					object obj27 = default;
					while (true)
					{
						bool flag = num < array.Length;
						object obj6 = !flag;
						if (num >= array.Length)
						{
							break;
						}
						if (obj6 == null)
						{
							Vector3[] array2 = _0024wxonmI;
							if (_0024wxonmI == null)
							{
								goto IL_0885;
							}
							object obj7 = array + num;
							// not recovered: Unmanaged memory load: [v509 @ X11_v5+20]
							bool flag2 = (nint)0 < (nint)array2.Length;
							object obj8 = !flag2;
							if (obj8 == null)
							{
								object obj9 = num + 1;
								bool flag3 = (nint)obj9 < array.Length;
								object obj10 = !flag3;
								if (obj10 == null)
								{
									object obj11 = (object)array + obj9;
									// not recovered: Unmanaged memory load: [v512 @ X12_v6+20]
									bool flag4 = (nint)0 < (nint)array2.Length;
									object obj12 = !flag4;
									if (obj12 == null)
									{
										object obj13 = num + 2;
										bool flag5 = (nint)obj13 < array.Length;
										object obj14 = !flag5;
										if (obj14 == null)
										{
											object obj15 = (object)array + obj13;
											// not recovered: Unmanaged memory load: [v515 @ X8_v9+20]
											bool flag6 = (nint)0 < (nint)array2.Length;
											object obj16 = !flag6;
											if (obj16 == null)
											{
												// not recovered: Unmanaged memory load: [v509 @ X11_v5+20]
												object obj17 = (nint)0 * (nint)12;
												object obj18 = (object)_0024wxonmI + obj17;
												// not recovered: Unmanaged memory load: [v512 @ X12_v6+20]
												object obj19 = (nint)0 * (nint)12;
												object obj20 = (object)_0024wxonmI + obj19;
												// not recovered: Unmanaged memory load: [v515 @ X8_v9+20]
												object obj21 = (nint)0 * (nint)12;
												object obj22 = (object)_0024wxonmI + obj21;
												// not recovered: Unmanaged memory load: [v243 @ X10_v8+28]
												object obj23 = 0 - obj24;
												// not recovered: Unmanaged memory load: [v243 @ X10_v8+20]
												object obj25 = 0 - _2;
												// not recovered: Unmanaged memory load: [v243 @ X10_v8+24]
												object obj26 = 0 - obj27;
												// not recovered: Unmanaged memory load: [v226 @ X11_v7+20]
												object obj28 = 0 - _2;
												// not recovered: Unmanaged memory load: [v226 @ X11_v7+24]
												object obj29 = 0 - obj27;
												// not recovered: Unmanaged memory load: [v271 @ X8_v11+20]
												object obj30 = 0 - _2;
												// not recovered: Unmanaged memory load: [v271 @ X8_v11+24]
												object obj31 = 0 - obj27;
												object obj32 = obj23 * obj23;
												object obj33 = obj25 * obj25;
												object obj34 = obj26 * obj26;
												object obj35 = obj28 * obj28;
												object obj36 = obj29 * obj29;
												// not recovered: Unmanaged memory load: [v226 @ X11_v7+28]
												object obj37 = 0 - obj24;
												object obj38 = obj30 * obj30;
												object obj39 = obj31 * obj31;
												object obj40 = obj33 + obj34;
												// not recovered: Unmanaged memory load: [v271 @ X8_v11+28]
												object obj41 = 0 - obj24;
												object obj42 = obj35 + obj36;
												object obj43 = obj37 * obj37;
												object obj44 = obj40 + obj32;
												object obj45 = obj38 + obj39;
												object obj46 = obj41 * obj41;
												object obj47 = obj42 + obj43;
												float num2 = (float)obj44 - _3;
												bool flag7 = num2 < 0f;
												bool flag8 = num2 == 0f;
												object obj48 = obj44 ^ _3;
												object obj49 = obj44 ^ num2;
												object obj50 = obj48 & obj49;
												bool flag9 = (nint)obj50 < 0;
												object obj51 = obj45 + obj46;
												bool flag10 = flag7 == flag9;
												object obj52 = !flag8;
												object obj53 = flag10 & obj52;
												object obj54 = ~obj53;
												bool flag11;
												bool flag12;
												bool flag13;
												if (obj54 == null)
												{
													float num3 = (float)obj47 - _3;
													flag11 = num3 < 0f;
													flag12 = num3 == 0f;
													object obj55 = obj47 ^ _3;
													object obj56 = obj47 ^ num3;
													object obj57 = obj55 & obj56;
													flag13 = (nint)obj57 < 0;
												}
												else
												{
													flag13 = false;
													flag12 = true;
													flag11 = false;
												}
												bool flag14 = flag11 == flag13;
												object obj58 = !flag12;
												object obj59 = flag14 & obj58;
												object obj60 = ~obj59;
												bool flag15;
												bool flag16;
												bool flag17;
												if (obj60 == null)
												{
													float num4 = (float)obj51 - _3;
													flag15 = num4 < 0f;
													flag16 = num4 == 0f;
													object obj61 = obj51 ^ _3;
													object obj62 = obj51 ^ num4;
													object obj63 = obj61 & obj62;
													flag17 = (nint)obj63 < 0;
												}
												else
												{
													flag17 = false;
													flag16 = true;
													flag15 = false;
												}
												bool flag18 = flag15 == flag17;
												object obj64 = !flag16;
												object obj65 = flag18 & obj64;
												if (obj65 == null)
												{
													// not recovered: Unmanaged memory load: [v226 @ X11_v7+24]
													nint num5 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+24]
													object obj66 = num5 - 0;
													// not recovered: Unmanaged memory load: [v226 @ X11_v7+28]
													nint num6 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+28]
													object obj67 = num6 - 0;
													// not recovered: Unmanaged memory load: [v271 @ X8_v11+24]
													nint num7 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+24]
													object obj68 = num7 - 0;
													// not recovered: Unmanaged memory load: [v271 @ X8_v11+28]
													nint num8 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+28]
													object obj69 = num8 - 0;
													// not recovered: Unmanaged memory load: [v226 @ X11_v7+20]
													nint num9 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+20]
													object obj70 = num9 - 0;
													// not recovered: Unmanaged memory load: [v271 @ X8_v11+20]
													nint num10 = 0;
													// not recovered: Unmanaged memory load: [v243 @ X10_v8+20]
													object obj71 = num10 - 0;
													object obj72 = obj67 * obj68;
													object obj73 = obj66 * obj69;
													object obj74 = obj67 * obj71;
													object obj75 = obj70 * obj69;
													object obj76 = obj66 * obj71;
													object obj77 = obj73 - obj72;
													object obj78 = obj70 * obj68;
													object obj79 = obj74 - obj75;
													object obj80 = obj78 - obj76;
													object obj81 = _4 * obj77;
													object obj82 = obj4 * obj79;
													object obj83 = obj81 + obj82;
													object obj84 = obj2 * obj80;
													object obj85 = obj84 + obj83;
													if ((nint)obj85 < 0)
													{
														List<int> list2 = _0024WzUvbw;
														if (_0024WzUvbw != null)
														{
															// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+10]
															object obj86 = 0;
															// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+1C]
															object obj87 = (nint)0 + (nint)1;
															// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+10]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+18]
																nint num11 = 0;
																// not recovered: Unmanaged memory load: [v272 @ X8_v14+18]
																bool flag19 = num11 < 0;
																object obj88 = !flag19;
																if (obj88 == null)
																{
																	// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+18]
																	object obj89 = (nint)0 + (nint)1;
																	// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+18]
																	nint num12 = 0;
																	// not recovered: Unmanaged memory load: [v272 @ X8_v14+18]
																	bool flag20 = num12 < 0;
																	object obj90 = !flag20;
																	if (obj90 != null)
																	{
																		goto IL_08a0;
																	}
																	// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+10]
																	nint num13 = 0;
																	// not recovered: Unmanaged memory load: [v260 @ X0_v9 (System.Collections.Generic.List`1<System.Int32>)+18]
																	object obj91 = num13 + 0;
																}
																else
																{
																	_0024WzUvbw.AddWithResize(num);
																}
																obj2 = obj3;
																obj4 = obj5;
																result = (Vector3)_0024WzUvbw;
																goto IL_0948;
															}
														}
														goto IL_0885;
													}
												}
												goto IL_0948;
											}
										}
									}
								}
							}
						}
						goto IL_08a0;
						IL_0948:
						array = _1._0024NgWTqG;
						num += 3;
						bool flag21 = _1._0024NgWTqG == null;
						object obj92 = !flag21;
						if (obj92 != null)
						{
							continue;
						}
						goto IL_0885;
						IL_08a0:
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
						return (Vector3)ex;
					}
					goto IL_089b;
				}
			}
		}
		goto IL_0885;
		IL_089b:
		return result;
		IL_0885:
		NullReferenceException ex2 = new NullReferenceException();
		result = (Vector3)ex2;
		goto IL_089b;
	}

	[Token(Token = "0x6001260")]
	[Address(RVA = "0x1A5EA10", Offset = "0x1A5AA10", Length = "0xB70")]
	private unsafe void _0024oKmcUV(_0024lNcuhp _1, Transform _2, Vector3 _3, Vector3 _4, Vector3 _5, Vector3 _6, int _7, float _8)
	{
		bool flag = _0024WzUvbw == null;
		Vector3 vector = (Vector3)0;
		if (flag)
		{
			goto IL_1f1f;
		}
		// not recovered: Unmanaged memory load: [3CD84F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5438]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD57B0]
		object obj3 = 0;
		List<int>.Enumerator enumerator = _0024WzUvbw.GetEnumerator();
		int num = _7 + 3;
		bool flag2 = _7 < 0;
		int num2 = _7 ^ _7;
		int num3 = _7 & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag2 == flag3;
		object obj4 = !flag4;
		object obj5 = ~obj4;
		if (obj5 != null)
		{
			num = _7;
		}
		int num4 = num >> 2;
		int num5 = (int)(num & 0xFFFFFFFCL);
		object obj6 = _7 - num5;
		double num6 = (double)num4 + 0.5;
		List<_0024VYqxdt>.Enumerator enumerator2 = (List<_0024VYqxdt>.Enumerator)0;
		Transform transform2 = default;
		Transform transform = transform2;
		double num8 = default;
		double num7 = num8;
		double num10 = default;
		double num9 = num10;
		double num12 = default;
		double num11 = num12;
		Vector3 vector3 = default;
		Vector3 vector2 = vector3;
		double num13 = 0.5;
		object obj8 = default;
		object obj7 = obj8;
		// not recovered: Unmanaged memory load: [A1D7AC]
		double num14 = 0.0;
		int num15 = num4;
		List<int>.Enumerator enumerator3 = default;
		OutOfMemoryException ex = default;
		object obj9 = default;
		object obj10 = default;
		_0024lNcuhp obj11 = default;
		double num22 = default;
		int num23 = default;
		object obj44 = default;
		List<int>.Enumerator enumerator4 = default;
		List<_0024VYqxdt>.Enumerator enumerator6 = default;
		_0024lNcuhp obj89;
		Vector2 vector5;
		object obj93 = default;
		object obj94 = default;
		double num65 = default;
		Vector2 vector6;
		double num39 = default;
		int num37 = default;
		while (true)
		{
			bool flag5 = enumerator3.MoveNext();
			bool flag6 = !flag5;
			ex = (OutOfMemoryException)(&enumerator3);
			obj9 = 0;
			obj10 = 0;
			vector = (Vector3)num14;
			if (flag6)
			{
				break;
			}
			bool flag7 = obj11 == null;
			int num16 = 0;
			if (flag7)
			{
				goto IL_1e30;
			}
			int[] array = obj11._0024NgWTqG;
			bool flag8 = obj11._0024NgWTqG == null;
			num16 = 0;
			if (flag8)
			{
				goto IL_1e14;
			}
			bool flag9 = num8 < (double)array.Length;
			object obj12 = !flag9;
			num16 = 0;
			if (obj12 == null)
			{
				Vector3[] array2 = _0024wxonmI;
				bool flag10 = _0024wxonmI == null;
				num16 = 0;
				if (flag10)
				{
					goto IL_1df8;
				}
				double num17 = (double)obj11._0024NgWTqG + num8;
				// not recovered: Unmanaged memory load: [v1381 @ X11_v22 (System.Double)+20]
				bool flag11 = (nint)0 < (nint)array2.Length;
				object obj13 = !flag11;
				num16 = 0;
				if (obj13 != null)
				{
					goto IL_1dce;
				}
				double num18 = num8 + 1.0;
				bool flag12 = num18 < (double)array.Length;
				object obj14 = !flag12;
				num16 = 0;
				if (obj14 != null)
				{
					goto IL_1dea;
				}
				double num19 = (double)obj11._0024NgWTqG + num18;
				// not recovered: Unmanaged memory load: [v1812 @ X13_v26 (System.Double)+20]
				bool flag13 = (nint)0 < (nint)array2.Length;
				object obj15 = !flag13;
				num16 = 0;
				if (obj15 != null)
				{
					goto IL_1e06;
				}
				double num20 = num8 + 2.0;
				bool flag14 = num20 < (double)array.Length;
				object obj16 = !flag14;
				num16 = 0;
				if (obj16 != null)
				{
					goto IL_1e22;
				}
				double num21 = (double)obj11._0024NgWTqG + num20;
				// not recovered: Unmanaged memory load: [v2049 @ X9_v28 (System.Double)+20]
				bool flag15 = (nint)0 < (nint)array2.Length;
				object obj17 = !flag15;
				num16 = 0;
				if (obj17 == null)
				{
					// not recovered: Unmanaged memory load: [v1381 @ X11_v22 (System.Double)+20]
					object obj18 = (nint)0 * (nint)12;
					object obj19 = (object)_0024wxonmI + obj18;
					// not recovered: Unmanaged memory load: [v1812 @ X13_v26 (System.Double)+20]
					object obj20 = (nint)0 * (nint)12;
					object obj21 = (object)_0024wxonmI + obj20;
					// not recovered: Unmanaged memory load: [v2049 @ X9_v28 (System.Double)+20]
					object obj22 = (nint)0 * (nint)12;
					object obj23 = (object)_0024wxonmI + obj22;
					bool flag16 = (nint)obj7 > 0;
					num13 = _8;
					num14 = num22;
					num15 = num23;
					if (!flag16)
					{
						// not recovered: Unmanaged memory load: [v2122 @ X8_v36+24]
						nint num24 = 0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+24]
						object obj24 = num24 - 0;
						// not recovered: Unmanaged memory load: [v2122 @ X8_v36+20]
						double num25 = 0.0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+20]
						num9 = num25 - 0.0;
						// not recovered: Unmanaged memory load: [v1868 @ X11_v27+24]
						nint num26 = 0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+24]
						object obj25 = num26 - 0;
						// not recovered: Unmanaged memory load: [v1868 @ X11_v27+28]
						nint num27 = 0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+28]
						object obj26 = num27 - 0;
						// not recovered: Unmanaged memory load: [v1868 @ X11_v27+20]
						nint num28 = 0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+20]
						object obj27 = num28 - 0;
						// not recovered: Unmanaged memory load: [v2122 @ X8_v36+28]
						nint num29 = 0;
						// not recovered: Unmanaged memory load: [v1869 @ X10_v29+28]
						object obj28 = num29 - 0;
						double num30 = (double)obj26 * (double)obj24;
						double num31 = (double)obj26 * num9;
						object obj29 = obj27 * obj24;
						double num32 = (double)obj25 * (double)obj28;
						object obj30 = obj27 * obj28;
						double num33 = (double)obj25 * num9;
						double num34 = num32 - num30;
						double num35 = num31 - (double)obj30;
						vector2 = (Vector3)(obj29 - num33);
						num11 = (double)vector2 * (double)vector2;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						double num36 = num11;
						// not recovered: Unmanaged memory load: [A1DF8C]
						if (num36 > 0.0)
						{
							num13 = num34 / num11;
							num15 = (int)(num35 / num11);
							num14 = (double)vector2 / num11;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj31 = 0;
							object obj32 = obj31;
							// not recovered: Unmanaged memory load: [v2299 @ X8_v107+98]
							object obj33 = 0;
							num13 = (double)obj33;
							// not recovered: Unmanaged memory load: [v2247 @ X8_v108+4]
							num15 = 0;
							// not recovered: Unmanaged memory load: [v2247 @ X8_v108+8]
							num14 = 0.0;
						}
					}
					List<_0024VYqxdt> list = _0024qsIvSJ;
					bool flag17 = _0024qsIvSJ == null;
					num16 = 0;
					if (!flag17)
					{
						// not recovered: Unmanaged memory load: [v1885 @ X8_v38 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
						object obj34 = (nint)0 + (nint)1;
						_ = 0;
						List<_0024VYqxdt> list2 = _0024qsIvSJ;
						if (_0024qsIvSJ != null)
						{
							// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							object obj35 = 0;
							object obj36 = obj;
							// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
							object obj37 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+20]
								object obj38 = 0 - _3;
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+24]
								object obj39 = -num37;
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+28]
								double num38 = 0.0 - num39;
								// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								nint num40 = 0;
								// not recovered: Unmanaged memory load: [v2045 @ X8_v42+18]
								bool flag18 = num40 < 0;
								object obj40 = !flag18;
								object obj41 = vector3 * obj38;
								double num30 = num12 * (double)obj39;
								object obj42 = _5 * obj38;
								object obj43 = obj44 * obj39;
								double num41 = num13;
								// not recovered: Unmanaged memory load: [A1D7AC]
								double num42 = num41 * 0.0;
								double num43 = num15;
								// not recovered: Unmanaged memory load: [A1D7AC]
								double num44 = num43 * 0.0;
								double num45 = num14;
								// not recovered: Unmanaged memory load: [A1D7AC]
								double num46 = num45 * 0.0;
								double num47 = (double)obj41 + num30;
								double num48 = num10 * num38;
								double num32 = (double)obj42 + (double)obj43;
								num9 = (double)_6 * num38;
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+20]
								num11 = 0.0 + num42;
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+24]
								vector2 = (Vector3)(0 + num44);
								// not recovered: Unmanaged memory load: [v1869 @ X10_v29+28]
								num13 = 0.0 + num46;
								num15 = (int)(num48 + num47);
								num14 = num9 + num32;
								if (obj40 == null)
								{
									// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
									object obj45 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
									nint num49 = 0;
									// not recovered: Unmanaged memory load: [v2045 @ X8_v42+18]
									bool flag19 = num49 < 0;
									object obj46 = !flag19;
									num16 = 0;
									if (obj46 != null)
									{
										goto IL_1e84;
									}
									// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
									object obj47 = (nint)0 * (nint)20;
									// not recovered: Unmanaged memory load: [v2041 @ X0_v66 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
									object obj48 = 0 + obj47;
									num16 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [v2290 @ X9_v36+38]
									object obj49 = 0;
									// not recovered: Unmanaged memory load: [v2375 @ X8_v96+58]
									transform = (Transform)0;
									_0024qsIvSJ.AddWithResize((_0024VYqxdt)(&enumerator4));
									num7 = num14;
									num16 = (int)(&enumerator4);
								}
								List<_0024VYqxdt> list3 = _0024qsIvSJ;
								if (_0024qsIvSJ != null)
								{
									// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
									object obj50 = 0;
									object obj51 = obj;
									// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
									object obj52 = (nint)0 + (nint)1;
									// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+20]
										object obj53 = 0 - _3;
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+24]
										object obj54 = -num37;
										// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
										nint num50 = 0;
										// not recovered: Unmanaged memory load: [v2213 @ X8_v44+18]
										bool flag20 = num50 < 0;
										object obj55 = !flag20;
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+28]
										double num51 = 0.0 - num39;
										object obj56 = vector3 * obj53;
										double num52 = num12 * (double)obj54;
										object obj57 = _5 * obj53;
										object obj58 = obj44 * obj54;
										num9 = (double)obj56 + num52;
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+20]
										num11 = 0.0 + num42;
										object obj59 = obj57 + obj58;
										num32 = num10 * num51;
										num30 = (double)_6 * num51;
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+24]
										vector2 = (Vector3)(0 + num44);
										// not recovered: Unmanaged memory load: [v1868 @ X11_v27+28]
										num13 = 0.0 + num46;
										num15 = (int)(num32 + num9);
										num14 = num30 + (double)obj59;
										if (obj55 == null)
										{
											// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
											object obj60 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
											nint num53 = 0;
											// not recovered: Unmanaged memory load: [v2213 @ X8_v44+18]
											bool flag21 = num53 < 0;
											object obj61 = !flag21;
											if (obj61 != null)
											{
												goto IL_1ea0;
											}
											// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
											object obj62 = (nint)0 * (nint)20;
											// not recovered: Unmanaged memory load: [v2209 @ X0_v72 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
											object obj63 = 0 + obj62;
										}
										else
										{
											// not recovered: Unmanaged memory load: [v2344 @ X9_v38+38]
											object obj64 = 0;
											// not recovered: Unmanaged memory load: [v2431 @ X8_v94+58]
											transform = (Transform)0;
											_0024qsIvSJ.AddWithResize((_0024VYqxdt)(&enumerator4));
											num7 = num14;
											num16 = (int)(&enumerator4);
										}
										List<_0024VYqxdt> list4 = _0024qsIvSJ;
										if (_0024qsIvSJ != null)
										{
											// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
											object obj65 = 0;
											object obj66 = obj;
											// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
											object obj67 = (nint)0 + (nint)1;
											// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+20]
												object obj68 = 0 - _3;
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+24]
												object obj69 = -num37;
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+28]
												double num54 = 0.0 - num39;
												// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
												nint num55 = 0;
												// not recovered: Unmanaged memory load: [v1962 @ X8_v46+18]
												bool flag22 = num55 < 0;
												object obj70 = !flag22;
												object obj71 = vector3 * obj68;
												double num56 = num12 * (double)obj69;
												object obj72 = _5 * obj68;
												object obj73 = obj44 * obj69;
												num9 = (double)obj71 + num56;
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+20]
												num11 = 0.0 + num42;
												object obj74 = obj72 + obj73;
												num32 = num10 * num54;
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+24]
												vector2 = (Vector3)(0 + num44);
												num30 = (double)_6 * num54;
												// not recovered: Unmanaged memory load: [v2122 @ X8_v36+28]
												num13 = 0.0 + num46;
												num15 = (int)(num32 + num9);
												num14 = num30 + (double)obj74;
												object obj79;
												double num58;
												double num59;
												double num60;
												if (obj70 == null)
												{
													// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
													object obj75 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
													nint num57 = 0;
													// not recovered: Unmanaged memory load: [v1962 @ X8_v46+18]
													bool flag23 = num57 < 0;
													object obj76 = !flag23;
													if (obj76 != null)
													{
														goto IL_1e76;
													}
													// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
													object obj77 = (nint)0 * (nint)20;
													// not recovered: Unmanaged memory load: [v1958 @ X0_v73 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
													object obj78 = 0 + obj77;
													obj79 = obj6;
													num58 = 0.25;
													num59 = 1.0;
													num60 = 0.5;
													obj7 = obj8;
												}
												else
												{
													// not recovered: Unmanaged memory load: [v2386 @ X9_v40+38]
													object obj80 = 0;
													// not recovered: Unmanaged memory load: [v2473 @ X8_v92+58]
													transform = (Transform)0;
													_0024qsIvSJ.AddWithResize((_0024VYqxdt)(&enumerator4));
													num7 = num14;
													obj79 = obj6;
													num58 = 0.25;
													num59 = 1.0;
													num60 = 0.5;
													obj7 = obj8;
												}
												_0024pOuLPQ(0, 1f);
												_0024pOuLPQ(0, -1f);
												_0024pOuLPQ(1, 1f);
												_0024pOuLPQ(1, -1f);
												List<_0024VYqxdt> list5 = _0024qsIvSJ;
												bool flag24 = _0024qsIvSJ == null;
												num16 = 1;
												num14 = -1.0;
												if (flag24)
												{
													goto IL_1e5a;
												}
												// not recovered: Unmanaged memory load: [v739 @ X0_v78 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
												bool flag25 = (nint)0 < (nint)3;
												num14 = -1.0;
												if (flag25)
												{
													continue;
												}
												List<Vector3> list6 = _0024CvwuRy;
												bool flag26 = _0024CvwuRy == null;
												num16 = 1;
												num14 = -1.0;
												if (!flag26)
												{
													List<_0024VYqxdt>.Enumerator enumerator5 = _0024qsIvSJ.GetEnumerator();
													vector = (Vector3)enumerator6;
													num15 = (int)num7;
													while (enumerator2.MoveNext())
													{
														object obj91;
														object obj95;
														if ((object)transform2 != null)
														{
															List<Vector3> list7 = _0024CvwuRy;
															Vector3 vector4 = transform2.InverseTransformPoint((Vector3)num7);
															if (_0024CvwuRy != null)
															{
																// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
																object obj81 = 0;
																object obj82 = obj2;
																// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
																object obj83 = (nint)0 + (nint)1;
																// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
																if ((nint)0 != 0)
																{
																	// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																	nint num61 = 0;
																	// not recovered: Unmanaged memory load: [v526 @ X8_v79+18]
																	bool flag27 = num61 < 0;
																	object obj84 = !flag27;
																	if (obj84 == null)
																	{
																		// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																		object obj85 = (nint)0 + (nint)1;
																		// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																		nint num62 = 0;
																		// not recovered: Unmanaged memory load: [v526 @ X8_v79+18]
																		bool flag28 = num62 < 0;
																		object obj86 = !flag28;
																		if (obj86 != null)
																		{
																			goto IL_1b62;
																		}
																		// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
																		object obj87 = (nint)0 * (nint)12;
																		// not recovered: Unmanaged memory load: [v653 @ X24_v20 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
																		object obj88 = 0 + obj87;
																		obj89 = null;
																	}
																	else
																	{
																		// not recovered: Unmanaged memory load: [v2571 @ X10_v61+38]
																		object obj90 = 0;
																		// not recovered: Unmanaged memory load: [v2586 @ X8_v90+58]
																		obj89 = (_0024lNcuhp)0;
																		_0024CvwuRy.AddWithResize((Vector3)num7);
																	}
																	List<Vector2> list8 = _0024wBuCAc;
																	if ((nint)obj7 > 0)
																	{
																		if (_0024wBuCAc != null)
																		{
																			// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
																			obj91 = 0;
																			// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
																			object obj92 = (nint)0 + (nint)1;
																			// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
																			if ((nint)0 != 0)
																			{
																				vector5 = (Vector2)(obj93 + num60);
																				num15 = (int)(obj94 + num60);
																				// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																				obj95 = 0;
																				// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																				nint num63 = 0;
																				// not recovered: Unmanaged memory load: [v2825 @ X8_v81+18]
																				bool flag29 = num63 < 0;
																				object obj96 = !flag29;
																				if (obj96 == null)
																				{
																					// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																					object obj97 = (nint)0 + (nint)1;
																					// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																					nint num64 = 0;
																					// not recovered: Unmanaged memory load: [v2825 @ X8_v81+18]
																					bool flag30 = num64 < 0;
																					object obj98 = !flag30;
																					object obj99 = ~obj98;
																					vector = vector5;
																					if (obj99 != null)
																					{
																						goto IL_13d4;
																					}
																					goto IL_1bd7;
																				}
																				_0024wBuCAc.AddWithResize(vector5);
																				num13 = num65;
																				vector = vector5;
																				continue;
																			}
																		}
																		goto IL_1a82;
																	}
																	if (_0024wBuCAc != null)
																	{
																		// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
																		obj91 = 0;
																		// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+1C]
																		object obj100 = (nint)0 + (nint)1;
																		// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+10]
																		if ((nint)0 != 0)
																		{
																			object obj101 = obj93 + obj79;
																			double num66 = num6 - (double)obj94;
																			// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																			obj95 = 0;
																			// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																			nint num67 = 0;
																			// not recovered: Unmanaged memory load: [v2825 @ X8_v81+18]
																			bool flag31 = num67 < 0;
																			object obj102 = !flag31;
																			double num68 = (double)obj101 + num60;
																			double num69 = num66 * num60;
																			vector6 = (Vector2)(num68 * num58);
																			num15 = (int)(num59 - num69);
																			if (obj102 == null)
																			{
																				// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																				object obj103 = (nint)0 + (nint)1;
																				// not recovered: Unmanaged memory load: [v2552 @ X0_v107 (System.Collections.Generic.List`1<UnityEngine.Vector2>)+18]
																				nint num70 = 0;
																				// not recovered: Unmanaged memory load: [v2825 @ X8_v81+18]
																				bool flag32 = num70 < 0;
																				object obj104 = !flag32;
																				vector = vector6;
																				if (obj104 == null)
																				{
																					goto IL_13d4;
																				}
																				goto IL_1c4f;
																			}
																			_0024wBuCAc.AddWithResize(vector6);
																			num13 = num65;
																			vector = vector6;
																			continue;
																		}
																	}
																	goto IL_1af2;
																}
															}
															goto IL_19b0;
														}
														goto IL_1a1d;
														IL_13d4:
														object obj105 = obj91 + obj95;
														object obj106 = obj105 + 32;
														obj106 = vector;
														num13 = num65;
													}
													// not recovered: Method not found @277284C
													num16 = 0;
													enumerator4 = (List<int>.Enumerator)(&enumerator2);
													num14 = (double)vector;
													goto IL_1e68;
												}
												goto IL_1e92;
											}
										}
										goto IL_1dc0;
									}
								}
								goto IL_1db2;
							}
						}
						NullReferenceException ex2 = new NullReferenceException();
						num16 = 0;
						goto IL_1db2;
					}
					goto IL_1ddc;
				}
				goto IL_1e3e;
			}
			goto IL_1e4c;
			IL_1db2:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_1dc0;
			IL_1e68:
			OutOfMemoryException ex4 = new OutOfMemoryException();
			goto IL_1e76;
			IL_1e92:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_1ea0;
			IL_1dc0:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_1dce;
			IL_1dce:
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			goto IL_1ddc;
			IL_1dea:
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
			goto IL_1df8;
			IL_1e06:
			IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
			goto IL_1e14;
			IL_1df8:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_1e06;
			IL_1ddc:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_1dea;
			IL_1e14:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_1e22;
			IL_1e3e:
			IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
			goto IL_1e4c;
			IL_1e5a:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_1e68;
			IL_1e4c:
			IndexOutOfRangeException ex15 = new IndexOutOfRangeException();
			goto IL_1e5a;
			IL_1e22:
			IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
			goto IL_1e30;
			IL_1e30:
			NullReferenceException ex17 = new NullReferenceException();
			goto IL_1e3e;
			IL_1e76:
			IndexOutOfRangeException ex18 = new IndexOutOfRangeException();
			goto IL_1e84;
			IL_1e84:
			IndexOutOfRangeException ex19 = new IndexOutOfRangeException();
			goto IL_1e92;
			IL_1ea0:
			IndexOutOfRangeException ex20 = new IndexOutOfRangeException();
			_0024lNcuhp obj107 = (_0024lNcuhp)num16;
			// not recovered: Method not found @186C100
			ex = (OutOfMemoryException)(&enumerator3);
			obj9 = 0;
			obj10 = 0;
			transform2 = transform;
			num10 = num9;
			num12 = num11;
			vector3 = vector2;
			num39 = num13;
			obj11 = obj107;
			vector = (Vector3)num14;
			num37 = num15;
			goto IL_1f1f;
		}
		goto IL_1fb9;
		IL_1b62:
		IndexOutOfRangeException ex21 = new IndexOutOfRangeException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = null;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = (Vector3)num7;
		int num71 = default;
		num37 = num71;
		NullReferenceException ex22 = (NullReferenceException)(object)ex21;
		goto IL_1f32;
		IL_20cf:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_2332:
		// not recovered: Method not found @277284C
		object obj108;
		bool flag33 = obj108 == null;
		object obj109 = !flag33;
		if (obj109 == null)
		{
			bool flag34 = obj10 == null;
			object obj110 = !flag34;
			OutOfMemoryException ex23 = ex;
			if (obj110 == null)
			{
				return;
			}
		}
		else
		{
			OutOfMemoryException ex23 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num13;
		_0024lNcuhp obj111 = null;
		num37 = num15;
		goto IL_20cf;
		IL_19b0:
		ex22 = new NullReferenceException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = null;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = (Vector3)num7;
		num37 = num71;
		goto IL_1f32;
		IL_1f32:
		NullReferenceException ex24 = ex22;
		_0024lNcuhp obj112 = obj11;
		// not recovered: Method not found @15D4A5C
		if ((nint)obj112 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj10 = 1;
			transform = transform2;
			num9 = num10;
			num11 = num12;
			vector2 = vector3;
			num13 = num39;
			num15 = num37;
			goto IL_1fb9;
		}
		bool flag35 = (nint)obj112 != 1;
		obj111 = obj112;
		NullReferenceException ex25 = ex24;
		if (flag35)
		{
			goto IL_20cf;
		}
		// not recovered: Method not found @3AE3D70
		object obj113 = default;
		obj108 = obj113;
		// not recovered: Method not found @3AE3D80
		transform = transform2;
		num9 = num10;
		num11 = num12;
		vector2 = vector3;
		num13 = num39;
		num15 = num37;
		goto IL_2332;
		IL_1c4f:
		IndexOutOfRangeException ex26 = new IndexOutOfRangeException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = obj89;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = vector6;
		num37 = num15;
		ex22 = (NullReferenceException)(object)ex26;
		goto IL_1f32;
		IL_1a82:
		ex22 = new NullReferenceException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = obj89;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = (Vector3)num7;
		num37 = num71;
		goto IL_1f32;
		IL_1af2:
		ex22 = new NullReferenceException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = obj89;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = (Vector3)num7;
		num37 = num71;
		goto IL_1f32;
		IL_1bd7:
		IndexOutOfRangeException ex27 = new IndexOutOfRangeException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num65;
		obj11 = obj89;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		vector = vector5;
		num37 = num15;
		ex22 = (NullReferenceException)(object)ex27;
		goto IL_1f32;
		IL_1f1f:
		ex22 = new NullReferenceException();
		goto IL_1f32;
		IL_1a1d:
		ex22 = new NullReferenceException();
		ex = (OutOfMemoryException)(&enumerator3);
		obj9 = 0;
		obj10 = 0;
		transform2 = transform;
		num10 = num9;
		num12 = num11;
		vector3 = vector2;
		num39 = num13;
		obj11 = null;
		enumerator4 = (List<int>.Enumerator)(&enumerator2);
		num37 = num15;
		goto IL_1f32;
		IL_1fb9:
		obj108 = obj9;
		goto IL_2332;
	}

	[Token(Token = "0x6001261")]
	[Address(RVA = "0x1A5F588", Offset = "0x1A5B588", Length = "0x68")]
	private unsafe static _0024VYqxdt _0024cKAtAM(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		object obj = _1 - _2;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj6 = default;
		object obj7 = default;
		object obj5 = obj6 - obj7;
		object obj9 = default;
		object obj8 = obj6 + obj9;
		object obj10 = obj * _3;
		object obj12 = default;
		object obj11 = obj2 * obj12;
		object obj13 = obj * _5;
		object obj15 = default;
		object obj14 = obj2 * obj15;
		object obj16 = default;
		Vector3 vector = _1 + obj16;
		object obj18 = default;
		object obj17 = obj3 + obj18;
		object obj19 = obj5 * _4;
		object obj20 = obj10 + obj11;
		object obj22 = default;
		object obj21 = obj5 * obj22;
		object obj23 = obj13 + obj14;
		_0024VYqxdt obj24 = default;
		((_0024VYqxdt*)(nint)obj24)->_0024liRaSG = vector;
		Vector2 vector2 = (Vector2)(obj19 + obj20);
		object obj25 = obj21 + obj23;
		((_0024VYqxdt*)(nint)obj24)->_0024NjEaaa = vector2;
		IntPtr intPtr = default;
		return (_0024VYqxdt)(nint)intPtr;
	}

	[Token(Token = "0x6001262")]
	[Address(RVA = "0x1A5F5F0", Offset = "0x1A5B5F0", Length = "0x364")]
	private unsafe void _0024pOuLPQ(int _1, float _2)
	{
		object obj = this + 128;
		object obj2 = obj;
		bool flag = obj == null;
		float num = _2;
		Wounds wounds = this;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v64 @ X8_v3+1C]
			object obj3 = (nint)0 + (nint)1;
			_ = 0;
			wounds = (Wounds)(this + 120);
			bool flag2 = (object)wounds == null;
			num = _2;
			nint num2 = (nint)wounds;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD84F8]
				object obj4 = 0;
				float num4 = default;
				float num3 = num4;
				double num6 = default;
				double num5 = num6;
				double num8 = default;
				double num7 = num8;
				float num10 = default;
				float num9 = num10;
				float num11 = _2;
				double num13 = default;
				double num12 = num13;
				nint num15 = default;
				nint num14 = num15;
				int num16 = 0;
				List<_0024VYqxdt> list = (List<_0024VYqxdt>)(object)wounds;
				double num19 = default;
				string message = default;
				object obj11 = default;
				object obj35 = default;
				object obj41;
				do
				{
					int num17 = num16;
					// not recovered: Unmanaged memory load: [v241 @ X23_v5 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
					bool flag3 = (nint)num17 >= (nint)0;
					num4 = num3;
					num6 = num5;
					num8 = num7;
					num10 = num9;
					num = num11;
					num13 = num12;
					num15 = num14;
					num2 = (nint)list;
					if (!flag3)
					{
						_0024VYqxdt obj5 = list[num16];
						List<_0024VYqxdt> list2 = (List<_0024VYqxdt>)(object)wounds;
						bool flag4 = (object)wounds == null;
						num4 = num3;
						num6 = num5;
						num8 = num7;
						num10 = num9;
						num = num11;
						num13 = num12;
						num15 = unchecked((nint)null);
						num2 = (nint)list;
						if (flag4)
						{
							break;
						}
						object obj6 = num16 + 1;
						// not recovered: Unmanaged memory load: [v252 @ X0_v12 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
						object obj7 = obj6 / 0;
						// not recovered: Unmanaged memory load: [v252 @ X0_v12 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
						object obj8 = obj7 * 0;
						int index = obj6 - obj8;
						_0024VYqxdt obj9 = ((List<_0024VYqxdt>)(object)wounds)[index];
						bool flag5 = _1 == 0;
						double num18 = num19;
						double num20 = num19;
						if (!flag5)
						{
							if (_1 != 1)
							{
								// not recovered: Method not found @18338E0
								IndexOutOfRangeException ex = new IndexOutOfRangeException(message);
								// not recovered: Method not found @18338E0
								// not recovered: Method not found @18338E0
								ArgumentNullException ex2 = new ArgumentNullException();
								goto IL_081d;
							}
							num18 = num11;
							num20 = num11;
						}
						num = (float)num20 * _2;
						double num21 = 0.5 - (double)num;
						bool flag6 = num21 < 0.0;
						num10 = num;
						num13 = num5;
						float num22 = num;
						double num23 = num19;
						double num24 = num5;
						object obj10 = obj11;
						num15 = unchecked((nint)null);
						if (!flag6)
						{
							List<_0024VYqxdt> list3 = (List<_0024VYqxdt>)obj;
							bool flag7 = obj == null;
							num4 = num3;
							num6 = num5;
							num8 = 0.5;
							num10 = num;
							num13 = num5;
							num15 = unchecked((nint)null);
							num2 = (nint)list;
							if (flag7)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							object obj12 = 0;
							object obj13 = obj4;
							// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
							object obj14 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							bool flag8 = (nint)0 == 0;
							num4 = num3;
							num6 = num5;
							num8 = 0.5;
							num10 = num;
							num13 = num5;
							num15 = unchecked((nint)null);
							num2 = (nint)list;
							if (flag8)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
							nint num25 = 0;
							// not recovered: Unmanaged memory load: [v266 @ X8_v18+18]
							bool flag9 = num25 < 0;
							object obj15 = !flag9;
							if (obj15 == null)
							{
								// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								object obj16 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								nint num26 = 0;
								// not recovered: Unmanaged memory load: [v266 @ X8_v18+18]
								bool flag10 = num26 < 0;
								object obj17 = !flag10;
								if (obj17 != null)
								{
									goto IL_081d;
								}
								// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								object obj18 = (nint)0 * (nint)20;
								// not recovered: Unmanaged memory load: [v253 @ X0_v17 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
								object obj19 = 0 + obj18;
								num10 = num;
								num13 = num5;
								num22 = num;
								num23 = num19;
								num24 = num5;
								obj10 = obj11;
								num15 = unchecked((nint)null);
							}
							else
							{
								// not recovered: Unmanaged memory load: [v246 @ X9_v13+38]
								object obj20 = 0;
								// not recovered: Unmanaged memory load: [v517 @ X8_v19+58]
								num15 = 0;
								((List<_0024VYqxdt>)obj).AddWithResize((_0024VYqxdt)(&obj11));
								num10 = num;
								num13 = num5;
								num22 = num;
								num23 = num19;
								num24 = num5;
								obj10 = obj11;
							}
						}
						bool flag11 = num21 < 0.0;
						object obj21 = num21 ^ num21;
						object obj22 = num21 & obj21;
						bool flag12 = (nint)obj22 < 0;
						float num27 = (float)num18 * _2;
						bool flag13 = flag11 == flag12;
						double num28 = 0.5 - (double)num27;
						bool flag14 = num28 < 0.0;
						object obj23 = num28 ^ num28;
						object obj24 = num28 & obj23;
						bool flag15 = (nint)obj24 < 0;
						bool flag16 = flag14 == flag15;
						object obj25 = !flag16;
						object obj26 = flag13 ^ obj25;
						object obj27 = obj26 & 1;
						bool flag17 = obj27 == null;
						object obj28 = !flag17;
						num8 = 0.5;
						num19 = num19;
						num = (float)num28;
						if (obj28 == null)
						{
							double num29 = num21 - num28;
							num6 = num21 / num29;
							bool flag18 = num6 < 0.0;
							num8 = 0.0;
							if (!flag18)
							{
								bool flag19 = !(num6 > 1.0);
								num8 = num6;
								if (!flag19)
								{
									num8 = 1.0;
								}
							}
							bool flag20 = num6 < 0.0;
							num = 0f;
							if (!flag20)
							{
								bool flag21 = !(num6 > 1.0);
								num = (float)num6;
								if (!flag21)
								{
									num = 1f;
								}
							}
							List<_0024VYqxdt> list4 = (List<_0024VYqxdt>)obj;
							bool flag22 = obj == null;
							num4 = num3;
							num2 = (nint)list;
							if (flag22)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							object obj29 = 0;
							object obj30 = obj4;
							// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+1C]
							object obj31 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
							bool flag23 = (nint)0 == 0;
							num4 = num3;
							num2 = (nint)list;
							if (flag23)
							{
								break;
							}
							object obj32 = obj11 - obj10;
							double num30 = num13 - num24;
							double num31 = num19 - num23;
							num10 -= num22;
							// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
							nint num32 = 0;
							// not recovered: Unmanaged memory load: [v267 @ X8_v15+18]
							bool flag24 = num32 < 0;
							object obj33 = !flag24;
							object obj34 = obj32 * obj35;
							double num33 = num30 * num8;
							num3 = (float)num31 * num;
							float num34 = num10 * num;
							num13 = (double)obj10 + (double)obj34;
							num5 = num24 + num33;
							num8 = num23 + (double)num3;
							num = num22 + num34;
							if (obj33 == null)
							{
								// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								object obj36 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								nint num35 = 0;
								// not recovered: Unmanaged memory load: [v267 @ X8_v15+18]
								bool flag25 = num35 < 0;
								object obj37 = !flag25;
								if (obj37 != null)
								{
									goto IL_081d;
								}
								// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+18]
								object obj38 = (nint)0 * (nint)20;
								// not recovered: Unmanaged memory load: [v254 @ X0_v16 (System.Collections.Generic.List`1<Wounds+$VYqxdt>)+10]
								object obj39 = 0 + obj38;
								num19 = num19;
							}
							else
							{
								// not recovered: Unmanaged memory load: [v247 @ X9_v10+38]
								object obj40 = 0;
								// not recovered: Unmanaged memory load: [v595 @ X8_v16+58]
								num15 = 0;
								((List<_0024VYqxdt>)obj).AddWithResize((_0024VYqxdt)(&obj11));
								num19 = num8;
							}
						}
						num2 = (nint)wounds;
						num16++;
						bool flag26 = (object)wounds == null;
						obj41 = !flag26;
						num4 = num3;
						num6 = num5;
						num7 = num8;
						num9 = num10;
						num11 = num;
						num12 = num13;
						num14 = num15;
						list = (List<_0024VYqxdt>)(object)wounds;
						continue;
					}
					wounds = (Wounds)obj;
					// not recovered: Method not found @1833880
					obj = num2;
					// not recovered: Method not found @1833880
					return;
					IL_081d:
					throw new IndexOutOfRangeException();
				}
				while (obj41 != null);
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6001263")]
	[Address(RVA = "0x1A5CD4C", Offset = "0x1A58D4C", Length = "0xFC")]
	private void _0024xwvARl(_0024gRULNK _1, float _2)
	{
		_1._0024kxLEzN = _2;
		_1._0024HSfTqn.GetPropertyBlock(_0024KGprax);
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj = 0;
		_0024KGprax.SetColor((string)obj, _1._0024jdgnMi);
		// not recovered: Unmanaged memory load: [3CD5C00]
		object obj2 = 0;
		_0024KGprax.SetFloat((string)obj2, _2);
		if (_1._0024OdRhQN > 0f)
		{
			// not recovered: Unmanaged memory load: [3CD84A0]
			object obj3 = 0;
			_0024KGprax.SetFloat((string)obj3, _1._0024OdRhQN);
		}
		_1._0024HSfTqn.SetPropertyBlock(_0024KGprax);
	}

	[Token(Token = "0x6001264")]
	[Address(RVA = "0x1A5CE48", Offset = "0x1A58E48", Length = "0xA4")]
	private static void _0024fFHhqz(_0024gRULNK _1, bool _2)
	{
		if ((bool)_1._0024hgvwjd)
		{
			UnityEngine.Object.Destroy(_1._0024hgvwjd);
		}
		if (_2 && (bool)_1._0024hgizRw)
		{
			UnityEngine.Object.Destroy(_1._0024hgizRw);
		}
	}

	[Token(Token = "0x6001265")]
	[Address(RVA = "0x1A5F954", Offset = "0x1A5B954", Length = "0x13C")]
	public static void _0024xbGSMv(GorillaBodyRig _1)
	{
		// not recovered: Unmanaged memory load: [3CD8458]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X8_v10+98]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v121 @ X8_v12+50]
		List<System.__Canon> list = (List<System.__Canon>)0;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		do
		{
			num--;
			System.__Canon _Canon = list[num];
			// not recovered: Unmanaged memory load: [v186 @ X0_v13 (System.__Canon)+28]
			bool flag = (UnityEngine.Object)0 != _1;
			bool flag2 = !flag;
			object obj7 = !flag2;
			if (obj7 == null)
			{
				System.__Canon _2 = list[num];
				_0024fFHhqz((_0024gRULNK)(object)_2, _2: false);
				list.RemoveAt(num);
			}
		}
		while (num > 0);
	}

	[Token(Token = "0x6001266")]
	[Address(RVA = "0x1A5FA90", Offset = "0x1A5BA90", Length = "0xF4")]
	public static void _0024FcCgmL(Transform _1, Transform _2)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD77E0]
			object obj = 0;
			// not recovered: Method not found @1E46280
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v50 @ X0_v7+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v50 @ X0_v7+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD84E0]
				object obj4 = 0;
				object obj5 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj6 = !flag;
					if (obj6 != null)
					{
						break;
					}
					object obj7 = obj2 + obj5;
					// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
						string text = ((UnityEngine.Object)0).name;
						if (text == (string)obj4)
						{
							// not recovered: Unmanaged memory load: [v98 @ X8_v10+20]
							Transform transform = ((Component)0).transform;
							if ((object)transform == null)
							{
								goto IL_0196;
							}
							transform.SetParent(_2, worldPositionStays: true);
						}
						// not recovered: Unmanaged memory load: [v50 @ X0_v7+18]
						obj3 = 0;
						obj5++;
						object obj8 = obj5;
						// not recovered: Unmanaged memory load: [v50 @ X0_v7+18]
						if ((nint)obj8 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_0196;
				}
				goto IL_01a4;
			}
		}
		goto IL_0196;
		IL_01a4:
		throw new IndexOutOfRangeException();
		IL_0196:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01a4;
	}

	[Token(Token = "0x6001267")]
	[Address(RVA = "0x1A5FB84", Offset = "0x1A5BB84", Length = "0x13C")]
	public static void _0024aQymvt(Transform _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD77E0]
			object obj = 0;
			// not recovered: Method not found @1E46280
			object obj2 = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v54 @ X0_v7+18]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v54 @ X0_v7+18]
				if ((nint)0 < (nint)1)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD84E0]
				object obj4 = 0;
				object obj5 = 0;
				object obj6 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3);
					object obj7 = !flag;
					if (obj7 != null)
					{
						break;
					}
					object obj8 = obj2 + obj5;
					// not recovered: Unmanaged memory load: [v102 @ X8_v10+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v102 @ X8_v10+20]
						string text = ((UnityEngine.Object)0).name;
						if (text == (string)obj4)
						{
							// not recovered: Unmanaged memory load: [v102 @ X8_v10+20]
							Mesh sharedMesh = ((MeshFilter)0).sharedMesh;
							bool flag2 = obj6 == null;
							object obj9 = !flag2;
							if (obj9 == null)
							{
								obj6 = 1;
							}
							if ((bool)sharedMesh)
							{
								// not recovered: Unmanaged memory load: [v102 @ X8_v10+20]
								Mesh sharedMesh2 = ((MeshFilter)0).sharedMesh;
								UnityEngine.Object.Destroy(sharedMesh2);
							}
						}
						// not recovered: Unmanaged memory load: [v54 @ X0_v7+18]
						obj3 = 0;
						obj5++;
						object obj10 = obj5;
						// not recovered: Unmanaged memory load: [v54 @ X0_v7+18]
						if ((nint)obj10 >= 0)
						{
							return;
						}
						continue;
					}
					goto IL_01c8;
				}
				goto IL_01d6;
			}
		}
		goto IL_01c8;
		IL_01d6:
		throw new IndexOutOfRangeException();
		IL_01c8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_01d6;
	}

	[Token(Token = "0x6001268")]
	[Address(RVA = "0x1A5FCC0", Offset = "0x1A5BCC0", Length = "0x2C0")]
	private void Update()
	{
		float time = Time.time;
		List<_0024gRULNK> list = _0024ByZffg;
		int num = list._size;
		if (list._size < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD47C0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5268]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		float num2 = time;
		object obj4 = 0;
		object obj5 = 0;
		double num3 = 1.0;
		object obj6 = 10604544;
		Vector3 vector2 = default;
		do
		{
			num--;
			System.__Canon _ = ((List<System.__Canon>)(object)_0024ByZffg)[num];
			bool flag = obj5 == null;
			object obj7 = !flag;
			if (obj7 == null)
			{
				object obj8 = obj;
				// not recovered: Unmanaged memory load: [v389 @ X0_v35+DC]
				obj6 = 0;
				obj5 = 1;
			}
			// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+10]
			if ((bool)(UnityEngine.Object)0)
			{
				float num4 = time;
				// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+40]
				num2 = num4 - 0f;
				float num5 = lastTime - num2;
				// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+28]
				bool flag2 = (UnityEngine.Object)0;
				bool flag3 = num5 < 0f;
				object obj9 = !flag3;
				bool flag4 = num5 == 0f;
				object obj10 = ~obj9;
				object obj11 = obj10 | flag4;
				if (obj11 == null && flag2)
				{
					float num6 = num5 / fadeTime;
					bool flag5 = num6 < 0f;
					float num7 = 0f;
					if (!flag5)
					{
						bool flag6 = !((double)num6 > num3);
						num7 = num6;
						if (!flag6)
						{
							num7 = 1f;
						}
					}
					float num8 = num7;
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+4C]
					if (num8 != 0f)
					{
						_0024xwvARl((_0024gRULNK)(object)_, num7);
					}
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+44]
					num2 = 0f;
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+44]
					if (time > 0f)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+48]
					num2 = 0f;
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+48]
					if (time < 0f)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+10]
					if (((GameObject)0).activeInHierarchy)
					{
						// not recovered: Unmanaged memory load: [A1DC98]
						nint num9 = 0;
						// not recovered: Unmanaged memory load: [A1D90C]
						float num10 = UnityEngine.Random.Range(num9, 0f);
						float num11 = time + num10;
						// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+20]
						Bounds bounds = ((Renderer)0).bounds;
						object obj12 = obj3;
						// not recovered: Unmanaged memory load: [v537 @ X8_v13+98]
						obj6 = 0;
						bool flag7 = obj4 == null;
						object obj13 = !flag7;
						Vector3 vector = vector2;
						if (obj13 == null)
						{
							object obj14 = obj2;
							// not recovered: Unmanaged memory load: [v547 @ X0_v31+DC]
							obj6 = 0;
							vector = vector2;
							obj4 = 1;
						}
						Vector3 _2 = vector;
						// not recovered: Unmanaged memory load: [v319 @ X8_v11+24]
						nint num12 = 0;
						// not recovered: Unmanaged memory load: [A1DCDC]
						GunFX._0024qtYPYC(_2, (Vector3)num12, 0f);
						num2 = (float)vector;
						num3 = 1.0;
					}
					continue;
				}
			}
			_0024fFHhqz((_0024gRULNK)(object)_, _2: true);
			// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+28]
			bool flag8 = (UnityEngine.Object)0;
			bool flag9 = !flag8;
			object obj15 = !flag9;
			if (obj15 == null)
			{
				Dictionary<GorillaBodyRig, _0024NyiUvf> dictionary = _0024jQibPp;
				// not recovered: Unmanaged memory load: [v216 @ X0_v8 (System.__Canon)+28]
				bool flag10 = ((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).Remove((System.__Canon)0);
			}
			((List<System.__Canon>)(object)_0024ByZffg).RemoveAt(num);
		}
		while (num > 0);
	}

	[Token(Token = "0x6001269")]
	[Address(RVA = "0x1A5FF80", Offset = "0x1A5BF80", Length = "0x338")]
	public Wounds()
	{
		// not recovered: Unmanaged memory load: [3CD8510]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8520]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD8530]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD5B00]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD8540]
		object obj5 = 0;
		bleedTime = 2.5f;
		// not recovered: Unmanaged memory load: [A1E260]
		entrySize = 0f;
		flinch = 9f;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj6 = this + 64;
		obj6 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj7 = this + 72;
		obj7 = dictionary2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = this + 80;
		obj8 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj9 = 0;
		List<Vector3> list2 = new List<Vector3>();
		object obj10 = this + 88;
		obj10 = list2;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD5B88]
		object obj11 = 0;
		List<Vector2> list3 = new List<Vector2>();
		object obj12 = this + 96;
		obj12 = list3;
		// not recovered: Method not found @1833880
		List<int> list4 = new List<int>();
		object obj13 = this + 104;
		obj13 = list4;
		// not recovered: Method not found @1833880
		List<int> list5 = new List<int>();
		object obj14 = this + 112;
		obj14 = list5;
		// not recovered: Method not found @1833880
		List<_0024VYqxdt> list6 = new List<_0024VYqxdt>();
		object obj15 = this + 120;
		obj15 = list6;
		// not recovered: Method not found @1833880
		List<_0024VYqxdt> list7 = new List<_0024VYqxdt>();
		object obj16 = this + 128;
		obj16 = list7;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4E30]
		object obj17 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj18 = this + 136;
		object obj19 = default;
		obj18 = obj19;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj20 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj21 = this + 144;
		object obj22 = default;
		obj21 = obj22;
		// not recovered: Method not found @1833880
		gashes = 6;
		base._002Ector();
	}
}
