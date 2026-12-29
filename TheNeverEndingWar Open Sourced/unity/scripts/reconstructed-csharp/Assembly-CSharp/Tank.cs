using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000147")]
public class Tank : Vehicle
{
	[Serializable]
	[Token(Token = "0x2000148")]
	public class Hatch
	{
		[Token(Token = "0x4000BD7")]
		[FieldOffset(Offset = "0x10")]
		public Transform[] lids;

		[Token(Token = "0x4000BD8")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] farLids;

		[Token(Token = "0x4000BD9")]
		[FieldOffset(Offset = "0x20")]
		public Vector3[] open;

		[Token(Token = "0x4000BDA")]
		[FieldOffset(Offset = "0x28")]
		public Transform[] grips;

		[Token(Token = "0x4000BDB")]
		[FieldOffset(Offset = "0x30")]
		public int[] seats;

		[Token(Token = "0x4000BDC")]
		[FieldOffset(Offset = "0x38")]
		public Transform hole;

		[Token(Token = "0x4000BDD")]
		[FieldOffset(Offset = "0x40")]
		public Vector2 holeSize;

		[NonSerialized]
		[Token(Token = "0x4000BDE")]
		[FieldOffset(Offset = "0x48")]
		public bool shut;

		[NonSerialized]
		[Token(Token = "0x4000BDF")]
		[FieldOffset(Offset = "0x4C")]
		public float swing;

		[NonSerialized]
		[Token(Token = "0x4000BE0")]
		[FieldOffset(Offset = "0x50")]
		public float changedAt;

		[NonSerialized]
		[Token(Token = "0x4000BE1")]
		[FieldOffset(Offset = "0x54")]
		public float emptyFor;

		[NonSerialized]
		[Token(Token = "0x4000BE2")]
		[FieldOffset(Offset = "0x58")]
		public AudioSource voice;

		[Token(Token = "0x17000131")]
		public bool Open
		{
			[Token(Token = "0x600095E")]
			[Address(RVA = "0x1B14A8C", Offset = "0x1B10A8C", Length = "0x18")]
			get
			{
				float num = swing;
				// not recovered: Unmanaged memory load: [A1DF3C]
				float num2 = num - 0f;
				bool flag = num2 < 0f;
				float num3 = swing;
				// not recovered: Unmanaged memory load: [A1DF3C]
				object obj = num3 ^ 0;
				object obj2 = swing ^ num2;
				object obj3 = obj & obj2;
				bool flag2 = (nint)obj3 < 0;
				return flag == flag2;
			}
		}

		[Token(Token = "0x600095D")]
		[Address(RVA = "0x1B149E0", Offset = "0x1B109E0", Length = "0x64")]
		public bool _0024vOVxwk(int _1)
		{
			int num = Array.IndexOf(seats, _1);
			int num2 = ~num;
			return (byte)(num2 >> 31) != 0;
		}

		[Token(Token = "0x600095F")]
		[Address(RVA = "0x1B14F24", Offset = "0x1B10F24", Length = "0x2C")]
		public bool _0024mGMrTn(float _1, float _2)
		{
			float num = _1 / (float)holeSize;
			float num2 = num * num;
			float num3 = num * num2;
			float num4 = num * num3;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			bool flag = (double)num4 < 1.0;
			object obj = !flag;
			float num5 = num4 - 1f;
			bool flag2 = num5 == 0f;
			object obj2 = ~obj;
			return (byte)((obj2 | flag2) ? 1 : 0) != 0;
		}

		[Token(Token = "0x6000960")]
		[Address(RVA = "0x1B16978", Offset = "0x1B12978", Length = "0x204")]
		public void _0024hmhedp()
		{
			Transform[] array = default;
			if (swing < 0f || !((double)swing > 1.0))
			{
				array = lids;
			}
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj = 0;
			object obj2 = 0;
			object obj9 = default;
			object obj10 = default;
			Vector3 euler = default;
			while (true)
			{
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
				Vector3[] array2 = open;
				bool flag2 = (nint)obj2 < array2.Length;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					break;
				}
				object obj5 = obj2 * 12;
				object obj6 = (object)array2 + obj5;
				object obj7 = (object)array + obj2;
				// not recovered: Unmanaged memory load: [v150 @ X9_v10+20]
				object obj8 = 0 * obj9;
				Quaternion quaternion = (Quaternion)(obj8 * obj10);
				Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [v240 @ X8_v8+20]
				((Transform)0).localRotation = quaternion;
				Transform[] array3 = farLids;
				bool flag3 = (nint)obj2 < array3.Length;
				object obj11 = !flag3;
				if (obj11 != null)
				{
					break;
				}
				object obj12 = (object)array3 + obj2;
				bool flag4 = obj == null;
				object obj13 = !flag4;
				if (obj13 == null)
				{
					obj = 1;
				}
				// not recovered: Unmanaged memory load: [v377 @ X8_v10+20]
				if ((bool)(UnityEngine.Object)0)
				{
					Transform[] array4 = farLids;
					bool flag5 = (nint)obj2 < array4.Length;
					object obj14 = !flag5;
					if (obj14 != null)
					{
						break;
					}
					Transform[] array5 = lids;
					bool flag6 = (nint)obj2 < array5.Length;
					object obj15 = !flag6;
					if (obj15 != null)
					{
						break;
					}
					object obj16 = (object)array5 + obj2;
					object obj17 = (object)array4 + obj2;
					// not recovered: Unmanaged memory load: [v153 @ X9_v15+20]
					Quaternion localRotation = ((Transform)0).localRotation;
					// not recovered: Unmanaged memory load: [v243 @ X8_v15+20]
					((Transform)0).localRotation = quaternion;
				}
				array = lids;
				obj2++;
				bool flag7 = lids == null;
				object obj18 = !flag7;
				euler = (Vector3)quaternion;
				if (obj18 == null)
				{
					throw new NullReferenceException();
				}
			}
			throw new IndexOutOfRangeException();
		}

		[Token(Token = "0x6000961")]
		[Address(RVA = "0x1B1CCC4", Offset = "0x1B18CC4", Length = "0x14")]
		public Hatch()
		{
			// not recovered: Unmanaged memory load: [A1CFA8]
			swing = 0f;
			base._002Ector();
		}
	}

	[Token(Token = "0x4000B7F")]
	public const byte _0024fNKEOk = 0;

	[Token(Token = "0x4000B80")]
	public const byte _0024RMaZfh = 1;

	[Token(Token = "0x4000B81")]
	public const byte _0024sHNksc = 2;

	[Token(Token = "0x4000B82")]
	public const byte _0024SqUdxa = 100;

	[Token(Token = "0x4000B83")]
	private const int _0024GMiZmB = 64;

	[Token(Token = "0x4000B84")]
	private const int _0024BSpjXx = 128;

	[Token(Token = "0x4000B85")]
	[FieldOffset(Offset = "0x140")]
	public Transform turret;

	[Token(Token = "0x4000B86")]
	[FieldOffset(Offset = "0x148")]
	public TankGun cannon;

	[Token(Token = "0x4000B87")]
	[FieldOffset(Offset = "0x150")]
	public TankTracks tracks;

	[Token(Token = "0x4000B88")]
	[FieldOffset(Offset = "0x158")]
	public Transform[] levers;

	[Token(Token = "0x4000B89")]
	[FieldOffset(Offset = "0x160")]
	public Transform[] leverGrips;

	[Token(Token = "0x4000B8A")]
	[FieldOffset(Offset = "0x168")]
	public Transform farTurret;

	[Token(Token = "0x4000B8B")]
	[FieldOffset(Offset = "0x170")]
	public Transform farGun;

	[Token(Token = "0x4000B8C")]
	[FieldOffset(Offset = "0x178")]
	public GameObject[] interior;

	[Token(Token = "0x4000B8D")]
	[FieldOffset(Offset = "0x180")]
	public float interiorRange;

	[Token(Token = "0x4000B8E")]
	[FieldOffset(Offset = "0x184")]
	public int loaderSeat;

	[Token(Token = "0x4000B8F")]
	[FieldOffset(Offset = "0x188")]
	public int openSeat;

	[Token(Token = "0x4000B90")]
	[FieldOffset(Offset = "0x18C")]
	public int bowSeat;

	[Token(Token = "0x4000B91")]
	[FieldOffset(Offset = "0x190")]
	public Transform shellSpot;

	[Token(Token = "0x4000B92")]
	[FieldOffset(Offset = "0x198")]
	public Transform gunnerSpot;

	[Token(Token = "0x4000B93")]
	[FieldOffset(Offset = "0x1A0")]
	public Transform shell3D;

	[Token(Token = "0x4000B94")]
	[FieldOffset(Offset = "0x1A8")]
	public float shellReach;

	[Token(Token = "0x4000B95")]
	[FieldOffset(Offset = "0x1AC")]
	public float breechReach;

	[Token(Token = "0x4000B96")]
	[FieldOffset(Offset = "0x1B0")]
	public AudioClip grabClip;

	[Token(Token = "0x4000B97")]
	[FieldOffset(Offset = "0x1B8")]
	public AudioClip driveClip;

	[Token(Token = "0x4000B98")]
	[FieldOffset(Offset = "0x1C0")]
	public AudioClip trackClip;

	[Token(Token = "0x4000B99")]
	[FieldOffset(Offset = "0x1C8")]
	public AudioClip hatchClip;

	[Token(Token = "0x4000B9A")]
	[FieldOffset(Offset = "0x1D0")]
	public AudioClip creakClip;

	[Token(Token = "0x4000B9B")]
	[FieldOffset(Offset = "0x1D8")]
	public Hatch[] hatches;

	[Token(Token = "0x4000B9C")]
	[FieldOffset(Offset = "0x1E0")]
	public Transform duck;

	[Token(Token = "0x4000B9D")]
	[FieldOffset(Offset = "0x1E8")]
	public Renderer[] outside;

	[Token(Token = "0x4000B9E")]
	[FieldOffset(Offset = "0x1F0")]
	public Renderer[] inside;

	[Token(Token = "0x4000B9F")]
	[FieldOffset(Offset = "0x1F8")]
	public Renderer[] plugs;

	[Token(Token = "0x4000BA0")]
	[FieldOffset(Offset = "0x200")]
	public Renderer barrel;

	[Token(Token = "0x4000BA1")]
	[FieldOffset(Offset = "0x208")]
	public float hatchTime;

	[Token(Token = "0x4000BA2")]
	[FieldOffset(Offset = "0x20C")]
	public float hatchReach;

	[Token(Token = "0x4000BA3")]
	[FieldOffset(Offset = "0x210")]
	public float driveVolume;

	[Token(Token = "0x4000BA4")]
	[FieldOffset(Offset = "0x214")]
	public float trackVolume;

	[Token(Token = "0x4000BA5")]
	[FieldOffset(Offset = "0x218")]
	public float holdBack;

	[Token(Token = "0x4000BA6")]
	[FieldOffset(Offset = "0x21C")]
	public float trackHalf;

	[Token(Token = "0x4000BA7")]
	[FieldOffset(Offset = "0x220")]
	public float trackFront;

	[Token(Token = "0x4000BA8")]
	[FieldOffset(Offset = "0x224")]
	public float topSpeed;

	[Token(Token = "0x4000BA9")]
	[FieldOffset(Offset = "0x228")]
	public float reverseSpeed;

	[Token(Token = "0x4000BAA")]
	[FieldOffset(Offset = "0x22C")]
	public float turnRate;

	[Token(Token = "0x4000BAB")]
	[FieldOffset(Offset = "0x230")]
	public float pull;

	[Token(Token = "0x4000BAC")]
	[FieldOffset(Offset = "0x234")]
	public float brakes;

	[Token(Token = "0x4000BAD")]
	[FieldOffset(Offset = "0x238")]
	public float turnPull;

	[Token(Token = "0x4000BAE")]
	[FieldOffset(Offset = "0x23C")]
	public float leverTravel;

	[Token(Token = "0x4000BAF")]
	[FieldOffset(Offset = "0x240")]
	public float leverTilt;

	[Token(Token = "0x4000BB0")]
	[FieldOffset(Offset = "0x244")]
	public float leverReach;

	[Token(Token = "0x4000BB1")]
	[FieldOffset(Offset = "0x248")]
	public float weight;

	[Token(Token = "0x4000BB2")]
	[FieldOffset(Offset = "0x24C")]
	public float kickTilt;

	[Token(Token = "0x4000BB3")]
	[FieldOffset(Offset = "0x250")]
	public float kickShove;

	[Token(Token = "0x4000BB4")]
	[FieldOffset(Offset = "0x254")]
	public float rockSpeed;

	[Token(Token = "0x4000BB5")]
	[FieldOffset(Offset = "0x258")]
	public float rockFade;

	[Token(Token = "0x4000BB6")]
	[FieldOffset(Offset = "0x25C")]
	private float _0024SlpDvZ;

	[Token(Token = "0x4000BB7")]
	[FieldOffset(Offset = "0x260")]
	private float _0024dLIJmN;

	[Token(Token = "0x4000BB8")]
	[FieldOffset(Offset = "0x264")]
	private float _0024muuRnK;

	[Token(Token = "0x4000BB9")]
	[FieldOffset(Offset = "0x268")]
	private float _0024rkHFya;

	[Token(Token = "0x4000BBA")]
	[FieldOffset(Offset = "0x26C")]
	private Vector2 _0024zmFQJu;

	[Token(Token = "0x4000BBB")]
	[FieldOffset(Offset = "0x274")]
	private Vector2 _0024kktxzG;

	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x27C")]
	private float _0024QoXTXy;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x280")]
	private float _0024ahqiDY;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x284")]
	private float _0024HMXABw;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x288")]
	private Vector3 _0024MHbEGM;

	[Token(Token = "0x4000BC0")]
	[FieldOffset(Offset = "0x298")]
	private readonly float[] _0024EuGxUG;

	[Token(Token = "0x4000BC1")]
	[FieldOffset(Offset = "0x2A0")]
	private readonly float[] _0024RaNAYD;

	[Token(Token = "0x4000BC2")]
	[FieldOffset(Offset = "0x2A8")]
	private readonly bool[] _0024QjnkUx;

	[Token(Token = "0x4000BC3")]
	[FieldOffset(Offset = "0x2B0")]
	private readonly int[] _0024jnFcxg;

	[Token(Token = "0x4000BC4")]
	[FieldOffset(Offset = "0x2B8")]
	private readonly float[] _0024QUIgda;

	[Token(Token = "0x4000BC5")]
	[FieldOffset(Offset = "0x2C0")]
	private readonly float[] _0024eTeNwQ;

	[Token(Token = "0x4000BC6")]
	[FieldOffset(Offset = "0x2C8")]
	private readonly Quaternion[] _0024zPOUWP;

	[Token(Token = "0x4000BC7")]
	[FieldOffset(Offset = "0x2D0")]
	private Quaternion[] _0024npQpEM;

	[Token(Token = "0x4000BC8")]
	[FieldOffset(Offset = "0x2D8")]
	private int _0024AiarpR;

	[Token(Token = "0x4000BC9")]
	[FieldOffset(Offset = "0x2DC")]
	private float _0024UoweBL;

	[Token(Token = "0x4000BCA")]
	[FieldOffset(Offset = "0x2E0")]
	private int _0024vuhxVH;

	[Token(Token = "0x4000BCB")]
	[FieldOffset(Offset = "0x2E4")]
	private int _0024oKMYqZ;

	[Token(Token = "0x4000BCC")]
	[FieldOffset(Offset = "0x2E8")]
	private bool _0024dtNOBV;

	[Token(Token = "0x4000BCD")]
	[FieldOffset(Offset = "0x2EC")]
	private float _0024LEbjIk;

	[Token(Token = "0x4000BCE")]
	[FieldOffset(Offset = "0x2F0")]
	private float _0024PwXmig;

	[Token(Token = "0x4000BCF")]
	[FieldOffset(Offset = "0x2F4")]
	private Quaternion _0024cSXepU;

	[Token(Token = "0x4000BD0")]
	[FieldOffset(Offset = "0x304")]
	private float _0024ootuuA;

	[Token(Token = "0x4000BD1")]
	[FieldOffset(Offset = "0x308")]
	private bool _0024EkgorS;

	[Token(Token = "0x4000BD2")]
	[FieldOffset(Offset = "0x30C")]
	private Vector3 _0024lgaArS;

	[Token(Token = "0x4000BD3")]
	[FieldOffset(Offset = "0x318")]
	private AudioSource _0024VacRte;

	[Token(Token = "0x4000BD4")]
	[FieldOffset(Offset = "0x320")]
	private AudioSource[] _0024dMImsH;

	[Token(Token = "0x4000BD5")]
	[FieldOffset(Offset = "0x328")]
	private readonly List<AudioLowPassFilter> _0024VVjcDb;

	[Token(Token = "0x4000BD6")]
	private static readonly Vector3[] _0024ZthUCN;

	[Token(Token = "0x1700012D")]
	public new float _0024ZMneaX
	{
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x1B144BC", Offset = "0x1B104BC", Length = "0x8")]
		get
		{
			return _0024SlpDvZ;
		}
	}

	[Token(Token = "0x1700012E")]
	public new bool _0024TuhcKq
	{
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x1B144C4", Offset = "0x1B104C4", Length = "0x10")]
		get
		{
			int num = ~_0024AiarpR;
			return (byte)(num >> 31) != 0;
		}
	}

	[Token(Token = "0x1700012F")]
	public override string _0024RNniif
	{
		[Token(Token = "0x600091A")]
		[Address(RVA = "0x1B144D4", Offset = "0x1B104D4", Length = "0x40")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB7A8]
			return (string)0;
		}
	}

	[Token(Token = "0x17000130")]
	public override byte _0024rBVOZE
	{
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x1B16490", Offset = "0x1B12490", Length = "0xA0")]
		get
		{
			Hatch[] array = hatches;
			if (hatches == null)
			{
				goto IL_0185;
			}
			byte b;
			if (array.Length >= 1)
			{
				object obj = ~array.Length;
				object obj2 = array.Length & obj;
				b = 0;
				object obj3 = 0;
				while (array.Length != (nint)obj3)
				{
					object obj4 = (object)hatches + obj3;
					// not recovered: Unmanaged memory load: [v155 @ X14_v5+20]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v155 @ X14_v5+20]
					if ((nint)0 == 0)
					{
						goto IL_0185;
					}
					object obj6 = 2 << (int)obj3;
					obj3++;
					// not recovered: Unmanaged memory load: [v28 @ X14_v6+48]
					object obj7 = (((nint)0 != 0) ? obj6 : ((object)0));
					b = (byte)(obj7 | b);
					if (obj2 != obj3)
					{
						continue;
					}
					goto IL_01cd;
				}
				goto IL_0193;
			}
			b = 0;
			goto IL_01cd;
			IL_0193:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (byte)(int)ex;
			IL_0185:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0193;
			IL_01cd:
			TankGun tankGun = cannon;
			if ((object)cannon != null)
			{
				bool flag = (byte)(~(tankGun._0024qoQPRs ? 1u : 0u)) != 0;
				object obj8 = !flag;
				if (obj8 == null)
				{
					object obj9 = (tankGun._0024IxJWDj ? ((object)64) : ((object)128));
					b = (byte)(obj9 | b);
				}
				return b;
			}
			goto IL_0185;
		}
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x1B14514", Offset = "0x1B10514", Length = "0x30")]
	public override Transform _0024PLyezO(int _1)
	{
		if (_1 == 0 || bowSeat == _1)
		{
			if ((object)looks != null)
			{
				return looks.transform;
			}
			return (Transform)(object)new NullReferenceException();
		}
		return turret;
	}

	[Token(Token = "0x600091C")]
	[Address(RVA = "0x1B14544", Offset = "0x1B10544", Length = "0x70")]
	public void _0024GxbOcR(float _1)
	{
		object obj = this + 628;
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num2 = num * 0f;
		// not recovered: Method not found @3AE3E00
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 * obj4;
		object obj5 = obj + obj2;
		obj = obj5;
	}

	[Token(Token = "0x600091D")]
	[Address(RVA = "0x1B145B4", Offset = "0x1B105B4", Length = "0x134")]
	private void _0024bitvyL(float _1)
	{
		object obj = this + 620;
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj2 = 0;
		object obj3 = obj;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v5 @ X9_v3+98]
		object obj5 = 0;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		object obj7 = default;
		object obj6 = obj7;
		// not recovered: Unmanaged memory load: [A1D78C]
		if ((nint)obj6 < 0)
		{
			object obj8 = _0024kktxzG - obj5;
			// not recovered: Unmanaged memory load: [this @ X0 (Tank)+278]
			object obj10 = default;
			object obj9 = 0 - obj10;
			object obj11 = obj8 * obj8;
			obj7 = obj9 * obj9;
			object obj12 = obj11 + obj7;
			// not recovered: Unmanaged memory load: [A1D78C]
			if ((nint)obj12 < 0)
			{
				return;
			}
		}
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		float num = default;
		if (num > 0f)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Unmanaged memory load: [v1 @ X8_v1+8]
			object obj13 = 0;
			object obj15 = default;
			object obj14 = obj7 * obj15;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj16 = default;
			obj13 = obj16;
			object obj17 = default;
			obj3 = obj17;
			object obj22 = default;
			do
			{
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				float num2 = num;
				// not recovered: Unmanaged memory load: [A1D890]
				num = num2 + 0f;
				object obj18 = obj3 * obj7;
				object obj19 = obj13 * obj14;
				object obj20 = obj19 + obj18;
				object obj21 = obj20 * obj22;
				obj13 -= obj21;
				object obj23 = obj13 * obj22;
				obj3 += obj23;
			}
			while (num > 0f);
			obj = obj3;
		}
		object obj24 = obj3 * obj3;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		// not recovered: Unmanaged memory load: [A1D9A0]
		if ((nint)obj24 < 0)
		{
			// not recovered: Unmanaged memory load: [v1 @ X8_v1+8]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v1 @ X8_v1+8]
			object obj25 = num3 * 0;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			// not recovered: Unmanaged memory load: [A1DBB4]
			if ((nint)obj25 < 0)
			{
				// not recovered: Unmanaged memory load: [v5 @ X9_v3+98]
				object obj26 = 0;
				obj = obj26;
			}
		}
		_0024weaREB();
	}

	[Token(Token = "0x600091E")]
	[Address(RVA = "0x1B146E8", Offset = "0x1B106E8", Length = "0x23C")]
	private void _0024weaREB()
	{
		object obj = this + 620;
		object obj2 = obj * obj;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		object obj3 = default;
		float num;
		float num3;
		object obj5;
		if ((nint)obj3 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj4 = obj / obj2;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			num = trackHalf * (float)obj4;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			float num2 = 0 - obj3;
			Vector3 axis = default;
			Quaternion quaternion = Quaternion.Internal_AngleAxis(num2, in axis);
			num3 = num2;
			obj5 = obj4;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj8 = 0;
			object obj9 = obj8;
			// not recovered: Unmanaged memory load: [v113 @ X8_v12+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X9_v4+98]
			object obj11 = 0;
			num3 = (float)obj11;
			num = (float)obj10 * trackHalf;
			obj5 = obj10;
		}
		float num4 = num;
		// not recovered: Unmanaged memory load: [A1D840]
		Vector3 vector = (Vector3)(num4 * 0);
		Transform transform = looks.transform;
		Vector3 vector2 = (Quaternion)num3 * vector;
		object obj12 = vector - num3;
		float num5 = (float)obj3 * kickShove;
		float num6 = num5 / kickTilt;
		float num7 = (float)obj5 * num6;
		Vector3 localPosition = (Vector3)(obj12 - num7);
		transform.localPosition = localPosition;
		Transform transform2 = looks.transform;
		transform2.localRotation = (Quaternion)num3;
	}

	[Token(Token = "0x600091F")]
	[Address(RVA = "0x1B14924", Offset = "0x1B10924", Length = "0x24")]
	public override bool _0024anyXqY(int _1)
	{
		if (openSeat == _1)
		{
			nint num = (nint)this;
			// not recovered: Unmanaged memory load: [v13 @ X8_v2 (Il2CppClass<Tank>)+378]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v13 @ X8_v2 (Il2CppClass<Tank>)+370]
			object obj2 = 0;
			// not recovered: Indirect jump: v15 @ X3_v1 (should have been resolved before IL gen)
		}
		return true;
	}

	[Token(Token = "0x6000920")]
	[Address(RVA = "0x1B14948", Offset = "0x1B10948", Length = "0x98")]
	private Hatch _0024RsxoEJ(int _1)
	{
		Hatch[] array = hatches;
		if (hatches == null)
		{
			goto IL_017b;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			goto IL_011c;
		}
		object obj2 = hatches + 32;
		object obj3 = 0;
		Hatch result;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj4 = !flag;
			if (obj4 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v41 @ X24_v6+v44 @ X23_v7*8]
			result = (Hatch)0;
			// not recovered: Unmanaged memory load: [v41 @ X24_v6+v44 @ X23_v7*8]
			if ((nint)0 == 0)
			{
				goto IL_017b;
			}
			// not recovered: Unmanaged memory load: [v41 @ X24_v6+v44 @ X23_v7*8]
			bool flag2 = ((Hatch)0)._0024vOVxwk(_1);
			bool flag3 = !flag2;
			object obj5 = !flag3;
			if (obj5 == null)
			{
				obj = array.Length;
				obj3++;
				if ((nint)obj3 < array.Length)
				{
					continue;
				}
				goto IL_011c;
			}
			goto IL_0197;
		}
		goto IL_0189;
		IL_017b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0189;
		IL_0189:
		return (Hatch)(object)new IndexOutOfRangeException();
		IL_011c:
		Hatch[] array2 = hatches;
		if (hatches == null)
		{
			goto IL_017b;
		}
		if (array2.Length == 0)
		{
			goto IL_0189;
		}
		result = array2[0];
		goto IL_0197;
		IL_0197:
		return result;
	}

	[Token(Token = "0x6000921")]
	[Address(RVA = "0x1B14A44", Offset = "0x1B10A44", Length = "0x1C")]
	public override bool _0024CGRKzA(int _1)
	{
		Hatch hatch = _0024RsxoEJ(_1);
		if (hatch != null)
		{
			return hatch.shut;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000922")]
	[Address(RVA = "0x1B14A60", Offset = "0x1B10A60", Length = "0x2C")]
	public override bool _0024RbCDYO(int _1)
	{
		Hatch hatch = _0024RsxoEJ(_1);
		if (hatch != null)
		{
			float num = hatch.swing;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num2 = num - 0f;
			bool flag = num2 < 0f;
			float swing = hatch.swing;
			// not recovered: Unmanaged memory load: [A1DF3C]
			object obj = swing ^ 0;
			object obj2 = hatch.swing ^ num2;
			object obj3 = obj & obj2;
			bool flag2 = (nint)obj3 < 0;
			bool flag3 = flag == flag2;
			return !flag3;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000923")]
	[Address(RVA = "0x1B14AA4", Offset = "0x1B10AA4", Length = "0x148")]
	public override bool _0024PSvtlW(Vector3 _1)
	{
		Collider[] array = shell;
		object obj5;
		if (shell != null)
		{
			bool flag = array.Length < 0;
			bool flag2 = array.Length == 0;
			object obj = array.Length ^ array.Length;
			object obj2 = array.Length & obj;
			bool flag3 = (nint)obj2 < 0;
			bool flag4 = flag == flag3;
			object obj3 = !flag2;
			object obj4 = flag4 & obj3;
			bool flag5 = array.Length < 1;
			obj5 = obj4;
			if (flag5)
			{
				goto IL_02f2;
			}
			object obj6 = array.Length & 0xFFFFFFFFL;
			object obj7 = shell + 32;
			object obj9 = default;
			object obj8 = obj9;
			object obj11 = default;
			object obj10 = obj11;
			Vector3 vector = _1;
			object obj12 = 0;
			object obj13 = 0;
			object obj14 = obj4;
			while (true)
			{
				bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
				object obj15 = !flag6;
				if (obj15 == null)
				{
					bool flag7 = obj13 == null;
					object obj16 = !flag7;
					if (obj16 == null)
					{
						obj13 = 1;
					}
					// not recovered: Unmanaged memory load: [v92 @ X25_v4+v94 @ X22_v5*8]
					if ((bool)(UnityEngine.Object)0)
					{
						// not recovered: Unmanaged memory load: [v92 @ X25_v4+v94 @ X22_v5*8]
						if ((nint)0 == 0)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v92 @ X25_v4+v94 @ X22_v5*8]
						if (((Collider)0).enabled)
						{
							// not recovered: Unmanaged memory load: [v92 @ X25_v4+v94 @ X22_v5*8]
							Vector3 vector2 = ((Collider)0).ClosestPoint(_1);
							object obj17 = _1 - _1;
							object obj18 = obj11 - obj11;
							obj8 = obj9 - obj9;
							object obj19 = obj17 * obj17;
							object obj20 = obj18 * obj18;
							object obj21 = obj19 + obj20;
							obj10 = obj8 * obj8;
							vector = (Vector3)(obj10 + obj21);
							Vector3 vector3 = vector;
							// not recovered: Unmanaged memory load: [A1DE9C]
							bool flag8 = vector3 < (object)0;
							obj5 = obj14;
							if (flag8)
							{
								goto IL_02f2;
							}
						}
					}
					obj6 = array.Length;
					obj12++;
					object obj22 = obj12 - array.Length;
					bool flag9 = (nint)obj22 < 0;
					object obj23 = obj12 ^ array.Length;
					object obj24 = obj12 ^ obj22;
					object obj25 = obj23 & obj24;
					bool flag10 = (nint)obj25 < 0;
					bool flag11 = flag9 == flag10;
					object obj26 = !flag11;
					bool flag12 = (nint)obj12 < array.Length;
					obj5 = obj26;
					obj14 = obj26;
					if (flag12)
					{
						continue;
					}
					goto IL_02f2;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_02f2:
		return (byte)(obj5 & 1) != 0;
	}

	[Token(Token = "0x6000924")]
	[Address(RVA = "0x1B14BEC", Offset = "0x1B10BEC", Length = "0x338")]
	public unsafe override bool _0024WTKJLb(int _1, Vector3 _2, Vector3 _3)
	{
		Hatch hatch = _0024RsxoEJ(_1);
		if (hatch != null)
		{
			float swing = hatch.swing;
			// not recovered: Unmanaged memory load: [A1DF3C]
			if (swing < 0f)
			{
				goto IL_0031;
			}
			if ((object)hatch.hole != null)
			{
				Vector3 vector = hatch.hole.InverseTransformPoint(_2);
				if ((object)hatch.hole != null)
				{
					Vector3 vector2 = hatch.hole.InverseTransformDirection(_3);
					object obj = default;
					bool flag = (nint)obj < 0;
					object obj2 = !flag;
					bool flag2 = obj == null;
					object obj3 = ~obj2;
					object obj4 = obj3 | flag2;
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [A1D890]
						object obj5 = default;
						if ((nint)obj5 <= 0)
						{
							object obj6 = 0 - obj;
							float num = (float)obj6 / (float)obj5;
							object obj8 = default;
							object obj7 = _3 * obj8;
							object obj9 = _2 + obj7;
							object obj10 = obj9 / hatch.holeSize;
							object obj11 = obj10 * obj10;
							object obj12 = obj10 * obj11;
							object obj13 = obj10 * obj12;
							// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
							bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0);
							object obj14 = !flag3;
							double num2 = (double)obj13 - 1.0;
							bool flag4 = num2 == 0.0;
							object obj15 = !flag4;
							object obj16 = obj14 & obj15;
							if (obj16 == null)
							{
								if ((object)hatch.hole != null)
								{
									bool flag5 = hatch.hole.IsChildOf(turret);
									Collider[] array = shell;
									if (shell != null)
									{
										object obj17 = _3 * _3;
										object obj19 = default;
										object obj18 = obj19 * obj19;
										object obj20 = obj5 * obj5;
										object obj21 = obj17 + obj18;
										float num3 = (float)obj20 + (float)obj21;
										// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
										float num4 = num3;
										// not recovered: Unmanaged memory load: [A1DF8C]
										float num5 = num4 - 0f;
										bool flag6 = num5 < 0f;
										bool flag7 = num5 == 0f;
										float num6 = num3;
										// not recovered: Unmanaged memory load: [A1DF8C]
										object obj22 = num6 ^ 0;
										object obj23 = num3 ^ num5;
										object obj24 = obj22 & obj23;
										bool flag8 = (nint)obj24 < 0;
										bool flag9 = flag6 == flag8;
										object obj25 = !flag7;
										object obj26 = flag9 & obj25;
										object obj27 = ~obj26;
										if (obj27 == null)
										{
										}
										bool flag10 = flag6 == flag8;
										object obj28 = !flag7;
										object obj29 = flag10 & obj28;
										object obj30 = ~obj29;
										if (obj30 == null)
										{
										}
										bool flag11 = flag6 == flag8;
										object obj31 = !flag7;
										object obj32 = flag11 & obj31;
										object obj33 = ~obj32;
										if (obj33 == null)
										{
										}
										if (array.Length >= 1)
										{
											object obj34 = array.Length & 0xFFFFFFFFL;
											object obj35 = shell + 32;
											object obj36 = 0;
											object obj37 = 0;
											Vector3 vector3 = default;
											object obj43 = default;
											while (true)
											{
												bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj36) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34);
												object obj38 = !flag12;
												if (obj38 != null)
												{
													break;
												}
												bool flag13 = obj37 == null;
												object obj39 = !flag13;
												if (obj39 == null)
												{
													obj37 = 1;
												}
												// not recovered: Unmanaged memory load: [v131 @ X28_v5+v133 @ X25_v6*8]
												if (!(UnityEngine.Object)0)
												{
													goto IL_0571;
												}
												// not recovered: Unmanaged memory load: [v131 @ X28_v5+v133 @ X25_v6*8]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v131 @ X28_v5+v133 @ X25_v6*8]
													bool flag14 = ((Collider)0).Raycast((Ray)(&vector3), out var _, num);
													bool flag15 = !flag14;
													num3 = num;
													if (flag15)
													{
														goto IL_0571;
													}
													// not recovered: Unmanaged memory load: [v131 @ X28_v5+v133 @ X25_v6*8]
													Transform transform = ((Component)0).transform;
													if ((object)transform != null)
													{
														bool flag16 = transform.IsChildOf(turret);
														object obj40 = flag5 ^ flag16;
														object obj41 = obj40 & 1;
														bool flag17 = obj41 == null;
														object obj42 = !flag17;
														if (obj42 == null)
														{
															float num7 = (float)obj43 - num;
															num3 = (float)obj5 * num7;
															float num8 = num3;
															// not recovered: Unmanaged memory load: [A1DE08]
															float num9 = num8 - 0f;
															bool flag18 = num9 == 0f;
															obj31 = !flag18;
															float num10 = num3;
															// not recovered: Unmanaged memory load: [A1DE08]
															bool flag19 = num10 > 0f;
															vector3 = _2;
															if (!flag19)
															{
																goto IL_0571;
															}
														}
														goto IL_0031;
													}
												}
												goto IL_0692;
												IL_0571:
												obj34 = array.Length;
												obj36++;
												if ((nint)obj36 >= array.Length)
												{
													return true;
												}
											}
											goto IL_06a0;
										}
										return true;
									}
								}
								goto IL_0692;
							}
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [A1DC40]
						if ((nint)obj > 0)
						{
							object obj44 = _2 / hatch.holeSize;
							object obj45 = obj44 * obj44;
							object obj46 = obj44 * obj45;
							object obj47 = obj44 * obj46;
							// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
							bool flag20 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1.0);
							object obj48 = !flag20;
							double num11 = (double)obj47 - 1.0;
							bool flag21 = num11 == 0.0;
							object obj49 = ~obj48;
							return (byte)((obj49 | flag21) ? 1 : 0) != 0;
						}
					}
					goto IL_0031;
				}
			}
		}
		goto IL_0692;
		IL_06a0:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
		IL_0031:
		return false;
		IL_0692:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_06a0;
	}

	[Token(Token = "0x6000925")]
	[Address(RVA = "0x1B14F50", Offset = "0x1B10F50", Length = "0xEC")]
	public override bool _0024WJZbWi(int _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		if ((object)this != null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v24 @ X8_v1 (Il2CppClass<Tank>)+370] (should have been resolved before IL gen)
			object obj2 = default;
			object obj = obj2 & 1;
			bool flag = obj == null;
			object obj3 = !flag;
			if (obj3 == null && _0024RcSnGc(_1, _2, _3, _4: false))
			{
				return _0024RcSnGc(_1, _3, _4, _4: true);
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000926")]
	[Address(RVA = "0x1B1503C", Offset = "0x1B1103C", Length = "0x2D4")]
	private unsafe bool _0024RcSnGc(int _1, Vector3 _2, Vector3 _3, bool _4)
	{
		if ((object)this == null)
		{
			goto IL_03f4;
		}
		nint num = (nint)this;
		// not recovered: Indirect call: [v75 @ X8_v4 (Il2CppClass<Tank>)+360] (should have been resolved before IL gen)
		nint num2 = (nint)this;
		object obj2 = default;
		object obj = obj2 & 1;
		// not recovered: Indirect call: [v83 @ X8_v5 (Il2CppClass<Tank>)+360] (should have been resolved before IL gen)
		object obj4 = default;
		object obj3 = obj4 & 1;
		float num5 = default;
		bool result = default;
		if (obj != obj3)
		{
			object obj5 = obj2 & 1;
			bool flag = obj5 == null;
			nint num3 = (nint)this;
			object obj6 = !flag;
			object obj7 = ~obj6;
			float num6 = default;
			float num4 = ((obj7 != null) ? num5 : num6);
			object obj8 = !flag;
			object obj9 = ~obj8;
			Vector3 vector2 = default;
			Vector3 vector = ((obj9 != null) ? _3 : vector2);
			object obj10 = !flag;
			object obj11 = ~obj10;
			if (obj11 == null)
			{
			}
			object obj12 = !flag;
			object obj13 = ~obj12;
			object obj15 = default;
			object obj16 = default;
			object obj14 = ((obj13 != null) ? obj15 : obj16);
			object obj17 = !flag;
			object obj18 = ~obj17;
			if (obj18 == null)
			{
			}
			object obj19 = !flag;
			object obj20 = ~obj19;
			if (obj20 == null)
			{
			}
			object obj21 = vector - _3;
			object obj22 = obj14 - obj15;
			float num7 = num4 - num5;
			// not recovered: Indirect jump: [v217 @ X8_v21 (Il2CppClass<Tank>)+380] (should have been resolved before IL gen)
		}
		else
		{
			object obj23 = obj2 & 1;
			bool flag2 = obj23 == null;
			object obj24 = !flag2;
			result = true;
			if (obj24 == null)
			{
				bool flag4 = default;
				bool flag3 = !flag4;
				result = true;
				if (!flag3)
				{
					Collider[] array = shell;
					if (shell != null)
					{
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						float num8 = num5;
						// not recovered: Unmanaged memory load: [A1DF8C]
						float num9 = num8 - 0f;
						bool flag5 = num9 < 0f;
						bool flag6 = num9 == 0f;
						// not recovered: Unmanaged memory load: [A1DF8C]
						object obj25 = num5 ^ 0;
						object obj26 = num5 ^ num9;
						object obj27 = obj25 & obj26;
						bool flag7 = (nint)obj27 < 0;
						bool flag8 = flag5 == flag7;
						object obj28 = !flag6;
						object obj29 = flag8 & obj28;
						object obj30 = ~obj29;
						if (obj30 == null)
						{
						}
						bool flag9 = flag5 == flag7;
						object obj31 = !flag6;
						object obj32 = flag9 & obj31;
						object obj33 = ~obj32;
						if (obj33 == null)
						{
						}
						bool flag10 = flag5 == flag7;
						object obj34 = !flag6;
						object obj35 = flag10 & obj34;
						object obj36 = ~obj35;
						if (obj36 == null)
						{
						}
						bool flag11 = array.Length < 1;
						result = true;
						if (flag11)
						{
							goto IL_04f9;
						}
						object obj37 = array.Length & 0xFFFFFFFFL;
						object obj38 = shell + 32;
						object obj39 = 0;
						object obj40 = 0;
						Vector3 vector3 = default;
						while (true)
						{
							bool flag12 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj40) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj37);
							object obj41 = !flag12;
							if (obj41 == null)
							{
								bool flag13 = obj39 == null;
								object obj42 = !flag13;
								if (obj42 == null)
								{
									obj39 = 1;
								}
								// not recovered: Unmanaged memory load: [v128 @ X26_v4+v176 @ X23_v6*8]
								if ((bool)(UnityEngine.Object)0)
								{
									// not recovered: Unmanaged memory load: [v128 @ X26_v4+v176 @ X23_v6*8]
									if ((nint)0 == 0)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v128 @ X26_v4+v176 @ X23_v6*8]
									if (((Collider)0).enabled)
									{
										// not recovered: Unmanaged memory load: [v128 @ X26_v4+v176 @ X23_v6*8]
										bool flag14 = ((Collider)0).Raycast((Ray)(&vector3), out var hitInfo, num5);
										bool flag15 = !flag14;
										object obj43 = !flag15;
										nint num10 = unchecked((nint)null);
										flag4 = (byte)(&hitInfo) != 0;
										if (obj43 != null)
										{
											goto IL_03d8;
										}
									}
								}
								obj37 = array.Length;
								obj40++;
								if ((nint)obj40 < array.Length)
								{
									continue;
								}
								goto IL_03ca;
							}
							IndexOutOfRangeException ex = new IndexOutOfRangeException();
							break;
						}
					}
					goto IL_03f4;
				}
			}
		}
		goto IL_04f9;
		IL_04f9:
		return result;
		IL_03d8:
		result = false;
		goto IL_04f9;
		IL_03f4:
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_03ca:
		result = true;
		goto IL_04f9;
	}

	[Token(Token = "0x6000927")]
	[Address(RVA = "0x1B15310", Offset = "0x1B11310", Length = "0x38")]
	public override bool _0024vIRzzz(int _1)
	{
		if (openSeat == _1)
		{
			Hatch hatch = _0024RsxoEJ(_1);
			if (hatch != null)
			{
				return !hatch.shut;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return true;
	}

	[Token(Token = "0x6000928")]
	[Address(RVA = "0x1B15348", Offset = "0x1B11348", Length = "0xCC")]
	public override Vector3 _0024dCpMkJ(int _1)
	{
		if (openSeat == _1)
		{
			Hatch hatch = _0024RsxoEJ(_1);
			if (hatch == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (Vector3)ex;
			}
			float num = hatch.swing;
			// not recovered: Unmanaged memory load: [A1D7FC]
			float num2 = num + 0f;
			float num3 = num2;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num4 = num3 / 0f;
			if (num4 < 0f || !((double)num4 > 1.0))
			{
				return (Vector3)hatch;
			}
		}
		return (Vector3)this;
	}

	[Token(Token = "0x6000929")]
	[Address(RVA = "0x1B15414", Offset = "0x1B11414", Length = "0x434")]
	private bool _0024rCNgcU(int _1, Vector3 _2)
	{
		float num = hatchReach;
		Hatch hatch = _0024RsxoEJ(_1);
		object obj3 = default;
		object obj5 = default;
		object obj6;
		Vector3 vector2;
		object obj2;
		object obj4;
		Vector3 vector;
		if (hatch != null)
		{
			Transform[] grips = hatch.grips;
			if (hatch.grips != null)
			{
				object obj = grips.Length;
				if (grips.Length >= 1)
				{
					obj2 = obj3;
					obj4 = obj5;
					vector = _2;
					obj6 = 0;
					object obj7 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						object obj8 = !flag;
						if (obj8 != null)
						{
							break;
						}
						object obj9 = (object)hatch.grips + obj7;
						// not recovered: Unmanaged memory load: [v247 @ X8_v46+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v247 @ X8_v46+20]
							Vector3 position = ((Transform)0).position;
							object obj10 = vector - _2;
							object obj11 = obj4 - obj5;
							obj = grips.Length;
							obj2 -= obj3;
							obj7++;
							object obj12 = obj10 * obj10;
							object obj13 = obj11 * obj11;
							object obj14 = obj12 + obj13;
							obj4 = obj2 * obj2;
							vector = (Vector3)(obj4 + obj14);
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							float num2 = (float)vector - num;
							bool flag2 = num2 < 0f;
							bool flag3 = num2 == 0f;
							object obj15 = vector ^ num;
							object obj16 = vector ^ num2;
							object obj17 = obj15 & obj16;
							bool flag4 = (nint)obj17 < 0;
							bool flag5 = flag2 == flag4;
							object obj18 = !flag5;
							object obj19 = obj18 | flag3;
							object obj20 = ~obj19;
							vector2 = ((obj20 != null) ? ((Vector3)num) : vector);
							bool flag6 = flag2 == flag4;
							object obj21 = !flag6;
							object obj22 = obj21 | flag3;
							obj6 = obj22 | obj6;
							bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							num = (float)vector2;
							if (flag7)
							{
								continue;
							}
							goto IL_0223;
						}
						goto IL_08f7;
					}
					goto IL_0905;
				}
				obj2 = obj3;
				obj4 = obj5;
				vector = _2;
				goto IL_08db;
			}
		}
		goto IL_08f7;
		IL_08f7:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0905;
		IL_09a9:
		object obj23;
		float num3 = (float)obj23 - num;
		bool flag8 = num3 < 0f;
		bool flag9 = num3 == 0f;
		object obj24 = obj23 ^ num;
		object obj25 = obj23 ^ num3;
		object obj26 = obj24 & obj25;
		bool flag10 = (nint)obj26 < 0;
		bool flag11 = flag8 == flag10;
		object obj27 = !flag9;
		object obj28 = flag11 & obj27;
		object obj29 = obj28;
		goto IL_0a4b;
		IL_0223:
		object obj30 = obj6 & 1;
		bool flag12 = obj30 == null;
		object obj31 = !flag12;
		num = (float)vector2;
		if (obj31 == null)
		{
			goto IL_08db;
		}
		if (_1 != 0)
		{
			if (loaderSeat == _1)
			{
				if ((int)(_0024AiarpR & 0x80000000L) == 0)
				{
					goto IL_08e9;
				}
				if ((object)shellSpot != null)
				{
					Vector3 position2 = shellSpot.position;
					object obj32 = vector - _2;
					object obj33 = obj4 - obj5;
					object obj34 = obj2 - obj3;
					object obj35 = obj32 * obj32;
					object obj36 = obj33 * obj33;
					object obj37 = obj35 + obj36;
					object obj38 = obj34 * obj34;
					obj23 = obj38 + obj37;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num))
					{
						goto IL_08db;
					}
					TankGun tankGun = cannon;
					if ((object)cannon != null)
					{
						bool flag13 = (byte)(~(tankGun._0024qoQPRs ? 1u : 0u)) != 0;
						object obj39 = !flag13;
						if (obj39 != null)
						{
							goto IL_08e9;
						}
						if ((object)tankGun.leverGrip != null)
						{
							Vector3 position3 = tankGun.leverGrip.position;
							// not recovered: Method not found @1963D4C
							goto IL_09a9;
						}
					}
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3F8F148]
				object obj40 = 0;
				// not recovered: Unmanaged memory load: [3F8F148]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v252 @ X8_v23+1E8]
					bool flag14 = (nint)0 == 0;
					object obj41 = !flag14;
					if (obj41 == null && _0024DfRgVX(_1))
					{
						Transform transform = _0024UFIJfU(_1);
						if ((object)transform == null)
						{
							goto IL_08f7;
						}
						Vector3 position4 = transform.position;
						object obj42 = vector - _2;
						object obj43 = obj4 - obj5;
						obj2 -= obj3;
						object obj44 = obj42 * obj42;
						object obj45 = obj43 * obj43;
						object obj46 = obj44 + obj45;
						obj4 = obj2 * obj2;
						vector = (Vector3)(obj4 + obj46);
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						bool flag15 = vector < (object)num;
						object obj47 = !flag15;
						float num4 = (float)vector - num;
						bool flag16 = num4 == 0f;
						object obj48 = ~obj47;
						object obj49 = obj48 | flag16;
						if (obj49 != null)
						{
							goto IL_08db;
						}
					}
					// not recovered: Unmanaged memory load: [3F8F028]
					object obj50 = 0;
					// not recovered: Unmanaged memory load: [3F8F028]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v254 @ X8_v26+18]
						bool flag17 = (nint)0 < (nint)_1;
						object obj51 = !flag17;
						// not recovered: Unmanaged memory load: [v254 @ X8_v26+18]
						object obj52 = -_1;
						bool flag18 = obj52 == null;
						object obj53 = ~obj51;
						object obj54 = obj53 | flag18;
						if (obj54 != null)
						{
							goto IL_0905;
						}
						// not recovered: Unmanaged memory load: [3F8F028]
						object obj55 = (nint)0 + (nint)_1;
						// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
						object obj56 = 0;
						// not recovered: Unmanaged memory load: [v621 @ X8_v27+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v255 @ X8_v28+48]
							if ((bool)(UnityEngine.Object)0)
							{
								// not recovered: Unmanaged memory load: [3F8F000]
								object obj57 = 0;
								// not recovered: Indirect call: [v256 @ X8_v29+3E0] (should have been resolved before IL gen)
								object obj59 = default;
								object obj58 = obj59 & 1;
								if (obj58 != null)
								{
									// not recovered: Unmanaged memory load: [v255 @ X8_v28+48]
									if ((nint)0 == 0)
									{
										goto IL_08f7;
									}
									// not recovered: Unmanaged memory load: [v255 @ X8_v28+48]
									Transform transform2 = ((MountedGun)0)._0024eTsRbP(_2, num);
									bool flag19 = transform2;
									obj29 = (flag19 ? 1 : 0) ^ 1;
									goto IL_0a4b;
								}
							}
							goto IL_08e9;
						}
					}
				}
			}
		}
		else
		{
			Transform[] array = leverGrips;
			int num5 = _0024uSSuId(_2);
			if (leverGrips != null)
			{
				bool flag20 = num5 < array.Length;
				object obj60 = !flag20;
				if (obj60 != null)
				{
					goto IL_0905;
				}
				object obj61 = leverGrips + num5;
				// not recovered: Unmanaged memory load: [v251 @ X8_v13+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v251 @ X8_v13+20]
					Vector3 position5 = ((Transform)0).position;
					object obj62 = _2 - _2;
					object obj63 = obj5 - obj5;
					object obj64 = obj3 - obj3;
					object obj65 = obj62 * obj62;
					object obj66 = obj63 * obj63;
					object obj67 = obj65 + obj66;
					object obj68 = obj64 * obj64;
					obj23 = obj68 + obj67;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					goto IL_09a9;
				}
			}
		}
		goto IL_08f7;
		IL_0905:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_08e9:
		obj29 = 1;
		goto IL_0a4b;
		IL_0a4b:
		return (byte)(obj29 & 1) != 0;
		IL_08db:
		obj29 = 0;
		goto IL_0a4b;
	}

	[Token(Token = "0x600092A")]
	[Address(RVA = "0x1B15A24", Offset = "0x1B11A24", Length = "0xAC")]
	public bool _0024nKjbPr(int _1)
	{
		if (loaderSeat == _1)
		{
			return true;
		}
		Seat[] array = seats;
		if (seats != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_0108;
			}
			object obj5 = seats + _1;
			// not recovered: Unmanaged memory load: [v124 @ X8_v7+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v124 @ X8_v7+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v99 @ X8_v8+48]
				return (UnityEngine.Object)0 == cannon;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0108;
		IL_0108:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x600092B")]
	[Address(RVA = "0x1B15908", Offset = "0x1B11908", Length = "0xE4")]
	private bool _0024DfRgVX(int _1)
	{
		object obj;
		if (loaderSeat == _1)
		{
			obj = 1;
		}
		else if (_0024nKjbPr(_1) && (bool)gunnerSpot)
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v113 @ X8_v14+98]
			object obj4 = 0;
			if (obj4 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			bool flag = ((Vehicles)obj4)._0024fsJbry((Vehicle)this, loaderSeat);
			obj = (flag ? 1 : 0) ^ 1;
		}
		else
		{
			obj = 0;
		}
		return (byte)(obj & 1) != 0;
	}

	[Token(Token = "0x600092C")]
	[Address(RVA = "0x1B15B9C", Offset = "0x1B11B9C", Length = "0x38")]
	private Transform _0024MHfGKw(int _1)
	{
		if (loaderSeat == _1)
		{
			if ((object)cannon != null)
			{
				return (Transform)(cannon + 448);
			}
		}
		else if ((object)cannon != null)
		{
			return (Transform)(cannon + 464);
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x600092D")]
	[Address(RVA = "0x1B159EC", Offset = "0x1B119EC", Length = "0x38")]
	private Transform _0024UFIJfU(int _1)
	{
		TankGun tankGun = cannon;
		if ((object)cannon != null)
		{
			if (~(tankGun._0024IxJWDj ? 1u : 0u) == 0)
			{
				return _0024MHfGKw(_1);
			}
			if (loaderSeat == _1)
			{
				return shellSpot;
			}
			return gunnerSpot;
		}
		return (Transform)(object)new NullReferenceException();
	}

	[Token(Token = "0x600092E")]
	[Address(RVA = "0x1B15BD4", Offset = "0x1B11BD4", Length = "0x70")]
	public string _0024ApJcJl(int _1)
	{
		if (loaderSeat == _1)
		{
			// not recovered: Unmanaged memory load: [3CD8128]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CDB7B0]
		return (string)0;
	}

	[Token(Token = "0x600092F")]
	[Address(RVA = "0x1B15C44", Offset = "0x1B11C44", Length = "0x104")]
	public override bool _0024yiKBxh(int _1, Vector3 _2)
	{
		bool flag = _0024rCNgcU(_1, _2);
		if (flag)
		{
			Hatch hatch = _0024RsxoEJ(_1);
			float time = Time.time;
			if (hatch == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			float num = time - hatch.changedAt;
			// not recovered: Unmanaged memory load: [A1DE08]
			if (!(num < 0f))
			{
				bool _3 = !hatch.shut;
				_0024sPblar(hatch, _3);
				int num2 = Array.IndexOf((System.__Canon[])(object)hatches, (System.__Canon)(object)hatch);
				int num3 = (hatch.shut ? 1 : 0) | num2;
				byte _4 = (byte)(num3 + 2);
				Vehicles._0024lgsGxK(this, _1, _4);
			}
		}
		return flag;
	}

	[Token(Token = "0x6000930")]
	[Address(RVA = "0x1B16128", Offset = "0x1B12128", Length = "0x98")]
	public void _0024cWiQrS(int _1, int _2)
	{
		Hatch[] array = hatches;
		if (hatches != null)
		{
			int num = _2 >> 1;
			if (num >= array.Length)
			{
				return;
			}
			bool flag = num < array.Length;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_0180;
			}
			object obj2 = hatches + num;
			// not recovered: Unmanaged memory load: [v68 @ X8_v5+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v68 @ X8_v5+20]
				if (!((Hatch)0)._0024vOVxwk(_1))
				{
					return;
				}
				Hatch[] array2 = hatches;
				if (hatches != null)
				{
					bool flag2 = num < array2.Length;
					object obj3 = !flag2;
					if (obj3 == null)
					{
						object obj4 = hatches + num;
						bool _3 = (byte)(_2 & 1) != 0;
						// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
						_0024sPblar((Hatch)0, _3);
						return;
					}
					goto IL_0180;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0180;
		IL_0180:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000931")]
	[Address(RVA = "0x1B15D48", Offset = "0x1B11D48", Length = "0xD0")]
	private void _0024sPblar(Hatch _1, bool _2)
	{
		if (_1.shut != _2)
		{
			_1.shut = _2;
			float time = Time.time;
			bool flag = !_2;
			_1.changedAt = time;
			object obj = !flag;
			object obj2 = ~obj;
			double num;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [A1D990]
				num = 0.0;
			}
			else
			{
				num = 0.75;
			}
			AudioClip _3 = creakClip;
			double num2 = num;
			// not recovered: Unmanaged memory load: [A1D90C]
			_0024rsQLCk(_1, _3, (float)num2, 0f);
		}
	}

	[Token(Token = "0x6000932")]
	[Address(RVA = "0x1B161C0", Offset = "0x1B121C0", Length = "0xD4")]
	private static void _0024rsQLCk(Hatch _1, AudioClip _2, float _3, float _4)
	{
		if ((bool)_2 && _1.voice.isActiveAndEnabled)
		{
			_1.voice.pitch = _3;
			_1.voice.PlayOneShot(_2, _4);
		}
	}

	[Token(Token = "0x6000933")]
	[Address(RVA = "0x1B16294", Offset = "0x1B12294", Length = "0xB0")]
	public override void _0024JjlHSc(Vector3 _1)
	{
		if ((bool)grabClip)
		{
			AudioClip clip = grabClip;
			// not recovered: Unmanaged memory load: [A1D960]
			AudioSource.PlayClipAtPoint(clip, _1, 0f);
		}
	}

	[Token(Token = "0x6000934")]
	[Address(RVA = "0x1B16344", Offset = "0x1B12344", Length = "0xBC")]
	public override string _0024jLxwhC(int _1, Vector3 _2)
	{
		if (_0024rCNgcU(_1, _2))
		{
			Hatch hatch = _0024RsxoEJ(_1);
			if (hatch != null)
			{
				object result;
				if (~(hatch.shut ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [3CDB7D0]
					result = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDB7D8]
					result = 0;
				}
				return (string)result;
			}
			return (string)(object)new NullReferenceException();
		}
		return null;
	}

	[Token(Token = "0x6000935")]
	[Address(RVA = "0x1B16400", Offset = "0x1B12400", Length = "0x90")]
	public override string _0024NVDzTe(int _1)
	{
		Hatch hatch = _0024RsxoEJ(_1);
		if (hatch != null)
		{
			if (~(hatch.shut ? 1u : 0u) == 0)
			{
				return null;
			}
			object result;
			if (openSeat == _1)
			{
				// not recovered: Unmanaged memory load: [3CDB7E0]
				result = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDB7E8]
				result = 0;
			}
			return (string)result;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000937")]
	[Address(RVA = "0x1B16530", Offset = "0x1B12530", Length = "0xB0")]
	public override void _0024RNbxMr(byte _1)
	{
		Hatch[] array = hatches;
		bool flag = hatches == null;
		Hatch hatch = (Hatch)_1;
		if (!flag)
		{
			int num = _1 & 0xFF;
			float num3 = default;
			float num2 = num3;
			Hatch hatch2 = (Hatch)_1;
			object obj2 = default;
			object obj = obj2;
			float num5 = default;
			float num4 = num5;
			object obj3 = 0;
			Hatch[] array2 = hatches;
			object obj6;
			do
			{
				array = (Hatch[])array2.Length;
				bool flag2 = (nint)obj3 < array2.Length;
				object obj4 = !flag2;
				bool flag3 = (nint)obj3 >= array2.Length;
				num3 = num2;
				hatch = hatch2;
				obj2 = obj;
				num5 = num4;
				object obj5 = obj3;
				Tank tank = this;
				if (!flag3)
				{
					num5 = Time.time;
					array = hatches;
					bool flag4 = hatches == null;
					num3 = num2;
					hatch = hatch2;
					obj2 = obj;
					obj5 = obj3;
					tank = this;
					if (flag4)
					{
						break;
					}
					bool flag5 = (nint)obj3 < array.Length;
					obj4 = !flag5;
					if (obj4 == null)
					{
						obj2 = (object)hatches + obj3;
						// not recovered: Unmanaged memory load: [v89 @ X9_v1+20]
						hatch = (Hatch)0;
						// not recovered: Unmanaged memory load: [v89 @ X9_v1+20]
						bool flag6 = (nint)0 == 0;
						num3 = num2;
						obj5 = obj3;
						tank = this;
						if (flag6)
						{
							break;
						}
						num3 = hatch.changedAt;
						num5 -= hatch.changedAt;
						bool flag7 = (double)num5 < 1.5;
						obj4 = !flag7;
						if ((double)num5 > 1.5)
						{
							int num6 = num >> (int)obj3;
							int num7 = num6 >> 1;
							bool _2 = (byte)(num7 & 1) != 0;
							// not recovered: Unmanaged memory load: [v89 @ X9_v1+20]
							_0024sPblar((Hatch)0, _2);
							array = hatches;
						}
						obj5 = obj3 + 1;
						bool flag8 = array == null;
						obj6 = !flag8;
						tank = this;
						num2 = num3;
						hatch2 = hatch;
						obj = obj2;
						num4 = num5;
						obj3 = obj5;
						array2 = array;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				if ((object)tank.cannon == null)
				{
					break;
				}
				bool flag9 = num < 64;
				object obj7 = !flag9;
				int num8 = num >> 6;
				bool _3 = (byte)(num8 & 1) != 0;
				bool _4 = (byte)(int)(~obj7) != 0;
				tank.cannon._0024SyFQiE(_4, _3);
				return;
			}
			while (obj6 != null);
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000938")]
	[Address(RVA = "0x1B16660", Offset = "0x1B12660", Length = "0x270")]
	private void _0024PqcOFC(float _1)
	{
		Hatch[] array = hatches;
		if (hatches == null)
		{
			goto IL_0485;
		}
		object obj = array.Length;
		if (array.Length < 1)
		{
			goto IL_047e;
		}
		// not recovered: Unmanaged memory load: [3CD55F8]
		object obj2 = 0;
		IntPtr intPtr = default;
		nint num = intPtr;
		object obj3 = 0;
		object obj4 = 0;
		int num12 = default;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj5 = !flag;
			if (obj5 != null)
			{
				break;
			}
			object obj6 = (object)hatches + obj3;
			// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
			Hatch hatch = (Hatch)0;
			// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
			object obj10;
			if ((nint)0 != 0)
			{
				int[] array2 = hatch.seats;
				if (hatch.seats != null)
				{
					if (array2.Length >= 1)
					{
						object obj7 = array2.Length & 0xFFFFFFFFL;
						object obj8 = hatch.seats + 32;
						object obj9 = 0;
						obj10 = 0;
						while (true)
						{
							bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
							object obj11 = !flag2;
							if (obj11 != null)
							{
								break;
							}
							object obj12 = obj2;
							// not recovered: Unmanaged memory load: [v461 @ X8_v29+98]
							object obj13 = 0;
							if (obj13 != null)
							{
								// not recovered: Unmanaged memory load: [v217 @ X23_v6+v219 @ X26_v6*4]
								bool flag3 = ((Vehicles)obj13)._0024PBLtFb((Vehicle)this, 0);
								obj7 = array2.Length;
								obj9++;
								obj10 |= flag3;
								if ((nint)obj9 < array2.Length)
								{
									continue;
								}
								goto IL_018f;
							}
							goto IL_0485;
						}
						break;
					}
					obj10 = 0;
					goto IL_051f;
				}
			}
			goto IL_0485;
			IL_0563:
			double num2;
			object obj21;
			if ((double)hatch.swing != num2)
			{
				double num3 = num2 - (double)hatch.swing;
				float num4 = _1 / hatchTime;
				bool flag4 = num3 < 0.0;
				object obj14 = num3 ^ num3;
				object obj15 = num3 & obj14;
				bool flag5 = (nint)obj15 < 0;
				float num5 = 0f - num4;
				bool flag6 = flag4 == flag5;
				object obj16 = !flag6;
				object obj17 = ~obj16;
				float num6 = ((obj17 != null) ? num4 : num5);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num7 = hatch.swing + num6;
				bool flag7 = num5 < num4;
				object obj18 = !flag7;
				float num8 = num5 - num4;
				bool flag8 = num8 == 0f;
				object obj19 = !flag8;
				object obj20 = obj18 & obj19;
				double num9 = (((int)(~obj20) != 0) ? num2 : ((double)num7));
				hatch.swing = (float)num9;
				// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
				((Hatch)0)._0024hmhedp();
				if ((double)hatch.swing == num2)
				{
					double num10 = ((obj21 != null) ? 1.0 : 1.25);
					double num11;
					if (obj21 == null)
					{
						// not recovered: Unmanaged memory load: [A1DF18]
						num11 = 0.0;
					}
					else
					{
						num11 = 1.0;
					}
					bool flag9 = obj4 == null;
					object obj22 = !flag9;
					if (obj22 == null)
					{
						obj4 = 1;
					}
					// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
					_0024rsQLCk((Hatch)0, hatchClip, (float)num10, (float)num11);
					num4 = (float)num11;
					num = (nint)hatchClip;
				}
			}
			obj = array.Length;
			obj3++;
			if ((nint)obj3 < array.Length)
			{
				continue;
			}
			goto IL_047e;
			IL_018f:
			// not recovered: Unmanaged memory load: [v217 @ X23_v6+v219 @ X26_v6*4]
			num12 = 0;
			num = (nint)this;
			goto IL_051f;
			IL_054a:
			bool flag10;
			num2 = ((!flag10) ? 0.0 : 1.0);
			bool flag11;
			num12 = (flag11 ? 1 : 0);
			Hatch hatch2;
			num = (nint)hatch2;
			goto IL_0563;
			IL_051f:
			object obj23 = obj10 & 1;
			if (obj23 != null)
			{
				// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
				obj21 = (nint)0 + (nint)72;
				_ = 0;
				flag10 = obj21 == null;
				flag11 = (byte)num12 != 0;
				hatch2 = (Hatch)num;
				goto IL_054a;
			}
			// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
			obj21 = (nint)0 + (nint)72;
			// not recovered: Unmanaged memory load: [v469 @ X22_v11+C]
			float num13 = 0f + _1;
			if (obj21 != null)
			{
				// not recovered: Unmanaged memory load: [A1D90C]
				bool flag12 = !(num13 > 0f);
				num2 = 0.0;
				if (!flag12)
				{
					// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
					_0024sPblar((Hatch)0, _2: false);
					object obj24 = (hatch.shut ? 1 : 0) & 0xFF;
					flag10 = obj24 == null;
					flag11 = false;
					// not recovered: Unmanaged memory load: [v188 @ X8_v8+20]
					hatch2 = (Hatch)0;
					goto IL_054a;
				}
			}
			else
			{
				num2 = 1.0;
			}
			goto IL_0563;
		}
		goto IL_0493;
		IL_0493:
		throw new IndexOutOfRangeException();
		IL_0485:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0493;
		IL_047e:
		_0024ACtank();
	}

	[Token(Token = "0x6000939")]
	[Address(RVA = "0x1B16B7C", Offset = "0x1B12B7C", Length = "0x334")]
	private void _0024ACtank()
	{
		Hatch[] array = hatches;
		object obj3;
		if (array.Length >= 1)
		{
			object obj = ~array.Length;
			object obj2 = array.Length & obj;
			obj3 = 0;
			object obj4 = 0;
			while (array.Length != (nint)obj4)
			{
				object obj5 = (object)array + obj4;
				// not recovered: Unmanaged memory load: [v336 @ X12_v5+20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				float num = 0f;
				obj4++;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				object obj7 = num2 ^ 0;
				// not recovered: Unmanaged memory load: [v115 @ X12_v6+4C]
				object obj8 = 0 & obj7;
				bool flag3 = (nint)obj8 < 0;
				bool flag4 = flag == flag3;
				object obj9 = !flag2;
				object obj10 = flag4 & obj9;
				obj3 |= obj10;
				if (obj2 != obj4)
				{
					continue;
				}
				goto IL_0533;
			}
			goto IL_04f1;
		}
		obj3 = 0;
		goto IL_0533;
		IL_04f1:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0344:
		bool flag5;
		object obj11 = !flag5;
		bool _ = (byte)(1 & obj11) != 0;
		_0024ePoOmH(plugs, _);
		bool flag6;
		object obj20;
		object obj23;
		if (flag6)
		{
			bool flag7 = Vehicles._0024WGppCI;
			object obj12 = !flag7;
			bool _2 = (byte)(1 & obj12) != 0;
			object obj13 = !flag7;
			_0024ePoOmH(outside, _2);
			_0024ePoOmH(inside, flag7);
			object obj14 = obj13 & 1;
			bool flag8 = obj14 == null;
			object obj15 = !flag8;
			if (obj15 == null)
			{
				// not recovered: Unmanaged memory load: [3CD55F8]
				object obj16 = 0;
				object obj17 = obj16;
				// not recovered: Unmanaged memory load: [v540 @ X8_v18+98]
				object obj18 = 0;
				object obj19 = obj18;
				nint num3 = (nint)this;
				// not recovered: Indirect call: [v522 @ X9_v5 (Il2CppClass<Tank>)+2A0] (should have been resolved before IL gen)
				bool flag9 = obj20 == null;
				object obj21 = !flag9;
				if (obj21 == null)
				{
				}
				UnityEngine.Object obj22 = default;
				bool flag10 = obj22 == turret;
				obj23 = flag10;
				goto IL_04a3;
			}
		}
		else
		{
			_0024ePoOmH(outside, _2: true);
			_0024ePoOmH(inside, _2: false);
		}
		obj23 = 0;
		goto IL_04a3;
		IL_04a3:
		bool flag11 = barrel.enabled;
		if ((nint)obj23 == (flag11 ? 1 : 0))
		{
			bool flag12 = obj23 == null;
			barrel.enabled = flag12;
		}
		return;
		IL_0336:
		obj20 = 1;
		goto IL_0344;
		IL_0533:
		if (!Vehicles._0024RDPaOs)
		{
			obj20 = 0;
			flag6 = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj24 = 0;
			object obj25 = obj24;
			// not recovered: Unmanaged memory load: [v370 @ X8_v37+98]
			object obj26 = 0;
			object obj27 = obj26;
			// not recovered: Unmanaged memory load: [v232 @ X8_v39+90]
			bool flag13 = (UnityEngine.Object)0 == this;
			obj20 = 1;
			flag6 = flag13;
		}
		bool flag14 = !flag6;
		object obj28 = !flag14;
		flag5 = flag6;
		if (obj28 == null)
		{
			object obj29 = obj3 ^ 1;
			object obj30 = obj29 & 1;
			bool flag15 = obj30 == null;
			object obj31 = !flag15;
			flag5 = flag6;
			if (obj31 == null)
			{
				float num = interiorRange;
				bool flag16 = _0024mktgnT(interiorRange);
				flag5 = flag16;
			}
		}
		GameObject[] array2 = interior;
		if (array2.Length >= 1)
		{
			object obj32 = array2.Length & 0xFFFFFFFFL;
			object obj33 = array2 + 32;
			object obj34 = 0;
			while (true)
			{
				bool flag17 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
				object obj35 = !flag17;
				if (obj35 != null)
				{
					break;
				}
				bool flag18 = obj20 == null;
				object obj36 = !flag18;
				if (obj36 == null)
				{
					obj20 = 1;
				}
				// not recovered: Unmanaged memory load: [v74 @ X27_v5+v78 @ X26_v6*8]
				if ((bool)(UnityEngine.Object)0)
				{
					// not recovered: Unmanaged memory load: [v74 @ X27_v5+v78 @ X26_v6*8]
					bool activeSelf = ((GameObject)0).activeSelf;
					if (flag5 != activeSelf)
					{
						// not recovered: Unmanaged memory load: [v74 @ X27_v5+v78 @ X26_v6*8]
						((GameObject)0).SetActive(flag5);
					}
				}
				obj32 = array2.Length;
				obj34++;
				if ((nint)obj34 < array2.Length)
				{
					continue;
				}
				goto IL_0336;
			}
			goto IL_04f1;
		}
		goto IL_0344;
	}

	[Token(Token = "0x600093A")]
	[Address(RVA = "0x1B17088", Offset = "0x1B13088", Length = "0xEC")]
	private static void _0024ePoOmH(Renderer[] _1, bool _2)
	{
		if (_1.Length < 1)
		{
			return;
		}
		object obj = _1.Length & 0xFFFFFFFFL;
		object obj2 = _1 + 32;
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
			// not recovered: Unmanaged memory load: [v64 @ X24_v4+v66 @ X22_v5*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v64 @ X24_v4+v66 @ X22_v5*8]
				bool flag3 = ((Renderer)0).enabled;
				if (flag3 != _2)
				{
					// not recovered: Unmanaged memory load: [v64 @ X24_v4+v66 @ X22_v5*8]
					((Renderer)0).enabled = _2;
				}
			}
			obj = _1.Length;
			obj3++;
			if ((nint)obj3 >= _1.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600093B")]
	[Address(RVA = "0x1B171E8", Offset = "0x1B131E8", Length = "0xE0")]
	public override string _0024RqQiAR(int _1)
	{
		Seat[] array = seats;
		if (seats != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_0156;
			}
			object obj5 = seats + _1;
			// not recovered: Unmanaged memory load: [v84 @ X8_v6+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v84 @ X8_v6+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v80 @ X8_v7+48]
				if ((UnityEngine.Object)0 == cannon)
				{
					// not recovered: Unmanaged memory load: [3CDB7C8]
					return (string)0;
				}
				// not recovered: Unmanaged memory load: [3CD8128]
				object result = 0;
				if (loaderSeat == _1)
				{
					return (string)result;
				}
				return null;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0156;
		IL_0156:
		return (string)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600093C")]
	[Address(RVA = "0x1B172C8", Offset = "0x1B132C8", Length = "0x2C0")]
	public override string _0024PfCcnE(int _1, bool _2, float _3, bool _4)
	{
		Seat[] array = seats;
		object result;
		if (seats != null)
		{
			int num = default;
			bool flag = array.Length < num;
			object obj = !flag;
			object obj2 = array.Length - num;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_055a;
			}
			object obj5 = seats + num;
			// not recovered: Unmanaged memory load: [v149 @ X8_v6+20]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v149 @ X8_v6+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v138 @ X8_v7+48]
				if (!((UnityEngine.Object)0 == cannon))
				{
					if (bowSeat == num)
					{
						bool flag3 = !_4;
						object obj7 = !flag3;
						if (obj7 != null || (_2 && signPeriod < _3))
						{
							goto IL_03d6;
						}
						// not recovered: Unmanaged memory load: [3CDB808]
						result = 0;
					}
					else
					{
						if (loaderSeat != num)
						{
							goto IL_03d6;
						}
						if (_4)
						{
							goto IL_03c1;
						}
						TankGun tankGun = cannon;
						if ((object)cannon == null)
						{
							goto IL_054c;
						}
						bool flag4 = (byte)(~(tankGun._0024qoQPRs ? 1u : 0u)) != 0;
						num = (int)cannon;
						if (flag4)
						{
							goto IL_053d;
						}
						if (!((double)_3 < 10.0))
						{
							float time = Time.time;
							float num2 = time - tankGun._0024fJFhLV;
							if (!((double)num2 < 3.0))
							{
								goto IL_03c1;
							}
						}
						// not recovered: Unmanaged memory load: [3CDB800]
						result = 0;
					}
					goto IL_05e4;
				}
				TankGun tankGun2 = cannon;
				if ((object)cannon != null)
				{
					bool flag5 = (byte)(~(tankGun2._0024qoQPRs ? 1u : 0u)) != 0;
					object obj8 = !flag5;
					if (obj8 == null && _0024DfRgVX(num))
					{
						TankGun tankGun3 = cannon;
						if ((object)cannon != null)
						{
							bool flag6 = (byte)(~(tankGun3._0024qoQPRs ? 1u : 0u)) != 0;
							object obj9 = !flag6;
							if (obj9 == null)
							{
								float time2 = Time.time;
								float num3 = time2 - tankGun3._0024uIxfTj;
								if ((double)num3 < 1.5)
								{
									goto IL_053d;
								}
							}
							// not recovered: Unmanaged memory load: [3CD55F8]
							object obj10 = 0;
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [v487 @ X8_v38+98]
							object obj12 = 0;
							string text = _0024ApJcJl(num);
							if (obj12 != null)
							{
								bool flag7 = ((Vehicles)obj12)._0024vcjdTS(text);
								bool flag8 = !flag7;
								object obj13 = !flag8;
								if (obj13 != null)
								{
									goto IL_03c1;
								}
								num = (int)text;
								goto IL_053d;
							}
						}
					}
					else
					{
						TankGun tankGun4 = cannon;
						if (_4)
						{
							if ((object)cannon != null)
							{
								bool flag9 = (byte)(~(tankGun4._0024qoQPRs ? 1u : 0u)) != 0;
								object obj14 = !flag9;
								if (obj14 == null)
								{
									float time3 = Time.time;
									float num4 = time3 - tankGun4._0024uIxfTj;
									if ((double)num4 < 1.5)
									{
										goto IL_044d;
									}
								}
								goto IL_03c1;
							}
						}
						else if ((object)cannon != null)
						{
							if (~(tankGun4._0024qoQPRs ? 1u : 0u) != 0)
							{
								goto IL_044d;
							}
							if (_2)
							{
								// not recovered: Unmanaged memory load: [3CDB810]
								result = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CDB7F0]
								result = 0;
							}
							goto IL_05e4;
						}
					}
				}
			}
		}
		goto IL_054c;
		IL_03c1:
		// not recovered: Unmanaged memory load: [3CD4A78]
		result = 0;
		goto IL_05e4;
		IL_05e4:
		return (string)result;
		IL_053d:
		return _0024AcVcAU();
		IL_03d6:
		return null;
		IL_044d:
		// not recovered: Unmanaged memory load: [3CDB7F8]
		result = 0;
		goto IL_05e4;
		IL_055a:
		return (string)(object)new IndexOutOfRangeException();
		IL_054c:
		NullReferenceException ex = new NullReferenceException();
		goto IL_055a;
	}

	[Token(Token = "0x600093D")]
	[Address(RVA = "0x1B176A4", Offset = "0x1B136A4", Length = "0x90")]
	private string _0024AcVcAU()
	{
		TankGun tankGun = cannon;
		if ((object)cannon != null)
		{
			if (~(tankGun._0024IxJWDj ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CDB838]
				return (string)0;
			}
			if (_0024AiarpR >= 0)
			{
				// not recovered: Unmanaged memory load: [3CDB840]
				return (string)0;
			}
			// not recovered: Unmanaged memory load: [3CDB830]
			return (string)0;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600093E")]
	[Address(RVA = "0x1B17754", Offset = "0x1B13754", Length = "0x11C")]
	public override bool _0024ykaOax(int _1, out Vector3 _2)
	{
		TankGun tankGun = cannon;
		if ((object)cannon != null && (object)tankGun.breech != null)
		{
			Vector3 position = tankGun.breech.position;
			float x = default;
			_2.x = x;
			float y = default;
			_2.y = y;
			float z = default;
			_2.z = z;
			TankGun tankGun2 = cannon;
			if ((object)cannon != null)
			{
				bool flag = (byte)(~(tankGun2._0024qoQPRs ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null && (int)(_0024vuhxVH & 0x80000000L) != 0)
				{
					bool flag2 = (byte)(~(_0024dtNOBV ? 1u : 0u)) != 0;
					object obj2 = !flag2;
					if (obj2 == null && _0024DfRgVX(_1))
					{
						// not recovered: Unmanaged memory load: [3CD55F8]
						object obj3 = 0;
						object obj4 = obj3;
						// not recovered: Unmanaged memory load: [v117 @ X8_v13+98]
						object obj5 = 0;
						string _3 = _0024ApJcJl(_1);
						if (obj5 != null)
						{
							if (((Vehicles)obj5)._0024vcjdTS(_3))
							{
								goto IL_0187;
							}
							TankGun tankGun3 = cannon;
							if ((object)cannon != null)
							{
								if (~(tankGun3._0024IxJWDj ? 1u : 0u) != 0)
								{
									int num = (int)(_0024AiarpR & 0x80000000L);
									bool flag3 = num == 0;
									object obj6 = !flag3;
									if (obj6 == null)
									{
										return true;
									}
								}
								Transform transform = _0024UFIJfU(_1);
								if ((object)transform != null)
								{
									Vector3 position2 = transform.position;
									_2.x = x;
									_2.y = y;
									_2.z = z;
									return true;
								}
							}
						}
						goto IL_0291;
					}
				}
				goto IL_0187;
			}
		}
		goto IL_0291;
		IL_0291:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0187:
		return false;
	}

	[Token(Token = "0x600093F")]
	[Address(RVA = "0x1B17870", Offset = "0x1B13870", Length = "0x558")]
	protected override void Awake()
	{
		// not recovered: Unmanaged memory load: [3F8FFC6]
		Transform[] array = (Transform[])0;
		bool flag = (object)this == null;
		Transform transform = (Transform)66646016;
		double num5 = default;
		double num7 = default;
		Vector3 vector2 = default;
		double num4;
		double num6;
		Vector3 vector;
		if (!flag)
		{
			base.Awake();
			array = levers;
			bool flag2 = levers == null;
			transform = (Transform)66646016;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4D30]
				int num = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				transform = (Transform)(this + 720);
				IntPtr intPtr = default;
				_0024npQpEM = (Quaternion[])(nint)intPtr;
				// not recovered: Method not found @1833880
				array = levers;
				if (levers != null)
				{
					// not recovered: Unmanaged memory load: [3CD4940]
					object obj = 0;
					// not recovered: Unmanaged memory load: [3CD4888]
					object obj2 = 0;
					float num3 = default;
					float num2 = num3;
					string text = null;
					GameObject gameObject = null;
					Transform[] array2 = levers;
					IntPtr intPtr2 = default;
					AudioSource[] array4 = default;
					while (true)
					{
						num = array2.Length;
						bool flag3 = (nint)text < array2.Length;
						object obj3 = !flag3;
						bool flag4 = (nint)text >= array2.Length;
						num4 = num5;
						num6 = num7;
						vector = vector2;
						num3 = num2;
						string text2 = text;
						GameObject gameObject2 = gameObject;
						array = array2;
						Vector3 vector4;
						if (!flag4)
						{
							bool flag5 = (nint)text < array2.Length;
							obj3 = !flag5;
							if (obj3 == null)
							{
								array = (Transform[])(object)(array2 + text);
								bool flag6 = (object)array[0] == null;
								num3 = num2;
								text2 = text;
								gameObject2 = gameObject;
								if (flag6)
								{
									break;
								}
								num3 = (float)transform;
								Quaternion localRotation = array[0].localRotation;
								bool flag7 = (object)transform == null;
								text2 = text;
								gameObject2 = gameObject;
								if (flag7)
								{
									break;
								}
								text2 = text + 1;
								num = text2 - 1;
								int num8 = num;
								// not recovered: Unmanaged memory load: [v136 @ X26_v2 (System.Single)+18]
								bool flag8 = (nint)num8 < (nint)0;
								obj3 = !flag8;
								if (obj3 == null)
								{
									float num9 = (float)transform + (float)gameObject;
									gameObject2 = (GameObject)(gameObject + 16);
									array = levers;
									bool flag9 = levers == null;
									object obj4 = !flag9;
									num2 = (float)transform;
									text = text2;
									gameObject = gameObject2;
									array2 = levers;
									if (obj4 == null)
									{
										break;
									}
									continue;
								}
							}
						}
						else
						{
							bool flag10 = (object)shell3D == null;
							num5 = num4;
							num7 = num6;
							vector2 = vector;
							if (flag10)
							{
								break;
							}
							GameObject gameObject3 = shell3D.gameObject;
							bool flag11 = (object)gameObject3 == null;
							num5 = num4;
							num7 = num6;
							vector2 = vector;
							if (flag11)
							{
								break;
							}
							gameObject3.SetActive(value: false);
							bool flag12 = (object)duck == null;
							num5 = num4;
							num7 = num6;
							vector2 = vector;
							AudioClip audioClip = null;
							if (flag12)
							{
								break;
							}
							transform = turret;
							Vector3 position = duck.position;
							bool flag13 = (object)turret == null;
							num5 = num4;
							num7 = num6;
							vector2 = vector;
							audioClip = null;
							if (flag13)
							{
								break;
							}
							Vector3 vector3 = turret.InverseTransformPoint(vector);
							array = (Transform[])(object)seats;
							bool flag14 = seats == null;
							num5 = num4;
							num7 = num6;
							vector2 = vector;
							audioClip = null;
							if (flag14)
							{
								break;
							}
							num = openSeat;
							bool flag15 = openSeat < array.Length;
							obj3 = !flag15;
							if (obj3 == null)
							{
								object obj5 = seats + openSeat;
								// not recovered: Unmanaged memory load: [v556 @ X8_v6+20]
								array = (Transform[])0;
								// not recovered: Unmanaged memory load: [v556 @ X8_v6+20]
								bool flag16 = (nint)0 == 0;
								num5 = num4;
								num7 = num6;
								vector2 = vector;
								audioClip = null;
								if (flag16)
								{
									break;
								}
								bool flag17 = (object)array[0] == null;
								num5 = num4;
								num7 = num6;
								vector2 = vector;
								audioClip = null;
								if (flag17)
								{
									break;
								}
								transform = turret;
								Vector3 position2 = array[0].position;
								bool flag18 = (object)turret == null;
								num5 = num4;
								num7 = num6;
								vector2 = vector;
								vector4 = vector;
								audioClip = null;
								if (flag18)
								{
									break;
								}
								Vector3 vector5 = turret.InverseTransformPoint(vector);
								vector2 = vector - vector;
								num7 = num6 - num6;
								Hatch[] array3 = hatches;
								num5 = num4 - num4;
								_0024lgaArS = vector2;
								bool flag19 = hatches == null;
								vector4 = vector;
								audioClip = null;
								if (flag19)
								{
									break;
								}
								array = (Transform[])array3.Length;
								if (array3.Length < 1)
								{
									goto IL_0ad8;
								}
								text2 = (string)(hatches + 32);
								object obj6 = 0;
								audioClip = null;
								int num10 = openSeat;
								while (true)
								{
									bool flag20 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<Transform[], UIntPtr>(ref array);
									obj3 = !flag20;
									if (obj3 != null)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									Hatch hatch = (Hatch)0;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									bool flag21 = (nint)0 == 0;
									object obj7 = obj6;
									vector4 = vector;
									num3 = 1.1107041E+09f;
									num = num10;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag21)
									{
										goto end_IL_10bd;
									}
									array = hatch.lids;
									bool flag22 = hatch.lids == null;
									obj7 = obj6;
									vector4 = vector;
									num3 = 1.1107041E+09f;
									num = num10;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag22)
									{
										goto end_IL_10bd;
									}
									num = array.Length;
									bool flag23 = (object)array[0] == null;
									obj7 = obj6;
									vector4 = vector;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag23)
									{
										goto end_IL_10bd;
									}
									GameObject gameObject4 = array[0].gameObject;
									bool flag24 = (object)gameObject4 == null;
									obj7 = obj6;
									vector4 = vector;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag24)
									{
										goto end_IL_10bd;
									}
									// not recovered: Method not found @1E8AC94
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									gameObject2 = (GameObject)((nint)0 + (nint)88);
									gameObject2 = (GameObject)(nint)intPtr2;
									// not recovered: Method not found @1833880
									bool flag25 = (object)gameObject2 == null;
									obj7 = obj6;
									vector4 = vector;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag25)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).playOnAwake = false;
									bool flag26 = (object)gameObject2 == null;
									obj7 = obj6;
									vector4 = vector;
									audioClip = null;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag26)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).spatialBlend = 1f;
									bool flag27 = (object)gameObject2 == null;
									obj7 = obj6;
									vector2 = (Vector3)1.0;
									vector4 = vector;
									audioClip = null;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag27)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).rolloffMode = AudioRolloffMode.Linear;
									bool flag28 = (object)gameObject2 == null;
									obj7 = obj6;
									vector2 = (Vector3)1.0;
									vector4 = vector;
									audioClip = null;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag28)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).minDistance = 1.5f;
									bool flag29 = (object)gameObject2 == null;
									obj7 = obj6;
									vector2 = (Vector3)1.5;
									vector4 = vector;
									audioClip = null;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag29)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).maxDistance = 45f;
									bool flag30 = (object)gameObject2 == null;
									obj7 = obj6;
									vector2 = (Vector3)1110704128;
									vector4 = vector;
									audioClip = null;
									num3 = 1.1107041E+09f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									transform = (Transform)0;
									if (flag30)
									{
										goto end_IL_10bd;
									}
									((AudioSource)(object)gameObject2).dopplerLevel = 0f;
									// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+v75 @ X29_v6*8]
									((Hatch)0)._0024hmhedp();
									array = (Transform[])array3.Length;
									obj7 = obj6 + 1;
									bool flag31 = (nint)obj7 < array3.Length;
									obj6 = obj7;
									vector2 = (Vector3)0;
									audioClip = null;
									num10 = array.Length;
									if (flag31)
									{
										continue;
									}
									goto IL_0ad8;
								}
							}
						}
						goto IL_1093;
						IL_0ad8:
						bool flag32 = engineSpot;
						// not recovered: Unmanaged memory load: [3CD4EF8]
						object obj8 = 0;
						Transform _;
						if (flag32)
						{
							_ = engineSpot;
						}
						else
						{
							Transform transform2 = base.transform;
							_ = transform2;
						}
						AudioSource audioSource = _0024ANKixx(_, driveClip, engineRange);
						_0024VacRte = audioSource;
						object obj9 = this + 792;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						transform = (Transform)(this + 800);
						_0024dMImsH = array4;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [A1DF3C]
						vector4 = (Vector3)0;
						vector2 = (Vector3)engineRange;
						double num11 = 0.0;
						obj2 = 32;
						while (true)
						{
							bool flag33 = num11 < 0.0;
							obj3 = !flag33;
							if (num11 == 0.0)
							{
								// not recovered: Unmanaged memory load: [3CDB850]
								array = (Transform[])0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CDB848]
								array = (Transform[])0;
							}
							text2 = (string)(object)array;
							GameObject gameObject5 = new GameObject((string)(object)array);
							bool flag34 = (object)gameObject5 == null;
							AudioClip audioClip = null;
							num3 = (float)num11;
							gameObject2 = gameObject5;
							if (flag34)
							{
								break;
							}
							Transform transform3 = gameObject5.transform;
							Transform parent = base.transform;
							bool flag35 = (object)transform3 == null;
							audioClip = null;
							num3 = (float)num11;
							gameObject2 = (GameObject)(object)transform3;
							if (flag35)
							{
								break;
							}
							transform3.SetParent(parent, worldPositionStays: false);
							bool flag36 = num11 < 0.0;
							obj3 = !flag36;
							Vector3 vector6 = (Vector3)(0f - trackHalf);
							Vector3 localPosition = ((num11 != 0.0) ? ((Vector3)trackHalf) : vector6);
							transform3.localPosition = localPosition;
							audioClip = trackClip;
							text2 = (string)(object)_0024dMImsH;
							float num12 = engineRange * 0.75f;
							AudioSource audioSource2 = _0024ANKixx(transform3, trackClip, num12);
							bool flag37 = _0024dMImsH == null;
							object obj10 = 0;
							num5 = 0.0;
							num7 = (double)vector4;
							vector2 = (Vector3)num12;
							num3 = (float)num11;
							gameObject2 = (GameObject)(object)transform3;
							if (flag37)
							{
								break;
							}
							double num13 = num11;
							// not recovered: Unmanaged memory load: [v239 @ X22_v2 (System.String)+18]
							bool flag38 = num13 < 0.0;
							obj3 = !flag38;
							if (obj3 == null)
							{
								double num14 = (double)_0024dMImsH + num11;
								object obj11 = (object)_0024dMImsH + obj2;
								// not recovered: Method not found @1833880
								bool flag39 = trackClip;
								bool flag40 = !flag39;
								num7 = (double)vector4;
								vector2 = (Vector3)num12;
								Transform transform4 = transform3;
								array = (Transform[])num14;
								if (!flag40)
								{
									array = (Transform[])(object)transform;
									bool flag41 = (object)transform == null;
									obj10 = 0;
									num5 = 0.0;
									num7 = (double)vector4;
									vector2 = (Vector3)num12;
									num3 = (float)num11;
									gameObject2 = (GameObject)(object)transform3;
									if (flag41)
									{
										break;
									}
									num = array.Length;
									bool flag42 = num11 < (double)array.Length;
									obj3 = !flag42;
									if (obj3 != null)
									{
										goto IL_1093;
									}
									bool flag43 = (object)trackClip == null;
									obj10 = 0;
									num5 = 0.0;
									num7 = (double)vector4;
									vector2 = (Vector3)num12;
									num3 = (float)num11;
									gameObject2 = (GameObject)(object)transform3;
									if (flag43)
									{
										break;
									}
									array = (Transform[])(array + num11);
									transform4 = array[0];
									float length = trackClip.length;
									bool flag44 = (object)array[0] == null;
									obj10 = 0;
									num5 = 0.0;
									num7 = (double)vector4;
									vector2 = (Vector3)length;
									num3 = (float)num11;
									gameObject2 = (GameObject)(object)array[0];
									if (flag44)
									{
										break;
									}
									float num15 = length * 0.5f;
									float num16 = num15 * (float)num11;
									((AudioSource)(object)array[0]).time = num16;
									num7 = num11;
									vector2 = (Vector3)num16;
								}
								num3 = (float)num11 + 1f;
								obj2 += 8;
								bool flag45 = num3 < 2f;
								obj3 = !flag45;
								bool flag31 = num3 != 2f;
								obj10 = 0;
								num5 = 0.0;
								num11 = num3;
								if (flag31)
								{
									continue;
								}
								_0024gpaetr(_0024qGHxNH);
								_0024gpaetr(_0024VacRte);
								transform = (Transform)(object)_0024dMImsH;
								bool flag46 = _0024dMImsH == null;
								obj10 = 0;
								num5 = 0.0;
								gameObject2 = (GameObject)(object)transform4;
								if (flag46)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v379 @ X20_v3 (UnityEngine.Transform)+18]
								if ((nint)0 < (nint)1)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [v379 @ X20_v3 (UnityEngine.Transform)+18]
								object obj12 = 0 & 0xFFFFFFFFL;
								object obj13 = _0024dMImsH + 32;
								object obj14 = 0;
								while (true)
								{
									bool flag47 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
									object obj15 = !flag47;
									if (obj15 != null)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v468 @ X22_v9+v470 @ X21_v11*8]
									_0024gpaetr((AudioSource)0);
									// not recovered: Unmanaged memory load: [v379 @ X20_v3 (UnityEngine.Transform)+18]
									obj12 = 0;
									obj14++;
									object obj16 = obj14;
									// not recovered: Unmanaged memory load: [v379 @ X20_v3 (UnityEngine.Transform)+18]
									if ((nint)obj16 >= 0)
									{
										return;
									}
								}
							}
							goto IL_1093;
						}
						break;
						IL_1093:
						throw new IndexOutOfRangeException();
						continue;
						end_IL_10bd:
						break;
					}
				}
			}
		}
		num4 = num5;
		num6 = num7;
		vector = vector2;
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000940")]
	[Address(RVA = "0x1B180A0", Offset = "0x1B140A0", Length = "0x114")]
	private AudioSource _0024ANKixx(Transform _1, AudioClip _2, float _3)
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
					audioSource.clip = _2;
					audioSource.loop = true;
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 1f;
					audioSource.rolloffMode = AudioRolloffMode.Linear;
					audioSource.minDistance = engineNear;
					audioSource.maxDistance = _3;
					audioSource.dopplerLevel = 0f;
					audioSource.volume = 0f;
					return audioSource;
				}
			}
		}
		return (AudioSource)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000941")]
	[Address(RVA = "0x1B181B4", Offset = "0x1B141B4", Length = "0x1A4")]
	private void _0024gpaetr(AudioSource _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD51E8]
			object obj = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj2 = default;
			bool flag = obj2;
			bool flag2 = !flag;
			object obj3 = !flag2;
			UnityEngine.Object obj4 = obj2;
			if (obj3 == null)
			{
				GameObject gameObject = _1.gameObject;
				if ((object)gameObject == null)
				{
					goto IL_0272;
				}
				// not recovered: Unmanaged memory load: [3CD5200]
				object obj5 = 0;
				// not recovered: Method not found @1E8AC94
				UnityEngine.Object obj6 = default;
				obj4 = obj6;
			}
			if ((object)obj4 != null)
			{
				((AudioLowPassFilter)obj4).cutoffFrequency = 8000f;
				((Behaviour)obj4).enabled = false;
				if (_0024VVjcDb != null)
				{
					// not recovered: Unmanaged memory load: [3CDB880]
					object obj7 = 0;
					if (((List<System.__Canon>)(object)_0024VVjcDb).Contains((System.__Canon)(object)obj4))
					{
						return;
					}
					List<System.__Canon> list = (List<System.__Canon>)(object)_0024VVjcDb;
					if (_0024VVjcDb != null)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items != null)
						{
							bool flag3 = list._size < items.Length;
							object obj8 = !flag3;
							if (obj8 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag4 = list._size < items.Length;
								object obj9 = !flag4;
								if (obj9 == null)
								{
									object obj10 = list._items + list._size;
									object obj11 = obj10 + 32;
									obj11 = obj4;
									// not recovered: Method not found @1833880
									return;
								}
								goto IL_0280;
							}
							((List<System.__Canon>)(object)_0024VVjcDb).AddWithResize((System.__Canon)(object)obj4);
							return;
						}
					}
				}
			}
		}
		goto IL_0272;
		IL_0280:
		throw new IndexOutOfRangeException();
		IL_0272:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0280;
	}

	[Token(Token = "0x6000942")]
	[Address(RVA = "0x1B18358", Offset = "0x1B14358", Length = "0x1A4")]
	private static void _0024ayERmw(AudioSource _1, float _2, float _3, float _4)
	{
		float volume = _1.volume;
		float num = _2 - volume;
		float num2 = _4;
		// not recovered: Unmanaged memory load: [A1DCE0]
		float num3 = num2 * 0f;
		float num4 = _4;
		// not recovered: Unmanaged memory load: [A1DCE0]
		float num5 = num4 * 0f;
		float num6 = 0f - num5;
		bool flag = num < 0f;
		object obj = num ^ num;
		object obj2 = num & obj;
		bool flag2 = (nint)obj2 < 0;
		bool flag3 = flag == flag2;
		object obj3 = !flag3;
		object obj4 = ~obj3;
		float num7 = ((obj4 != null) ? num3 : num6);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float volume2 = volume + num7;
		bool flag4 = num6 < num3;
		object obj5 = !flag4;
		float num8 = num6 - num3;
		bool flag5 = num8 == 0f;
		object obj6 = !flag5;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		if (obj8 != null)
		{
			volume2 = _2;
		}
		_1.volume = volume2;
		float pitch = _1.pitch;
		float num9 = _4 * -6f;
		// not recovered: Method not found @3AE3DA0
		double num10 = 1.0 - (double)num9;
		bool flag6 = num10 < 0.0;
		double num11 = 0.0;
		if (!flag6)
		{
			bool flag7 = !(num10 > 1.0);
			num11 = num10;
			if (!flag7)
			{
				num11 = 1.0;
			}
		}
		float num12 = _3 - pitch;
		float num13 = num12 * (float)num11;
		float pitch2 = pitch + num13;
		_1.pitch = pitch2;
		float volume3 = _1.volume;
		bool isPlaying = _1.isPlaying;
		// not recovered: Unmanaged memory load: [A1DE1C]
		if (volume3 > 0f)
		{
			bool flag8 = !isPlaying;
			object obj9 = !flag8;
			if (obj9 == null)
			{
				AudioClip clip = _1.clip;
				if ((bool)clip)
				{
					_1.Play();
				}
			}
		}
		else if (isPlaying)
		{
			_1.Stop();
		}
	}

	[Token(Token = "0x6000943")]
	[Address(RVA = "0x1B184FC", Offset = "0x1B144FC", Length = "0x470")]
	private unsafe void _0024dBxbHK(float _1)
	{
		object obj2;
		if (~(_0024oyPBkb ? 1u : 0u) == 0)
		{
			bool flag = !base._0024tZgcUi;
			object obj = !flag;
			obj2 = obj;
		}
		else
		{
			obj2 = 1;
		}
		bool flag2;
		List<System.__Canon>.Enumerator enumerator;
		nint num2 = default;
		float num;
		if (!Vehicles._0024WGppCI)
		{
			flag2 = false;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD55F8]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v106 @ X8_v37+98]
			object obj5 = 0;
			object obj6 = obj5;
			bool flag3 = obj5 == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			num = _1;
			if (flag3)
			{
				goto IL_060d;
			}
			// not recovered: Unmanaged memory load: [v108 @ X8_v39+90]
			flag2 = (UnityEngine.Object)0 == this;
			object obj7 = 0;
			num2 = (nint)this;
		}
		bool flag4 = _0024EkgorS == flag2;
		enumerator = (List<System.__Canon>.Enumerator)0;
		if (flag4)
		{
			goto IL_01cf;
		}
		_0024EkgorS = flag2;
		bool flag5 = _0024VVjcDb == null;
		enumerator = (List<System.__Canon>.Enumerator)0;
		num = _1;
		if (flag5)
		{
			goto IL_060d;
		}
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024VVjcDb).GetEnumerator();
		Behaviour behaviour = default;
		Behaviour behaviour2;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj8 = default;
		NullReferenceException ex = default;
		while (enumerator.MoveNext())
		{
			bool flag6 = (object)behaviour == null;
			behaviour2 = null;
			enumerator = enumerator3;
			obj8 = 0;
			num = (float)enumerator3;
			ex = (NullReferenceException)(&enumerator);
			num2 = unchecked((nint)null);
			if (!flag6)
			{
				behaviour.enabled = flag2;
				object obj7 = 0;
				continue;
			}
			goto IL_0631;
		}
		// not recovered: Method not found @277284C
		behaviour2 = null;
		enumerator = enumerator3;
		obj8 = 0;
		num = (float)enumerator3;
		ex = (NullReferenceException)(&enumerator);
		num2 = unchecked((nint)null);
		NullReferenceException ex2 = (NullReferenceException)(&enumerator);
		object obj9 = 6;
		goto IL_0ccb;
		IL_061b:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		behaviour2 = behaviour;
		goto IL_0631;
		IL_0ccb:
		bool flag7 = (object)behaviour2 == null;
		object obj10 = !flag7;
		if (obj10 == null)
		{
			bool flag8 = (nint)obj9 == 6;
			behaviour = behaviour2;
			if (!flag8)
			{
				bool flag9 = obj9 == null;
				object obj11 = !flag9;
				behaviour = behaviour2;
				if (obj11 != null)
				{
					return;
				}
			}
			goto IL_01cf;
		}
		goto IL_063f;
		IL_0ca8:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0631:
		ex2 = new NullReferenceException();
		goto IL_063f;
		IL_060d:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_061b;
		IL_063f:
		// not recovered: Method not found @186C100
		object obj12;
		OutOfMemoryException ex5;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			behaviour2 = (Behaviour)1;
			obj12 = obj8;
		}
		else
		{
			bool flag10 = num2 != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag10)
			{
				goto IL_0ca8;
			}
			// not recovered: Method not found @3AE3D70
			object obj13 = default;
			obj12 = obj13;
			// not recovered: Method not found @3AE3D80
			obj8 = obj13;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj12 == null;
		object obj14 = !flag11;
		if (obj14 == null)
		{
			num2 = unchecked((nint)null);
			ex2 = ex;
			obj9 = 0;
			goto IL_0ccb;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex5 = ex7;
		goto IL_0ca8;
		IL_01cf:
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num4 = default;
		float num3 = num4 / turnRate;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num5 = _0024SlpDvZ / topSpeed;
		float num6 = num3;
		// not recovered: Unmanaged memory load: [A1DF18]
		float num7 = num6 * 0f;
		float num8 = num5 - num7;
		bool flag12 = num8 < 0f;
		bool flag13 = num8 == 0f;
		object obj15 = num5 ^ num7;
		object obj16 = num5 ^ num8;
		object obj17 = obj15 & obj16;
		bool flag14 = (nint)obj17 < 0;
		bool flag15 = flag12 == flag14;
		object obj18 = !flag13;
		object obj19 = flag15 & obj18;
		object obj20 = ~obj19;
		float num9 = ((obj20 != null) ? num7 : num5);
		bool flag16 = num9 < 0f;
		double num10 = 0.0;
		if (!flag16)
		{
			bool flag17 = !((double)num9 > 1.0);
			num10 = num9;
			if (!flag17)
			{
				num10 = 1.0;
			}
		}
		bool flag18 = obj2 == null;
		object obj21 = 10600448 + 2872;
		object obj22 = !flag18;
		object obj23 = ~obj22;
		double num11 = ((obj23 != null) ? num10 : 0.0);
		double num12 = num10 - (double)_0024ootuuA;
		bool flag19 = num12 < 0.0;
		bool flag20 = num12 == 0.0;
		object obj24 = num10 ^ (double)_0024ootuuA;
		object obj25 = num10 ^ num12;
		object obj26 = obj24 & obj25;
		bool flag21 = (nint)obj26 < 0;
		bool flag22 = flag19 == flag21;
		object obj27 = !flag20;
		object obj28 = flag22 & obj27;
		double num13 = num11 - (double)_0024ootuuA;
		// not recovered: Unmanaged memory load: [v511 @ X9_v12+v542 @ TEMPCOND_v18*4]
		float num14 = 0f * _1;
		// not recovered: Unmanaged memory load: [v511 @ X9_v12+v542 @ TEMPCOND_v18*4]
		float num15 = 0f * _1;
		float num16 = 0f - num15;
		bool flag23 = num13 < 0.0;
		object obj29 = num13 ^ num13;
		object obj30 = num13 & obj29;
		bool flag24 = (nint)obj30 < 0;
		bool flag25 = flag23 == flag24;
		object obj31 = !flag25;
		object obj32 = ~obj31;
		float num17 = ((obj32 != null) ? num14 : num16);
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num18 = _0024ootuuA + num17;
		bool flag26 = num16 < num14;
		object obj33 = !flag26;
		float num19 = num16 - num14;
		bool flag27 = num19 == 0f;
		object obj34 = !flag27;
		object obj35 = obj33 & obj34;
		double num20 = (((int)(~obj35) != 0) ? num11 : ((double)num18));
		double num21 = num20;
		// not recovered: Unmanaged memory load: [A1DAC8]
		double num22 = num21 * 0.0;
		_0024ootuuA = (float)num20;
		bool flag28 = num22 < 0.0;
		double num23 = 0.0;
		if (!flag28)
		{
			bool flag29 = !(num22 > 1.0);
			num23 = num22;
			if (!flag29)
			{
				num23 = 1.0;
			}
		}
		object obj36 = obj2 & 1;
		bool flag30 = obj36 == null;
		object obj37 = !flag30;
		double num24 = 0.0;
		if (obj37 == null)
		{
			double num25 = num23 + num23;
			double num26 = num23 * 3.0;
			double num27 = num23 * num25;
			double num28 = num23 * num26;
			double num29 = num23 * num27;
			double num30 = num28 - num29;
			double num31 = 1.0 - num30;
			double num32 = num31 * 0.0;
			double num33 = num30 + num32;
			num14 = driveVolume;
			num24 = num33 * (double)driveVolume;
		}
		float num34 = _0024muuRnK;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num35 = num34 * 0f;
		bool flag31 = num20 < 0.0;
		double num36 = 0.0;
		if (!flag31)
		{
			bool flag32 = !(num20 > 1.0);
			num36 = num20;
			if (!flag32)
			{
				num36 = 1.0;
			}
		}
		float num37 = num35 * trackHalf;
		// not recovered: Unmanaged memory load: [A1D710]
		float num38 = 0f;
		double num39 = num36;
		// not recovered: Unmanaged memory load: [A1DC60]
		double num40 = num39 * 0.0;
		double num41 = num40;
		// not recovered: Unmanaged memory load: [A1D710]
		double num42 = num41 + 0.0;
		_0024ayERmw(_0024VacRte, (float)num24, (float)num42, _1);
		float num43 = 0f - num37;
		num4 = (float)num42;
		float num44 = _1;
		object obj38 = 0;
		while (true)
		{
			bool flag33 = (byte)(~(base._0024tZgcUi ? 1u : 0u)) != 0;
			object obj39 = !flag33;
			num = 0f;
			if (obj39 == null)
			{
				num4 = _0024SlpDvZ;
				float num45 = ((obj38 != null) ? num43 : num37);
				num = num45 + num4;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			}
			AudioSource[] array = _0024dMImsH;
			if (_0024dMImsH == null)
			{
				break;
			}
			bool flag34 = (nint)obj38 < array.Length;
			object obj40 = !flag34;
			if (obj40 == null)
			{
				float num46 = topSpeed;
				// not recovered: Unmanaged memory load: [A1DEB8]
				float num47 = num46 * 0f;
				num36 = (double)num / (double)num47;
				bool flag35 = num36 < 0.0;
				double num48 = 0.0;
				if (!flag35)
				{
					bool flag36 = !(num36 > 1.0);
					num48 = num36;
					if (!flag36)
					{
						num48 = 1.0;
					}
				}
				float num49 = num / topSpeed;
				bool flag37 = num49 < 0f;
				double num50 = 0.0;
				if (!flag37)
				{
					bool flag38 = !((double)num49 > 1.0);
					num50 = num49;
					if (!flag38)
					{
						num50 = 1.0;
					}
				}
				double num51 = num50;
				// not recovered: Unmanaged memory load: [A1DEB8]
				double num52 = num51 * 0.0;
				num38 = trackVolume;
				object obj41 = (object)_0024dMImsH + obj38;
				float num53 = (float)num52;
				// not recovered: Unmanaged memory load: [A1DF48]
				num4 = num53 + 0f;
				float _2 = (float)num48 * trackVolume;
				// not recovered: Unmanaged memory load: [v713 @ X8_v32+20]
				_0024ayERmw((AudioSource)0, _2, num4, _1);
				obj38++;
				bool flag39 = (nint)obj38 != 2;
				num44 = _1;
				if (!flag39)
				{
					return;
				}
				continue;
			}
			goto IL_061b;
		}
		goto IL_060d;
	}

	[Token(Token = "0x6000944")]
	[Address(RVA = "0x1B1896C", Offset = "0x1B1496C", Length = "0xA4")]
	private void Update()
	{
		if (~(base._0024tZgcUi ? 1u : 0u) == 0 && (bool)_0024VacRte)
		{
			float deltaTime = Time.deltaTime;
			_0024bitvyL(deltaTime);
			float deltaTime2 = Time.deltaTime;
			_0024dBxbHK(deltaTime2);
			_0024ACtank();
		}
	}

	[Token(Token = "0x6000945")]
	[Address(RVA = "0x1B18A10", Offset = "0x1B14A10", Length = "0xA4")]
	protected override void _0024PaBRSF()
	{
		Transform transform = base.transform;
		Vector3 eulerAngles = transform.eulerAngles;
		float num = default;
		_0024dLIJmN = num;
		Transform transform2 = base.transform;
		Vector3 up = transform2.up;
		Vector3 vector = default;
		_0024MHbEGM = vector;
		Transform transform3 = base.transform;
		Vector3 forward = transform3.forward;
		object obj = base._0024ihHDYM * vector;
		// not recovered: Unmanaged memory load: [this @ X0 (Tank)+E0]
		float num2 = 0f * num;
		object obj2 = this + 612;
		// not recovered: Unmanaged memory load: [this @ X0 (Tank)+E4]
		object obj4 = default;
		object obj3 = 0 * obj4;
		obj2 = 0;
		float num3 = (float)obj + num2;
		float num4 = (float)obj3 + num3;
		_0024SlpDvZ = num4;
	}

	[Token(Token = "0x6000946")]
	[Address(RVA = "0x1B18AB4", Offset = "0x1B14AB4", Length = "0x134")]
	protected override void _0024HBjpFK()
	{
		_0024SlpDvZ = 0f;
		_0024muuRnK = 0f;
		_0024vuhxVH = -1;
		_0024AiarpR = -1;
		_0024dtNOBV = false;
		if ((object)shell3D != null)
		{
			GameObject gameObject = shell3D.gameObject;
			if ((object)gameObject != null)
			{
				gameObject.SetActive(value: false);
				object obj = 1;
				object obj2 = 0;
				while (true)
				{
					bool[] array = _0024QjnkUx;
					if (_0024QjnkUx == null)
					{
						break;
					}
					bool flag = (nint)obj2 < array.Length;
					object obj3 = !flag;
					if (obj3 == null)
					{
						object obj4 = (object)_0024QjnkUx + obj2;
						_ = 0;
						float[] array2 = _0024RaNAYD;
						if (_0024RaNAYD == null)
						{
							break;
						}
						bool flag2 = (nint)obj2 < array2.Length;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							object obj6 = (object)_0024RaNAYD + obj2;
							_ = 0;
							object obj7 = obj & 1;
							bool flag3 = obj7 == null;
							object obj8 = !flag3;
							obj = 0;
							obj2 = 1;
							if (obj8 != null)
							{
								continue;
							}
							if ((object)cannon == null)
							{
								break;
							}
							cannon._0024kTfThc();
							// not recovered: Unmanaged memory load: [3CD5B30]
							object obj9 = 0;
							object obj10 = obj9;
							// not recovered: Unmanaged memory load: [v211 @ X8_v9+98]
							object obj11 = 0;
							object obj12 = this + 620;
							obj12 = obj11;
							_0024weaREB();
							Hatch[] array3 = hatches;
							if (hatches == null)
							{
								break;
							}
							object obj13 = array3.Length;
							if (array3.Length < 1)
							{
								return;
							}
							object obj14 = hatches + 32;
							object obj15 = 0;
							while (true)
							{
								bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13);
								object obj16 = !flag4;
								if (obj16 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v20 @ X21_v5+v22 @ X20_v6*8]
								Hatch hatch = (Hatch)0;
								// not recovered: Unmanaged memory load: [v20 @ X21_v5+v22 @ X20_v6*8]
								if ((nint)0 == 0)
								{
									goto end_IL_0338;
								}
								hatch.shut = false;
								hatch.swing = 1f;
								hatch.emptyFor = 0f;
								// not recovered: Unmanaged memory load: [v20 @ X21_v5+v22 @ X20_v6*8]
								((Hatch)0)._0024hmhedp();
								obj13 = array3.Length;
								obj15++;
								if ((nint)obj15 >= array3.Length)
								{
									return;
								}
							}
						}
					}
					goto IL_0331;
					continue;
					end_IL_0338:
					break;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0331;
		IL_0331:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000947")]
	[Address(RVA = "0x1B18C60", Offset = "0x1B14C60", Length = "0x3C")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		Transform[] array = leverGrips;
		int num = _0024uSSuId(_1);
		if (leverGrips != null)
		{
			bool flag = num < array.Length;
			object obj = !flag;
			if (obj != null)
			{
				goto IL_00bc;
			}
			object obj2 = leverGrips + num;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v38 @ X8_v4+20]
				return ((Transform)0).position;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_00bc;
		IL_00bc:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (Vector3)ex2;
	}

	[Token(Token = "0x6000948")]
	[Address(RVA = "0x1B15848", Offset = "0x1B11848", Length = "0xC0")]
	private int _0024uSSuId(Vector3 _1)
	{
		Transform[] array = leverGrips;
		if (leverGrips != null)
		{
			if (array.Length == 0)
			{
				goto IL_024e;
			}
			if ((object)array[0] != null)
			{
				Vector3 position = array[0].position;
				Transform[] array2 = leverGrips;
				if (leverGrips != null)
				{
					object obj = array2.Length & 0xFFFFFFFEL;
					if (obj == null)
					{
						goto IL_024e;
					}
					if ((object)array2[1] != null)
					{
						object obj2 = _1 - _1;
						object obj4 = default;
						object obj3 = obj4 - obj4;
						object obj6 = default;
						object obj5 = obj6 - obj6;
						object obj7 = obj2 * obj2;
						object obj8 = obj3 * obj3;
						object obj9 = obj7 + obj8;
						object obj10 = obj5 * obj5;
						object obj11 = obj10 + obj9;
						Vector3 position2 = array2[1].position;
						object obj12 = obj9 - _1;
						object obj13 = obj10 - obj4;
						object obj14 = obj5 - obj6;
						object obj15 = obj12 * obj12;
						object obj16 = obj13 * obj13;
						object obj17 = obj15 + obj16;
						object obj18 = obj14 * obj14;
						object obj19 = obj18 + obj17;
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19);
						object obj20 = !flag;
						object obj21 = obj11 - obj19;
						bool flag2 = obj21 == null;
						object obj22 = !flag2;
						return obj20 & obj22;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_024e;
		IL_024e:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (int)ex2;
	}

	[Token(Token = "0x6000949")]
	[Address(RVA = "0x1B18C9C", Offset = "0x1B14C9C", Length = "0x30C")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		int num = _0024uSSuId(_2);
		bool[] array = _0024QjnkUx;
		object obj9 = default;
		if (_0024QjnkUx != null)
		{
			object obj = 1 - _1;
			bool flag = (nint)obj < array.Length;
			object obj2 = !flag;
			if (obj2 != null)
			{
				goto IL_0803;
			}
			object obj3 = (object)_0024QjnkUx + obj;
			// not recovered: Unmanaged memory load: [v265 @ X9_v4+20]
			bool flag2 = (nint)0 == 0;
			int num2 = num;
			if (!flag2)
			{
				int[] array2 = _0024jnFcxg;
				if (_0024jnFcxg == null)
				{
					goto IL_07f5;
				}
				bool flag3 = (nint)obj < array2.Length;
				object obj4 = !flag3;
				if (obj4 != null)
				{
					goto IL_0803;
				}
				object obj5 = (object)_0024jnFcxg + obj;
				// not recovered: Unmanaged memory load: [v440 @ X8_v29+20]
				object obj6 = -num;
				bool flag4 = obj6 == null;
				num2 = num ^ (flag4 ? 1 : 0);
			}
			Transform[] array3 = leverGrips;
			if (leverGrips != null)
			{
				bool flag5 = num2 < array3.Length;
				object obj7 = !flag5;
				if (obj7 != null)
				{
					goto IL_0803;
				}
				object obj8 = leverGrips + num2;
				// not recovered: Unmanaged memory load: [v213 @ X8_v8+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v213 @ X8_v8+20]
					Vector3 position = ((Transform)0).position;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)leverReach))
					{
						goto IL_083f;
					}
					bool[] array4 = _0024QjnkUx;
					if (_0024QjnkUx != null)
					{
						bool flag6 = array4.Length < _1;
						object obj10 = !flag6;
						object obj11 = array4.Length - _1;
						bool flag7 = obj11 == null;
						object obj12 = ~obj10;
						object obj13 = obj12 | flag7;
						if (obj13 != null)
						{
							goto IL_0803;
						}
						object obj14 = _0024QjnkUx + _1;
						_ = 1;
						int[] array5 = _0024jnFcxg;
						if (_0024jnFcxg != null)
						{
							bool flag8 = array5.Length < _1;
							object obj15 = !flag8;
							object obj16 = array5.Length - _1;
							bool flag9 = obj16 == null;
							object obj17 = ~obj15;
							object obj18 = obj17 | flag9;
							if (obj18 != null)
							{
								goto IL_0803;
							}
							object obj19 = _0024jnFcxg + _1;
							if ((object)looks != null)
							{
								float[] array6 = _0024QUIgda;
								Transform transform = looks.transform;
								if ((object)transform != null)
								{
									Vector3 vector = transform.InverseTransformPoint(_2);
									if (_0024QUIgda != null)
									{
										bool flag10 = array6.Length < _1;
										object obj20 = !flag10;
										object obj21 = array6.Length - _1;
										bool flag11 = obj21 == null;
										object obj22 = ~obj20;
										object obj23 = obj22 | flag11;
										if (obj23 != null)
										{
											goto IL_0803;
										}
										object obj24 = _0024QUIgda + _1;
										float[] array7 = _0024RaNAYD;
										if (_0024RaNAYD != null)
										{
											bool flag12 = num2 < array7.Length;
											object obj25 = !flag12;
											if (obj25 != null)
											{
												goto IL_0803;
											}
											float[] array8 = _0024eTeNwQ;
											if (_0024eTeNwQ != null)
											{
												bool flag13 = array8.Length < _1;
												object obj26 = !flag13;
												object obj27 = array8.Length - _1;
												bool flag14 = obj27 == null;
												object obj28 = ~obj26;
												object obj29 = obj28 | flag14;
												if (obj29 != null)
												{
													goto IL_0803;
												}
												object obj30 = _0024RaNAYD + num2;
												object obj31 = _0024eTeNwQ + _1;
												// not recovered: Unmanaged memory load: [v509 @ X8_v22+20]
												_ = 0;
												Transform[] array9 = levers;
												if (levers != null)
												{
													bool flag15 = num2 < array9.Length;
													object obj32 = !flag15;
													if (obj32 != null)
													{
														goto IL_0803;
													}
													object obj33 = levers + num2;
													// not recovered: Unmanaged memory load: [v219 @ X8_v25+20]
													if ((nint)0 != 0)
													{
														Quaternion[] array10 = _0024zPOUWP;
														// not recovered: Unmanaged memory load: [v219 @ X8_v25+20]
														Quaternion rotation = ((Transform)0).rotation;
														Quaternion rotation2 = default;
														Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
														if (_0024zPOUWP != null)
														{
															bool flag16 = array10.Length < _1;
															object obj34 = !flag16;
															object obj35 = array10.Length - _1;
															bool flag17 = obj35 == null;
															object obj36 = ~obj34;
															object obj37 = obj36 | flag17;
															if (obj37 != null)
															{
																goto IL_0803;
															}
															// not recovered: Unmanaged memory load: [v509 @ X8_v22+20]
															object obj39 = default;
															object obj38 = obj39 * 0;
															object obj41 = default;
															object obj40 = obj41 * _3;
															object obj43 = default;
															object obj42 = obj39 * obj43;
															object obj44 = _0024zPOUWP + _1;
															object obj45 = obj39 * obj9;
															object obj46 = _3 * _3;
															object obj48 = default;
															object obj47 = obj48 * _3;
															object obj49 = obj39 * _3;
															// not recovered: Unmanaged memory load: [v509 @ X8_v22+20]
															object obj50 = _3 * 0;
															object obj51 = obj40 + obj42;
															object obj52 = _3 * obj9;
															object obj53 = obj46 + obj38;
															object obj54 = obj48 * obj43;
															object obj55 = obj47 + obj45;
															// not recovered: Unmanaged memory load: [v509 @ X8_v22+20]
															object obj56 = obj41 * 0;
															object obj57 = obj49 - obj50;
															object obj58 = obj41 * obj43;
															object obj59 = obj52 + obj51;
															// not recovered: Unmanaged memory load: [v509 @ X8_v22+20]
															object obj60 = obj48 * 0;
															object obj61 = _3 * obj43;
															object obj62 = obj54 + obj53;
															object obj63 = obj41 * obj9;
															object obj64 = obj48 * obj9;
															object obj65 = obj56 + obj55;
															object obj66 = obj57 - obj58;
															object obj67 = obj59 - obj60;
															object obj68 = obj62 - obj63;
															object obj69 = obj65 - obj61;
															object obj70 = obj66 - obj64;
															goto IL_083f;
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
		}
		goto IL_07f5;
		IL_07f5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0803;
		IL_083f:
		float num3 = (float)obj9 - leverReach;
		bool flag18 = num3 < 0f;
		bool flag19 = num3 == 0f;
		object obj71 = obj9 ^ leverReach;
		object obj72 = obj9 ^ num3;
		object obj73 = obj71 & obj72;
		bool flag20 = (nint)obj73 < 0;
		bool flag21 = flag18 == flag20;
		object obj74 = !flag21;
		return (byte)((obj74 | flag19) ? 1 : 0) != 0;
		IL_0803:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x600094A")]
	[Address(RVA = "0x1B18FA8", Offset = "0x1B14FA8", Length = "0x12C")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
		bool[] array = _0024QjnkUx;
		if (_0024QjnkUx != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_03e8;
			}
			object obj5 = _0024QjnkUx + _1;
			// not recovered: Unmanaged memory load: [v137 @ X8_v4+20]
			if ((nint)0 == 0)
			{
				return;
			}
			if ((object)looks != null)
			{
				Transform transform = looks.transform;
				if ((object)transform != null)
				{
					Vector3 vector = transform.InverseTransformPoint(_2);
					float[] array2 = _0024QUIgda;
					if (_0024QUIgda != null)
					{
						bool flag3 = array2.Length < _1;
						object obj6 = !flag3;
						object obj7 = array2.Length - _1;
						bool flag4 = obj7 == null;
						object obj8 = ~obj6;
						object obj9 = obj8 | flag4;
						if (obj9 == null)
						{
							int[] array3 = _0024jnFcxg;
							if (_0024jnFcxg == null)
							{
								goto IL_03da;
							}
							bool flag5 = array3.Length < _1;
							object obj10 = !flag5;
							object obj11 = array3.Length - _1;
							bool flag6 = obj11 == null;
							object obj12 = ~obj10;
							object obj13 = obj12 | flag6;
							if (obj13 == null)
							{
								float[] array4 = _0024eTeNwQ;
								if (_0024eTeNwQ == null)
								{
									goto IL_03da;
								}
								bool flag7 = array4.Length < _1;
								object obj14 = !flag7;
								object obj15 = array4.Length - _1;
								bool flag8 = obj15 == null;
								object obj16 = ~obj14;
								object obj17 = obj16 | flag8;
								if (obj17 == null)
								{
									object obj18 = _0024QUIgda + _1;
									object obj19 = _0024eTeNwQ + _1;
									// not recovered: Unmanaged memory load: [v249 @ X9_v6+20]
									object obj21 = default;
									object obj20 = obj21 - 0;
									float num = (float)obj20 / leverTravel;
									float[] array5 = _0024RaNAYD;
									// not recovered: Unmanaged memory load: [v252 @ X9_v7+20]
									float num2 = 0f + num;
									bool flag9 = (double)num2 < -1.0;
									double num3 = -1.0;
									if (!flag9)
									{
										bool flag10 = !((double)num2 > 1.0);
										num3 = num2;
										if (!flag10)
										{
											num3 = 1.0;
										}
									}
									if (_0024RaNAYD == null)
									{
										goto IL_03da;
									}
									object obj22 = _0024jnFcxg + _1;
									// not recovered: Unmanaged memory load: [v281 @ X8_v9+20]
									bool flag11 = (nint)0 < (nint)array5.Length;
									object obj23 = !flag11;
									if (obj23 == null)
									{
										float[] array6 = _0024RaNAYD;
										// not recovered: Unmanaged memory load: [v281 @ X8_v9+20]
										object obj24 = array6 + 0;
										return;
									}
								}
							}
						}
						goto IL_03e8;
					}
				}
			}
		}
		goto IL_03da;
		IL_03e8:
		throw new IndexOutOfRangeException();
		IL_03da:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03e8;
	}

	[Token(Token = "0x600094B")]
	[Address(RVA = "0x1B190D4", Offset = "0x1B150D4", Length = "0x30")]
	public override void _0024UKjRdG(int _1)
	{
		bool[] array = _0024QjnkUx;
		if (_0024QjnkUx != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024QjnkUx + _1;
				_ = 0;
				return;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600094C")]
	[Address(RVA = "0x1B19104", Offset = "0x1B15104", Length = "0x144")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		int[] array = _0024jnFcxg;
		if (_0024jnFcxg != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_03a1;
			}
			Transform[] array2 = leverGrips;
			if (leverGrips != null)
			{
				object obj5 = _0024jnFcxg + _1;
				// not recovered: Unmanaged memory load: [v146 @ X8_v4+20]
				bool flag3 = (nint)0 < (nint)array2.Length;
				object obj6 = !flag3;
				if (obj6 != null)
				{
					goto IL_03a1;
				}
				Transform[] array3 = leverGrips;
				// not recovered: Unmanaged memory load: [v146 @ X8_v4+20]
				object obj7 = array3 + 0;
				// not recovered: Unmanaged memory load: [v95 @ X8_v6+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v95 @ X8_v6+20]
					Vector3 position = ((Transform)0).position;
					float num = default;
					_2.x = num;
					float y = default;
					_2.y = y;
					float num2 = default;
					_2.z = num2;
					Transform[] array4 = levers;
					if (levers != null)
					{
						// not recovered: Unmanaged memory load: [v146 @ X8_v4+20]
						bool flag4 = (nint)0 < (nint)array4.Length;
						object obj8 = !flag4;
						if (obj8 != null)
						{
							goto IL_03a1;
						}
						Transform[] array5 = levers;
						// not recovered: Unmanaged memory load: [v146 @ X8_v4+20]
						object obj9 = array5 + 0;
						// not recovered: Unmanaged memory load: [v97 @ X8_v8+20]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v97 @ X8_v8+20]
							Quaternion rotation = ((Transform)0).rotation;
							Quaternion[] array6 = _0024zPOUWP;
							if (_0024zPOUWP != null)
							{
								bool flag5 = array6.Length < _1;
								object obj10 = !flag5;
								object obj11 = array6.Length - _1;
								bool flag6 = obj11 == null;
								object obj12 = ~obj10;
								object obj13 = obj12 | flag6;
								if (obj13 == null)
								{
									object obj14 = _0024zPOUWP + _1;
									// not recovered: Unmanaged memory load: [v216 @ X8_v10+20]
									object obj16 = default;
									object obj15 = 0 * obj16;
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Unmanaged memory load: [v216 @ X8_v10+20]
									object obj18 = default;
									object obj17 = obj18 * 0;
									float num3 = num * num2;
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									float num4 = (float)obj15 + num3;
									float num5 = (float)obj15 - num3;
									// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
									// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
									float num6 = num5 - (float)obj17;
									// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
									float num7 = num4 + num2;
									// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
									float x = num7 - num6;
									_3.x = x;
									return;
								}
								goto IL_03a1;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_03a1;
		IL_03a1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600094D")]
	[Address(RVA = "0x1B19248", Offset = "0x1B15248", Length = "0x44")]
	private static float _0024GXbzdt(float _1)
	{
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Unmanaged memory load: [A1D9F8]
		object obj = default;
		bool flag = (nint)obj < 0;
		float result = 0f;
		if (!flag)
		{
			bool flag2 = _1 < 0f;
			object obj2 = _1 ^ _1;
			object obj3 = _1 & obj2;
			bool flag3 = (nint)obj3 < 0;
			// not recovered: Unmanaged memory load: [A1D87C]
			object obj4 = obj + 0;
			object obj5 = 0 - obj4;
			bool flag4 = flag2 == flag3;
			object obj6 = !flag4;
			object obj7 = ~obj6;
			object obj8 = ((obj7 != null) ? obj4 : obj5);
			float num = (float)obj8;
			// not recovered: Unmanaged memory load: [A1D794]
			result = num / 0f;
		}
		return result;
	}

	[Token(Token = "0x600094E")]
	[Address(RVA = "0x1B1928C", Offset = "0x1B1528C", Length = "0xF4C")]
	public unsafe override void _0024rNtmZz(float _1, bool _2)
	{
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		// not recovered: Unmanaged memory load: [3CDB7C0]
		object obj = 0;
		float num2 = default;
		double num = (double)num2 * 4.0;
		double num3 = (double)num2 * 4.0;
		double num4 = 0.0 - num3;
		RaycastHit raycastHit = (RaycastHit)0;
		object obj2 = 0;
		object obj3 = default;
		object obj43 = default;
		double num19 = default;
		Vector3 b = default;
		Vector3 a = default;
		object obj90 = default;
		object obj99 = default;
		object obj153 = default;
		object obj154 = default;
		Vector3 _10 = default;
		object obj166 = default;
		object obj168 = default;
		object obj177 = default;
		while (true)
		{
			bool[] array = _0024QjnkUx;
			if (array.Length == 0)
			{
				break;
			}
			object obj4;
			if (~(array[0] ? 1u : 0u) == 0)
			{
				int[] array2 = _0024jnFcxg;
				obj3 = array2.Length;
				if (array2.Length == 0)
				{
					break;
				}
				if ((nint)obj2 == array2[0])
				{
					obj4 = array2.Length;
					goto IL_0181;
				}
			}
			if (array.Length == 1)
			{
				break;
			}
			if (~(array[1] ? 1u : 0u) == 0)
			{
				int[] array3 = _0024jnFcxg;
				object obj5 = array3.Length & 0xFFFFFFFEL;
				if (obj5 == null)
				{
					break;
				}
				object obj6 = obj2 - array3[1];
				bool flag = obj6 == null;
				bool flag2 = !flag;
				obj4 = obj3;
				if (!flag2)
				{
					goto IL_0181;
				}
			}
			goto IL_01b1;
			IL_17d6:
			obj2++;
			bool flag3 = (nint)obj2 != 2;
			obj3 = obj4;
			if (flag3)
			{
				continue;
			}
			float[] array4 = _0024RaNAYD;
			if (array4.Length == 0)
			{
				break;
			}
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Unmanaged memory load: [A1D9F8]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [A1D9F8]
			bool flag4 = num4 < 0.0;
			RaycastHit raycastHit2 = (RaycastHit)0;
			double num5 = 0.0;
			if (!flag4)
			{
				bool flag5 = array4[0] < 0f;
				object obj8 = array4[0] ^ array4[0];
				object obj9 = array4[0] & obj8;
				bool flag6 = (nint)obj9 < 0;
				double num6 = num4;
				// not recovered: Unmanaged memory load: [A1D87C]
				double num7 = num6 + 0.0;
				double num8 = 0.0 - num7;
				bool flag7 = flag5 == flag6;
				object obj10 = !flag7;
				object obj11 = ~obj10;
				if (obj11 == null)
				{
					num7 = num8;
				}
				// not recovered: Unmanaged memory load: [A1D794]
				raycastHit2 = (RaycastHit)0;
				double num9 = num7;
				// not recovered: Unmanaged memory load: [A1D794]
				num5 = num9 / 0.0;
			}
			float[] array5 = _0024RaNAYD;
			object obj12 = array5.Length & 0xFFFFFFFEL;
			if (obj12 == null)
			{
				break;
			}
			float num10 = array5[1];
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			bool flag8 = raycastHit2 < obj7;
			float num11 = 0f;
			if (!flag8)
			{
				bool flag9 = array5[1] < 0f;
				object obj13 = array5[1] ^ array5[1];
				object obj14 = array5[1] & obj13;
				bool flag10 = (nint)obj14 < 0;
				// not recovered: Unmanaged memory load: [A1D794]
				num10 = 0f;
				RaycastHit raycastHit3 = raycastHit2;
				// not recovered: Unmanaged memory load: [A1D87C]
				obj7 = raycastHit3 + 0;
				object obj15 = 0 - obj7;
				bool flag11 = flag9 == flag10;
				object obj16 = !flag11;
				object obj17 = ~obj16;
				if (obj17 == null)
				{
					obj7 = obj15;
				}
				num11 = (float)obj7 / num10;
			}
			Transform transform = base.transform;
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			double num12 = num5 + (double)num11;
			double num13 = num5 - (double)num11;
			double num14 = num12 * 0.5;
			double num15 = num13 * 0.5;
			Quaternion rotation = transform2.rotation;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			double num16 = (double)num10 + -1.5;
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj18 = 0;
			object obj19 = 40;
			object obj20 = 0;
			object obj21 = 0;
			object obj22 = 0;
			while (true)
			{
				Vector3 vector = ((obj21 != null && (nint)obj21 != 3) ? ((Vector3)trackHalf) : ((Vector3)(0f - trackHalf)));
				object obj23 = obj;
				bool flag12 = (nint)obj21 < 2;
				object obj24 = !flag12;
				// not recovered: Unmanaged memory load: [v1057 @ X8_v17+98]
				object obj25 = 0;
				object obj26 = obj25;
				object obj27 = ~obj24;
				object obj28 = ~obj27;
				if (obj28 == null)
				{
				}
				Vector3 vector2 = (Quaternion)num15 * vector;
				object obj29 = obj21;
				// not recovered: Unmanaged memory load: [v236 @ X24_v4+18]
				bool flag13 = (nint)obj29 < 0;
				object obj30 = !flag13;
				if (obj30 != null)
				{
					break;
				}
				object obj31 = obj26 + obj19;
				obj31 = 0.5;
				object obj32 = obj;
				// not recovered: Unmanaged memory load: [v1065 @ X8_v21+98]
				object obj33 = 0;
				object obj34 = obj33;
				object obj35 = obj21;
				// not recovered: Unmanaged memory load: [v564 @ X8_v23+18]
				bool flag14 = (nint)obj35 < 0;
				object obj36 = !flag14;
				if (obj36 != null)
				{
					break;
				}
				object obj37 = obj18;
				object obj38 = obj34 + obj19;
				// not recovered: Unmanaged memory load: [v1068 @ X9_v13+98]
				object obj39 = 0;
				object obj40 = obj7;
				// not recovered: Unmanaged memory load: [v1069 @ X8_v24-8]
				object obj41 = obj40 + 0;
				// not recovered: Unmanaged memory load: [v392 @ X9_v14+24]
				Vector3 vector3 = (Vector3)0;
				// not recovered: Unmanaged memory load: [v392 @ X9_v14+18]
				object obj42 = 0 * obj43;
				Vector3 _3 = (Vector3)(obj41 + obj42);
				// not recovered: Unmanaged memory load: [v392 @ X9_v14+24]
				nint num17 = 0;
				// not recovered: Unmanaged memory load: [A1D738]
				bool flag15 = _0024EntUVk(_3, (Vector3)num17, 0f, out var _);
				float[] array6 = _0024EuGxUG;
				if (flag15)
				{
					bool flag16 = (nint)obj21 < array6.Length;
					object obj44 = !flag16;
					if (obj44 != null)
					{
						break;
					}
					object obj45 = (object)array6 + obj21;
					obj20++;
					double num18 = num19;
				}
				else
				{
					bool flag17 = (nint)obj21 < array6.Length;
					object obj46 = !flag17;
					if (obj46 != null)
					{
						break;
					}
					object obj45 = (object)array6 + obj21;
					double num18 = num16;
				}
				float[] array7 = _0024EuGxUG;
				bool flag18 = (nint)obj21 < array7.Length;
				object obj47 = !flag18;
				if (obj47 != null)
				{
					break;
				}
				object obj48 = (object)array7 + obj21;
				obj19 += 12;
				obj21++;
				object obj49 = obj22;
				// not recovered: Unmanaged memory load: [v1021 @ X8_v28+20]
				obj22 = obj49 + 0;
				if ((nint)obj19 != 88)
				{
					continue;
				}
				double num20 = (double)obj22 * 0.25;
				double num21 = num20;
				// not recovered: Unmanaged memory load: [A1DAC0]
				double num22 = num21 + 0.0;
				bool flag19 = (double)num10 < num22;
				object obj50 = !flag19;
				double num23 = (double)num10 - num22;
				bool flag20 = num23 == 0.0;
				object obj51 = ~obj50;
				object obj52 = obj51 | flag20;
				object obj53 = ~obj52;
				bool flag21;
				bool flag22;
				if (obj53 == null)
				{
					object obj54 = obj20 - 2;
					flag21 = (nint)obj54 < 0;
					object obj55 = obj20 ^ 2;
					object obj56 = obj20 ^ obj54;
					object obj57 = obj55 & obj56;
					flag22 = (nint)obj57 < 0;
				}
				else
				{
					flag22 = false;
					flag21 = true;
				}
				// not recovered: Unmanaged memory load: [3CD47E8]
				object obj58 = 0;
				bool flag23 = flag21 == flag22;
				object obj59 = !flag23;
				float num37;
				double num39;
				if (flag21 != flag22)
				{
					float num24 = num2;
					// not recovered: Unmanaged memory load: [A1DDF8]
					float num25 = num24 * 0f;
					float num26 = _0024rkHFya + num25;
					float num27 = num2 * num26;
					_0024rkHFya = num26;
					double num28 = (double)num10 + (double)num27;
					if (num28 < num20)
					{
						if ((double)num26 < -9.0)
						{
							float _5 = num26 * -9f;
							_0024OBavyh(_5);
							flag15 = (byte)(int)this != 0;
						}
						_0024rkHFya = 0f;
						num28 = -9.0;
					}
					object obj60 = obj18;
					// not recovered: Unmanaged memory load: [v1184 @ X9_v27+98]
					object obj61 = 0;
					float num29 = num2;
					// not recovered: Unmanaged memory load: [A1DA04]
					float num30 = num29 * 0f;
					// not recovered: Method not found @3AE3DA0
					float num31 = 1f - num30;
					Vector3 vector4 = Vector3.Internal_Slerp(in a, in b, num31);
					float num32 = num31 * num31;
					// not recovered: Unmanaged memory load: [v1187 @ X25_v6+18]
					nint num33 = 0;
					// not recovered: Unmanaged memory load: [v1187 @ X25_v6+18]
					object obj62 = num33 * 0;
					float num34 = num32 + (float)obj62;
					object obj63 = _0024MHbEGM * _0024MHbEGM;
					float num35 = (float)obj63 + num34;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					float num36;
					if (num35 > 0f)
					{
						num36 = num31 / num35;
						// not recovered: Unmanaged memory load: [v1187 @ X25_v6+18]
						num37 = 0f / num35;
						float num38 = (float)_0024MHbEGM / num35;
					}
					else
					{
						object obj64 = obj18;
						// not recovered: Unmanaged memory load: [v1253 @ X8_v101+98]
						object obj65 = 0;
						num36 = (float)obj65;
						// not recovered: Unmanaged memory load: [v1254 @ X8_v102+4]
						num37 = 0f;
						// not recovered: Unmanaged memory load: [v1254 @ X8_v102+8]
						float num38 = 0f;
					}
					_0024MHbEGM = (Vector3)num36;
					// not recovered: Unmanaged memory load: [v1187 @ X25_v6+18]
					b = (Vector3)0;
					a = _0024MHbEGM;
					num39 = (double)_0024MHbEGM;
					goto IL_229e;
				}
				object obj66 = 36;
				object obj67 = 0;
				while (true)
				{
					object obj68 = obj;
					// not recovered: Unmanaged memory load: [v1194 @ X10_v10+98]
					object obj69 = 0;
					object obj70 = obj69;
					float[] array8 = _0024EuGxUG;
					bool flag24 = (nint)obj67 < array8.Length;
					object obj71 = !flag24;
					if (obj71 != null)
					{
						break;
					}
					object obj72 = obj67;
					// not recovered: Unmanaged memory load: [v531 @ X10_v12+18]
					bool flag25 = (nint)obj72 < 0;
					object obj73 = !flag25;
					if (obj73 != null)
					{
						break;
					}
					object obj74 = (object)array8 + obj67;
					obj67++;
					// not recovered: Unmanaged memory load: [v526 @ X11_v9+20]
					_ = 0;
					obj66 += 12;
					if ((nint)obj67 != 4)
					{
						continue;
					}
					goto IL_0c2f;
				}
				break;
				IL_0c2f:
				object obj75 = obj;
				// not recovered: Unmanaged memory load: [v1258 @ X8_v60+98]
				object obj76 = 0;
				object obj77 = obj76;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+18]
				if ((nint)0 == 0)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+18]
				bool flag26 = (nint)0 < (nint)2;
				object obj78 = !flag26;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+18]
				object obj79 = -2;
				bool flag27 = obj79 == null;
				object obj80 = ~obj78;
				object obj81 = obj80 | flag27;
				if (obj81 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+18]
				if ((nint)0 == 3)
				{
					break;
				}
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+24]
				nint num40 = 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+3C]
				object obj82 = num40 - 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+28]
				nint num41 = 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+40]
				object obj83 = num41 - 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+2C]
				nint num42 = 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+44]
				object obj84 = num42 - 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+34]
				nint num43 = 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+4C]
				object obj85 = num43 - 0;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj86 = obj82 * obj85;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+34]
				nint num44 = 0;
				// not recovered: Unmanaged memory load: [v567 @ X8_v62+4C]
				object obj87 = num44 * 0;
				object obj88 = obj83 * obj84;
				object obj89 = obj83 * obj90;
				object obj91 = obj88 - obj87;
				object obj92 = obj86 - obj89;
				object obj93 = 0 - obj92;
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj94 = (((nint)obj91 >= 0) ? obj92 : obj93);
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
				// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
				object obj95 = obj94 * obj94;
				double num45 = num14 * num14;
				double num46 = (double)obj95 + num45;
				double num47 = (double)obj90 + num46;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				double num48;
				if (num47 > 0.0)
				{
					num48 = (double)obj94 / num47;
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					double num49 = num14 / num47;
				}
				else
				{
					object obj96 = obj18;
					// not recovered: Unmanaged memory load: [v1680 @ X8_v91+98]
					object obj97 = 0;
					num48 = (double)obj97;
					// not recovered: Unmanaged memory load: [v1681 @ X8_v92+4]
					double num49 = 0.0;
				}
				double num50 = (double)num2 * -6.0;
				// not recovered: Method not found @3AE3DA0
				object obj98 = (object)(&obj99);
				float num51 = 1f - (float)num50;
				Vector3 vector5 = Vector3.Internal_Slerp(in a, in b, num51);
				float num52 = num51 * num51;
				double num53 = 1.0 * 1.0;
				float num54 = num52 + (float)num53;
				object obj100 = obj93 * obj93;
				float num55 = (float)obj100 + num54;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				float num56;
				if (num55 > 0f)
				{
					num56 = num51 / num55;
					double num57 = 1.0 / (double)num55;
					float num58 = (float)obj93 / num55;
					num37 = (float)num57;
				}
				else
				{
					object obj101 = obj18;
					// not recovered: Unmanaged memory load: [v1822 @ X8_v88+98]
					object obj102 = 0;
					num56 = (float)obj102;
					// not recovered: Unmanaged memory load: [v1823 @ X8_v89+4]
					num37 = 0f;
					// not recovered: Unmanaged memory load: [v1823 @ X8_v89+8]
					float num58 = 0f;
				}
				_0024MHbEGM = (Vector3)num56;
				double num59 = (double)num2 * -14.0;
				// not recovered: Method not found @3AE3DA0
				double num60 = 1.0 - num59;
				bool flag28 = num60 < 0.0;
				double num61 = 0.0;
				if (!flag28)
				{
					bool flag29 = !(num60 > 1.0);
					num61 = num60;
					if (!flag29)
					{
						num61 = 1.0;
					}
				}
				double num62 = num20 - (double)num10;
				double num63 = num62 * num61;
				double num64 = (double)num10 + num63;
				double num65 = num64 - (double)num10;
				double num66 = num65 / (double)num2;
				bool flag30 = num66 < -6.0;
				double num67 = -6.0;
				if (!flag30)
				{
					bool flag31 = !(num66 > 6.0);
					num67 = num66;
					if (!flag31)
					{
						num67 = 6.0;
					}
				}
				_0024rkHFya = (float)num67;
				bool flag32 = num14 < 0.0;
				object obj103 = num14 ^ num14;
				object obj104 = num14 & obj103;
				bool flag33 = (nint)obj104 < 0;
				bool flag34 = flag32 == flag33;
				object obj105 = !flag34;
				object obj106 = ~obj105;
				if (obj106 == null)
				{
					object obj107 = 552;
				}
				else
				{
					object obj107 = 548;
				}
				double num68 = num14;
				// not recovered: Unmanaged memory load: [this @ X0 (Tank)+v2008 @ X8_v75]
				double num69 = num68 * 0.0;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				double num70 = num69 * (double)_0024SlpDvZ;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				bool flag35 = num70 < 0.0;
				double num71 = num69 - (double)_0024SlpDvZ;
				object obj108 = !flag35;
				object obj109 = ~obj108;
				bool flag36;
				if (obj109 == null)
				{
					float num72 = (float)obj88;
					// not recovered: Unmanaged memory load: [A1D738]
					float num73 = num72 - 0f;
					flag36 = num73 < 0f;
				}
				else
				{
					flag36 = true;
				}
				object obj110 = !flag36;
				object obj111 = ~obj110;
				if (obj111 == null)
				{
					object obj112 = 560;
				}
				else
				{
					object obj112 = 564;
				}
				bool flag37 = num71 < 0.0;
				object obj113 = num71 ^ num71;
				object obj114 = num71 & obj113;
				bool flag38 = (nint)obj114 < 0;
				double num74 = num15 * (double)turnRate;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num75 = num2;
				// not recovered: Unmanaged memory load: [this @ X0 (Tank)+v2051 @ X8_v77]
				float num76 = num75 * 0f;
				float num77 = num2;
				// not recovered: Unmanaged memory load: [this @ X0 (Tank)+v2051 @ X8_v77]
				float num78 = num77 * 0f;
				float num79 = 0f - num78;
				bool flag39 = flag37 == flag38;
				object obj115 = !flag39;
				object obj116 = ~obj115;
				if (obj116 != null)
				{
					num79 = num76;
				}
				bool flag40 = num15 < (double)num76;
				object obj117 = !flag40;
				double num80 = num15 - (double)num76;
				bool flag41 = num80 == 0.0;
				float num81 = num2 * turnPull;
				float num82 = num2 * turnPull;
				float num83 = 0f - num82;
				float num84 = _0024SlpDvZ + num79;
				double num85 = num74 - (double)_0024muuRnK;
				object obj118 = !flag41;
				object obj119 = obj117 & obj118;
				object obj120 = ~obj119;
				double num86 = ((obj120 != null) ? num69 : ((double)num84));
				bool flag42 = num85 < 0.0;
				object obj121 = num85 ^ num85;
				object obj122 = num85 & obj121;
				bool flag43 = (nint)obj122 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag44 = flag42 == flag43;
				object obj123 = !flag44;
				object obj124 = ~obj123;
				float num87 = ((obj124 != null) ? num81 : num83);
				bool flag45 = num84 < num81;
				object obj125 = !flag45;
				float num88 = num84 - num81;
				bool flag46 = num88 == 0f;
				_0024SlpDvZ = (float)num86;
				float num89 = _0024muuRnK + num87;
				object obj126 = !flag46;
				object obj127 = obj125 & obj126;
				object obj128 = ~obj127;
				num39 = ((obj128 != null) ? num74 : ((double)num89));
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				vector3 = (Vector3)((double)num2 * num39);
				_0024muuRnK = (float)num39;
				float num90 = _0024dLIJmN + (float)vector3;
				_0024dLIJmN = num90;
				// not recovered: Unmanaged memory load: [A1DE08]
				bool flag47 = !(num74 > 0.0);
				b = (Vector3)num48;
				a = _0024MHbEGM;
				if (!flag47)
				{
					object obj129 = obj18;
					// not recovered: Unmanaged memory load: [v2123 @ X8_v79+98]
					object obj130 = 0;
					Quaternion quaternion = Quaternion.Internal_FromToRotation(in a, in b);
					float num91 = _0024dLIJmN;
					// not recovered: Unmanaged memory load: [A1DFD0]
					float num92 = num91 * 0f;
					Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in a);
					float num93 = (float)vector3 * num92;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+18]
					object obj131 = 0 * vector3;
					object obj132 = obj18;
					Vector3 vector6 = vector3;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj133 = vector6 * 0;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+20]
					object obj134 = 0 * vector3;
					double num94 = (double)vector3 * num39;
					double num95 = num39 * (double)vector3;
					// not recovered: Unmanaged memory load: [v2141 @ X8_v81+98]
					object obj135 = 0;
					object obj136 = vector3 * vector3;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+18]
					float num96 = 0f * num92;
					float num97 = num93 + (float)obj131;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+20]
					double num98 = 0.0 * num39;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+20]
					float num99 = 0f * num92;
					object obj137 = obj133 + obj134;
					double num100 = num39 * (double)num92;
					double num101 = num94 + num95;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+18]
					nint num102 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj138 = num102 * 0;
					float num103 = (float)obj136 - num96;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+20]
					nint num104 = 0;
					// not recovered: Unmanaged memory load: [A1DFD0]
					object obj139 = num104 * 0;
					double num105 = num39;
					// not recovered: Unmanaged memory load: [A1DFD0]
					double num106 = num105 * 0.0;
					double num107 = num98 + (double)num97;
					// not recovered: Unmanaged memory load: [v2126 @ X8_v80+18]
					double num108 = 0.0 * num39;
					double num109 = num100 + (double)obj137;
					double num110 = num39 * num39;
					double num111 = (double)obj138 + num101;
					float num112 = num103 - (float)obj139;
					Quaternion quaternion3 = (Quaternion)(num107 - num106);
					double num113 = num109 - num108;
					num39 = num111 - (double)num99;
					vector3 = (Vector3)((double)num112 - num110);
					// not recovered: Unmanaged memory load: [v2147 @ X8_v82+48]
					Vector3 vector7 = quaternion3 * (Vector3)0;
					bool flag48 = num113 < -0.5;
					double num114 = -0.5;
					if (!flag48)
					{
						bool flag49 = !(num113 > 0.5);
						num114 = num113;
						if (!flag49)
						{
							num114 = 0.5;
						}
					}
					// not recovered: Unmanaged memory load: [this @ X0 (Tank)+28C]
					num37 = 0f;
					double num115 = num114;
					// not recovered: Unmanaged memory load: [A1DDF8]
					double num116 = num115 * 0.0;
					double num117 = num116 * (double)weight;
					double num118 = (double)num2 * num117;
					double num119 = num86 + num118;
					_0024SlpDvZ = (float)num119;
					b = (Vector3)num56;
					a = (Vector3)0;
				}
				goto IL_229e;
				IL_229e:
				object obj140 = obj18;
				// not recovered: Unmanaged memory load: [v1381 @ X8_v31+98]
				object obj141 = 0;
				Quaternion quaternion4 = Quaternion.Internal_FromToRotation(in a, in b);
				float num120 = _0024dLIJmN;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num121 = num120 * 0f;
				Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in a);
				float num122 = (float)vector3 * num121;
				// not recovered: Unmanaged memory load: [v1385 @ X8_v32+18]
				object obj142 = 0 * vector3;
				object obj143 = obj18;
				double num123 = (double)vector3 * num39;
				double num124 = num39 * (double)vector3;
				// not recovered: Unmanaged memory load: [v1406 @ X8_v33+98]
				object obj144 = 0;
				float num125 = num122 + (float)obj142;
				// not recovered: Unmanaged memory load: [v1385 @ X8_v32+20]
				double num126 = 0.0 * num39;
				// not recovered: Unmanaged memory load: [v1385 @ X8_v32+20]
				float num127 = 0f * num121;
				double num128 = num123 + num124;
				// not recovered: Unmanaged memory load: [v1385 @ X8_v32+18]
				nint num129 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj145 = num129 * 0;
				double num130 = num39;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num131 = num130 * 0.0;
				double num132 = num126 + (double)num125;
				double num133 = (double)obj145 + num128;
				Quaternion quaternion6 = (Quaternion)(num132 - num131);
				double num134 = num133 - (double)num127;
				// not recovered: Unmanaged memory load: [v1412 @ X8_v34+48]
				Vector3 vector8 = quaternion6 * (Vector3)0;
				float num135 = (float)quaternion6 * _0024SlpDvZ;
				double num136 = num134 * (double)_0024SlpDvZ;
				float num137 = num2 * num135;
				double num138 = (double)num2 * num136;
				ref float reference = ref *(float*)(this + 604);
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num139 = num37;
				// not recovered: Unmanaged memory load: [A1DA0C]
				object obj152;
				float _8;
				if (num139 > 0f)
				{
					bool flag50 = _0024SlpDvZ < 0f;
					object obj146 = _0024SlpDvZ ^ _0024SlpDvZ;
					object obj147 = _0024SlpDvZ & obj146;
					bool flag51 = (nint)obj147 < 0;
					bool flag52 = flag50 == flag51;
					object obj148 = !flag52;
					object obj149 = ~obj148;
					if (obj149 == null)
					{
					}
					Vector3 vector9 = quaternion6 * (Vector3)hull;
					// not recovered: Unmanaged memory load: [3CDB750]
					object obj150 = 0;
					object obj151 = obj150;
					float num140 = num137 / num37;
					// not recovered: Unmanaged memory load: [v1736 @ X0_v39+98]
					object results = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (Tank)+6C]
					nint num141 = 0;
					// not recovered: Unmanaged memory load: [A1D990]
					Vector3 halfExtents = (Vector3)(num141 * 0);
					Vector3 center = (Vector3)(obj7 + quaternion6);
					float num142 = 0f / num37;
					float num143 = (float)num138 / num37;
					int _6 = Physics.BoxCastNonAlloc(center, halfExtents, (Vector3)num140, (RaycastHit[])results, (Quaternion)num143, (float)quaternion6, 1, QueryTriggerInteraction.Ignore);
					if (_0024GtdcWU(_6, out var _))
					{
						// not recovered: Unmanaged memory load: [A1D90C]
						bool flag53 = (nint)0 >= (nint)0;
						obj152 = obj7;
						_8 = num2;
						if (!flag53)
						{
							float num144 = num142 * 0f;
							float num145 = num140 * (float)obj153;
							float num146 = num144 + num145;
							float num147 = num143 * (float)obj154;
							float num148 = num147 + num146;
							// not recovered: Unmanaged memory load: [A1DB10]
							float num149 = 0f - num148;
							float num150 = reference.m_value;
							// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
							bool flag54 = num149 < 0f;
							double num151 = 0.0;
							if (!flag54)
							{
								bool flag55 = !((double)num149 > 1.0);
								num151 = num149;
								if (!flag55)
								{
									num151 = 1.0;
								}
							}
							float num152 = num148 * (float)num151;
							bool flag56 = !((double)num152 > 7.0);
							obj152 = obj7;
							if (!flag56)
							{
								float num153 = num152 + -5f;
								num148 = num153 * 8f;
								_0024OBavyh(num148);
								num150 = _0024SlpDvZ;
								// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
								obj152 = obj7;
							}
							object obj155 = obj18;
							float num154 = num150;
							// not recovered: Unmanaged memory load: [A1D87C]
							float num155 = num154 * 0f;
							float num156 = num148 - 1.5f;
							bool flag57 = num156 < 0f;
							bool flag58 = num156 == 0f;
							object obj156 = (double)num148 ^ 1.5;
							object obj157 = num148 ^ num156;
							object obj158 = obj156 & obj157;
							bool flag59 = (nint)obj158 < 0;
							bool flag60 = flag57 == flag59;
							object obj159 = !flag58;
							object obj160 = flag60 & obj159;
							object obj161 = ~obj160;
							float value = ((obj161 != null) ? 0f : num155);
							reference.m_value = value;
							// not recovered: Unmanaged memory load: [v1959 @ X8_v54+98]
							object obj162 = 0;
							num137 = (float)obj162;
							_8 = num2;
						}
					}
					else
					{
						obj152 = obj7;
						_8 = num2;
					}
				}
				else
				{
					obj152 = obj7;
					_8 = num2;
				}
				Vector3 _9 = (Vector3)(num137 + obj152);
				Vector3 vector10 = Vehicles._0024akbuzd(_9, ref reference);
				_0024aztxPy(ref _10, quaternion6, _8);
				object obj163 = obj18;
				// not recovered: Unmanaged memory load: [v1721 @ X8_v40+98]
				object obj164 = 0;
				object obj165 = quaternion6 * obj166;
				double num157 = num134 * (double)_0024SlpDvZ;
				bool flag61 = obj59 == null;
				float num158 = 0f;
				if (!flag61)
				{
					num158 = _0024rkHFya;
				}
				// not recovered: Unmanaged memory load: [v568 @ X8_v41+18]
				object obj167 = 0 * obj168;
				// not recovered: Unmanaged memory load: [v568 @ X8_v41+20]
				float num159 = 0f * num158;
				Vector3 vector11 = (Vector3)(obj165 + obj167);
				double num160 = num157 + (double)num159;
				base._0024ihHDYM = vector11;
				Transform transform3 = base.transform;
				transform3.SetPositionAndRotation(_10, quaternion6);
				Vehicles._0024ghoBJk(this);
				return;
			}
			break;
			IL_0181:
			bool flag62 = !_2;
			object obj169 = !flag62;
			obj3 = obj4;
			if (obj169 == null)
			{
				goto IL_01b1;
			}
			goto IL_17d6;
			IL_01b1:
			float[] array9 = _0024RaNAYD;
			bool flag63 = (nint)obj2 < array9.Length;
			object obj170 = !flag63;
			if (obj170 != null)
			{
				break;
			}
			object obj171 = (object)array9 + obj2;
			// not recovered: Unmanaged memory load: [v849 @ X9_v32+20]
			object obj172 = -0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag64 = (nint)obj172 < 0;
			object obj173 = obj172 ^ obj172;
			object obj174 = obj172 & obj173;
			bool flag65 = (nint)obj174 < 0;
			bool flag66 = flag64 == flag65;
			object obj175 = !flag66;
			object obj176 = ~obj175;
			double num161 = ((obj176 != null) ? num : num4);
			bool flag67 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj177) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num);
			object obj178 = !flag67;
			double num162 = (double)obj177 - num;
			bool flag68 = num162 == 0.0;
			// not recovered: Unmanaged memory load: [v849 @ X9_v32+20]
			double num163 = 0.0 + num161;
			object obj179 = !flag68;
			object obj180 = obj178 & obj179;
			object obj181 = ~obj180;
			if (obj181 == null)
			{
				raycastHit = (RaycastHit)num163;
			}
			else
			{
				raycastHit = (RaycastHit)0;
			}
			obj4 = obj3;
			goto IL_17d6;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0x1B1A62C", Offset = "0x1B1662C", Length = "0x2F4")]
	private unsafe void _0024aztxPy(ref Vector3 _1, Quaternion _2, float _3)
	{
		Quaternion quaternion = default;
		Bounds bounds = default;
		if (!KeepOut._0024GpYhQV((Vector3)_1.x, quaternion, (Bounds)(&bounds), out var _4))
		{
			return;
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num = (double)_0024SlpDvZ + 8.0;
		double num2 = num * (double)_3;
		object obj = _4 * _4;
		double num3 = 0.0 * 0.0;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		double num4 = num3 + (double)obj;
		double num5 = num2 * num2;
		bool flag = !(num4 > num5);
		double num6 = 0.0;
		Vector3 vector = _4;
		if (!flag)
		{
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			double num7 = (double)_4 / num3;
			double num8 = 0.0 / num5;
			object obj2 = default;
			vector = (Vector3)(num7 * obj2);
			num6 = num8 * num2;
		}
		float x = _1.x + (float)vector;
		float z = _1.z + (float)num6;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj3 = 0;
		_1.x = x;
		object obj4 = obj3;
		_1.z = z;
		// not recovered: Unmanaged memory load: [v260 @ X8_v9+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v262 @ X8_v10+48]
		Vector3 vector2 = quaternion * (Vector3)0;
		object obj6 = _4 * _4;
		object obj8 = default;
		object obj7 = obj8 * obj8;
		object obj9 = obj6 + obj7;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		object obj11 = default;
		object obj10 = quaternion * obj11;
		object obj12 = default;
		float num9 = (float)obj12 * _0024SlpDvZ;
		// not recovered: Unmanaged memory load: [A1DF8C]
		object obj13;
		double num10;
		if ((nint)obj9 > 0)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			Vector3 vector3 = _4;
			// not recovered: Unmanaged memory load: [A1DF8C]
			obj13 = vector3 / 0;
			num10 = 0.0 / (double)obj9;
		}
		else
		{
			object obj14 = obj3;
			// not recovered: Unmanaged memory load: [v329 @ X8_v18+98]
			object obj15 = 0;
			obj13 = obj15;
			// not recovered: Unmanaged memory load: [v330 @ X8_v19+8]
			num10 = 0.0;
		}
		object obj16 = obj10 * obj13;
		float num11 = num9 * (float)num10;
		// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
		float num12 = num11 + (float)obj16;
		if ((double)num12 < -0.5)
		{
			if ((double)num12 < -2.0)
			{
				Vehicles._0024SUzLjj(this);
			}
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			float num13 = _0024SlpDvZ;
			// not recovered: Unmanaged memory load: [A1D87C]
			float num14 = num13 * 0f;
			double num15 = -2.0 - 1.5;
			bool flag2 = num15 < 0.0;
			bool flag3 = num15 == 0.0;
			object obj17 = -2.0 ^ 1.5;
			object obj18 = -2.0 ^ num15;
			object obj19 = obj17 & obj18;
			bool flag4 = (nint)obj19 < 0;
			bool flag5 = flag2 == flag4;
			object obj20 = !flag3;
			object obj21 = flag5 & obj20;
			object obj22 = ~obj21;
			if (obj22 != null)
			{
				num14 = 0f;
			}
			_0024SlpDvZ = num14;
		}
		Vehicles._0024GovaiG(this);
	}

	[Token(Token = "0x6000950")]
	[Address(RVA = "0x1B1A2E0", Offset = "0x1B162E0", Length = "0x64")]
	private void _0024OBavyh(float _1)
	{
		float time = Time.time;
		if (!(time < _0024HMXABw))
		{
			float time2 = Time.time;
			float num = time2 + 0.5f;
			_0024HMXABw = num;
			_0024zmtAXF(_1, null);
			Vehicles._0024SUzLjj(this);
		}
	}

	[Token(Token = "0x6000951")]
	[Address(RVA = "0x1B1B210", Offset = "0x1B17210", Length = "0x4")]
	public override void _0024dCORgi(float _1, string _2)
	{
	}

	[Token(Token = "0x6000952")]
	[Address(RVA = "0x1B1B214", Offset = "0x1B17214", Length = "0xA0")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		float value = _0024SlpDvZ / 30f;
		_1.m_value = value;
		float value2 = _0024muuRnK / 1.1190927E+09f;
		_2.m_value = value2;
		TankGun tankGun = cannon;
		float num = ((MountedGun)tankGun)._0024tBdniA / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num2 = num * 1.13587E+09f;
		float num3 = ((MountedGun)tankGun)._0024tBdniA - num2;
		bool flag = num3 < 0f;
		float num4 = 0f;
		if (!flag)
		{
			bool flag2 = num3 > 1.13587E+09f;
			float num5 = 1.13587E+09f;
			if (!flag2)
			{
				bool flag3 = !(num3 > 1.1274813E+09f);
				num5 = num3;
				num4 = num3;
				if (flag3)
				{
					goto IL_012c;
				}
			}
			num4 = num5 + 3.2833536E+09f;
		}
		goto IL_012c;
		IL_012c:
		float value3 = num4 / 1.1274813E+09f;
		_3.m_value = value3;
	}

	[Token(Token = "0x6000953")]
	[Address(RVA = "0x1B1B2B4", Offset = "0x1B172B4", Length = "0x4C")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
		TankGun tankGun = cannon;
		float num = _1 * 30f;
		float num2 = _2 * 1.1190927E+09f;
		_0024SlpDvZ = num;
		_0024muuRnK = num2;
		if (~(tankGun._0024FsKruJ ? 1u : 0u) != 0)
		{
			float num3 = _3 * 1.1274813E+09f;
			tankGun._0024GVTkUN = num3;
		}
	}

	[Token(Token = "0x6000954")]
	[Address(RVA = "0x1B1B300", Offset = "0x1B17300", Length = "0x5F8")]
	protected override void _0024nXmHnV(float _1)
	{
		_0024bitvyL(_1);
		TankTracks tankTracks = tracks;
		if ((object)tracks != null)
		{
			bool flag = tankTracks._0024eMAAzl == null;
			object obj = !flag;
			if (obj == null)
			{
				tracks._0024EeLtfN();
			}
			float num = _0024muuRnK;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num2 = num * 0f;
			float num3 = num2 * tankTracks._0024sGHIhm;
			float leftSpeed = _0024SlpDvZ + num3;
			float rightSpeed = _0024SlpDvZ - num3;
			tankTracks.leftSpeed = leftSpeed;
			tankTracks.rightSpeed = rightSpeed;
			Transform[] array = levers;
			if (levers != null)
			{
				Quaternion quaternion = (Quaternion)_0024muuRnK;
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				object obj2 = 0;
				double num8 = default;
				Vector3 euler = default;
				double num15 = default;
				while (true)
				{
					if ((nint)obj2 < array.Length)
					{
						bool[] array2 = _0024QjnkUx;
						if (_0024QjnkUx == null)
						{
							break;
						}
						bool flag2 = (byte)(~(array2[0] ? 1u : 0u)) != 0;
						object obj3 = !flag2;
						double num4;
						if (obj3 != null || ~(array2[1] ? 1u : 0u) == 0)
						{
							float[] array3 = _0024RaNAYD;
							if (_0024RaNAYD == null)
							{
								break;
							}
							bool flag3 = (nint)obj2 < array3.Length;
							object obj4 = !flag3;
							if (obj4 != null)
							{
								goto IL_0c8e;
							}
							object obj5 = (object)_0024RaNAYD + obj2;
							// not recovered: Unmanaged memory load: [v559 @ X10_v10+20]
							num4 = 0.0;
						}
						else
						{
							float num5 = _0024SlpDvZ / topSpeed;
							float num6 = _0024muuRnK;
							float num7 = 0f - _0024muuRnK;
							if (obj2 != null)
							{
								num6 = num7;
							}
							num8 = turnRate;
							float num9 = num6 / turnRate;
							double num10 = (double)num5 + (double)num9;
							bool flag4 = num10 < -1.0;
							num4 = -1.0;
							if (!flag4)
							{
								bool flag5 = !(num10 > 1.0);
								num4 = num10;
								if (!flag5)
								{
									num4 = 1.0;
								}
							}
						}
						bool flag6 = (nint)obj2 < array.Length;
						object obj6 = !flag6;
						if (obj6 == null)
						{
							Quaternion[] array4 = _0024npQpEM;
							if (_0024npQpEM == null)
							{
								break;
							}
							bool flag7 = (nint)obj2 < array4.Length;
							object obj7 = !flag7;
							if (obj7 == null)
							{
								double num11 = num4 * (double)leverTilt;
								object obj8 = (object)_0024npQpEM + obj2;
								object obj9 = (object)array + obj2;
								double num12 = num11;
								// not recovered: Unmanaged memory load: [A1DFD0]
								double num13 = num12 * 0.0;
								Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
								// not recovered: Unmanaged memory load: [v326 @ X8_v37+20]
								if ((nint)0 == 0)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+2C]
								double num14 = 0.0 * num15;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+20]
								double num16 = 0.0 * num13;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+2C]
								double num17 = 0.0 * num8;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+28]
								double num18 = 0.0 * num15;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+2C]
								double num19 = 0.0 * num13;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+20]
								double num20 = 0.0 * num15;
								double num21 = num14 - num16;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+24]
								float num22 = 0f * leverTilt;
								double num23 = num17 + num18;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+20]
								float num24 = 0f * leverTilt;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+28]
								float num25 = 0f * leverTilt;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+24]
								double num26 = 0.0 * num13;
								double num27 = num19 + num20;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+24]
								double num28 = 0.0 * num8;
								// not recovered: Unmanaged memory load: [v181 @ X9_v6+28]
								double num29 = 0.0 * num8;
								double num30 = num21 - (double)num22;
								float num31 = num24 + (float)num23;
								double num32 = num28 + num27;
								num15 = num30 - num29;
								num8 = (double)num31 - num26;
								quaternion = (Quaternion)(num32 - (double)num25);
								// not recovered: Unmanaged memory load: [v326 @ X8_v37+20]
								((Transform)0).localRotation = quaternion;
								array = levers;
								obj2++;
								bool flag8 = levers == null;
								object obj10 = !flag8;
								euler = (Vector3)num13;
								if (obj10 == null)
								{
									break;
								}
								continue;
							}
						}
						goto IL_0c8e;
					}
					if ((bool)farTurret)
					{
						if ((object)turret == null)
						{
							break;
						}
						Quaternion localRotation = turret.localRotation;
						if ((object)farTurret == null)
						{
							break;
						}
						farTurret.localRotation = quaternion;
					}
					if ((bool)farGun)
					{
						TankGun tankGun = cannon;
						if ((object)cannon == null || (object)tankGun.cradle == null)
						{
							break;
						}
						Quaternion localRotation2 = tankGun.cradle.localRotation;
						if ((object)farGun == null)
						{
							break;
						}
						farGun.localRotation = quaternion;
						TankGun tankGun2 = cannon;
						if ((object)cannon == null || (object)tankGun2.cradle == null)
						{
							break;
						}
						Vector3 localPosition = tankGun2.cradle.localPosition;
						if ((object)farGun == null)
						{
							break;
						}
						farGun.localPosition = (Vector3)quaternion;
					}
					_0024PqcOFC(_1);
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					float num33 = _0024SlpDvZ / topSpeed;
					double num34 = (double)_0024SlpDvZ - 1.0;
					bool flag9 = num34 < 0.0;
					bool flag10 = num34 == 0.0;
					object obj11 = (double)_0024SlpDvZ ^ 1.0;
					object obj12 = (double)_0024SlpDvZ ^ num34;
					object obj13 = obj11 & obj12;
					bool flag11 = (nint)obj13 < 0;
					bool flag12 = flag9 == flag11;
					object obj14 = !flag10;
					object obj15 = flag12 & obj14;
					object obj16 = ~obj15;
					double num35;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [A1DC98]
						num35 = 0.0;
					}
					else
					{
						num35 = 0.0;
					}
					float num36 = num33 - (float)num35;
					bool flag13 = num36 < 0f;
					bool flag14 = num36 == 0f;
					object obj17 = (double)num33 ^ num35;
					object obj18 = num33 ^ num36;
					object obj19 = obj17 & obj18;
					bool flag15 = (nint)obj19 < 0;
					bool flag16 = flag13 == flag15;
					object obj20 = !flag14;
					object obj21 = flag16 & obj20;
					object obj22 = ~obj21;
					double num37 = ((obj22 != null) ? num35 : ((double)num33));
					bool flag17 = num37 < 0.0;
					double num38 = 0.0;
					if (!flag17)
					{
						bool flag18 = !(num37 > 1.0);
						num38 = num37;
						if (!flag18)
						{
							num38 = 1.0;
						}
					}
					if (~(_0024oyPBkb ? 1u : 0u) == 0)
					{
						float time = Time.time;
						if (!(time < _0024QoXTXy))
						{
							float time2 = Time.time;
							double num41;
							if (num38 < 0.0)
							{
								float num39 = time2;
								// not recovered: Unmanaged memory load: [A1DEA0]
								float num40 = num39 + 0f;
								_0024QoXTXy = num40;
								num41 = 0.0;
							}
							else
							{
								double num42 = num38;
								// not recovered: Unmanaged memory load: [A1D9DC]
								double num43 = num42 * 0.0;
								double num44 = num38 - 1.0;
								bool flag19 = num44 < 0.0;
								bool flag20 = num44 == 0.0;
								object obj23 = num38 ^ 1.0;
								object obj24 = num38 ^ num44;
								object obj25 = obj23 & obj24;
								bool flag21 = (nint)obj25 < 0;
								double num45 = num43;
								// not recovered: Unmanaged memory load: [A1DEA0]
								double num46 = num45 + 0.0;
								bool flag22 = flag19 == flag21;
								object obj26 = !flag20;
								object obj27 = flag22 & obj26;
								object obj28 = ~obj27;
								if (obj28 == null)
								{
									// not recovered: Unmanaged memory load: [A1DD50]
									num46 = 0.0;
								}
								double num47 = num46 + (double)time2;
								_0024QoXTXy = (float)num47;
								bool flag23 = !(num38 > 1.0);
								num41 = num38;
								if (!flag23)
								{
									num41 = 1.0;
								}
							}
							double num48 = num41;
							// not recovered: Unmanaged memory load: [A1DF3C]
							double num49 = num48 * 0.0;
							float num50 = (float)num49;
							// not recovered: Unmanaged memory load: [A1DF3C]
							float _2 = num50 + 0f;
							_0024uaUlGp(1, _2);
						}
					}
					double num51 = num38;
					// not recovered: Unmanaged memory load: [A1E028]
					if (num51 > 0.0)
					{
						float time3 = Time.time;
						if (!(time3 < _0024ahqiDY) && _0024mktgnT(70f))
						{
							float time4 = Time.time;
							float num52 = time4;
							// not recovered: Unmanaged memory load: [A1DD50]
							float num53 = num52 + 0f;
							double num54 = num38;
							// not recovered: Unmanaged memory load: [A1DC98]
							double num55 = num54 * 0.0;
							_0024ahqiDY = num53;
							object obj29 = 4294967293L;
							object obj30 = 0;
							while (true)
							{
								Transform transform = base.transform;
								if ((object)transform == null)
								{
									break;
								}
								object obj31 = obj29 + 2;
								bool flag24 = _0024SlpDvZ < 0f;
								object obj32 = _0024SlpDvZ ^ _0024SlpDvZ;
								object obj33 = _0024SlpDvZ & obj32;
								bool flag25 = (nint)obj33 < 0;
								bool flag26 = flag24 == flag25;
								object obj34 = !flag26;
								object obj35 = ~obj34;
								if (obj35 == null)
								{
								}
								Vector3 vector = (Vector3)(trackHalf * obj31);
								Vector3 vector2 = transform.TransformPoint(vector);
								Transform transform2 = base.transform;
								if ((object)transform2 == null)
								{
									break;
								}
								Vector3 forward = transform2.forward;
								bool flag27 = obj30 == null;
								object obj36 = !flag27;
								if (obj36 == null)
								{
									obj30 = 1;
								}
								double num56 = (double)_0024SlpDvZ * 0.25;
								Vector3 _3 = vector * num56;
								// not recovered: Unmanaged memory load: [A1D994]
								GunFX._0024tzendN(vector, _3, 0f, (float)num55);
								obj29 += 2;
								if ((nint)obj29 < 0)
								{
									continue;
								}
								goto IL_0b97;
							}
							break;
						}
					}
					goto IL_0b97;
					IL_0b97:
					bool flag28 = _0024ootuuA < 0f;
					double num57 = 0.0;
					if (!flag28)
					{
						bool flag29 = !((double)_0024ootuuA > 1.0);
						num57 = _0024ootuuA;
						if (!flag29)
						{
							num57 = 1.0;
						}
					}
					bool flag30 = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
					float _4 = 0f;
					if (!flag30)
					{
						float num58 = _0024ootuuA;
						// not recovered: Unmanaged memory load: [A1DCE0]
						float num59 = num58 * 0f;
						bool flag31 = num59 < 0f;
						double num60 = 0.0;
						if (!flag31)
						{
							bool flag32 = !((double)num59 > 1.0);
							num60 = num59;
							if (!flag32)
							{
								num60 = 1.0;
							}
						}
						double num61 = num60 * -0.75;
						_4 = (float)num61 + 1f;
					}
					double num62 = num57;
					// not recovered: Unmanaged memory load: [A1DFB8]
					double num63 = num62 * 0.0;
					float num64 = (float)num63;
					// not recovered: Unmanaged memory load: [A1DB18]
					float _5 = num64 + 0f;
					_0024iuNxbH(_5, _4, _1);
					_0024dBxbHK(_1);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0c8e;
		IL_0c8e:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000955")]
	[Address(RVA = "0x1B1BCE8", Offset = "0x1B17CE8", Length = "0x19C")]
	public override bool _0024NsQqwM(int _1, Vector3 _2)
	{
		TankGun tankGun = cannon;
		object obj6;
		if ((object)cannon != null)
		{
			bool flag = (byte)(~(tankGun._0024qoQPRs ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj != null || (int)(_0024AiarpR & 0x80000000L) == 0 || (int)(_0024vuhxVH & 0x80000000L) == 0 || !_0024DfRgVX(_1))
			{
				goto IL_0163;
			}
			Transform transform = _0024UFIJfU(_1);
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				MountedGun mountedGun = cannon;
				if ((object)cannon != null)
				{
					// not recovered: Unmanaged memory load: [v68 @ X0_v15 (MountedGun)+1E9]
					if ((nint)0 == 0)
					{
						object obj2 = 424;
					}
					else
					{
						object obj2 = 580;
					}
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [this @ X0 (Tank)+v131 @ X8_v18]
					float num = default;
					bool flag2 = num < 0f;
					object obj3 = !flag2;
					float num2 = num;
					// not recovered: Unmanaged memory load: [this @ X0 (Tank)+v131 @ X8_v18]
					float num3 = num2 - 0f;
					bool flag3 = num3 == 0f;
					object obj4 = ~obj3;
					object obj5 = obj4 | flag3;
					if (obj5 != null)
					{
						if (loaderSeat == _1)
						{
							obj6 = 1;
						}
						else
						{
							Transform transform2 = cannon._0024eTsRbP(_2, num);
							bool flag4 = transform2;
							obj6 = (flag4 ? 1 : 0) ^ 1;
						}
						goto IL_028e;
					}
					goto IL_0163;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_028e:
		return (byte)(obj6 & 1) != 0;
		IL_0163:
		obj6 = 0;
		goto IL_028e;
	}

	[Token(Token = "0x6000956")]
	[Address(RVA = "0x1B1BE84", Offset = "0x1B17E84", Length = "0x1B8")]
	public override bool _0024jlOQYp(int _1, int _2, Vector3 _3)
	{
		object obj2 = default;
		if ((object)this != null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v52 @ X8_v4 (Il2CppClass<Tank>)+2E0] (should have been resolved before IL gen)
			object obj = obj2 & 1;
			if (obj == null)
			{
				goto IL_0269;
			}
			TankGun tankGun = cannon;
			_0024oKMYqZ = _1;
			if ((object)cannon != null)
			{
				if (~(tankGun._0024IxJWDj ? 1u : 0u) == 0)
				{
					_0024vuhxVH = _2;
					tankGun._0024thUcsg = true;
					tankGun._0024Svtduj = tankGun._0024xLFfVg;
					float num2 = cannon._0024BHarYW(_3);
					float num3 = tankGun.leverSwing * tankGun._0024xLFfVg;
					float num4 = num2 - num3;
					tankGun._0024zkvDUh = num4;
					goto IL_0269;
				}
				_0024AiarpR = _2;
				_0024UoweBL = 0f;
				_0024dtNOBV = false;
				_0024LEbjIk = 0f;
				Transform transform = _0024UFIJfU(_1);
				if ((object)transform != null)
				{
					Transform child = transform.GetChild(0);
					if ((object)child != null)
					{
						Quaternion rotation = child.rotation;
						_0024cSXepU = (Quaternion)_3;
						if ((object)shell3D != null)
						{
							GameObject gameObject = shell3D.gameObject;
							if ((object)gameObject != null)
							{
								gameObject.SetActive(value: true);
								_0024FRonDu(_3);
								if ((bool)grabClip)
								{
									AudioClip clip = grabClip;
									// not recovered: Unmanaged memory load: [A1DF48]
									AudioSource.PlayClipAtPoint(clip, _3, 0f);
								}
								goto IL_0269;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0269:
		return (byte)(obj2 & 1) != 0;
	}

	[Token(Token = "0x6000957")]
	[Address(RVA = "0x1B1C074", Offset = "0x1B18074", Length = "0x384")]
	private void _0024FRonDu(Vector3 _1)
	{
		TankGun tankGun = cannon;
		Quaternion rotation = tankGun.cradle.rotation;
		double num = (double)_0024UoweBL * 4.0;
		bool flag = num < 0.0;
		double num2 = 0.0;
		if (!flag)
		{
			bool flag2 = !(num > 1.0);
			num2 = num;
			if (!flag2)
			{
				num2 = 1.0;
			}
		}
		double num3 = num2 + num2;
		double num4 = num2 * 3.0;
		double num5 = num2 * num3;
		double num6 = num2 * num5;
		double num7 = num2 * num4;
		double num8 = num7 - num6;
		double num9 = 1.0 - num8;
		double num10 = num9 * 0.0;
		double num11 = num8 + num10;
		Quaternion a = default;
		Quaternion b = default;
		Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, (float)num11);
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v315 @ X8_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v316 @ X8_v7+48]
		Vector3 vector = (Quaternion)num11 * (Vector3)0;
		TankGun tankGun2 = cannon;
		float num12 = (float)num11 * holdBack;
		object obj4 = default;
		float num13 = (float)obj4 * holdBack;
		object obj5 = default;
		float num14 = (float)obj5 * holdBack;
		float num15 = (float)_1 + num12;
		float num16 = (float)obj4 + num13;
		float num17 = (float)obj5 + num14;
		Vector3 position = tankGun2.breech.position;
		float num18 = num15 - num12;
		float num19 = num16 - num13;
		float num20 = num17 - num14;
		Vector3 forward = tankGun.cradle.forward;
		float num21 = num18 * num12;
		float num22 = num19 * num13;
		float num23 = num21 + num22;
		float num24 = num20 * num14;
		float num25 = (_0024PwXmig = num24 + num23);
		Vector3 forward2 = tankGun.cradle.forward;
		float num26 = num25 * _0024PwXmig;
		float num27 = num24 * _0024PwXmig;
		float num28 = num14 * _0024PwXmig;
		float num29 = num18 - num26;
		float num30 = num19 - num27;
		float num31 = num20 - num28;
		float num32 = num29 * num29;
		float num33 = num30 * num30;
		float num34 = num32 + num33;
		float num35 = num31 * num31;
		float num36 = num35 + num34;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		bool flag4;
		if (~(_0024dtNOBV ? 1u : 0u) == 0)
		{
			float num37 = _0024PwXmig;
			// not recovered: Unmanaged memory load: [A1DA9C]
			if (!(num37 > 0f))
			{
				goto IL_03f9;
			}
			float num38 = breechReach;
			// not recovered: Unmanaged memory load: [A1DAC0]
			float num39 = num38 + 0f;
			float num40 = num36 - num39;
			bool flag3 = num40 < 0f;
			flag4 = flag3;
		}
		else
		{
			float num41 = _0024PwXmig;
			// not recovered: Unmanaged memory load: [A1DD98]
			bool flag5 = !(num41 > 0f);
			flag4 = false;
			if (!flag5)
			{
				bool flag6 = !((double)_0024PwXmig < 0.25);
				flag4 = false;
				if (!flag6)
				{
					if (!(num36 < breechReach))
					{
						goto IL_03f9;
					}
					double num42 = (double)_0024UoweBL - 0.25;
					bool flag7 = num42 < 0.0;
					bool flag8 = num42 == 0.0;
					object obj6 = (double)_0024UoweBL ^ 0.25;
					object obj7 = (double)_0024UoweBL ^ num42;
					object obj8 = obj6 & obj7;
					bool flag9 = (nint)obj8 < 0;
					bool flag10 = flag7 == flag9;
					object obj9 = !flag8;
					bool flag11 = (byte)((flag10 & obj9) ? 1 : 0) != 0;
					flag4 = flag11;
				}
			}
		}
		goto IL_066f;
		IL_066f:
		bool flag12 = !flag4;
		_0024dtNOBV = flag4;
		object obj10 = !flag12;
		object obj11 = ~obj10;
		double num43 = ((obj11 != null) ? 0.0 : 1.0);
		float deltaTime = Time.deltaTime;
		double num44 = num43 - (double)_0024LEbjIk;
		TankGun tankGun3 = cannon;
		float num45 = deltaTime * 10f;
		float num46 = deltaTime * 10f;
		float num47 = 0f - num46;
		bool flag13 = num44 < 0.0;
		object obj12 = num44 ^ num44;
		object obj13 = num44 & obj12;
		bool flag14 = (nint)obj13 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag15 = flag13 == flag14;
		object obj14 = !flag15;
		object obj15 = ~obj14;
		if (obj15 != null)
		{
			num47 = num45;
		}
		bool flag16 = num44 < (double)num45;
		object obj16 = !flag16;
		double num48 = num44 - (double)num45;
		bool flag17 = num48 == 0.0;
		float num49 = _0024LEbjIk + num47;
		object obj17 = !flag17;
		object obj18 = obj16 & obj17;
		object obj19 = ~obj18;
		double num50 = ((obj19 != null) ? num43 : ((double)num49));
		_0024LEbjIk = (float)num50;
		Vector3 position2 = tankGun3.breech.position;
		Vector3 forward3 = tankGun.cradle.forward;
		bool flag18 = _0024LEbjIk < 0f;
		double num51 = 0.0;
		if (!flag18)
		{
			bool flag19 = !((double)_0024LEbjIk > 1.0);
			num51 = _0024LEbjIk;
			if (!flag19)
			{
				num51 = 1.0;
			}
		}
		double num52 = num50 * (double)_0024PwXmig;
		double num53 = num50 + num52;
		double num54 = num53 - (double)num15;
		double num55 = num54 * num51;
		Vector3 position3 = (Vector3)((double)num15 + num55);
		shell3D.SetPositionAndRotation(position3, (Quaternion)num11);
		return;
		IL_03f9:
		flag4 = false;
		goto IL_066f;
	}

	[Token(Token = "0x6000958")]
	[Address(RVA = "0x1B1C3F8", Offset = "0x1B183F8", Length = "0x74")]
	public override bool _0024PImDKY(int _1, int _2, out Vector3 _3)
	{
		object obj3 = default;
		if (_0024vuhxVH == _2)
		{
			Transform transform = _0024MHfGKw(_1);
			if ((object)transform == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Vector3 position = transform.position;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v30 @ X8_v6+98]
			obj3 = 0;
		}
		_3.x = (float)obj3;
		// not recovered: Unmanaged memory load: [v31 @ X8_v7+4]
		_3.y = 0f;
		// not recovered: Unmanaged memory load: [v31 @ X8_v7+8]
		_3.z = 0f;
		object obj4 = _0024vuhxVH - _2;
		return obj4 == null;
	}

	[Token(Token = "0x6000959")]
	[Address(RVA = "0x1B1C46C", Offset = "0x1B1846C", Length = "0x1A4")]
	public override void _0024tHCxUZ(int _1, int _2, Vector3 _3)
	{
		TankGun tankGun = default;
		Vector3 _4 = default;
		if (_0024vuhxVH == _2)
		{
			tankGun = cannon;
			if (~(tankGun._0024thUcsg ? 1u : 0u) == 0)
			{
				if (tankGun._0024rKEeTt(_4))
				{
					tankGun = cannon;
					_0024vuhxVH = -1;
					bool flag = (object)cannon == null;
					object obj = !flag;
					if (obj == null)
					{
						throw new NullReferenceException();
					}
					goto IL_0218;
				}
				return;
			}
		}
		else
		{
			if (_0024AiarpR != _2)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			float num = _0024UoweBL + deltaTime;
			_0024UoweBL = num;
			_0024FRonDu(_4);
			TankGun tankGun2 = cannon;
			bool flag2 = (byte)(~(tankGun2._0024qoQPRs ? 1u : 0u)) != 0;
			object obj2 = !flag2;
			if (obj2 == null && ~(tankGun2._0024IxJWDj ? 1u : 0u) != 0)
			{
				if (~(_0024dtNOBV ? 1u : 0u) != 0)
				{
					return;
				}
				float num2 = _0024PwXmig;
				// not recovered: Unmanaged memory load: [A1D1B0]
				if (!(num2 > 0f))
				{
					return;
				}
			}
			nint num3 = (nint)this;
			// not recovered: Indirect jump: [v221 @ X8_v8 (Il2CppClass<Tank>)+310] (should have been resolved before IL gen)
		}
		_0024vuhxVH = -1;
		goto IL_0218;
		IL_0218:
		if (~(tankGun._0024thUcsg ? 1u : 0u) == 0)
		{
			tankGun._0024RtdQhz();
			// not recovered: Unmanaged memory load: [A1D9F8]
			GunHands._0024HuNPDX(_2, 1f, 0f);
			Vehicles._0024lgsGxK(this, _1, 1);
		}
	}

	[Token(Token = "0x600095A")]
	[Address(RVA = "0x1B1C740", Offset = "0x1B18740", Length = "0x128")]
	public override void _0024RVeAib(int _1)
	{
		if (_0024vuhxVH == _1)
		{
			TankGun tankGun = cannon;
			_0024vuhxVH = -1;
			tankGun._0024thUcsg = false;
		}
		if (_0024AiarpR != _1)
		{
			return;
		}
		_0024AiarpR = -1;
		GameObject gameObject = shell3D.gameObject;
		gameObject.SetActive(value: false);
		if (~(_0024dtNOBV ? 1u : 0u) == 0)
		{
			TankGun tankGun2 = cannon;
			float num = tankGun2.pushDepth;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num2 = num * 0f;
			if (_0024PwXmig > num2 && ~(tankGun2._0024qoQPRs ? 1u : 0u) != 0)
			{
				_0024dtNOBV = false;
				bool flag = (byte)(~(tankGun2._0024IxJWDj ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null)
				{
					tankGun2._0024yyjnpy(_0024PwXmig);
					// not recovered: Unmanaged memory load: [A1D960]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DDC8]
					GunHands._0024HuNPDX(_1, num3, 0f);
					Vehicles._0024lgsGxK(this, _0024oKMYqZ, 100);
				}
				return;
			}
		}
		_0024dtNOBV = false;
	}

	[Token(Token = "0x600095B")]
	[Address(RVA = "0x1B1C8E0", Offset = "0x1B188E0", Length = "0x29C")]
	public Tank()
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5768]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj4 = 0;
		object obj5 = this + 520;
		interiorRange = 9f;
		// not recovered: Unmanaged memory load: [A1D0A0]
		openSeat = 0;
		// not recovered: Unmanaged memory load: [A1F9F0]
		obj5 = 0;
		// not recovered: Unmanaged memory load: [A1E7F0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1FDC0]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1E140]
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [A20E20]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1D6B8]
		shellReach = 0f;
		object obj7 = obj6;
		rockFade = 0.35f;
		// not recovered: Unmanaged memory load: [v76 @ X8_v12+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v13+18]
		_0024MHbEGM = (Vector3)0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v13+20]
		_ = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array = default;
		_0024EuGxUG = array;
		object obj9 = this + 664;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array2 = default;
		_0024RaNAYD = array2;
		object obj10 = this + 672;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool[] array3 = default;
		_0024QjnkUx = array3;
		object obj11 = this + 680;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		int[] array4 = default;
		_0024jnFcxg = array4;
		object obj12 = this + 688;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array5 = default;
		_0024QUIgda = array5;
		object obj13 = this + 696;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array6 = default;
		_0024eTeNwQ = array6;
		object obj14 = this + 704;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		Quaternion[] array7 = default;
		if (array7.Length != 0)
		{
			bool flag = array7.Length == 1;
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj15 = 0;
			object obj16 = obj15;
			// not recovered: Unmanaged memory load: [v186 @ X10_v3+98]
			object obj17 = 0;
			if (!flag)
			{
				object obj18 = obj15;
				object obj19 = this + 712;
				// not recovered: Unmanaged memory load: [v189 @ X8_v18+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [3CDB8A0]
				object obj21 = 0;
				_0024zPOUWP = array7;
				// not recovered: Method not found @1833880
				_0024AiarpR = -1;
				_0024vuhxVH = -1;
				List<System.__Canon> list = new List<System.__Canon>();
				object obj22 = this + 808;
				_0024VVjcDb = (List<AudioLowPassFilter>)(object)list;
				// not recovered: Method not found @1833880
				base._002Ector();
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600095C")]
	[Address(RVA = "0x1B1CC50", Offset = "0x1B18C50", Length = "0x74")]
	static Tank()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB7C0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
		object obj4 = 0;
		object obj5 = default;
		obj4 = obj5;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
	}
}
