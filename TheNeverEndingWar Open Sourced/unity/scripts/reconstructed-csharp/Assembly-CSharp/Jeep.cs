using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000144")]
public class Jeep : Vehicle
{
	[Token(Token = "0x4000B15")]
	[FieldOffset(Offset = "0x140")]
	public Transform[] wheels;

	[Token(Token = "0x4000B16")]
	[FieldOffset(Offset = "0x148")]
	public Transform steeringWheel;

	[Token(Token = "0x4000B17")]
	[FieldOffset(Offset = "0x150")]
	public float wheelRadius;

	[Token(Token = "0x4000B18")]
	[FieldOffset(Offset = "0x154")]
	public float rimRadius;

	[Token(Token = "0x4000B19")]
	[FieldOffset(Offset = "0x158")]
	public float topSpeed;

	[Token(Token = "0x4000B1A")]
	[FieldOffset(Offset = "0x15C")]
	public float reverseSpeed;

	[Token(Token = "0x4000B1B")]
	[FieldOffset(Offset = "0x160")]
	public float pull;

	[Token(Token = "0x4000B1C")]
	[FieldOffset(Offset = "0x164")]
	public float brakes;

	[Token(Token = "0x4000B1D")]
	[FieldOffset(Offset = "0x168")]
	public float turnSlow;

	[Token(Token = "0x4000B1E")]
	[FieldOffset(Offset = "0x16C")]
	public float turnFast;

	[Token(Token = "0x4000B1F")]
	[FieldOffset(Offset = "0x170")]
	public float fullWheel;

	[Token(Token = "0x4000B20")]
	[FieldOffset(Offset = "0x174")]
	public float gripReach;

	[Token(Token = "0x4000B21")]
	[FieldOffset(Offset = "0x178")]
	public float weight;

	[Token(Token = "0x4000B22")]
	[FieldOffset(Offset = "0x180")]
	public Handling handling;

	[Token(Token = "0x4000B23")]
	[FieldOffset(Offset = "0x188")]
	public float spring;

	[Token(Token = "0x4000B24")]
	[FieldOffset(Offset = "0x18C")]
	public float damping;

	[Token(Token = "0x4000B25")]
	[FieldOffset(Offset = "0x190")]
	public float bodyRoll;

	[Token(Token = "0x4000B26")]
	[FieldOffset(Offset = "0x194")]
	public float bodyPitch;

	[Token(Token = "0x4000B27")]
	[FieldOffset(Offset = "0x198")]
	private float _0024xIrZIF;

	[Token(Token = "0x4000B28")]
	[FieldOffset(Offset = "0x19C")]
	private float _0024SGlBnl;

	[Token(Token = "0x4000B29")]
	[FieldOffset(Offset = "0x1A0")]
	private float _0024sOcJtS;

	[Token(Token = "0x4000B2A")]
	[FieldOffset(Offset = "0x1A4")]
	private Vector2 _0024uXDFAf;

	[Token(Token = "0x4000B2B")]
	[FieldOffset(Offset = "0x1AC")]
	private Vector2 _0024gWysSe;

	[Token(Token = "0x4000B2C")]
	[FieldOffset(Offset = "0x1B4")]
	private float _0024XqXfhj;

	[Token(Token = "0x4000B2D")]
	[FieldOffset(Offset = "0x1B8")]
	private float _0024NVqBtl;

	[Token(Token = "0x4000B2E")]
	[FieldOffset(Offset = "0x1BC")]
	private float _0024QcpTRr;

	[Token(Token = "0x4000B2F")]
	[FieldOffset(Offset = "0x1C0")]
	private Vector3 _0024peCufV;

	[Token(Token = "0x4000B30")]
	[FieldOffset(Offset = "0x1D0")]
	private Vector3[] _0024UUIwbK;

	[Token(Token = "0x4000B31")]
	[FieldOffset(Offset = "0x1D8")]
	private Quaternion _0024hOfPAS;

	[Token(Token = "0x4000B32")]
	[FieldOffset(Offset = "0x1E8")]
	private readonly float[] _0024rdPGhV;

	[Token(Token = "0x4000B33")]
	[FieldOffset(Offset = "0x1F0")]
	private readonly float[] _0024yaIubz;

	[Token(Token = "0x4000B34")]
	[FieldOffset(Offset = "0x1F8")]
	private readonly float[] _0024QmioTd;

	[Token(Token = "0x4000B35")]
	[FieldOffset(Offset = "0x200")]
	private readonly bool[] _0024PCtzcZ;

	[Token(Token = "0x4000B36")]
	[FieldOffset(Offset = "0x208")]
	private readonly Vector3[] _0024ymEqkV;

	[Token(Token = "0x4000B37")]
	[FieldOffset(Offset = "0x210")]
	private readonly Quaternion[] _0024AcgqmM;

	[Token(Token = "0x4000B38")]
	[FieldOffset(Offset = "0x218")]
	private float _0024gECCLF;

	[Token(Token = "0x4000B39")]
	[FieldOffset(Offset = "0x21C")]
	private float _0024epadHu;

	[Token(Token = "0x4000B3A")]
	[FieldOffset(Offset = "0x220")]
	private float _0024FXoORy;

	[Token(Token = "0x4000B3B")]
	private static readonly Vector3[] _0024hnvwHn;

	[Token(Token = "0x17000126")]
	public new float _0024ZMneaX
	{
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x1B0F03C", Offset = "0x1B0B03C", Length = "0x8")]
		get
		{
			return _0024xIrZIF;
		}
	}

	[Token(Token = "0x17000127")]
	public override string _0024TuhcKq
	{
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x1B0F044", Offset = "0x1B0B044", Length = "0x40")]
		get
		{
			// not recovered: Unmanaged memory load: [3CDB758]
			return (string)0;
		}
	}

	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x1B0F084", Offset = "0x1B0B084", Length = "0x224")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		object obj = this + 472;
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		if ((object)steeringWheel != null)
		{
			Transform parent = steeringWheel.parent;
			if ((object)parent != null)
			{
				Vector3 vector = parent.InverseTransformPoint(_1);
				if ((object)steeringWheel != null)
				{
					Vector3 localPosition = steeringWheel.localPosition;
					Vector3 vector2 = _1 - _1;
					Vector3 vector3 = (Quaternion)obj * vector2;
					object obj2 = obj * obj;
					object obj4 = default;
					object obj3 = obj4 * obj4;
					object obj5 = obj2 + obj3;
					// not recovered: Unmanaged memory load: [A1DF14]
					object obj9;
					if ((nint)obj5 < 0)
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v223 @ X8_v19+98]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v224 @ X8_v20+3C]
						obj9 = 0;
					}
					else
					{
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DF14]
						nint num = 0;
						// not recovered: Unmanaged memory load: [A1DF8C]
						if (num > 0)
						{
							// not recovered: Unmanaged memory load: [A1DF14]
							obj9 = obj / 0;
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj10 = 0;
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [v279 @ X8_v14+98]
							object obj12 = 0;
							obj9 = obj12;
						}
					}
					if ((object)steeringWheel != null)
					{
						Transform parent2 = steeringWheel.parent;
						if ((object)steeringWheel != null)
						{
							Vector3 localPosition2 = steeringWheel.localPosition;
							Vector3 vector4 = (Vector3)(obj9 * rimRadius);
							Vector3 vector5 = _0024hOfPAS * vector4;
							if ((object)parent2 != null)
							{
								// not recovered: Unmanaged memory load: [A1DF14]
								Vector3 position = (Vector3)(0 + _0024hOfPAS);
								return parent2.TransformPoint(position);
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x60008E7")]
	[Address(RVA = "0x1B0F2A8", Offset = "0x1B0B2A8", Length = "0x110")]
	protected override void Awake()
	{
		// not recovered: Unmanaged memory load: [3F8FF9E]
		Transform[] array = (Transform[])0;
		bool flag = (object)this == null;
		object obj = 66646016;
		if (!flag)
		{
			base.Awake();
			array = wheels;
			bool flag2 = wheels == null;
			obj = 66646016;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4930]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				IntPtr intPtr = default;
				_0024UUIwbK = (Vector3[])(nint)intPtr;
				object obj3 = this + 464;
				// not recovered: Method not found @1833880
				array = wheels;
				bool flag3 = wheels == null;
				obj = 66646016;
				if (!flag3)
				{
					Vector3[] array3 = default;
					Vector3[] array2 = array3;
					object obj4 = 0;
					Transform[] array4 = wheels;
					object obj5 = 0;
					Quaternion quaternion = default;
					while (true)
					{
						obj2 = array4.Length;
						bool flag4 = (nint)obj5 < array4.Length;
						object obj6 = !flag4;
						bool flag5 = (nint)obj5 >= array4.Length;
						array3 = array2;
						object obj7 = obj4;
						array = array4;
						obj = obj5;
						if (!flag5)
						{
							bool flag6 = (nint)obj5 < array4.Length;
							obj6 = !flag6;
							if (obj6 == null)
							{
								array = (Transform[])(object)((object)array4 + obj5);
								bool flag7 = (object)array[0] == null;
								array3 = array2;
								obj7 = obj4;
								obj = obj5;
								if (flag7)
								{
									break;
								}
								array3 = _0024UUIwbK;
								Vector3 localPosition = array[0].localPosition;
								bool flag8 = _0024UUIwbK == null;
								obj7 = obj4;
								obj = obj5;
								if (flag8)
								{
									break;
								}
								obj = obj5 + 1;
								obj2 = obj - 1;
								bool flag9 = (nint)obj2 < array3.Length;
								obj6 = !flag9;
								if (obj6 == null)
								{
									object obj8 = (object)_0024UUIwbK + obj4;
									obj7 = obj4 + 12;
									array = wheels;
									bool flag10 = wheels == null;
									object obj9 = !flag10;
									array2 = _0024UUIwbK;
									obj4 = obj7;
									array4 = wheels;
									obj5 = obj;
									if (obj9 == null)
									{
										break;
									}
									continue;
								}
							}
							throw new IndexOutOfRangeException();
						}
						if ((object)steeringWheel == null)
						{
							break;
						}
						Quaternion localRotation = steeringWheel.localRotation;
						_0024hOfPAS = quaternion;
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x1B0F3B8", Offset = "0x1B0B3B8", Length = "0x124")]
	protected override void _0024PaBRSF()
	{
		Transform transform = base.transform;
		Vector3 eulerAngles = transform.eulerAngles;
		float num = default;
		_0024SGlBnl = num;
		Transform transform2 = base.transform;
		Vector3 up = transform2.up;
		Handling handling = this.handling;
		Vector3 vector = default;
		_0024peCufV = vector;
		handling.forward = 0f;
		handling.turn = 0f;
		handling.lean = 0f;
		Handling handling2 = this.handling;
		Transform transform3 = base.transform;
		Vector3 forward = transform3.forward;
		object obj = base._0024ihHDYM * vector;
		// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+E0]
		float num2 = 0f * num;
		float num3 = (float)obj + num2;
		// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+E4]
		object obj3 = default;
		object obj2 = 0 * obj3;
		float num4 = (handling2.forward = (_0024xIrZIF = (float)obj2 + num3));
		Handling handling3 = this.handling;
		Transform transform4 = base.transform;
		Vector3 right = transform4.right;
		float num5 = (float)base._0024ihHDYM * num4;
		// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+E0]
		object obj4 = 0 * obj2;
		// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+E4]
		object obj5 = 0 * obj3;
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj6 = 0;
		object obj7 = obj6;
		float num6 = num5 + (float)obj4;
		float side = (float)obj5 + num6;
		handling3.side = side;
		_0024sOcJtS = 0f;
		// not recovered: Unmanaged memory load: [v112 @ X8_v5+98]
		object obj8 = 0;
		object obj9 = this + 420;
		obj9 = obj8;
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x1B0F4DC", Offset = "0x1B0B4DC", Length = "0x84")]
	protected override void _0024HBjpFK()
	{
		Handling handling = this.handling;
		_0024xIrZIF = 0f;
		if (this.handling != null)
		{
			// not recovered: Unmanaged memory load: [3CD5B30]
			object obj = 0;
			handling.forward = 0f;
			handling.turn = 0f;
			handling.lean = 0f;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v8 @ X10_v5+98]
			object obj3 = 0;
			object obj4 = this + 420;
			_0024XqXfhj = 0f;
			_0024QcpTRr = 0f;
			obj4 = obj3;
			object obj5 = 0;
			object obj6 = 1;
			while (true)
			{
				bool[] array = _0024PCtzcZ;
				if (_0024PCtzcZ == null)
				{
					break;
				}
				bool flag = (nint)obj5 < array.Length;
				object obj7 = !flag;
				if (obj7 == null)
				{
					object obj8 = (object)_0024PCtzcZ + obj5;
					_ = 0;
					object obj9 = obj6 & 1;
					bool flag2 = obj9 == null;
					object obj10 = !flag2;
					obj5 = 1;
					obj6 = 0;
					if (obj10 == null)
					{
						return;
					}
					continue;
				}
				goto IL_015b;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_015b;
		IL_015b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0x1B0F560", Offset = "0x1B0B560", Length = "0xC4")]
	private float _0024qXKWUg(Vector3 _1)
	{
		bool flag = (object)steeringWheel == null;
		float num = (float)_1;
		if (!flag)
		{
			Transform parent = steeringWheel.parent;
			bool flag2 = (object)parent == null;
			num = (float)_1;
			if (!flag2)
			{
				Vector3 vector = parent.InverseTransformPoint(_1);
				bool flag3 = (object)steeringWheel == null;
				num = (float)_1;
				if (!flag3)
				{
					Vector3 localPosition = steeringWheel.localPosition;
					object obj = this + 472;
					Vector3 vector2 = _1 - _1;
					object obj3 = default;
					object obj2 = obj3 - obj3;
					object obj5 = default;
					object obj4 = obj5 - obj5;
					Quaternion rotation = default;
					Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
					Vector3 vector3 = (Quaternion)obj * vector2;
					// not recovered: Method not found @3AE3E50
					float num2 = (float)obj;
					// not recovered: Unmanaged memory load: [A1DB54]
					return num2 * 0f;
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60008EB")]
	[Address(RVA = "0x1B0F624", Offset = "0x1B0B624", Length = "0x428")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		object obj = this + 472;
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		bool result;
		if ((object)steeringWheel != null)
		{
			Transform parent = steeringWheel.parent;
			if ((object)parent != null)
			{
				Vector3 vector = parent.InverseTransformPoint(_2);
				if ((object)steeringWheel != null)
				{
					Vector3 localPosition = steeringWheel.localPosition;
					Vector3 vector2 = _2 - _2;
					Vector3 vector3 = (Quaternion)obj * vector2;
					object obj2 = obj * obj;
					object obj4 = default;
					object obj3 = obj4 * obj4;
					object obj5 = obj2 + obj3;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
					float num = rimRadius - gripReach;
					bool flag = num < 0f;
					bool flag2 = num == 0f;
					object obj6 = rimRadius ^ gripReach;
					object obj7 = rimRadius ^ num;
					object obj8 = obj6 & obj7;
					bool flag3 = (nint)obj8 < 0;
					bool flag4 = flag == flag3;
					object obj9 = !flag4;
					result = (byte)((obj9 | flag2) ? 1 : 0) != 0;
					if (rimRadius > gripReach)
					{
						goto IL_0848;
					}
					bool[] array = _0024PCtzcZ;
					if (_0024PCtzcZ != null)
					{
						bool flag5 = array.Length < _1;
						object obj10 = !flag5;
						object obj11 = array.Length - _1;
						bool flag6 = obj11 == null;
						object obj12 = ~obj10;
						object obj13 = obj12 | flag6;
						if (obj13 != null)
						{
							goto IL_0835;
						}
						object obj14 = _0024PCtzcZ + _1;
						_ = 1;
						float[] array2 = _0024QmioTd;
						float num2 = _0024qXKWUg(_2);
						if (_0024QmioTd != null)
						{
							bool flag7 = array2.Length < _1;
							object obj15 = !flag7;
							object obj16 = array2.Length - _1;
							bool flag8 = obj16 == null;
							object obj17 = ~obj15;
							object obj18 = obj17 | flag8;
							if (obj18 != null)
							{
								goto IL_0835;
							}
							object obj19 = _0024QmioTd + _1;
							// not recovered: Unmanaged memory load: [A1DF14]
							object obj23;
							object obj24 = default;
							if ((nint)obj5 < 0)
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj20 = 0;
								object obj21 = obj20;
								// not recovered: Unmanaged memory load: [v536 @ X8_v29+98]
								object obj22 = 0;
								// not recovered: Unmanaged memory load: [v537 @ X8_v30+18]
								obj23 = 0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [A1DF8C]
								num2 = 0f;
								// not recovered: Unmanaged memory load: [A1DF8C]
								if ((nint)obj3 > 0)
								{
									obj23 = obj / obj3;
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									obj24 = obj3;
									num2 = 0f;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD4870]
									object obj25 = 0;
									object obj26 = obj25;
									// not recovered: Unmanaged memory load: [v588 @ X8_v24+98]
									object obj27 = 0;
									obj23 = obj27;
									obj24 = obj3;
								}
							}
							if ((object)steeringWheel != null)
							{
								Vector3[] array3 = _0024ymEqkV;
								Quaternion localRotation = steeringWheel.localRotation;
								Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
								// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
								// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
								// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
								// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								object obj28 = obj24 * _3;
								// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
								// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
								object obj29 = obj24 * obj;
								object obj30 = obj24 + obj28;
								// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
								float num3 = (float)obj30 + num2;
								Vector3 vector4 = (Vector3)(obj23 * rimRadius);
								float num4 = num3 - (float)obj29;
								Quaternion quaternion3 = default;
								Vector3 vector5 = quaternion3 * vector4;
								if (_0024ymEqkV != null)
								{
									bool flag9 = array3.Length < _1;
									object obj31 = !flag9;
									object obj32 = array3.Length - _1;
									bool flag10 = obj32 == null;
									object obj33 = ~obj31;
									object obj34 = obj33 | flag10;
									if (obj34 != null)
									{
										goto IL_0835;
									}
									object obj35 = _1 * 12;
									object obj36 = (object)_0024ymEqkV + obj35;
									if ((object)steeringWheel != null)
									{
										Quaternion[] array4 = _0024AcgqmM;
										Quaternion rotation2 = steeringWheel.rotation;
										Quaternion quaternion4 = Quaternion.Internal_Inverse(in rotation);
										if (_0024AcgqmM != null)
										{
											bool flag11 = array4.Length < _1;
											object obj37 = !flag11;
											object obj38 = array4.Length - _1;
											bool flag12 = obj38 == null;
											object obj39 = ~obj37;
											object obj40 = obj39 | flag12;
											if (obj40 != null)
											{
												goto IL_0835;
											}
											object obj41 = _0024AcgqmM + _1;
											object obj43 = default;
											object obj42 = _3 * obj43;
											object obj45 = default;
											object obj44 = obj45 * quaternion3;
											object obj47 = default;
											object obj46 = obj47 * obj43;
											object obj48 = obj45 * quaternion3;
											object obj50 = default;
											object obj49 = obj50 * obj43;
											float num5 = (float)obj45 * num4;
											object obj51 = obj45 * obj43;
											object obj52 = _3 * quaternion3;
											object obj53 = obj42 + obj44;
											object obj54 = obj50 * quaternion3;
											object obj55 = obj46 + obj48;
											float num6 = (float)_3 * num4;
											float num7 = (float)obj49 + num5;
											object obj56 = obj47 * quaternion3;
											object obj57 = obj50 * quaternion3;
											object obj58 = obj51 - obj52;
											object obj59 = obj47 * quaternion3;
											object obj60 = _3 * quaternion3;
											object obj61 = obj54 + obj53;
											float num8 = (float)obj47 * num4;
											float num9 = (float)obj50 * num4;
											float num10 = num6 + (float)obj55;
											float num11 = (float)obj56 + num7;
											object obj62 = obj58 - obj59;
											float num12 = (float)obj61 - num8;
											float num13 = num10 - (float)obj57;
											float num14 = num11 - (float)obj60;
											float num15 = (float)obj62 - num9;
											goto IL_0848;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0835;
		IL_0848:
		return result;
		IL_0835:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x1B0FA4C", Offset = "0x1B0BA4C", Length = "0x13C")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
		bool[] array = _0024PCtzcZ;
		bool flag = array.Length < _1;
		object obj = !flag;
		object obj2 = array.Length - _1;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		float num;
		double num2;
		float[] array3;
		float num7;
		if (obj4 == null)
		{
			object obj5 = array + _1;
			// not recovered: Unmanaged memory load: [v122 @ X8_v4+20]
			if ((nint)0 == 0)
			{
				return;
			}
			num = _0024qXKWUg(_2);
			bool[] array2 = _0024PCtzcZ;
			if (array2.Length != 0)
			{
				if (~(array2[0] ? 1u : 0u) == 0)
				{
					if (array2.Length == 1)
					{
						goto IL_0305;
					}
					num2 = (array2[1] ? 0.5 : 1.0);
				}
				else
				{
					num2 = 1.0;
				}
				array3 = _0024QmioTd;
				bool flag3 = array3.Length < _1;
				object obj6 = !flag3;
				object obj7 = array3.Length - _1;
				bool flag4 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag4;
				if (obj9 == null)
				{
					object obj10 = array3 + _1;
					object obj11 = obj10 + 32;
					float num3 = num - (float)obj11;
					float num4 = num3 / 1.13587E+09f;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					float num5 = num4 * 1.13587E+09f;
					float num6 = num3 - num5;
					bool flag5 = num6 < 0f;
					num7 = 0f;
					if (!flag5)
					{
						bool flag6 = num6 > 1.13587E+09f;
						float num8 = 1.13587E+09f;
						if (!flag6)
						{
							bool flag7 = !(num6 > 1.1274813E+09f);
							num8 = num6;
							num7 = num6;
							if (flag7)
							{
								goto IL_0320;
							}
						}
						num7 = num8 + 3.2833536E+09f;
					}
					goto IL_0320;
				}
			}
		}
		goto IL_0305;
		IL_0320:
		double num9 = num2 * (double)num7;
		double num10 = (double)_0024XqXfhj + num9;
		double num11 = 0f - fullWheel;
		if (!(num10 < num11))
		{
			bool flag8 = !(num10 > (double)fullWheel);
			num11 = num10;
			if (!flag8)
			{
				num11 = fullWheel;
			}
		}
		_0024XqXfhj = (float)num11;
		bool flag9 = array3.Length < _1;
		object obj12 = !flag9;
		object obj13 = array3.Length - _1;
		bool flag10 = obj13 == null;
		object obj14 = ~obj12;
		object obj15 = obj14 | flag10;
		if (obj15 == null)
		{
			object obj11 = num;
			return;
		}
		goto IL_0305;
		IL_0305:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60008ED")]
	[Address(RVA = "0x1B0FB88", Offset = "0x1B0BB88", Length = "0x30")]
	public override void _0024UKjRdG(int _1)
	{
		bool[] array = _0024PCtzcZ;
		if (_0024PCtzcZ != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 == null)
			{
				object obj5 = _0024PCtzcZ + _1;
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

	[Token(Token = "0x60008EE")]
	[Address(RVA = "0x1B0FBB8", Offset = "0x1B0BBB8", Length = "0x114")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		Vector3[] array = _0024ymEqkV;
		if (_0024ymEqkV != null)
		{
			bool flag = array.Length < _1;
			object obj = !flag;
			object obj2 = array.Length - _1;
			bool flag2 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag2;
			if (obj4 != null)
			{
				goto IL_02f1;
			}
			if ((object)steeringWheel != null)
			{
				object obj5 = _1 * 12;
				object obj6 = (object)_0024ymEqkV + obj5;
				Transform transform = steeringWheel;
				// not recovered: Unmanaged memory load: [v80 @ X8_v4+20]
				Vector3 vector = transform.TransformPoint((Vector3)0);
				// not recovered: Unmanaged memory load: [v80 @ X8_v4+20]
				_2.x = 0f;
				// not recovered: Unmanaged memory load: [v80 @ X8_v4+24]
				_2.y = 0f;
				// not recovered: Unmanaged memory load: [v80 @ X8_v4+28]
				_2.z = 0f;
				if ((object)steeringWheel != null)
				{
					Quaternion rotation = steeringWheel.rotation;
					Quaternion[] array2 = _0024AcgqmM;
					if (_0024AcgqmM != null)
					{
						bool flag3 = array2.Length < _1;
						object obj7 = !flag3;
						object obj8 = array2.Length - _1;
						bool flag4 = obj8 == null;
						object obj9 = ~obj7;
						object obj10 = obj9 | flag4;
						if (obj10 == null)
						{
							object obj11 = _0024AcgqmM + _1;
							// not recovered: Unmanaged memory load: [v195 @ X8_v6+20]
							object obj13 = default;
							object obj12 = 0 * obj13;
							// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
							// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							// not recovered: Unmanaged memory load: [v195 @ X8_v6+20]
							object obj15 = default;
							object obj14 = obj15 * 0;
							// not recovered: Unmanaged memory load: [v80 @ X8_v4+20]
							float num = 0f;
							// not recovered: Unmanaged memory load: [v80 @ X8_v4+28]
							float num2 = num * 0f;
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							float num3 = (float)obj12 + num2;
							float num4 = (float)obj12 - num2;
							// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
							// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
							float num5 = num4 - (float)obj14;
							// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
							float num6 = num3;
							// not recovered: Unmanaged memory load: [v80 @ X8_v4+28]
							float num7 = num6 + 0f;
							// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
							float x = num7 - num5;
							_3.x = x;
							return;
						}
						goto IL_02f1;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02f1;
		IL_02f1:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60008EF")]
	[Address(RVA = "0x1B0FCCC", Offset = "0x1B0BCCC", Length = "0x1030")]
	public override void _0024rNtmZz(float _1, bool _2)
	{
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		bool flag = !_2;
		float _3 = 0f;
		float num = 0f;
		if (!flag)
		{
			float num2 = Vehicles._0024ZkpfdI(1);
			float num3 = Vehicles._0024ZkpfdI(0);
			_3 = num3;
			num = num2;
		}
		bool[] array = _0024PCtzcZ;
		float num4 = num - _0024QcpTRr;
		float num6 = default;
		double num5 = (double)num6 * 3.0;
		double num7 = (double)num6 * 3.0;
		double num8 = 0.0 - num7;
		bool flag2 = num4 < 0f;
		object obj = num4 ^ num4;
		object obj2 = num4 & obj;
		bool flag3 = (nint)obj2 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag4 = flag2 == flag3;
		object obj3 = !flag4;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num8 = num5;
		}
		bool flag5 = (double)num4 < num5;
		object obj5 = !flag5;
		float num9 = num4 - (float)num5;
		bool flag6 = num9 == 0f;
		double num10 = (double)_0024QcpTRr + num8;
		object obj6 = !flag6;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		float num11 = (_0024QcpTRr = ((obj8 != null) ? num : ((float)num10)));
		if (_0024PCtzcZ != null)
		{
			bool flag7 = (byte)(~(array[0] ? 1u : 0u)) != 0;
			object obj9 = !flag7;
			if (obj9 == null)
			{
				bool flag8 = (byte)(~(array[1] ? 1u : 0u)) != 0;
				object obj10 = !flag8;
				if (obj10 == null)
				{
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					double num12 = (double)_0024xIrZIF * 30.0;
					double num13 = num12 + 30.0;
					double num14 = num13 - 1132593152.0;
					bool flag9 = num14 < 0.0;
					bool flag10 = num14 == 0.0;
					object obj11 = num13 ^ 0x43820000;
					object obj12 = num13 ^ num14;
					object obj13 = obj11 & obj12;
					bool flag11 = (nint)obj13 < 0;
					bool flag12 = flag9 == flag11;
					object obj14 = !flag10;
					object obj15 = flag12 & obj14;
					object obj16 = ~obj15;
					if (obj16 == null)
					{
						num13 = 1132593152.0;
					}
					num8 = 0.0 - (double)_0024XqXfhj;
					double num15 = (double)num6 * num13;
					double num16 = (double)num6 * num13;
					double num17 = 0.0 - num16;
					bool flag13 = num8 < 0.0;
					object obj17 = num8 ^ num8;
					object obj18 = num8 & obj17;
					bool flag14 = (nint)obj18 < 0;
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					bool flag15 = flag13 == flag14;
					object obj19 = !flag15;
					object obj20 = ~obj19;
					if (obj20 != null)
					{
						num17 = num15;
					}
					bool flag16 = num8 < num15;
					object obj21 = !flag16;
					double num18 = num8 - num15;
					bool flag17 = num18 == 0.0;
					double num19 = (double)_0024XqXfhj + num17;
					object obj22 = !flag17;
					object obj23 = obj21 & obj22;
					object obj24 = ~obj23;
					num11 = (_0024XqXfhj = ((obj24 != null) ? 0f : ((float)num19)));
					num4 = 0f;
				}
			}
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Quaternion rotation = transform2.rotation;
					double num20 = num8 + -1.5;
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj25 = 0;
					object obj26 = 8;
					object obj27 = 0;
					float num21 = 0f;
					object obj28 = 0;
					Vector3 b = default;
					Vector3 a = default;
					object obj125 = default;
					float num101 = default;
					float num102 = default;
					double num103 = default;
					object obj135 = default;
					float _14 = default;
					Vector3 _15 = default;
					object obj159 = default;
					object obj161 = default;
					object obj165 = default;
					while (true)
					{
						Vector3[] array2 = _0024UUIwbK;
						if (_0024UUIwbK == null)
						{
							break;
						}
						object obj29 = obj26 - 8;
						bool flag18 = (nint)obj29 < array2.Length;
						object obj30 = !flag18;
						double num26;
						bool flag29;
						object obj64;
						object obj65;
						float num40;
						if (obj30 == null)
						{
							object obj31 = (object)_0024UUIwbK + obj27;
							float num22 = num11;
							// not recovered: Unmanaged memory load: [v1095 @ X8_v11+20]
							Vector3 vector = (Quaternion)num22 * (Vector3)0;
							object obj32 = obj25;
							float num23 = num11 + num11;
							// not recovered: Unmanaged memory load: [v1103 @ X8_v12+98]
							object obj33 = 0;
							// not recovered: Unmanaged memory load: [v1108 @ X8_v13+18]
							nint num24 = 0;
							// not recovered: Unmanaged memory load: [A1D998]
							object obj34 = num24 * 0;
							Vector3 _4 = (Vector3)(num23 + obj34);
							// not recovered: Unmanaged memory load: [v1108 @ X8_v13+24]
							bool flag19 = _0024EntUVk(_4, (Vector3)0, 4f, out var _);
							float[] array3 = _0024rdPGhV;
							if (flag19)
							{
								if (_0024rdPGhV == null)
								{
									break;
								}
								bool flag20 = (nint)obj29 < array3.Length;
								object obj35 = !flag20;
								if (obj35 != null)
								{
									goto IL_19d2;
								}
								obj28++;
							}
							else
							{
								if (_0024rdPGhV == null)
								{
									break;
								}
								bool flag21 = (nint)obj29 < array3.Length;
								object obj36 = !flag21;
								if (obj36 != null)
								{
									goto IL_19d2;
								}
							}
							float[] array4 = _0024rdPGhV;
							if (_0024rdPGhV == null)
							{
								break;
							}
							bool flag22 = (nint)obj29 < array4.Length;
							object obj37 = !flag22;
							if (obj37 == null)
							{
								obj26++;
								obj27 += 12;
								float num25 = num21;
								// not recovered: Unmanaged memory load: [v710 @ X8_v15 (System.Single[])+v322 @ X23_v4*4]
								num21 = num25 + 0f;
								if ((nint)obj26 != 12)
								{
									continue;
								}
								num26 = (double)num21 * 0.25;
								double num27 = num26;
								// not recovered: Unmanaged memory load: [A1D9F8]
								double num28 = num27 + 0.0;
								bool flag23 = num8 < num28;
								object obj38 = !flag23;
								double num29 = num8 - num28;
								bool flag24 = num29 == 0.0;
								object obj39 = ~obj38;
								object obj40 = obj39 | flag24;
								object obj41 = ~obj40;
								bool flag25;
								bool flag26;
								bool flag27;
								if (obj41 == null)
								{
									object obj42 = obj28 - 1;
									flag25 = (nint)obj42 < 0;
									flag26 = obj42 == null;
									object obj43 = obj28 ^ 1;
									object obj44 = obj28 ^ obj42;
									object obj45 = obj43 & obj44;
									flag27 = (nint)obj45 < 0;
								}
								else
								{
									flag27 = false;
									flag26 = true;
									flag25 = false;
								}
								bool flag28 = flag25 == flag27;
								object obj46 = !flag26;
								flag29 = (byte)((flag28 & obj46) ? 1 : 0) != 0;
								if (flag29)
								{
									// not recovered: Unmanaged memory load: [3CDB760]
									object obj47 = 0;
									object obj48 = obj47;
									// not recovered: Unmanaged memory load: [v1198 @ X0_v79+98]
									object obj49 = 0;
									object obj50 = obj49;
									object obj51 = obj49 + 32;
									object obj52 = 0;
									object obj53 = 0;
									while (true)
									{
										Vector3[] array5 = _0024UUIwbK;
										if (_0024UUIwbK == null)
										{
											break;
										}
										bool flag30 = (nint)obj53 < array5.Length;
										object obj54 = !flag30;
										if (obj54 == null)
										{
											object obj55 = (object)_0024UUIwbK + obj52;
											float num30 = num11;
											// not recovered: Unmanaged memory load: [v1244 @ X8_v73+20]
											Vector3 vector2 = (Quaternion)num30 * (Vector3)0;
											float[] array6 = _0024rdPGhV;
											if (_0024rdPGhV == null)
											{
												break;
											}
											bool flag31 = (nint)obj53 < array6.Length;
											object obj56 = !flag31;
											if (obj56 == null)
											{
												if (obj49 == null)
												{
													break;
												}
												object obj57 = obj53;
												// not recovered: Unmanaged memory load: [v319 @ X24_v10+18]
												bool flag32 = (nint)obj57 < 0;
												object obj58 = !flag32;
												if (obj58 == null)
												{
													object obj59 = (object)_0024rdPGhV + obj53;
													obj53++;
													object obj60 = obj51 + obj52;
													obj52 += 12;
													obj60 = num11;
													// not recovered: Unmanaged memory load: [v1226 @ X8_v75+20]
													_ = 0;
													if ((nint)obj53 != 4)
													{
														continue;
													}
													goto IL_072c;
												}
											}
										}
										goto IL_19d2;
									}
									break;
								}
								object obj61 = obj25;
								float num31 = num6;
								// not recovered: Unmanaged memory load: [A1DDF8]
								float num32 = num31 * 0f;
								float num33 = _0024sOcJtS + num32;
								float num34 = num6 * num33;
								_0024sOcJtS = num33;
								float num35 = num6;
								// not recovered: Unmanaged memory load: [A1DA04]
								float num36 = num35 * 0f;
								// not recovered: Unmanaged memory load: [v1185 @ X9_v15+98]
								object obj62 = 0;
								double num37 = num8 + (double)num34;
								// not recovered: Method not found @3AE3DA0
								float num38 = 1f - num36;
								Vector3 vector3 = Vector3.Internal_Slerp(in a, in b, num38);
								object obj63 = _0024peCufV * _0024peCufV;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DF8C]
								float num39;
								if ((nint)obj63 > 0)
								{
									num39 = num38 / (float)obj63;
									// not recovered: Unmanaged memory load: [v1192 @ X24_v7+18]
									obj64 = 0 / obj63;
									obj65 = _0024peCufV / obj63;
								}
								else
								{
									object obj66 = obj25;
									// not recovered: Unmanaged memory load: [v1270 @ X8_v66+98]
									object obj67 = 0;
									num39 = (float)obj67;
									// not recovered: Unmanaged memory load: [v1271 @ X8_v67+4]
									obj64 = 0;
									// not recovered: Unmanaged memory load: [v1271 @ X8_v67+8]
									obj65 = 0;
								}
								_0024peCufV = (Vector3)num39;
								a = _0024peCufV;
								num40 = num6;
								goto IL_2416;
							}
						}
						goto IL_19d2;
						IL_2416:
						object obj68 = obj25;
						// not recovered: Unmanaged memory load: [v1337 @ X8_v18+98]
						object obj69 = 0;
						Quaternion quaternion = Quaternion.Internal_FromToRotation(in a, in b);
						float num41 = _0024SGlBnl;
						// not recovered: Unmanaged memory load: [A1DFD0]
						float num42 = num41 * 0f;
						Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in a);
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						float num43 = 0f * num42;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+20]
						nint num44 = 0;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						object obj70 = num44 * 0;
						object obj71 = obj25;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						nint num45 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj72 = num45 * 0;
						object obj73 = obj65;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						object obj74 = obj73 * 0;
						// not recovered: Unmanaged memory load: [v1360 @ X8_v21+98]
						object obj75 = 0;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						nint num46 = 0;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+18]
						object obj76 = num46 * 0;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+20]
						float num47 = 0f * num42;
						float num48 = num43 + (float)obj70;
						object obj77 = obj65 * obj64;
						object obj78 = obj72 + obj74;
						float num49 = (float)obj64 * num42;
						float num50 = (float)obj76 - num47;
						object obj79 = obj65;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj80 = obj79 * 0;
						object obj81 = obj64;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj82 = obj81 * 0;
						float num51 = (float)obj77 + num48;
						// not recovered: Unmanaged memory load: [v1340 @ X8_v19+20]
						object obj83 = 0 * obj64;
						object obj84 = obj64 * obj64;
						float num52 = num49 + (float)obj78;
						float num53 = num50 - (float)obj80;
						Quaternion quaternion3 = (Quaternion)(num51 - obj82);
						float num54 = num52 - (float)obj83;
						float num55 = num53 - (float)obj84;
						// not recovered: Unmanaged memory load: [v1366 @ X8_v22+48]
						Vector3 vector4 = quaternion3 * (Vector3)0;
						object obj85 = obj25;
						// not recovered: Unmanaged memory load: [v1391 @ X8_v23+98]
						object obj86 = 0;
						// not recovered: Unmanaged memory load: [v1395 @ X8_v24+3C]
						Vector3 vector5 = quaternion3 * (Vector3)0;
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						float num56 = _0024xIrZIF / topSpeed;
						bool flag33 = num56 < 0f;
						double num57 = 0.0;
						if (!flag33)
						{
							bool flag34 = !((double)num56 > 1.0);
							num57 = num56;
							if (!flag34)
							{
								num57 = 1.0;
							}
						}
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						Vector3[] array7 = _0024UUIwbK;
						double num58 = num57 - 1.0;
						bool flag35 = num58 < 0.0;
						bool flag36 = num58 == 0.0;
						object obj87 = num57 ^ 1.0;
						object obj88 = num57 ^ num58;
						object obj89 = obj87 & obj88;
						bool flag37 = (nint)obj89 < 0;
						bool flag38 = flag35 == flag37;
						object obj90 = !flag36;
						object obj91 = flag38 & obj90;
						object obj92 = ~obj91;
						if (obj92 == null)
						{
							num57 = 1.0;
						}
						if (_0024UUIwbK == null)
						{
							break;
						}
						bool flag39 = array7.Length < 2;
						object obj93 = !flag39;
						object obj94 = array7.Length - 2;
						bool flag40 = obj94 == null;
						object obj95 = ~obj93;
						object obj96 = obj95 | flag40;
						double num73;
						Handling handling;
						float num77;
						if (obj96 == null)
						{
							float num59 = num40;
							// not recovered: Unmanaged memory load: [A1DF14]
							if (num59 > 0f)
							{
								float num60 = turnFast;
								// not recovered: Unmanaged memory load: [A1D98C]
								float num61 = num60 * 0f;
								float num62 = num61 - turnSlow;
								double num63 = num57 * (double)num62;
								double num64 = (double)num54 - 0.5;
								bool flag41 = num64 < 0.0;
								bool flag42 = num64 == 0.0;
								object obj97 = (double)num54 ^ 0.5;
								object obj98 = (double)num54 ^ num64;
								object obj99 = obj97 & obj98;
								bool flag43 = (nint)obj99 < 0;
								double num65 = (double)turnSlow + num63;
								bool flag44 = flag41 == flag43;
								object obj100 = !flag42;
								object obj101 = flag44 & obj100;
								object obj102 = ~obj101;
								double num66 = ((obj102 != null) ? ((double)num54) : 0.5);
								double num67 = (double)_0024XqXfhj * num65;
								double num68 = num67 / (double)fullWheel;
								double num69 = ((!((double)num54 < -0.5)) ? num66 : (-0.5));
								double num70 = (double)num54 - 0.5;
								bool flag45 = num70 < 0.0;
								bool flag46 = num70 == 0.0;
								object obj103 = (double)num54 ^ 0.5;
								object obj104 = (double)num54 ^ num70;
								object obj105 = obj103 & obj104;
								bool flag47 = (nint)obj105 < 0;
								bool flag48 = flag45 == flag47;
								object obj106 = !flag46;
								object obj107 = flag48 & obj106;
								object obj108 = ~obj107;
								double num71 = ((obj108 != null) ? ((double)num54) : 0.5);
								// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
								double num72;
								if ((double)num54 < -0.5)
								{
									num72 = -0.5;
									num73 = -0.5;
								}
								else
								{
									num72 = num71;
									num73 = -0.5;
								}
								while (true)
								{
									// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
									if (flag29)
									{
										if (this.handling == null)
										{
											break;
										}
										this.handling._0024SVwZFV(num4, this, _0024QcpTRr, _3, (float)num68, num54, _0024oyPBkb, (float)num72, (float)num69);
										num73 = num68;
									}
									else
									{
										if (this.handling == null)
										{
											break;
										}
										this.handling._0024ppZwIv(num4);
									}
									handling = this.handling;
									if (this.handling == null)
									{
										break;
									}
									num40 -= num4;
									float num74 = num4 * handling.turn;
									float num75 = _0024SGlBnl + num74;
									_0024SGlBnl = num75;
									float num76 = num40;
									// not recovered: Unmanaged memory load: [A1DF14]
									if (num76 > 0f)
									{
										continue;
									}
									goto IL_11fd;
								}
								break;
							}
							handling = this.handling;
							bool flag49 = this.handling == null;
							num77 = num55;
							if (flag49)
							{
								break;
							}
							goto IL_123b;
						}
						goto IL_19d2;
						IL_11fd:
						num77 = (float)num73;
						goto IL_123b;
						IL_072c:
						// not recovered: Unmanaged memory load: [v319 @ X24_v10+18]
						bool flag50 = (nint)0 < (nint)1;
						object obj109 = !flag50;
						// not recovered: Unmanaged memory load: [v319 @ X24_v10+18]
						object obj110 = -1;
						bool flag51 = obj110 == null;
						object obj111 = ~obj109;
						object obj112 = obj111 | flag51;
						if (obj112 == null)
						{
							// not recovered: Unmanaged memory load: [v319 @ X24_v10+18]
							bool flag52 = (nint)0 < (nint)3;
							object obj113 = !flag52;
							// not recovered: Unmanaged memory load: [v319 @ X24_v10+18]
							object obj114 = -3;
							bool flag53 = obj114 == null;
							object obj115 = ~obj113;
							object obj116 = obj115 | flag53;
							if (obj116 == null)
							{
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+30]
								nint num78 = 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+3C]
								object obj117 = num78 - 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+34]
								nint num79 = 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+40]
								object obj118 = num79 - 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+20]
								nint num80 = 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+44]
								object obj119 = num80 - 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+28]
								nint num81 = 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+4C]
								object obj120 = num81 - 0;
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								object obj121 = obj117 * obj120;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+28]
								nint num82 = 0;
								// not recovered: Unmanaged memory load: [v319 @ X24_v10+4C]
								object obj122 = num82 * 0;
								object obj123 = obj118 * obj119;
								object obj124 = obj118 * obj125;
								object obj126 = obj123 - obj122;
								object obj127 = obj121 - obj124;
								object obj128 = 0 - obj127;
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								if ((nint)obj126 < 0)
								{
								}
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
								// not recovered: Not implemented instruction: "Instruction BSL not yet implemented."
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DF8C]
								if ((nint)obj125 > 0)
								{
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
								}
								// not recovered: Unmanaged memory load: [A1DB18]
								Vector3 vector6 = Vector3.Internal_Slerp(in a, in b, 0f);
								double num83 = (double)num6 * -9.0;
								// not recovered: Method not found @3AE3DA0
								float num84 = 1f - (float)num83;
								Vector3 vector7 = Vector3.Internal_Slerp(in a, in b, num84);
								float num85 = num84 * num84;
								double num86 = 1.0 * 1.0;
								float num87 = num85 + (float)num86;
								object obj129 = _0024peCufV * _0024peCufV;
								float num88 = (float)obj129 + num87;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DF8C]
								float num89;
								if ((nint)obj129 > 0)
								{
									// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
									object obj130 = _0024peCufV / obj129;
									num89 = num84 / num88;
								}
								else
								{
									object obj131 = obj25;
									// not recovered: Unmanaged memory load: [v1752 @ X8_v95+98]
									object obj132 = 0;
									num89 = (float)obj132;
									// not recovered: Unmanaged memory load: [v1753 @ X8_v96+8]
									object obj130 = 0;
								}
								Handling handling2 = this.handling;
								_0024peCufV = (Vector3)num89;
								if (this.handling == null)
								{
									break;
								}
								Vector3 vector8 = (Quaternion)num11 * (Vector3)handling2.side;
								object obj133 = _0024peCufV * num11;
								float num90 = num4;
								// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
								float num91 = num90 * 0f;
								float num92 = (float)obj133 + num91;
								// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
								object obj134 = 0f - num92;
								double num93 = (double)obj134;
								// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C4]
								double num94 = num93 / 0.0;
								bool flag54 = num94 < -9.0;
								double num95 = -9.0;
								if (!flag54)
								{
									bool flag55 = !(num94 > 9.0);
									num95 = num94;
									if (!flag55)
									{
										num95 = 9.0;
									}
								}
								double num96 = (double)_0024sOcJtS - num95;
								if (num96 < -9.0)
								{
									double num97 = num95 - (double)_0024sOcJtS;
									float _6 = (float)num97 * 9f;
									_0024GTwJdK(_6);
								}
								bool flag56 = !(num6 > 0f);
								double num98 = num8;
								if (!flag56)
								{
									float num99 = _0024sOcJtS;
									float num100 = num6;
									num98 = num8;
									num100 = num101;
									num99 = num102;
									num98 = num103;
									double num110;
									do
									{
										double num104 = num26 - num98;
										double num105 = (double)num99 - num95;
										// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
										double num106 = num104 * (double)spring;
										double num107 = num105 * (double)damping;
										num100 -= (float)obj135;
										double num108 = num106 - num107;
										double num109 = (double)obj135 * num108;
										num110 = (double)num99 + num109;
										double num111 = (double)obj135 * num110;
										num98 += num111;
									}
									while (num100 > 0f);
									_0024sOcJtS = (float)num110;
								}
								double num112 = num26;
								// not recovered: Unmanaged memory load: [A1DE24]
								double num113 = num112 + 0.0;
								float num116;
								if (num98 < num113)
								{
									double num114 = (double)_0024sOcJtS - num95;
									bool flag57 = num114 < 0.0;
									bool flag58 = num114 == 0.0;
									object obj136 = (double)_0024sOcJtS ^ num95;
									object obj137 = (double)_0024sOcJtS ^ num114;
									object obj138 = obj136 & obj137;
									bool flag59 = (nint)obj138 < 0;
									bool flag60 = flag57 == flag59;
									object obj139 = !flag58;
									object obj140 = flag60 & obj139;
									object obj141 = ~obj140;
									double num115 = ((obj141 != null) ? num95 : ((double)_0024sOcJtS));
									num116 = (float)num115;
								}
								else
								{
									num116 = _0024sOcJtS;
								}
								bool flag61 = (double)num116 < -12.0;
								double num117 = -12.0;
								if (!flag61)
								{
									bool flag62 = !((double)num116 > 9.0);
									num117 = num116;
									if (!flag62)
									{
										num117 = 9.0;
									}
								}
								float num39 = (float)_0024peCufV;
								// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C4]
								obj64 = 0;
								// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
								obj65 = 0;
								_0024sOcJtS = (float)num117;
								a = _0024peCufV;
								num40 = num6;
								goto IL_2416;
							}
						}
						goto IL_19d2;
						IL_123b:
						object obj142 = obj25;
						_0024xIrZIF = handling.forward;
						// not recovered: Unmanaged memory load: [v1594 @ X8_v27+98]
						object obj143 = 0;
						Quaternion quaternion4 = Quaternion.Internal_FromToRotation(in a, in b);
						float num118 = _0024SGlBnl;
						// not recovered: Unmanaged memory load: [A1DFD0]
						float num119 = num118 * 0f;
						Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in a);
						float num120 = num77 * num119;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+20]
						float num121 = 0f * num77;
						object obj144 = obj25;
						float num122 = num77;
						// not recovered: Unmanaged memory load: [A1DFD0]
						float num123 = num122 * 0f;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+18]
						float num124 = 0f * num77;
						float num125 = num77;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						float num126 = num125 * 0f;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						float num127 = 0f * num77;
						// not recovered: Unmanaged memory load: [v1643 @ X8_v29+98]
						object obj145 = 0;
						float num128 = num77 * num77;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+20]
						float num129 = 0f * num119;
						float num130 = num120 + num121;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+18]
						nint num131 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						object obj146 = num131 * 0;
						float num132 = num123 + num124;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						float num133 = 0f * num119;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+18]
						float num134 = 0f * num119;
						float num135 = num126 + num127;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+20]
						nint num136 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj147 = num136 * 0;
						float num137 = num128 - num129;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+18]
						nint num138 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj148 = num138 * 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						nint num139 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj149 = num139 * 0;
						float num140 = (float)obj146 + num130;
						// not recovered: Unmanaged memory load: [v1599 @ X8_v28+20]
						nint num141 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						object obj150 = num141 * 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						nint num142 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1C8]
						object obj151 = num142 * 0;
						float num143 = num133 + num132;
						float num144 = (float)obj147 + num135;
						float num145 = num137 - (float)obj148;
						Quaternion quaternion6 = (Quaternion)(num140 - obj149);
						float num146 = num143 - (float)obj150;
						float num147 = num144 - num134;
						float num148 = num145 - (float)obj151;
						// not recovered: Unmanaged memory load: [v1649 @ X8_v30+48]
						Vector3 vector9 = quaternion6 * (Vector3)0;
						object obj152 = obj25;
						// not recovered: Unmanaged memory load: [v1688 @ X8_v31+98]
						object obj153 = 0;
						// not recovered: Unmanaged memory load: [v1689 @ X8_v32+3C]
						Vector3 vector10 = quaternion6 * (Vector3)0;
						Handling handling3 = this.handling;
						if (this.handling == null)
						{
							break;
						}
						float num149 = num147 * _0024xIrZIF;
						float num150 = (float)quaternion6 * _0024xIrZIF;
						float num151 = (float)quaternion6 * handling3.side;
						float num152 = num147 * handling3.side;
						float num153 = num150 + num151;
						float num154 = num149 + num152;
						float num155 = num6 * num153;
						float num156 = num6 * num154;
						// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
						// not recovered: Unmanaged memory load: [A1DA0C]
						Vector3 vector11;
						float num167;
						if (num151 > 0f)
						{
							float _7 = num156 / num151;
							Vector3 _8 = (Vector3)(num155 / num151);
							if (_0024DpjAvw((Vector3)num11, quaternion6, _8, _7, out var _))
							{
								Handling handling4 = this.handling;
								if (this.handling == null)
								{
									break;
								}
								float num157 = (float)quaternion6 * handling4.forward;
								float num158 = num147 * handling4.forward;
								float num159 = (float)quaternion6 * handling4.side;
								float num160 = num147 * handling4.side;
								float num161 = num157 + num159;
								float num162 = num158 + num160;
								num155 = num6 * num161;
								float num163 = num6 * num162;
								float num164 = num155 * num155;
								float num165 = num163 * num163;
								float num166 = num164 + num165;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [A1DA0C]
								if (num166 > 0f)
								{
									float _10 = num163 / num166;
									Vector3 _11 = (Vector3)(num155 / num166);
									bool flag63 = _0024DpjAvw((Vector3)num11, quaternion6, _11, _10, out var _);
									bool flag64 = !flag63;
									vector11 = (Vector3)num11;
									if (!flag64)
									{
										object obj154 = obj25;
										// not recovered: Unmanaged memory load: [v2172 @ X8_v51+98]
										object obj155 = 0;
										num155 = (float)obj155;
										vector11 = (Vector3)num11;
									}
								}
								else
								{
									vector11 = (Vector3)num11;
								}
							}
							else
							{
								vector11 = (Vector3)num11;
							}
							Handling handling5 = this.handling;
							if (this.handling == null)
							{
								break;
							}
							num167 = handling5.forward;
							_0024xIrZIF = handling5.forward;
						}
						else
						{
							num167 = _0024xIrZIF;
							vector11 = (Vector3)num11;
						}
						Vector3 _13 = num155 + vector11;
						Vector3 vector12 = Vehicles._0024akbuzd(_13, ref _14);
						if (num167 != _0024xIrZIF)
						{
							Handling handling6 = this.handling;
							_0024xIrZIF = num167;
							if (this.handling == null)
							{
								break;
							}
							handling6.forward = num167;
							Handling handling7 = this.handling;
							if (this.handling == null)
							{
								break;
							}
							float num168 = handling7.side;
							// not recovered: Unmanaged memory load: [A1D790]
							float side = num168 * 0f;
							handling7.side = side;
						}
						_0024dRVEBr(ref _15, quaternion6, num6);
						Handling handling8 = this.handling;
						if (this.handling == null)
						{
							break;
						}
						object obj156 = obj25;
						float num169 = num147 * handling8.side;
						// not recovered: Unmanaged memory load: [v2101 @ X8_v41+98]
						object obj157 = 0;
						float num170 = num147 * _0024xIrZIF;
						object obj158 = quaternion6 * obj159;
						object obj160 = quaternion6 * obj161;
						float num171 = num170 + num169;
						object obj162 = obj158 + obj160;
						bool flag65 = !flag29;
						object obj163 = !flag65;
						float num172 = 0f;
						if (obj163 == null)
						{
							num172 = _0024sOcJtS;
						}
						// not recovered: Unmanaged memory load: [v709 @ X8_v42+18]
						object obj164 = 0 * obj165;
						// not recovered: Unmanaged memory load: [v709 @ X8_v42+20]
						float num173 = 0f * num172;
						float num174 = num171 + num173;
						Vector3 vector13 = (Vector3)(obj162 + obj164);
						base._0024ihHDYM = vector13;
						_0024ZKHIiM(flag29, num6);
						Transform transform3 = base.transform;
						Vector2 vector14 = _0024uXDFAf;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj166 = vector14 * 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1A8]
						nint num175 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj167 = num175 * 0;
						Quaternion quaternion7 = Quaternion.Internal_FromEulerRad(in a);
						if ((object)transform3 == null)
						{
							break;
						}
						float num176 = num148 * (float)obj166;
						object obj168 = quaternion6 * obj164;
						float num177 = num147 * (float)obj167;
						float num178 = num176 + (float)obj168;
						float num179 = num146;
						// not recovered: Unmanaged memory load: [A1DFD0]
						float num180 = num179 * 0f;
						float num181 = num180 + num178;
						Quaternion rotation2 = (Quaternion)(num181 - num177);
						transform3.SetPositionAndRotation(_15, rotation2);
						Vehicles._0024ghoBJk(this);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_19d2;
		IL_19d2:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60008F0")]
	[Address(RVA = "0x1B10D68", Offset = "0x1B0CD68", Length = "0x3E8")]
	private bool _0024DpjAvw(Vector3 _1, Quaternion _2, Vector3 _3, float _4, out Vector3 _5)
	{
		_5.x = (float)_3;
		float num = default;
		_5.y = num;
		_5.z = _4;
		// not recovered: Unmanaged memory load: [3CDB750]
		object obj = 0;
		Quaternion rotation = default;
		Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
		Vector3 vector = (Quaternion)0 * _3;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		object obj2 = default;
		object obj3 = default;
		double num3;
		Vector3 vector2;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) <= System.Runtime.CompilerServices.Unsafe.As<Quaternion, UIntPtr>(ref _2))
		{
			bool flag = (nint)obj3 < 0;
			object obj4 = obj3 ^ obj3;
			object obj5 = obj3 & obj4;
			bool flag2 = (nint)obj5 < 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+6C]
			double num2 = 0.0;
			// not recovered: Unmanaged memory load: [A1D990]
			num3 = num2 * 0.0;
			bool flag3 = flag == flag2;
			object obj6 = !flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
			}
			vector2 = (Vector3)0;
		}
		else
		{
			bool flag4 = 0 < 0;
			bool flag5 = 0 < 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+6C]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [A1D740]
			Vector3 vector3 = (Vector3)(num4 + 0);
			Vector3 vector4 = 0 - vector3;
			bool flag6 = flag4 == flag5;
			object obj8 = !flag6;
			object obj9 = ~obj8;
			if (obj9 == null)
			{
				num3 = 0.25;
				vector2 = vector4;
			}
			else
			{
				num3 = 0.25;
				vector2 = vector3;
			}
		}
		Vector3 vector5 = _2 * vector2;
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v197 @ X0_v9+98]
		object results = 0;
		Vector3 center = _1 + _2;
		object obj11 = default;
		float _6 = (float)obj3 + (float)obj11;
		int _7 = Physics.BoxCastNonAlloc(center, (Vector3)num3, _3, (RaycastHit[])results, (Quaternion)_4, (float)_2, 1, QueryTriggerInteraction.Ignore);
		object obj21;
		object obj22;
		object obj23;
		if (_0024GtdcWU(_7, out var _))
		{
			// not recovered: Unmanaged memory load: [A1D90C]
			if ((nint)0 < (nint)0)
			{
				object obj12 = default;
				bool flag7 = (nint)obj12 < 0;
				object obj13 = !flag7;
				bool flag8 = obj12 == null;
				object obj14 = ~obj13;
				object obj15 = obj14 | flag8;
				if (obj15 == null)
				{
					object obj17 = default;
					object obj16 = obj17 * obj17;
					object obj19 = default;
					object obj18 = obj19 * obj19;
					object obj20 = obj16 + obj18;
					// not recovered: Unmanaged memory load: [A1DBB4]
					bool flag9 = (nint)obj20 >= 0;
					obj21 = obj19;
					obj22 = obj17;
					obj23 = 0;
					if (flag9)
					{
						goto IL_04df;
					}
				}
				obj22 = 0 - _3;
				obj23 = 0f - num;
				obj21 = 0f - _4;
				goto IL_04df;
			}
		}
		return false;
		IL_04df:
		Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
		object obj24 = obj22 * obj22;
		object obj25 = obj23 * obj23;
		object obj26 = obj24 + obj25;
		object obj27 = obj21 * obj21;
		object obj28 = obj26 + obj27;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		Vector3 vector6;
		if ((nint)obj28 > 0)
		{
			vector6 = (Vector3)(obj22 / obj28);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj29 = 0;
			object obj30 = obj29;
			// not recovered: Unmanaged memory load: [v505 @ X8_v21+98]
			object obj31 = 0;
			vector6 = (Vector3)obj31;
		}
		Quaternion quaternion3 = default;
		Vector3 vector7 = quaternion3 * vector6;
		if (handling != null)
		{
			float num5 = handling._0024TejLbp(_6, (float)quaternion3);
			if ((double)num5 > 7.0)
			{
				float num6 = num5 + -5f;
				float _9 = num6 * 14f;
				_0024GTwJdK(_9);
			}
			else if ((double)num5 > 2.5)
			{
				_0024XOjLxQ();
			}
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60008F1")]
	[Address(RVA = "0x1B114F0", Offset = "0x1B0D4F0", Length = "0x4C")]
	private void _0024XOjLxQ()
	{
		float time = Time.time;
		if (!(time < _0024FXoORy))
		{
			float time2 = Time.time;
			float num = time2;
			// not recovered: Unmanaged memory load: [A1DC98]
			float num2 = num + 0f;
			_0024FXoORy = num2;
			Vehicles._0024SUzLjj(this);
		}
	}

	[Token(Token = "0x60008F2")]
	[Address(RVA = "0x1B11414", Offset = "0x1B0D414", Length = "0xDC")]
	private void _0024ZKHIiM(bool _1, float _2)
	{
		double num4 = default;
		object obj;
		if (_1)
		{
			Handling handling = this.handling;
			float num = handling.push * bodyPitch;
			double num2 = 0f - num;
			float num3 = handling.lean * bodyRoll;
			bool flag = num2 < -3.0;
			num4 = -3.0;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [A1DA58]
				bool flag2 = !(num2 > 0.0);
				num4 = num2;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [A1DA58]
					num4 = 0.0;
				}
			}
			bool flag3 = (double)num3 < -4.0;
			obj = 0;
			if (!flag3)
			{
				bool flag4 = !((double)num3 > 4.0);
				obj = 0;
				num4 = 4.0;
				if (!flag4)
				{
					obj = 0;
					num4 = 4.0;
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1CA20]
			obj = 0;
		}
		float num5 = default;
		if (num5 > 0f)
		{
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj2 = this + 420;
			double num6 = (double)obj2;
			// not recovered: Unmanaged memory load: [v138 @ X8_v4+8]
			double num7 = 0.0;
			double num8 = default;
			num7 = num8;
			double num9 = default;
			num6 = num9;
			object obj3 = default;
			object obj4 = default;
			do
			{
				double num10 = (double)obj - num6;
				double num11 = num7 * 0.0;
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				double num12 = num10 * num4;
				num5 -= (float)obj3;
				double num13 = num12 + num11;
				double num14 = num13 * (double)obj4;
				num7 += num14;
				double num15 = num7 * (double)obj4;
				num6 += num15;
			}
			while (num5 > 0f);
			obj2 = num6;
		}
	}

	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x1B11150", Offset = "0x1B0D150", Length = "0x2C4")]
	private unsafe void _0024dRVEBr(ref Vector3 _1, Quaternion _2, float _3)
	{
		Quaternion quaternion = default;
		if (KeepOut._0024GpYhQV((Vector3)_1.x, _2, (Bounds)(&quaternion), out var _4))
		{
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			double num = (double)_0024xIrZIF + 8.0;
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
			float num9 = _1.x + (float)vector;
			float z = _1.z + (float)num6;
			_1.x = num9;
			_1.z = z;
			Quaternion rotation = default;
			Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
			object obj3 = _4 * _4;
			double num10 = 0.0 * 0.0;
			double num11 = (double)obj3 + num10;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 vector2;
			if (num11 > 0.0)
			{
				vector2 = _4 / num11;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v360 @ X8_v18+98]
				object obj6 = 0;
				vector2 = (Vector3)obj6;
			}
			Vector3 vector3 = (Quaternion)num9 * vector2;
			float num12 = this.handling._0024TejLbp(_1.z, num9);
			if ((double)num12 > 2.0)
			{
				Vehicles._0024SUzLjj(this);
			}
			Handling handling = this.handling;
			_0024xIrZIF = handling.forward;
			Vehicles._0024GovaiG(this);
		}
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x1B1153C", Offset = "0x1B0D53C", Length = "0x2EC")]
	private void _0024AJGGWq(float _1)
	{
		bool flag = (byte)(~(_0024oyPBkb ? 1u : 0u)) != 0;
		double num2 = default;
		float num = (float)num2;
		if (!flag)
		{
			float time = Time.time;
			bool flag2 = time < _0024gECCLF;
			num = (float)num2;
			if (!flag2)
			{
				float time2 = Time.time;
				double num3 = _0024QcpTRr;
				if (_0024QcpTRr < 0f)
				{
					float num4 = time2;
					// not recovered: Unmanaged memory load: [A1DE08]
					float num5 = num4 + 0f;
					_0024gECCLF = num5;
					num3 = 0.0;
				}
				else
				{
					double num6 = _0024QcpTRr;
					// not recovered: Unmanaged memory load: [A1D858]
					double num7 = num6 * 0.0;
					double num8 = (double)_0024QcpTRr - 1.0;
					bool flag3 = num8 < 0.0;
					bool flag4 = num8 == 0.0;
					object obj = (double)_0024QcpTRr ^ 1.0;
					object obj2 = (double)_0024QcpTRr ^ num8;
					object obj3 = obj & obj2;
					bool flag5 = (nint)obj3 < 0;
					double num9 = num7;
					// not recovered: Unmanaged memory load: [A1DE08]
					num2 = num9 + 0.0;
					bool flag6 = flag3 == flag5;
					object obj4 = !flag4;
					object obj5 = flag6 & obj4;
					object obj6 = ~obj5;
					if (obj6 == null)
					{
						// not recovered: Unmanaged memory load: [A1DD50]
						num2 = 0.0;
					}
					float num10 = time2 + (float)num2;
					_0024gECCLF = num10;
					if (num3 > 1.0)
					{
						num3 = 1.0;
					}
				}
				double num11 = num3;
				// not recovered: Unmanaged memory load: [A1DE08]
				double num12 = num11 * 0.0;
				float num13 = (float)num12;
				// not recovered: Unmanaged memory load: [A1DE08]
				float _2 = num13 + 0f;
				_0024uaUlGp(1, _2);
				num = (float)num2;
			}
		}
		Handling handling = this.handling;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num14 = handling.side;
		// not recovered: Unmanaged memory load: [A1DA04]
		float num15 = num14 + 0f;
		double num16 = num15;
		// not recovered: Unmanaged memory load: [A1DF3C]
		double num17 = num16 * 0.0;
		bool flag7 = num17 < 0.0;
		double num18 = 0.0;
		if (!flag7)
		{
			bool flag8 = !(num17 > 1.0);
			num18 = num17;
			if (!flag8)
			{
				num18 = 1.0;
			}
		}
		double num19 = ((!(num18 < (double)_1)) ? num18 : ((double)_1));
		// not recovered: Unmanaged memory load: [A1E028]
		if (num19 < 0.0)
		{
			return;
		}
		float time3 = Time.time;
		if (time3 < _0024epadHu || !_0024mktgnT(70f))
		{
			return;
		}
		float time4 = Time.time;
		// not recovered: Unmanaged memory load: [A1DCDC]
		float num20 = 0f;
		Transform[] array = wheels;
		float num21 = time4;
		// not recovered: Unmanaged memory load: [A1DCDC]
		float num22 = num21 + 0f;
		_0024epadHu = num22;
		double num23 = num19;
		// not recovered: Unmanaged memory load: [A1DE08]
		double num24 = num23 * 0.0;
		object obj7 = 2;
		// not recovered: Unmanaged memory load: [A1D790]
		Vector3 vector = (Vector3)0;
		object obj8 = 0;
		while (true)
		{
			bool flag9 = (nint)obj7 < array.Length;
			object obj9 = !flag9;
			if ((nint)obj7 < array.Length)
			{
				if (obj9 != null)
				{
					break;
				}
				object obj10 = (object)array + obj7;
				// not recovered: Unmanaged memory load: [v269 @ X8_v15+20]
				Vector3 position = ((Transform)0).position;
				Transform transform = base.transform;
				Vector3 up = transform.up;
				Transform transform2 = base.transform;
				Vector3 forward = transform2.forward;
				bool flag10 = obj8 == null;
				object obj11 = !flag10;
				Vector3 vector2 = vector;
				if (obj11 == null)
				{
					vector2 = vector;
					obj8 = 1;
				}
				float num25 = wheelRadius;
				// not recovered: Unmanaged memory load: [A1D960]
				float num26 = num25 * 0f;
				double num27 = (double)_0024xIrZIF * 0.25;
				float num28 = (float)vector * num26;
				float num29 = num20 * num26;
				float num30 = num * num26;
				Vector3 _3 = vector2 * num27;
				vector -= num28;
				num20 -= num29;
				num -= num30;
				Vector3 _4 = vector;
				// not recovered: Unmanaged memory load: [A1D790]
				GunFX._0024tzendN(_4, _3, 0f, (float)num24);
				array = wheels;
				obj7++;
				bool flag11 = wheels == null;
				object obj12 = !flag11;
				if (obj12 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x1B10CFC", Offset = "0x1B0CCFC", Length = "0x6C")]
	private void _0024GTwJdK(float _1)
	{
		float time = Time.time;
		if (!(time < _0024FXoORy))
		{
			float time2 = Time.time;
			float num = time2 + 0.5f;
			_0024FXoORy = num;
			_0024zmtAXF(_1, null);
			Vehicles._0024SUzLjj(this);
		}
	}

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x1B11828", Offset = "0x1B0D828", Length = "0x2C")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		float value = _0024XqXfhj / fullWheel;
		_1.m_value = value;
		float value2 = _0024xIrZIF / 30f;
		_2.m_value = value2;
		_3.m_value = _0024QcpTRr;
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x1B11854", Offset = "0x1B0D854", Length = "0x20")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
		_0024QcpTRr = _3;
		float num = fullWheel * _1;
		float num2 = _2 * 30f;
		_0024XqXfhj = num;
		_0024xIrZIF = num2;
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x1B11874", Offset = "0x1B0D874", Length = "0x780")]
	protected unsafe override void _0024nXmHnV(float _1)
	{
		float num = _0024xIrZIF / wheelRadius;
		float num2 = num;
		// not recovered: Unmanaged memory load: [A1DB54]
		float num3 = num2 * 0f;
		float num4 = num3 * _1;
		float num5 = _0024NVqBtl + num4;
		float num6 = num5 / 1.13587E+09f;
		// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		float num7 = num6 * 1.13587E+09f;
		float num8 = num5 - num7;
		bool flag = num8 < 0f;
		float num9 = 0f;
		if (!flag)
		{
			bool flag2 = !(num8 > 1.13587E+09f);
			num9 = num8;
			if (!flag2)
			{
				num9 = 1.13587E+09f;
			}
		}
		float num10 = _0024XqXfhj;
		// not recovered: Unmanaged memory load: [A1DCA0]
		float num11 = num10 * 0f;
		_0024NVqBtl = num9;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		bool flag3 = (object)steeringWheel == null;
		object obj = 0;
		double num33;
		double num37;
		object obj11;
		float num38;
		double num39;
		if (!flag3)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E4]
			object obj3 = default;
			object obj2 = 0 * obj3;
			float num12 = (float)_0024hOfPAS * num9;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E4]
			nint num13 = 0;
			// not recovered: Unmanaged memory load: [A1DCA0]
			object obj4 = num13 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E0]
			object obj5 = 0 * obj3;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E4]
			float num14 = 0f * num11;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1DC]
			object obj6 = 0 * obj3;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E4]
			float num15 = 0f * num9;
			object obj7 = _0024hOfPAS * obj3;
			float num16 = (float)obj2 - num12;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1DC]
			float num17 = 0f * num11;
			object obj8 = obj4 + obj5;
			float num18 = (float)_0024hOfPAS * num11;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E0]
			float num19 = 0f * num11;
			float num20 = num14 + (float)obj6;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E0]
			float num21 = 0f * num9;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1DC]
			float num22 = 0f * num9;
			float num23 = num15 + (float)obj7;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1DC]
			nint num24 = 0;
			// not recovered: Unmanaged memory load: [A1DCA0]
			object obj9 = num24 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Jeep)+1E0]
			nint num25 = 0;
			// not recovered: Unmanaged memory load: [A1DCA0]
			object obj10 = num25 * 0;
			float num26 = num16 - num17;
			float num27 = num18 + (float)obj8;
			float num28 = num21 + num20;
			float num29 = (float)obj9 + num23;
			float num30 = num26 - (float)obj10;
			float num31 = num27 - num22;
			Quaternion localRotation = (Quaternion)(num29 - num19);
			steeringWheel.localRotation = localRotation;
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			float num32 = _0024xIrZIF / topSpeed;
			bool flag4 = num32 < 0f;
			num33 = 0.0;
			if (!flag4)
			{
				bool flag5 = !((double)num32 > 1.0);
				num33 = num32;
				if (!flag5)
				{
					num33 = 1.0;
				}
			}
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1D90C]
			double num34 = 0.0;
			float num35 = num32;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num36 = num35 * 0f;
			bool flag6 = num36 < 0f;
			num37 = 0.0;
			if (!flag6)
			{
				bool flag7 = !((double)num36 > 1.0);
				num37 = num36;
				num34 = 1.0;
				if (!flag7)
				{
					num37 = 1.0;
					num34 = 1.0;
				}
			}
			Camera main = Camera.main;
			if (!main)
			{
				obj11 = 1;
				obj = 0;
				goto IL_13ba;
			}
			bool flag8 = (object)main == null;
			num38 = _1;
			num39 = num33;
			obj = 0;
			if (!flag8)
			{
				Transform transform = main.transform;
				bool flag9 = (object)transform == null;
				num38 = _1;
				num39 = num33;
				obj = 0;
				if (!flag9)
				{
					Vector3 position = transform.position;
					Transform transform2 = base.transform;
					bool flag10 = (object)transform2 == null;
					num38 = _1;
					num39 = num33;
					obj = 0;
					if (!flag10)
					{
						Vector3 position2 = transform2.position;
						float num40 = num36 - num36;
						double num41 = num34 - num34;
						num31 -= num31;
						float num42 = num40 * num40;
						double num43 = num41 * num41;
						double num44 = (double)num42 + num43;
						float num45 = num31 * num31;
						float num46 = num45 + (float)num44;
						float num47 = num46;
						// not recovered: Unmanaged memory load: [A1D814]
						float num48 = num47 - 0f;
						bool flag11 = num48 < 0f;
						object obj12 = !flag11;
						obj11 = obj12;
						obj = 0;
						bool flag12 = (byte)(int)position2 != 0;
						goto IL_13ba;
					}
				}
			}
		}
		goto IL_1142;
		IL_1142:
		throw new NullReferenceException();
		IL_13ba:
		Transform[] array = wheels;
		bool flag13 = wheels == null;
		num38 = _1;
		num39 = num33;
		if (!flag13)
		{
			float num49 = turnFast - turnSlow;
			double num50 = (double)num49 * num37;
			double num51 = (double)turnSlow + num50;
			double num52 = (double)_0024XqXfhj * num51;
			double num53 = num52 / (double)fullWheel;
			float num54 = _1 * -18f;
			// not recovered: Method not found @3AE3DA0
			double num55 = 1.0 - (double)num54;
			double num56 = num55 - 1.0;
			bool flag14 = num56 < 0.0;
			bool flag15 = num56 == 0.0;
			object obj13 = num55 ^ 1.0;
			object obj14 = num55 ^ num56;
			object obj15 = obj13 & obj14;
			bool flag16 = (nint)obj15 < 0;
			bool flag17 = flag14 == flag16;
			object obj16 = !flag15;
			object obj17 = flag17 & obj16;
			object obj18 = ~obj17;
			double num57 = ((obj18 != null) ? num55 : 1.0);
			double num58 = num53;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num59 = num58 * 0.0;
			double num60 = ((!(num55 < 0.0)) ? num57 : 0.0);
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj20 = 0;
			euler = (Vector3)0;
			double num61 = 0.5;
			object obj21 = 0;
			object obj22 = obj;
			object obj28 = default;
			object obj42 = default;
			object obj50 = default;
			while (true)
			{
				bool flag18 = (nint)obj21 >= array.Length;
				num38 = _1;
				num39 = num33;
				obj = obj22;
				if (!flag18)
				{
					object obj23 = obj11 & 1;
					bool flag19 = obj23 == null;
					object obj24 = !flag19;
					double num62 = 0.0;
					if (obj24 == null)
					{
						Transform transform3 = base.transform;
						Vector3[] array2 = _0024UUIwbK;
						bool flag20 = _0024UUIwbK == null;
						num38 = _1;
						num39 = num33;
						obj = 0;
						if (flag20)
						{
							break;
						}
						bool flag21 = (nint)obj21 < array2.Length;
						object obj25 = !flag21;
						if (obj25 != null)
						{
							goto IL_124b;
						}
						bool flag22 = (object)transform3 == null;
						num38 = _1;
						num39 = num33;
						obj = 0;
						if (flag22)
						{
							break;
						}
						object obj26 = obj21 * 12;
						object obj27 = (object)_0024UUIwbK + obj26;
						// not recovered: Unmanaged memory load: [v514 @ X8_v35+20]
						Vector3 vector = transform3.TransformPoint((Vector3)0);
						Transform transform4 = base.transform;
						bool flag23 = (object)transform4 == null;
						num38 = _1;
						num39 = num33;
						obj = 0;
						if (flag23)
						{
							break;
						}
						Vector3 up = transform4.up;
						Transform transform5 = base.transform;
						bool flag24 = (object)transform5 == null;
						num38 = _1;
						num39 = num33;
						obj = 0;
						if (flag24)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v514 @ X8_v35+28]
						double num63 = 0.0 * num61;
						// not recovered: Unmanaged memory load: [v514 @ X8_v35+20]
						double num64 = 0.0 * num61;
						// not recovered: Unmanaged memory load: [v514 @ X8_v35+20]
						double num65 = 0.0 + num64;
						Vector3 up2 = transform5.up;
						Vector3 _2 = (Vector3)(0.0 - num63);
						// not recovered: Unmanaged memory load: [A1DD40]
						if (_0024EntUVk((Vector3)num65, _2, 0f, out var _3))
						{
							double num66 = (double)wheelRadius + num61;
							double num67 = num66 - (double)obj28;
							// not recovered: Unmanaged memory load: [A1D87C]
							num62 = 0.0;
							// not recovered: Unmanaged memory load: [A1D87C]
							bool flag25 = num67 < 0.0;
							object obj29 = 0;
							obj22 = (object)(&_3);
							if (!flag25)
							{
								// not recovered: Unmanaged memory load: [A1D9F8]
								bool flag26 = !(num67 > 0.0);
								obj29 = 0;
								obj22 = (object)(&_3);
								num62 = num67;
								if (!flag26)
								{
									obj29 = 0;
									obj22 = (object)(&_3);
									// not recovered: Unmanaged memory load: [A1D9F8]
									num62 = 0.0;
								}
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [A1D87C]
							num62 = 0.0;
							object obj29 = 0;
							obj22 = (object)(&_3);
						}
					}
					float[] array3 = _0024yaIubz;
					bool flag27 = _0024yaIubz == null;
					num38 = _1;
					num39 = num33;
					obj = obj22;
					if (flag27)
					{
						break;
					}
					bool flag28 = (nint)obj21 < array3.Length;
					object obj30 = !flag28;
					if (obj30 == null)
					{
						object obj31 = (object)_0024yaIubz + obj21;
						double num68 = num62;
						// not recovered: Unmanaged memory load: [v515 @ X8_v22+20]
						double num69 = num68 - 0.0;
						double num70 = num69 * num60;
						// not recovered: Unmanaged memory load: [v515 @ X8_v22+20]
						double num71 = 0.0 + num70;
						Transform[] array4 = wheels;
						bool flag29 = wheels == null;
						num38 = _1;
						num39 = num33;
						obj = obj22;
						if (flag29)
						{
							break;
						}
						bool flag30 = (nint)obj21 < array4.Length;
						object obj32 = !flag30;
						if (obj32 == null)
						{
							Vector3[] array5 = _0024UUIwbK;
							bool flag31 = _0024UUIwbK == null;
							num38 = _1;
							num39 = num33;
							obj = obj22;
							if (flag31)
							{
								break;
							}
							bool flag32 = (nint)obj21 < array5.Length;
							object obj33 = !flag32;
							if (obj33 == null)
							{
								float[] array6 = _0024yaIubz;
								bool flag33 = _0024yaIubz == null;
								num38 = _1;
								num39 = num33;
								obj = obj22;
								if (flag33)
								{
									break;
								}
								bool flag34 = (nint)obj21 < array6.Length;
								object obj34 = !flag34;
								if (obj34 == null)
								{
									object obj35 = (object)wheels + obj21;
									// not recovered: Unmanaged memory load: [v284 @ X9_v8+20]
									bool flag35 = (nint)0 == 0;
									num38 = _1;
									num39 = num33;
									obj = obj22;
									if (flag35)
									{
										break;
									}
									object obj36 = obj19;
									object obj37 = (object)_0024yaIubz + obj21;
									object obj38 = obj21 * 12;
									object obj39 = (object)_0024UUIwbK + obj38;
									// not recovered: Unmanaged memory load: [v1009 @ X9_v9+98]
									object obj40 = 0;
									// not recovered: Unmanaged memory load: [v285 @ X9_v10+18]
									object obj41 = 0 * obj42;
									// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
									nint num72 = 0;
									// not recovered: Unmanaged memory load: [v214 @ X10_v6+20]
									object obj43 = num72 * 0;
									// not recovered: Unmanaged memory load: [v1011 @ X8_v25+20]
									Vector3 localPosition = (Vector3)(0 + obj41);
									// not recovered: Unmanaged memory load: [v1011 @ X8_v25+28]
									object obj44 = 0 + obj43;
									// not recovered: Unmanaged memory load: [v284 @ X9_v8+20]
									((Transform)0).localPosition = localPosition;
									Vector3[] array7 = _0024UUIwbK;
									bool flag36 = _0024UUIwbK == null;
									num38 = _1;
									num39 = num33;
									obj = 0;
									if (flag36)
									{
										break;
									}
									bool flag37 = (nint)obj21 < array7.Length;
									object obj45 = !flag37;
									if (obj45 == null)
									{
										object obj46 = obj21 * 12;
										object obj47 = (object)_0024UUIwbK + obj46;
										// not recovered: Unmanaged memory load: [v1030 @ X8_v27+20]
										object obj48;
										object obj49;
										Vector3 vector2;
										object obj51;
										if ((nint)0 > (nint)0)
										{
											Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
											// not recovered: Unmanaged memory load: [A1C828]
											euler = (Vector3)0;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											obj48 = 0;
											obj49 = obj50;
											// not recovered: Unmanaged memory load: [A1C828]
											vector2 = (Vector3)0;
											obj = 0;
											obj51 = obj44;
										}
										else
										{
											object obj52 = obj20;
											// not recovered: Unmanaged memory load: [v1046 @ X8_v31+98]
											object obj53 = 0;
											vector2 = (Vector3)obj53;
											// not recovered: Unmanaged memory load: [v1047 @ X8_v32+4]
											obj49 = 0;
											// not recovered: Unmanaged memory load: [v1047 @ X8_v32+8]
											obj51 = 0;
											// not recovered: Unmanaged memory load: [v1047 @ X8_v32+C]
											obj48 = 0;
											obj = 0;
										}
										Transform[] array8 = wheels;
										bool flag38 = wheels == null;
										num38 = _1;
										num39 = num33;
										if (flag38)
										{
											break;
										}
										bool flag39 = (nint)obj21 < array8.Length;
										object obj54 = !flag39;
										if (obj54 == null)
										{
											bool flag40 = (nint)obj21 < 2;
											object obj55 = !flag40;
											object obj56 = (object)wheels + obj21;
											object obj57 = ~obj55;
											object obj58 = ~obj57;
											double num73 = ((obj58 != null) ? 0.0 : num59);
											Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
											float num74 = _0024NVqBtl;
											// not recovered: Unmanaged memory load: [A1DFD0]
											Vector3 vector3 = (Vector3)(num74 * 0);
											Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
											// not recovered: Unmanaged memory load: [v511 @ X8_v30+20]
											bool flag41 = (nint)0 == 0;
											num38 = _1;
											num39 = num33;
											obj = 0;
											if (flag41)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											nint num75 = 0;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											object obj59 = num75 * 0;
											double num76 = num73 * (double)vector3;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											object obj60 = 0 * vector3;
											double num77 = num73;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											double num78 = num77 * 0.0;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											object obj61 = 0 * obj44;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											object obj62 = obj44 * 0;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											nint num79 = 0;
											// not recovered: Unmanaged memory load: [A1DFD0]
											object obj63 = num79 * 0;
											double num80 = num59;
											// not recovered: Unmanaged memory load: [v285 @ X9_v10+20]
											double num81 = num80 * 0.0;
											double num82 = (double)obj59 - num76;
											double num83 = num59;
											// not recovered: Unmanaged memory load: [A1DFD0]
											double num84 = num83 * 0.0;
											object obj64 = obj44 * obj44;
											double num85 = (double)obj60 + num78;
											double num86 = num59 * (double)obj44;
											double num87 = num73 * (double)obj44;
											object obj65 = obj61 + obj62;
											double num88 = num73;
											// not recovered: Unmanaged memory load: [A1DFD0]
											double num89 = num88 * 0.0;
											// not recovered: Unmanaged memory load: [A1DFD0]
											object obj66 = obj44 * 0;
											double num90 = (double)obj63 + num81;
											object obj67 = obj44 * vector3;
											double num91 = num59 * (double)vector3;
											double num92 = num82 - num84;
											double num93 = num86 + num85;
											double num94 = num89 + (double)obj65;
											double num95 = (double)obj67 + num90;
											double num96 = num92 - (double)obj64;
											double num97 = num93 - (double)obj66;
											double num98 = num94 - num91;
											double num99 = num95 - num87;
											double num100 = (double)vector2 * num96;
											double num101 = (double)obj48 * num97;
											double num102 = (double)obj51 * num99;
											double num103 = num100 + num101;
											double num104 = (double)obj49 * num98;
											double num105 = num102 + num103;
											Quaternion localRotation2 = (Quaternion)(num105 - num104);
											// not recovered: Unmanaged memory load: [v511 @ X8_v30+20]
											((Transform)0).localRotation = localRotation2;
											array = wheels;
											obj21++;
											bool flag42 = wheels == null;
											object obj68 = !flag42;
											num38 = _1;
											num39 = num33;
											obj = 0;
											euler = vector3;
											num61 = 0.5;
											obj22 = 0;
											if (obj68 == null)
											{
												break;
											}
											continue;
										}
									}
								}
							}
						}
					}
					goto IL_124b;
				}
				_0024AJGGWq((float)num39);
				double num106 = num39 - (double)_0024QcpTRr;
				bool flag43 = num106 < 0.0;
				bool flag44 = num106 == 0.0;
				object obj69 = num39 ^ (double)_0024QcpTRr;
				object obj70 = num39 ^ num106;
				object obj71 = obj69 & obj70;
				bool flag45 = (nint)obj71 < 0;
				double num107 = num39;
				// not recovered: Unmanaged memory load: [A1DB18]
				double num108 = num107 * 0.0;
				bool flag46 = flag43 == flag45;
				object obj72 = !flag44;
				object obj73 = flag46 & obj72;
				object obj74 = ~obj73;
				double num109 = ((obj74 != null) ? ((double)_0024QcpTRr) : num39);
				double num110 = (double)_0024QcpTRr * 0.25;
				double num111 = num109;
				// not recovered: Unmanaged memory load: [A1DF18]
				double num112 = num111 * 0.0;
				double num113 = num108;
				// not recovered: Unmanaged memory load: [A1D990]
				double num114 = num113 + 0.0;
				double num115 = num112;
				// not recovered: Unmanaged memory load: [A1DEB8]
				double num116 = num115 + 0.0;
				float _4 = (float)num114 + (float)num110;
				float _5 = (_0024oyPBkb ? ((float)num116) : 0f);
				_0024iuNxbH(_4, _5, num38);
				return;
				IL_124b:
				throw new IndexOutOfRangeException();
			}
		}
		goto IL_1142;
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x1B11FF4", Offset = "0x1B0DFF4", Length = "0x24C")]
	public Jeep()
	{
		// not recovered: Unmanaged memory load: [3CDB768]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD5768]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4D30]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [A206A0]
		wheelRadius = 0f;
		// not recovered: Unmanaged memory load: [A20C70]
		pull = 0f;
		// not recovered: Unmanaged memory load: [A1C8E8]
		fullWheel = 0f;
		weight = 0.35f;
		object obj6 = new object();
		// not recovered: Unmanaged memory load: [A1E270]
		_ = 0;
		// not recovered: Unmanaged memory load: [A20860]
		_ = 0;
		object obj7 = this + 384;
		handling = (Handling)obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj8 = 0;
		object obj9 = this + 392;
		object obj10 = obj8;
		// not recovered: Unmanaged memory load: [A21070]
		obj9 = 0;
		// not recovered: Unmanaged memory load: [v90 @ X9_v5+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v10+18]
		_0024peCufV = (Vector3)0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v10+20]
		_ = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array = default;
		_0024rdPGhV = array;
		object obj12 = this + 488;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array2 = default;
		_0024yaIubz = array2;
		object obj13 = this + 496;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] array3 = default;
		_0024QmioTd = array3;
		object obj14 = this + 504;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool[] array4 = default;
		_0024PCtzcZ = array4;
		object obj15 = this + 512;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		Vector3[] array5 = default;
		_0024ymEqkV = array5;
		object obj16 = this + 520;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		Quaternion[] array6 = default;
		if (array6.Length != 0)
		{
			bool flag = array6.Length == 1;
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj17 = 0;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v182 @ X10_v3+98]
			object obj19 = 0;
			if (!flag)
			{
				object obj20 = obj17;
				object obj21 = this + 528;
				// not recovered: Unmanaged memory load: [v185 @ X8_v15+98]
				object obj22 = 0;
				_0024AcgqmM = array6;
				// not recovered: Method not found @1833880
				base._002Ector();
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60008FA")]
	[Address(RVA = "0x1B12240", Offset = "0x1B0E240", Length = "0x74")]
	static Jeep()
	{
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB760]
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
