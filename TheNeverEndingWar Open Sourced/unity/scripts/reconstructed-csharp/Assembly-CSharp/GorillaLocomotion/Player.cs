using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GorillaLocomotion;

[Token(Token = "0x200022D")]
public class Player : MonoBehaviour
{
	[Token(Token = "0x4001768")]
	private static Player _0024KZozuf;

	[Token(Token = "0x4001769")]
	[FieldOffset(Offset = "0x20")]
	public SphereCollider headCollider;

	[Token(Token = "0x400176A")]
	[FieldOffset(Offset = "0x28")]
	public CapsuleCollider bodyCollider;

	[Token(Token = "0x400176B")]
	[FieldOffset(Offset = "0x30")]
	public Transform leftHandFollower;

	[Token(Token = "0x400176C")]
	[FieldOffset(Offset = "0x38")]
	public Transform rightHandFollower;

	[Token(Token = "0x400176D")]
	[FieldOffset(Offset = "0x40")]
	public Transform rightHandTransform;

	[Token(Token = "0x400176E")]
	[FieldOffset(Offset = "0x48")]
	public Transform leftHandTransform;

	[Token(Token = "0x400176F")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 _0024SKrJkh;

	[Token(Token = "0x4001770")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 _0024WUaRrb;

	[Token(Token = "0x4001771")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 _0024dCCAor;

	[Token(Token = "0x4001772")]
	[FieldOffset(Offset = "0x78")]
	private Rigidbody _0024mIEuoK;

	[Token(Token = "0x4001773")]
	[FieldOffset(Offset = "0x80")]
	public int velocityHistorySize;

	[Token(Token = "0x4001774")]
	[FieldOffset(Offset = "0x84")]
	public float maxArmLength;

	[Token(Token = "0x4001775")]
	[FieldOffset(Offset = "0x88")]
	public float unStickDistance;

	[Token(Token = "0x4001776")]
	[FieldOffset(Offset = "0x8C")]
	public float velocityLimit;

	[Token(Token = "0x4001777")]
	[FieldOffset(Offset = "0x90")]
	public float maxJumpSpeed;

	[Token(Token = "0x4001778")]
	[FieldOffset(Offset = "0x94")]
	public float jumpMultiplier;

	[Token(Token = "0x4001779")]
	[FieldOffset(Offset = "0x98")]
	public float minimumRaycastDistance;

	[Token(Token = "0x400177A")]
	[FieldOffset(Offset = "0x9C")]
	public float defaultSlideFactor;

	[Token(Token = "0x400177B")]
	[FieldOffset(Offset = "0xA0")]
	public float defaultPrecision;

	[Token(Token = "0x400177C")]
	[FieldOffset(Offset = "0xA8")]
	private Vector3[] _0024qZDnac;

	[Token(Token = "0x400177D")]
	[FieldOffset(Offset = "0xB0")]
	private float[] _0024uJNhqb;

	[Token(Token = "0x400177E")]
	private const float _0024MkFSYz = 72f;

	[Token(Token = "0x400177F")]
	[FieldOffset(Offset = "0xB8")]
	private int _0024Qyvjnh;

	[Token(Token = "0x4001780")]
	[FieldOffset(Offset = "0xBC")]
	private Vector3 _0024jCQtCB;

	[Token(Token = "0x4001781")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 _0024NRaMBF;

	[Token(Token = "0x4001782")]
	[FieldOffset(Offset = "0xD4")]
	private bool _0024cbjpio;

	[Token(Token = "0x4001783")]
	[FieldOffset(Offset = "0xD8")]
	private Vector3 _0024JotOpT;

	[Token(Token = "0x4001784")]
	[FieldOffset(Offset = "0xE4")]
	public Vector3 rightHandOffset;

	[Token(Token = "0x4001785")]
	[FieldOffset(Offset = "0xF0")]
	public Vector3 leftHandOffset;

	[Token(Token = "0x4001786")]
	[FieldOffset(Offset = "0xFC")]
	public LayerMask locomotionEnabledLayers;

	[Token(Token = "0x4001787")]
	[FieldOffset(Offset = "0x100")]
	public bool wasLeftHandTouching;

	[Token(Token = "0x4001788")]
	[FieldOffset(Offset = "0x101")]
	public bool wasRightHandTouching;

	[Token(Token = "0x4001789")]
	[FieldOffset(Offset = "0x102")]
	public bool disableMovement;

	[Token(Token = "0x400178A")]
	[FieldOffset(Offset = "0x103")]
	public bool seated;

	[Token(Token = "0x17000270")]
	public static Player _0024ZMneaX
	{
		[Token(Token = "0x600128A")]
		[Address(RVA = "0x1A6371C", Offset = "0x1A5F71C", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (Player)0;
		}
	}

	[Token(Token = "0x600128B")]
	[Address(RVA = "0x1A63764", Offset = "0x1A5F764", Length = "0xE8")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3 != null;
		bool flag2 = !flag;
		object obj4 = 0;
		if (!flag2)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v60 @ X8_v10+98]
			object obj6 = 0;
			bool flag3 = (UnityEngine.Object)obj6 != this;
			bool flag4 = !flag3;
			obj4 = 0;
			if (!flag4)
			{
				GameObject obj7 = gameObject;
				UnityEngine.Object.Destroy(obj7);
				goto IL_00e8;
			}
		}
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X8_v7+98]
		object obj9 = 0;
		obj9 = this;
		object obj10 = obj;
		// not recovered: Method not found @1833880
		goto IL_00e8;
		IL_00e8:
		_0024FUPQtM();
	}

	[Token(Token = "0x600128C")]
	[Address(RVA = "0x1A6384C", Offset = "0x1A5F84C", Length = "0x168")]
	public void _0024FUPQtM()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4930]
		object obj2 = 0;
		// not recovered: Method not found @1E45870
		object obj3 = this + 120;
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		object obj5 = velocityHistorySize + velocityHistorySize;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj6 = this + 168;
		object obj7 = default;
		obj6 = obj7;
		// not recovered: Method not found @1833880
		object obj8 = obj6;
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj9 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj10 = this + 176;
		object obj11 = default;
		obj10 = obj11;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v80 @ X20_v8-80]
		Transform transform = ((Component)0).transform;
		Vector3 position = transform.position;
		Vector3 vector = default;
		_0024SKrJkh = vector;
		Transform transform2 = rightHandFollower.transform;
		Vector3 position2 = transform2.position;
		_0024WUaRrb = vector;
		Transform transform3 = headCollider.transform;
		Vector3 position3 = transform3.position;
		_0024dCCAor = vector;
		_0024Qyvjnh = 0;
		Transform transform4 = base.transform;
		Vector3 position4 = transform4.position;
		_0024JotOpT = vector;
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0x1A639B4", Offset = "0x1A5F9B4", Length = "0x1F0")]
	public void _0024YsWynl(Vector3 _1)
	{
		if ((object)this != null)
		{
			Transform transform = base.transform;
			bool flag = (object)transform == null;
			Player player = this;
			if (!flag)
			{
				Vector3 position = transform.position;
				Vector3 position2 = (transform.position = _1 + _1);
				Transform transform2 = base.transform;
				bool flag2 = (object)transform2 == null;
				player = this;
				if (!flag2)
				{
					Vector3 position3 = transform2.position;
					bool flag3 = (object)_0024mIEuoK == null;
					player = this;
					if (!flag3)
					{
						_0024mIEuoK.position = position2;
						bool flag4 = (object)_0024mIEuoK == null;
						player = this;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [3CD4870]
							object obj = 0;
							object obj2 = obj;
							// not recovered: Unmanaged memory load: [v227 @ X8_v5+98]
							object obj3 = 0;
							_0024mIEuoK.linearVelocity = (Vector3)obj3;
							Vector3 vector2 = _0024ZxhPXT();
							bool flag5 = (object)leftHandFollower == null;
							player = this;
							if (!flag5)
							{
								leftHandFollower.position = (Vector3)obj3;
								Vector3 vector3 = _0024mxKqLx();
								bool flag6 = (object)rightHandFollower == null;
								player = this;
								if (!flag6)
								{
									rightHandFollower.position = (Vector3)obj3;
									bool flag7 = (object)leftHandFollower == null;
									player = this;
									if (!flag7)
									{
										Vector3 position4 = leftHandFollower.position;
										_0024SKrJkh = (Vector3)obj3;
										// not recovered: Unmanaged memory load: [v64 @ X8_v6+4]
										_ = 0;
										// not recovered: Unmanaged memory load: [v64 @ X8_v6+8]
										_ = 0;
										bool flag8 = (object)rightHandFollower == null;
										player = this;
										if (!flag8)
										{
											Vector3 position5 = rightHandFollower.position;
											_0024WUaRrb = (Vector3)obj3;
											// not recovered: Unmanaged memory load: [v64 @ X8_v6+4]
											_ = 0;
											// not recovered: Unmanaged memory load: [v64 @ X8_v6+8]
											_ = 0;
											bool flag9 = (object)headCollider == null;
											player = this;
											if (!flag9)
											{
												Transform transform3 = headCollider.transform;
												bool flag10 = (object)transform3 == null;
												player = this;
												if (!flag10)
												{
													Vector3 position6 = transform3.position;
													_0024dCCAor = (Vector3)obj3;
													// not recovered: Unmanaged memory load: [v64 @ X8_v6+4]
													_ = 0;
													// not recovered: Unmanaged memory load: [v64 @ X8_v6+8]
													_ = 0;
													Transform transform4 = base.transform;
													bool flag11 = (object)transform4 == null;
													player = this;
													if (!flag11)
													{
														Vector3 position7 = transform4.position;
														Vector3[] array = _0024qZDnac;
														_0024JotOpT = (Vector3)obj3;
														// not recovered: Unmanaged memory load: [v64 @ X8_v6+4]
														_ = 0;
														// not recovered: Unmanaged memory load: [v64 @ X8_v6+8]
														_ = 0;
														bool flag12 = _0024qZDnac == null;
														player = this;
														if (!flag12)
														{
															object obj4 = 0;
															object obj5 = 0;
															object obj10;
															do
															{
																bool flag13 = (nint)obj4 >= array.Length;
																player = this;
																if (!flag13)
																{
																	bool flag14 = (nint)obj4 < array.Length;
																	object obj6 = !flag14;
																	if (obj6 == null)
																	{
																		object obj7 = obj;
																		object obj8 = (object)array + obj5;
																		obj5 += 12;
																		obj4++;
																		// not recovered: Unmanaged memory load: [v251 @ X11_v5+98]
																		object obj9 = 0;
																		// not recovered: Unmanaged memory load: [v29 @ X11_v6+8]
																		_ = 0;
																		array = _0024qZDnac;
																		bool flag15 = _0024qZDnac == null;
																		obj10 = !flag15;
																		player = this;
																		continue;
																	}
																	throw new IndexOutOfRangeException();
																}
																object obj11 = obj;
																// not recovered: Unmanaged memory load: [v178 @ X8_v2+98]
																object obj12 = 0;
																player._0024NRaMBF = (Vector3)obj12;
																// not recovered: Unmanaged memory load: [v183 @ X9_v2+8]
																_ = 0;
																// not recovered: Unmanaged memory load: [v178 @ X8_v2+98]
																object obj13 = 0;
																player.wasLeftHandTouching = false;
																player._0024jCQtCB = (Vector3)obj13;
																// not recovered: Unmanaged memory load: [v186 @ X8_v3+8]
																_ = 0;
																return;
															}
															while (obj10 != null);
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
		throw new NullReferenceException();
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0x1A63FE4", Offset = "0x1A5FFE4", Length = "0x130")]
	public void _0024kfgjds()
	{
		Vector3 vector = _0024ZxhPXT();
		Vector3 vector2 = default;
		_0024SKrJkh = vector2;
		Vector3 vector3 = _0024mxKqLx();
		_0024WUaRrb = vector2;
		leftHandFollower.position = _0024SKrJkh;
		rightHandFollower.position = _0024WUaRrb;
		Transform transform = headCollider.transform;
		Vector3 position = transform.position;
		_0024dCCAor = _0024WUaRrb;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
		_ = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
		_ = 0;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		_0024JotOpT = _0024WUaRrb;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
		_ = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
		_ = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v167 @ X9_v3+98]
		object obj3 = 0;
		_0024NRaMBF = (Vector3)obj3;
		// not recovered: Unmanaged memory load: [v168 @ X10_v3+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v167 @ X9_v3+98]
		object obj4 = 0;
		Vector3[] array = _0024qZDnac;
		_0024jCQtCB = (Vector3)obj4;
		// not recovered: Unmanaged memory load: [v55 @ X10_v4+8]
		_ = 0;
		object obj5 = 0;
		object obj6 = 0;
		while (true)
		{
			if ((nint)obj6 < array.Length)
			{
				bool flag = (nint)obj6 < array.Length;
				object obj7 = !flag;
				if (obj7 != null)
				{
					break;
				}
				object obj8 = obj;
				object obj9 = (object)array + obj5;
				obj5 += 12;
				obj6++;
				// not recovered: Unmanaged memory load: [v185 @ X12_v5+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v23 @ X12_v6+8]
				_ = 0;
				array = _0024qZDnac;
				bool flag2 = _0024qZDnac == null;
				object obj11 = !flag2;
				if (obj11 == null)
				{
					throw new NullReferenceException();
				}
				continue;
			}
			wasLeftHandTouching = false;
			return;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600128F")]
	[Address(RVA = "0x1A63BA4", Offset = "0x1A5FBA4", Length = "0x220")]
	private Vector3 _0024ZxhPXT()
	{
		Vector3 vector = _0024oIqFVX(leftHandTransform, leftHandOffset);
		Vector3 result;
		if ((object)headCollider != null)
		{
			Transform transform = headCollider.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				object obj = leftHandOffset - leftHandOffset;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+F4]
				nint num = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+F4]
				object obj2 = num - 0;
				// not recovered: Unmanaged memory load: [3CD47E8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+F8]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+F8]
				object obj4 = num2 - 0;
				object obj5 = obj * obj;
				object obj6 = obj2 * obj2;
				object obj7 = obj5 + obj6;
				object obj8 = obj4 * obj4;
				object obj9 = obj8 + obj7;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)maxArmLength))
				{
					result = ((Player)obj3)._0024oIqFVX(leftHandTransform, leftHandOffset);
					goto IL_027c;
				}
				if ((object)headCollider != null)
				{
					Transform transform2 = headCollider.transform;
					if ((object)transform2 != null)
					{
						Vector3 position2 = transform2.position;
						Vector3 vector2 = ((Player)position2)._0024oIqFVX(leftHandTransform, leftHandOffset);
						if ((object)headCollider != null)
						{
							Transform transform3 = headCollider.transform;
							if ((object)transform3 != null)
							{
								Vector3 position3 = transform3.position;
								result = (Vector3)obj3;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+F8]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [A1DF8C]
								if (num3 <= 0)
								{
								}
								goto IL_027c;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_027c:
		return result;
	}

	[Token(Token = "0x6001290")]
	[Address(RVA = "0x1A63DC4", Offset = "0x1A5FDC4", Length = "0x220")]
	private Vector3 _0024mxKqLx()
	{
		Vector3 vector = _0024oIqFVX(rightHandTransform, rightHandOffset);
		Vector3 result;
		if ((object)headCollider != null)
		{
			Transform transform = headCollider.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				object obj = rightHandOffset - rightHandOffset;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+E8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+E8]
				object obj2 = num - 0;
				// not recovered: Unmanaged memory load: [3CD47E8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+EC]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+EC]
				object obj4 = num2 - 0;
				object obj5 = obj * obj;
				object obj6 = obj2 * obj2;
				object obj7 = obj5 + obj6;
				object obj8 = obj4 * obj4;
				object obj9 = obj8 + obj7;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)maxArmLength))
				{
					result = ((Player)obj3)._0024oIqFVX(rightHandTransform, rightHandOffset);
					goto IL_027c;
				}
				if ((object)headCollider != null)
				{
					Transform transform2 = headCollider.transform;
					if ((object)transform2 != null)
					{
						Vector3 position2 = transform2.position;
						Vector3 vector2 = ((Player)position2)._0024oIqFVX(rightHandTransform, rightHandOffset);
						if ((object)headCollider != null)
						{
							Transform transform3 = headCollider.transform;
							if ((object)transform3 != null)
							{
								Vector3 position3 = transform3.position;
								result = (Vector3)obj3;
								// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
								// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+EC]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [A1DF8C]
								if (num3 <= 0)
								{
								}
								goto IL_027c;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_027c:
		return result;
	}

	[Token(Token = "0x6001291")]
	[Address(RVA = "0x1A64114", Offset = "0x1A60114", Length = "0x80")]
	private Vector3 _0024oIqFVX(Transform _1, Vector3 _2)
	{
		if ((object)_1 != null)
		{
			Vector3 position = _1.position;
			Quaternion rotation = _1.rotation;
			return (Quaternion)_2 * _2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6001292")]
	[Address(RVA = "0x1A64194", Offset = "0x1A60194", Length = "0xFD8")]
	private unsafe void Update()
	{
		bool flag3;
		bool flag4;
		object obj10;
		object obj13;
		object obj14;
		object obj15;
		object obj23;
		object obj26;
		Vector3 vector4;
		Vector3 _2;
		object obj28 = default;
		object obj32 = default;
		object obj35;
		object obj37;
		object obj38;
		object obj40;
		object obj24;
		if (~(seated ? 1u : 0u) != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v896 @ X0_v8+98]
			object obj3 = 0;
			if ((bool)(UnityEngine.Object)obj3)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v942 @ X0_v225+98]
				object obj5 = 0;
				bool flag = ((WarNet)obj5)._0024qpRVuG;
				bool flag2 = !flag;
				object obj6 = !flag2;
				if (obj6 != null)
				{
					goto IL_0005;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4908]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v938 @ X8_v17+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v939 @ X8_v18+A]
			if ((nint)0 != 0)
			{
				Transform transform = bodyCollider.transform;
				Transform transform2 = headCollider.transform;
				Vector3 eulerAngles = transform2.eulerAngles;
				transform.eulerAngles = (Vector3)0;
				Transform transform3 = headCollider.transform;
				Vector3 position = transform3.position;
				_0024dCCAor = (Vector3)0;
				int num69 = 0;
				Vector3 vector = _0024ZxhPXT();
				_0024SKrJkh = (Vector3)0;
				int num70 = 0;
				Vector3 vector2 = _0024mxKqLx();
				_0024WUaRrb = (Vector3)0;
				int num71 = 0;
				leftHandFollower.position = _0024SKrJkh;
				rightHandFollower.position = _0024WUaRrb;
				wasLeftHandTouching = false;
				Transform transform4 = base.transform;
				Vector3 position2 = transform4.position;
				_0024JotOpT = _0024WUaRrb;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
				int num72 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
				int num73 = 0;
				return;
			}
			flag3 = Blades._0024kZiQZQ(0);
			flag4 = Blades._0024kZiQZQ(1);
			if (flag3)
			{
				wasLeftHandTouching = false;
			}
			if (flag4)
			{
				wasRightHandTouching = false;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v966 @ X8_v24+98]
			object obj12 = 0;
			obj13 = obj12;
			// not recovered: Unmanaged memory load: [v710 @ X8_v25+4]
			obj14 = 0;
			// not recovered: Unmanaged memory load: [v710 @ X8_v25+8]
			obj15 = 0;
			float deltaTime = Time.deltaTime;
			object obj16 = obj10;
			// not recovered: Unmanaged memory load: [v968 @ X8_v26+98]
			object obj17 = 0;
			Transform transform5 = bodyCollider.transform;
			Transform transform6 = headCollider.transform;
			Vector3 eulerAngles2 = transform6.eulerAngles;
			// not recovered: Unmanaged memory load: [v969 @ X8_v27+24]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v969 @ X8_v27+24]
			object obj18 = num + 0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
			object obj20 = default;
			object obj19 = obj18 * obj20;
			object obj22 = default;
			object obj21 = obj19 * obj22;
			obj23 = obj21 * obj22;
			transform5.eulerAngles = (Vector3)0;
			Vector3 vector3 = _0024ZxhPXT();
			obj24 = this + 80;
			bool flag5 = !flag3;
			object obj25 = !flag5;
			obj26 = 0;
			vector4 = (Vector3)0;
			if (obj25 == null)
			{
				object obj27 = 0 - _0024SKrJkh;
				Vector3 _ = (Vector3)(obj23 + obj27);
				bool flag6 = _0024fzjsan(_0024SKrJkh, minimumRaycastDistance, _, defaultPrecision, out _2, _6: true);
				bool flag7 = !flag6;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
				obj28 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
				obj26 = 0;
				vector4 = _0024SKrJkh;
				if (!flag7)
				{
					object obj29;
					object obj30;
					object obj31;
					if (~(wasLeftHandTouching ? 1u : 0u) == 0)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
						obj29 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
						obj30 = 0;
						obj31 = obj24;
					}
					else
					{
						obj29 = obj32;
						obj30 = 0;
						obj31 = (object)(&_2);
					}
					Vector3 vector5 = _0024ZxhPXT();
					object obj33 = obj10;
					object obj34 = obj30;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
					obj35 = obj34 - 0;
					object obj36 = obj29;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
					obj37 = obj36 - 0;
					obj38 = obj31 - _0024SKrJkh;
					// not recovered: Unmanaged memory load: [v1214 @ X8_v121+98]
					object obj39 = 0;
					// not recovered: Unmanaged memory load: [v1054 @ X8_v122+4]
					obj28 = 0;
					// not recovered: Unmanaged memory load: [v1054 @ X8_v122+8]
					obj26 = 0;
					vector4 = (Vector3)obj39;
					_0024mIEuoK.linearVelocity = (Vector3)obj39;
					obj40 = 1;
					goto IL_172d;
				}
			}
			obj38 = obj13;
			obj37 = obj14;
			obj35 = obj15;
			obj40 = 0;
			goto IL_172d;
		}
		goto IL_0005;
		IL_0005:
		Transform transform7 = bodyCollider.transform;
		Transform transform8 = headCollider.transform;
		Vector3 eulerAngles3 = transform8.eulerAngles;
		transform7.eulerAngles = (Vector3)0;
		_0024kfgjds();
		return;
		IL_1a6b:
		bool flag8 = obj40 == null;
		double num3;
		double num2 = num3;
		object obj42;
		object obj41 = obj42;
		double num5;
		double num4 = num5;
		Vector3 vector7;
		Vector3 vector6 = vector7;
		if (!flag8)
		{
			goto IL_11a5;
		}
		goto IL_1435;
		IL_1c6c:
		bool flag9;
		object obj43 = (flag9 ? 1 : 0) ^ 1;
		goto IL_1993;
		IL_07cb:
		object obj45;
		object obj44 = obj45 & 1;
		bool flag10 = obj44 == null;
		object obj46 = !flag10;
		object obj47;
		object obj48;
		object obj49;
		object obj50;
		object obj51;
		if (obj46 == null)
		{
			bool flag11 = (byte)(~(wasRightHandTouching ? 1u : 0u)) != 0;
			obj28 = obj47;
			obj14 = obj48;
			obj13 = obj49;
			obj15 = obj50;
			obj42 = obj45;
			obj26 = obj51;
			if (flag11)
			{
				goto IL_08ba;
			}
		}
		object obj52 = obj38 + obj49;
		obj28 = obj37 + obj48;
		obj26 = obj35 + obj50;
		double num6 = (double)obj52 * 0.5;
		double num7 = (double)obj28 * 0.5;
		double num8 = (double)obj26 * 0.5;
		obj42 = obj45;
		goto IL_08ec;
		IL_08ba:
		num6 = (double)obj38 + (double)obj13;
		num7 = (double)obj37 + (double)obj14;
		num8 = (double)obj35 + (double)obj15;
		goto IL_08ec;
		IL_1612:
		leftHandFollower.position = _0024SKrJkh;
		rightHandFollower.position = _0024WUaRrb;
		bool flag12;
		wasLeftHandTouching = flag12;
		bool flag13;
		wasRightHandTouching = flag13;
		return;
		IL_08ec:
		float radius = headCollider.radius;
		Transform transform9 = headCollider.transform;
		Vector3 position3 = transform9.position;
		double num9 = num6 + (double)radius;
		double num10 = num7 + (double)obj28;
		double num11 = num8 + (double)obj26;
		float num12 = defaultPrecision;
		Vector3 _3 = num9 - _0024dCCAor;
		double num13 = num10;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
		double num14 = num13 - 0.0;
		double num15 = num11;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
		double num16 = num15 - 0.0;
		bool flag14 = _0024fzjsan(_0024dCCAor, radius, _3, defaultPrecision, out _2, _6: false);
		bool flag15 = !flag14;
		float num17 = (float)num16;
		Vector3 vector8 = (Vector3)radius;
		bool flag16 = false;
		object obj53 = 0;
		RaycastHit hitInfo;
		if (!flag15)
		{
			Transform transform10 = headCollider.transform;
			Vector3 position4 = transform10.position;
			Transform transform11 = headCollider.transform;
			Vector3 position5 = transform11.position;
			num6 = (double)_2 - (double)_0024dCCAor;
			double num18 = (double)obj32;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
			num7 = num18 - 0.0;
			double num19 = 0.0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
			num8 = num19 - 0.0;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			object obj54 = _0024dCCAor - _0024dCCAor;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
			nint num20 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
			object obj55 = num20 - 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
			nint num21 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
			object obj56 = num21 - 0;
			double num22 = num6 + (double)obj54;
			double num23 = num7 + (double)obj55;
			double num24 = num8 + (double)obj56;
			float radius2 = headCollider.radius;
			float num25 = radius2 * defaultPrecision;
			float num26 = num25;
			// not recovered: Unmanaged memory load: [A1DBEC]
			float num27 = num26 * 0f;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
			num17 = 0f + num27;
			if (Physics.Raycast(_0024dCCAor, (Vector3)num22, out hitInfo, num17, (int)locomotionEnabledLayers))
			{
				Transform transform12 = headCollider.transform;
				Vector3 position6 = transform12.position;
				num6 = (double)_0024dCCAor - (double)_0024dCCAor;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
				double num28 = 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+6C]
				num7 = num28 - 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
				double num29 = 0.0;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+70]
				num8 = num29 - 0.0;
			}
			vector8 = (Vector3)num22;
			flag16 = false;
			_3 = (Vector3)num23;
			num14 = num24;
			obj53 = 1;
		}
		object obj57 = obj10;
		// not recovered: Unmanaged memory load: [v1268 @ X8_v35+98]
		object obj58 = 0;
		double num30 = num8;
		// not recovered: Unmanaged memory load: [v1269 @ X8_v36+8]
		num5 = num30 - 0.0;
		double num31 = num7;
		// not recovered: Unmanaged memory load: [v1269 @ X8_v36+4]
		double num32 = num31 - 0.0;
		double num33 = num6 - (double)obj58;
		double num34 = num33 * num33;
		double num35 = num32 * num32;
		double num36 = num34 + num35;
		double num37 = num5 * num5;
		double num38 = num37 + num36;
		// not recovered: Unmanaged memory load: [A1D78C]
		num3 = 0.0;
		// not recovered: Unmanaged memory load: [A1D78C]
		bool flag17 = num38 < 0.0;
		vector7 = (Vector3)num38;
		if (!flag17)
		{
			Transform transform13 = base.transform;
			Transform transform14 = base.transform;
			Vector3 position7 = transform14.position;
			num5 = num8 + num5;
			num3 = num7 + num3;
			vector7 = (transform13.position = (Vector3)(num6 + num38));
		}
		Transform transform15 = headCollider.transform;
		Vector3 position8 = transform15.position;
		_0024dCCAor = vector7;
		Vector3 vector10 = _0024ZxhPXT();
		bool flag18 = !flag3;
		object obj59 = !flag18;
		if (obj59 != null)
		{
			goto IL_0e5e;
		}
		num12 = defaultPrecision;
		_3 = vector7 - _0024SKrJkh;
		double num39 = num3;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
		num14 = num39 - 0.0;
		double num40 = num5;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
		double num41 = num40 - 0.0;
		object obj60 = obj40 & 1;
		object obj62;
		bool flag19;
		if (obj60 != null)
		{
			object obj61 = obj42 & 1;
			if (obj61 != null)
			{
				obj62 = 0;
				goto IL_1889;
			}
		}
		else
		{
			flag19 = wasLeftHandTouching;
			bool flag20 = !wasLeftHandTouching;
			object obj63 = !flag20;
			object obj64 = ~obj63;
			object obj65 = ((obj64 != null) ? ((object)1) : obj42);
			object obj66 = obj65 & 1;
			bool flag21 = obj66 == null;
			object obj67 = !flag21;
			if (obj67 != null)
			{
				goto IL_1c59;
			}
		}
		flag19 = wasRightHandTouching;
		goto IL_1c59;
		IL_1c59:
		obj62 = (flag19 ? 1 : 0) ^ 1;
		goto IL_1889;
		IL_1961:
		Vector3 vector11 = _0024mxKqLx();
		bool flag22 = !flag4;
		object obj68 = !flag22;
		if (obj68 != null)
		{
			goto IL_0ffa;
		}
		num12 = defaultPrecision;
		_3 = vector7 - _0024WUaRrb;
		double num42 = num3;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
		num14 = num42 - 0.0;
		double num43 = num5;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
		double num44 = num43 - 0.0;
		object obj69 = obj40 & 1;
		if (obj69 != null)
		{
			object obj70 = obj42 & 1;
			if (obj70 != null)
			{
				obj43 = 0;
				goto IL_1993;
			}
		}
		else
		{
			flag9 = wasLeftHandTouching;
			bool flag23 = !wasLeftHandTouching;
			object obj71 = !flag23;
			object obj72 = ~obj71;
			object obj73 = ((obj72 != null) ? ((object)1) : obj42);
			object obj74 = obj73 & 1;
			bool flag24 = obj74 == null;
			object obj75 = !flag24;
			if (obj75 != null)
			{
				goto IL_1c6c;
			}
		}
		flag9 = wasRightHandTouching;
		goto IL_1c6c;
		IL_0e5e:
		Vector3 vector12 = _0024ZxhPXT();
		_0024SKrJkh = vector7;
		goto IL_1961;
		IL_0ffa:
		Vector3 vector13 = _0024mxKqLx();
		_0024WUaRrb = vector7;
		_0024NJTYBq();
		object obj76 = obj42 | obj40;
		if ((nint)obj76 == 1)
		{
			goto IL_1050;
		}
		obj42 = 0;
		goto IL_1a6b;
		IL_11a5:
		Vector3 vector14 = _0024ZxhPXT();
		object obj77 = vector7 - _0024SKrJkh;
		double num45 = num3;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
		double num46 = num45 - 0.0;
		double num47 = num5;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
		double num48 = num47 - 0.0;
		object obj78 = obj77 * obj77;
		double num49 = num46 * num46;
		double num50 = (double)obj78 + num49;
		double num51 = num48 * num48;
		double num52 = num50 + num51;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		bool flag25 = !(num52 > (double)unStickDistance);
		num2 = unStickDistance;
		vector6 = (Vector3)num52;
		if (!flag25)
		{
			Transform transform16 = headCollider.transform;
			Vector3 position9 = transform16.position;
			Vector3 vector15 = _0024ZxhPXT();
			Transform transform17 = headCollider.transform;
			Vector3 position10 = transform17.position;
			Vector3 vector16 = _0024ZxhPXT();
			Transform transform18 = headCollider.transform;
			Vector3 position11 = transform18.position;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			double num53 = num52 - num52;
			bool flag26 = !flag14;
			object obj79 = !flag26;
			if (obj79 == null)
			{
			}
			float maxDistance = (float)num5 - minimumRaycastDistance;
			float radius3 = minimumRaycastDistance * defaultPrecision;
			if (!Physics.SphereCast((Vector3)num52, radius3, (Vector3)num53, out hitInfo, maxDistance, (int)locomotionEnabledLayers))
			{
				Vector3 vector17 = _0024ZxhPXT();
				_0024SKrJkh = (Vector3)num52;
				float unStickDistance2 = unStickDistance;
				num2 = unStickDistance;
				obj53 = 1;
				obj41 = obj42;
				flag12 = false;
				num4 = num5;
				vector6 = (Vector3)num52;
				goto IL_1b6d;
			}
			num2 = unStickDistance;
			obj53 = 1;
			vector6 = (Vector3)num52;
		}
		obj41 = obj42;
		flag12 = true;
		num4 = num5;
		goto IL_1b6d;
		IL_1b6d:
		if (obj41 != null)
		{
			Vector3 vector18 = _0024mxKqLx();
			object obj80 = vector6 - _0024WUaRrb;
			double num54 = num2;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
			double num55 = num54 - 0.0;
			double num56 = num4;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
			double num57 = num56 - 0.0;
			object obj81 = obj80 * obj80;
			double num58 = num55 * num55;
			double num59 = (double)obj81 + num58;
			double num60 = num57 * num57;
			double num61 = num59 + num60;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (num61 > (double)unStickDistance)
			{
				Transform transform19 = headCollider.transform;
				Vector3 position12 = transform19.position;
				Vector3 vector19 = _0024mxKqLx();
				Transform transform20 = headCollider.transform;
				Vector3 position13 = transform20.position;
				Vector3 vector20 = _0024mxKqLx();
				Transform transform21 = headCollider.transform;
				Vector3 position14 = transform21.position;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				double num62 = num61 - num61;
				bool flag27 = obj53 == null;
				object obj82 = !flag27;
				if (obj82 == null)
				{
				}
				float maxDistance2 = (float)num4 - minimumRaycastDistance;
				float radius4 = minimumRaycastDistance * defaultPrecision;
				if (!Physics.SphereCast((Vector3)num61, radius4, (Vector3)num62, out hitInfo, maxDistance2, (int)locomotionEnabledLayers))
				{
					Vector3 vector21 = _0024mxKqLx();
					_0024WUaRrb = (Vector3)num61;
					float unStickDistance3 = unStickDistance;
					flag13 = false;
					goto IL_1612;
				}
			}
			flag13 = true;
		}
		else
		{
			flag13 = false;
		}
		goto IL_1612;
		IL_1889:
		bool flag28 = obj62 == null;
		bool flag29 = !flag28;
		bool flag30 = _0024fzjsan(_0024SKrJkh, minimumRaycastDistance, _3, num12, out _2, flag29);
		bool flag31 = !flag30;
		num17 = (float)num41;
		vector8 = (Vector3)minimumRaycastDistance;
		flag16 = flag29;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
		num3 = 0.0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
		num5 = 0.0;
		vector7 = _0024SKrJkh;
		if (flag31)
		{
			goto IL_0e5e;
		}
		obj24 = _2;
		int num74 = 0;
		num17 = (float)num41;
		vector8 = (Vector3)minimumRaycastDistance;
		flag16 = flag29;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+54]
		num3 = 0.0;
		obj40 = 1;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+58]
		num5 = 0.0;
		vector7 = _0024SKrJkh;
		goto IL_1961;
		IL_172d:
		Vector3 vector22 = _0024mxKqLx();
		object obj83 = this + 92;
		bool flag32 = !flag4;
		object obj84 = !flag32;
		if (obj84 == null)
		{
			object obj85 = vector4 - _0024WUaRrb;
			Vector3 _4 = (Vector3)(obj23 + obj85);
			bool flag33 = _0024fzjsan(_0024WUaRrb, minimumRaycastDistance, _4, defaultPrecision, out _2, _6: true);
			bool flag34 = !flag33;
			object obj86 = default;
			obj28 = obj86;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
			obj26 = 0;
			if (!flag34)
			{
				object obj87;
				object obj88;
				object obj89;
				if (~(wasRightHandTouching ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
					obj87 = 0;
					obj88 = this + 100;
					obj89 = obj83;
				}
				else
				{
					obj88 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _2, 8));
					obj89 = (object)(&_2);
					obj87 = obj32;
				}
				Vector3 vector23 = _0024mxKqLx();
				object obj90 = obj10;
				object obj91 = obj88;
				// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
				obj15 = obj91 - 0;
				obj14 = obj87 - obj86;
				obj13 = obj89 - _0024WUaRrb;
				// not recovered: Unmanaged memory load: [v1235 @ X8_v115+98]
				object obj92 = 0;
				// not recovered: Unmanaged memory load: [v1135 @ X8_v116+4]
				obj28 = 0;
				// not recovered: Unmanaged memory load: [v1135 @ X8_v116+8]
				obj26 = 0;
				_0024mIEuoK.linearVelocity = (Vector3)obj92;
				object obj93 = obj40 & 1;
				bool flag35 = obj93 == null;
				object obj94 = !flag35;
				obj42 = 1;
				// not recovered: Unmanaged memory load: [v1135 @ X8_v116+4]
				obj47 = 0;
				obj48 = obj14;
				obj49 = obj13;
				obj50 = obj15;
				obj45 = 1;
				// not recovered: Unmanaged memory load: [v1135 @ X8_v116+8]
				obj51 = 0;
				if (obj94 == null)
				{
					goto IL_0782;
				}
				goto IL_07cb;
			}
		}
		object obj95 = obj40 & 1;
		bool flag36 = obj95 == null;
		obj42 = 0;
		if (flag36)
		{
			goto IL_0782;
		}
		obj47 = obj28;
		obj48 = obj14;
		obj49 = obj13;
		obj50 = obj15;
		obj45 = 0;
		obj51 = obj26;
		goto IL_07cb;
		IL_1050:
		bool flag37 = (byte)(~(disableMovement ? 1u : 0u)) != 0;
		object obj96 = !flag37;
		if (obj96 == null)
		{
			object obj97 = _0024NRaMBF * _0024NRaMBF;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+CC]
			nint num63 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+CC]
			object obj98 = num63 * 0;
			object obj99 = obj97 + obj98;
			object obj100 = default;
			vector7 = (Vector3)(obj99 + obj100);
			num3 = velocityLimit;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			if (vector7 > (object)velocityLimit)
			{
				object obj101 = this + 200;
				// not recovered: Method not found @194AC94
				float num64 = (float)vector7 * jumpMultiplier;
				if (num64 > maxJumpSpeed)
				{
					object obj102 = this + 200;
					// not recovered: Method not found @198C704
					num5 *= (double)maxJumpSpeed;
					float num65 = maxJumpSpeed * maxJumpSpeed;
					vector7 = (Vector3)(num64 * maxJumpSpeed);
					num3 = num65;
				}
				else
				{
					double num66 = jumpMultiplier;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+D0]
					num5 = num66 * 0.0;
					float num67 = jumpMultiplier;
					// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+CC]
					float num68 = num67 * 0f;
					vector7 = jumpMultiplier * _0024NRaMBF;
					num3 = num68;
				}
				_0024mIEuoK.linearVelocity = vector7;
				bool flag38 = obj40 == null;
				object obj103 = !flag38;
				num2 = num3;
				obj41 = obj42;
				num4 = num5;
				vector6 = vector7;
				if (obj103 != null)
				{
					goto IL_11a5;
				}
				goto IL_1435;
			}
		}
		goto IL_1a6b;
		IL_0782:
		bool flag39 = (byte)(~(wasLeftHandTouching ? 1u : 0u)) != 0;
		obj47 = obj28;
		obj48 = obj14;
		obj49 = obj13;
		obj50 = obj15;
		obj45 = obj42;
		obj51 = obj26;
		if (!flag39)
		{
			goto IL_07cb;
		}
		goto IL_08ba;
		IL_1435:
		flag12 = false;
		goto IL_1b6d;
		IL_1993:
		bool flag40 = obj43 == null;
		bool flag41 = !flag40;
		bool flag42 = _0024fzjsan(_0024WUaRrb, minimumRaycastDistance, _3, num12, out _2, flag41);
		bool flag43 = !flag42;
		num17 = (float)num44;
		vector8 = (Vector3)minimumRaycastDistance;
		flag16 = flag41;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
		num3 = 0.0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
		num5 = 0.0;
		vector7 = _0024WUaRrb;
		if (flag43)
		{
			goto IL_0ffa;
		}
		obj83 = _2;
		int num75 = 0;
		_0024NJTYBq();
		num17 = (float)num44;
		vector8 = (Vector3)minimumRaycastDistance;
		flag16 = flag41;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+60]
		num3 = 0.0;
		obj42 = 1;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+64]
		num5 = 0.0;
		vector7 = _0024WUaRrb;
		goto IL_1050;
	}

	[Token(Token = "0x6001293")]
	[Address(RVA = "0x1A6516C", Offset = "0x1A6116C", Length = "0x3C4")]
	private bool _0024fzjsan(Vector3 _1, float _2, Vector3 _3, float _4, out Vector3 _5, bool _6)
	{
		float num = _2 * _4;
		float num4 = default;
		float num6 = default;
		if (_0024FtanBA(_1, num, _3, _4, out _5, out var _7))
		{
			Collider collider = _7.collider;
			if ((object)collider != null)
			{
				// not recovered: Unmanaged memory load: [3CD8610]
				object obj = 0;
				// not recovered: Method not found @1E45870
				UnityEngine.Object obj2 = default;
				float num2;
				if (obj2 != null)
				{
					if ((object)obj2 == null)
					{
						goto IL_03c5;
					}
					// not recovered: Unmanaged memory load: [v119 @ X0_v27 (UnityEngine.Object)+20]
					num2 = 0f;
				}
				else if (_6)
				{
					// not recovered: Unmanaged memory load: [A1DFD4]
					num2 = 0f;
				}
				else
				{
					num2 = defaultSlideFactor;
				}
				// not recovered: Unmanaged memory load: [3CD4860]
				object obj3 = 0;
				object obj4 = _1 + _3;
				object obj5 = default;
				float num3 = num4 + (float)obj5;
				object obj6 = default;
				float num5 = num6 + (float)obj6;
				object obj8 = default;
				object obj7 = obj8 * obj8;
				object obj9 = 0 * 0;
				object obj10 = obj3;
				// not recovered: Unmanaged memory load: [v342 @ X8_v29+98]
				object obj11 = 0;
				float num7 = num5 - _5.z;
				object obj12 = obj7 + obj9;
				object obj14 = default;
				object obj13 = obj14 * obj14;
				object obj15 = obj13 + obj12;
				float num8 = (float)obj4 - _5.x;
				float num9 = num3 - _5.y;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
				{
					float num10 = num8 * (float)obj8;
					float num11 = num9 * 0f;
					float num12 = num7 * (float)obj14;
					float num13 = num10 + num11;
					float num14 = num12 + num13;
					float num15 = num14 / (float)obj15;
					float num16 = (float)obj8 * num15;
					num8 -= num16;
				}
				Vector3 vector = (Vector3)(num2 * num8);
				float num17 = _4 * _4;
				bool flag = _0024FtanBA((Vector3)_5.x, _2, vector, num17, out _5, out _7);
				bool flag2 = !flag;
				object obj16 = !flag2;
				if (obj16 == null)
				{
					float _8 = num17 * _4;
					Vector3 vector2 = _5.x + vector;
					Vector3 _9 = obj4 - vector2;
					if (!_0024FtanBA(vector2, _2, _9, _8, out _5, out _7))
					{
						_5.z = _5.z;
						_5.x = _5.x;
						_5.y = _5.y;
						return true;
					}
				}
				return true;
			}
			goto IL_03c5;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj17 = 0;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF8C]
		float num18;
		if (num6 > 0f)
		{
			num18 = (float)_3 / num6;
		}
		else
		{
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v166 @ X8_v17+98]
			object obj19 = 0;
			num18 = (float)obj19;
		}
		float num19 = num;
		// not recovered: Unmanaged memory load: [A1D910]
		float num20 = num19 * 0f;
		float num21 = _4;
		// not recovered: Unmanaged memory load: [A1DA68]
		float _10 = num21 * 0f;
		float num22 = num;
		// not recovered: Unmanaged memory load: [A1DA68]
		float _11 = num22 * 0f;
		float num23 = num20 + num6;
		Vector3 _12 = (Vector3)(num23 * num18);
		if (_0024FtanBA(_1, _11, _12, _10, out _5, out _7))
		{
			_5.x = (float)_1;
			_5.y = num4;
			_5.z = num6;
			return true;
		}
		object obj20 = obj17;
		// not recovered: Unmanaged memory load: [v365 @ X8_v14+98]
		object obj21 = 0;
		_5.x = (float)obj21;
		// not recovered: Unmanaged memory load: [v367 @ X8_v15+8]
		_5.z = 0f;
		return false;
		IL_03c5:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6001294")]
	[Address(RVA = "0x1A65718", Offset = "0x1A61718", Length = "0x478")]
	private bool _0024FtanBA(Vector3 _1, float _2, Vector3 _3, float _4, out Vector3 _5, out RaycastHit _6)
	{
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num2 = default;
		float num = num2 * _4;
		double num3 = 1.0 - (double)_4;
		double num4 = num3 * (double)num2;
		object obj = default;
		float maxDistance = (float)num4 + (float)obj;
		Vector3 vector = default;
		float num9 = default;
		float y = default;
		if (Physics.SphereCast(vector, num, _3, out _6, maxDistance, (int)locomotionEnabledLayers))
		{
			object obj3 = default;
			object obj2 = _6.m_Normal * obj3;
			// not recovered: Unmanaged memory load: [_6 @ X2 (UnityEngine.RaycastHit&)+14]
			float num5 = 0f * num2;
			float num6 = (float)_6.m_Point + (float)obj2;
			// not recovered: Unmanaged memory load: [_6 @ X2 (UnityEngine.RaycastHit&)+8]
			float num7 = 0f + num5;
			_5.x = num6;
			_5.z = num7;
			float num8 = num7 - num9;
			Vector3 direction = num6 - vector;
			float num10 = _4 * _4;
			float num11 = num * _4;
			float num12 = num8 * num8;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			double num13 = 1.0 - (double)num10;
			double num14 = num13 * (double)num2;
			float maxDistance2 = (float)num14 + num12;
			bool flag = Physics.SphereCast(vector, num11, direction, out var hitInfo, maxDistance2, (int)locomotionEnabledLayers);
			float num15 = _5.z - num9;
			float num16 = _5.x - (float)vector;
			if (flag)
			{
				float num17 = num15 * num15;
				// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Unmanaged memory load: [A1DF8C]
				float num18;
				float num20;
				if (num17 > 0f)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					num18 = num15 / num17;
					float num19 = num16;
					// not recovered: Unmanaged memory load: [A1DF8C]
					num20 = num19 / 0f;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4870]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v440 @ X8_v32+98]
					object obj6 = 0;
					num20 = (float)obj6;
					// not recovered: Unmanaged memory load: [v441 @ X8_v33+8]
					num18 = 0f;
				}
				double num21 = (double)_6.m_Distance - num14;
				if (num21 < 0.0)
				{
					num21 = 0.0;
				}
				object obj7 = default;
				float num22 = num20 * (float)obj7;
				double num23 = (double)num18 * num21;
				float x = (float)vector + num22;
				double num24 = (double)num9 + num23;
				_5.x = x;
				_5.z = (float)num24;
				_6.m_Point = (Vector3)hitInfo;
				_ = 0;
				_6.m_UV = (Vector2)0;
			}
			else
			{
				object obj8 = num16 * num16;
				object obj10 = default;
				object obj9 = obj10 * obj10;
				object obj11 = obj8 + obj9;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num25 = num11;
				// not recovered: Unmanaged memory load: [A1DBEC]
				float num26 = num25 * 0f;
				float maxDistance3 = num26 + (float)obj11;
				if (Physics.Raycast(vector, (Vector3)num16, out hitInfo, maxDistance3, (int)locomotionEnabledLayers))
				{
					_5.z = num9;
					_5.x = (float)vector;
					_5.y = y;
					_6.m_UV = (Vector2)0;
					_6.m_Point = (Vector3)hitInfo;
					_ = 0;
					return true;
				}
			}
			return true;
		}
		float num27 = num;
		// not recovered: Unmanaged memory load: [A1DBEC]
		float num28 = num27 * 0f;
		float maxDistance4 = num28 + (float)obj;
		if (Physics.Raycast(vector, _3, out _6, maxDistance4, (int)locomotionEnabledLayers))
		{
			_5.z = num9;
			_5.x = (float)vector;
			_5.y = y;
			return true;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v251 @ X8_v14+98]
		object obj14 = 0;
		_5.x = (float)obj14;
		// not recovered: Unmanaged memory load: [v252 @ X8_v15+8]
		_5.z = 0f;
		return false;
	}

	[Token(Token = "0x6001295")]
	[Address(RVA = "0x1A65B90", Offset = "0x1A61B90", Length = "0x14")]
	public bool _0024wLVcAp(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = 256 + 1;
		}
		else
		{
			object obj2 = 256;
		}
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+v10 @ X8_v2]
		return false;
	}

	[Token(Token = "0x6001296")]
	[Address(RVA = "0x1A65BA4", Offset = "0x1A61BA4", Length = "0x334")]
	public void _0024twLbfk(float _1)
	{
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		if (_1 < 0f)
		{
			return;
		}
		if ((object)headCollider != null)
		{
			Transform transform = headCollider.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v356 @ X8_v4+98]
				object obj3 = 0;
				Vector3 axis = default;
				Quaternion quaternion = Quaternion.Internal_AngleAxis(_1, in axis);
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					object obj4 = obj;
					// not recovered: Unmanaged memory load: [v360 @ X8_v6+98]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v333 @ X8_v7+18]
					transform2.RotateAround((Vector3)_1, (Vector3)0, _1);
					Transform transform3 = base.transform;
					if ((object)transform3 != null)
					{
						Vector3 position2 = transform3.position;
						if ((object)_0024mIEuoK != null)
						{
							_0024mIEuoK.position = (Vector3)_1;
							Transform transform4 = base.transform;
							if ((object)transform4 != null)
							{
								Quaternion rotation = transform4.rotation;
								if ((object)_0024mIEuoK != null)
								{
									_0024mIEuoK.rotation = (Quaternion)_1;
									Vector3 vector = _0024SKrJkh - _1;
									Vector3 vector2 = (Quaternion)_1 * vector;
									float num = _1 + _1;
									// not recovered: Unmanaged memory load: [A1DF14]
									nint num2 = 0;
									// not recovered: Unmanaged memory load: [v332 @ X8_v5+20]
									object obj6 = num2 + 0;
									object obj8 = default;
									object obj7 = obj8 + obj8;
									Vector3 vector3 = _0024WUaRrb - _1;
									_0024SKrJkh = (Vector3)num;
									Vector3 vector4 = (Quaternion)_1 * vector3;
									float num3 = _1 + _1;
									// not recovered: Unmanaged memory load: [A1DF14]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v332 @ X8_v5+20]
									object obj9 = num4 + 0;
									object obj10 = obj8 + obj8;
									_0024WUaRrb = (Vector3)num3;
									if ((object)leftHandFollower != null)
									{
										Vector3 position3 = leftHandFollower.position;
										Vector3 vector5 = (Vector3)(num3 - _1);
										Vector3 vector6 = (Quaternion)_1 * vector5;
										Vector3 vector7 = (Vector3)(_1 + _1);
										leftHandFollower.position = vector7;
										if ((object)rightHandFollower != null)
										{
											Vector3 position4 = rightHandFollower.position;
											Vector3 vector8 = vector7 - _1;
											Vector3 vector9 = (Quaternion)_1 * vector8;
											Vector3 vector10 = (Vector3)(_1 + _1);
											// not recovered: Unmanaged memory load: [A1DF14]
											nint num5 = 0;
											// not recovered: Unmanaged memory load: [v332 @ X8_v5+20]
											object obj11 = num5 + 0;
											object obj12 = obj8 + obj8;
											rightHandFollower.position = vector10;
											Transform transform5 = base.transform;
											if ((object)transform5 != null)
											{
												Vector3 position5 = transform5.position;
												_0024JotOpT = vector10;
												Vector3 vector11 = (Quaternion)_1 * _0024NRaMBF;
												Vector3[] array = _0024qZDnac;
												_0024NRaMBF = (Vector3)_1;
												// not recovered: Unmanaged memory load: [v332 @ X8_v5+20]
												_ = 0;
												if (_0024qZDnac != null)
												{
													object obj13 = 0;
													object obj14 = 0;
													while (true)
													{
														if ((nint)obj13 >= array.Length)
														{
															return;
														}
														bool flag = (nint)obj13 < array.Length;
														object obj15 = !flag;
														if (obj15 != null)
														{
															break;
														}
														object obj16 = (object)array + obj14;
														// not recovered: Unmanaged memory load: [v292 @ X23_v4+20]
														Vector3 vector12 = (Quaternion)_1 * (Vector3)0;
														bool flag2 = (nint)obj13 < array.Length;
														object obj17 = !flag2;
														if (obj17 != null)
														{
															break;
														}
														// not recovered: Unmanaged memory load: [v332 @ X8_v5+20]
														_ = 0;
														obj14 += 12;
														obj13++;
														array = _0024qZDnac;
														bool flag3 = _0024qZDnac == null;
														object obj18 = !flag3;
														if (obj18 != null)
														{
															continue;
														}
														goto IL_0575;
													}
													goto IL_0583;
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
		goto IL_0575;
		IL_0575:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0583;
		IL_0583:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6001297")]
	[Address(RVA = "0x1A65530", Offset = "0x1A61530", Length = "0x1E8")]
	private void _0024NJTYBq()
	{
		float deltaTime = Time.deltaTime;
		Vector3[] array = _0024qZDnac;
		object obj = _0024Qyvjnh + 1;
		object obj2 = obj / array.Length;
		object obj3 = obj2 * array.Length;
		int num = obj - obj3;
		_0024Qyvjnh = num;
		Transform transform = base.transform;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		Vector3 position = transform.position;
		Vector3[] array2 = _0024qZDnac;
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj4 = 0 - _0024JotOpT;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+E0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+DC]
		object obj7 = default;
		object obj6 = obj7 - 0;
		// not recovered: Unmanaged memory load: [this @ X0 (GorillaLocomotion.Player)+E0]
		object obj9 = default;
		object obj8 = obj9 - 0;
		float num2 = (float)obj4 / deltaTime;
		float num3 = (float)obj6 / deltaTime;
		float num4 = (float)obj8 / deltaTime;
		_0024jCQtCB = (Vector3)num2;
		bool flag = _0024Qyvjnh < array2.Length;
		object obj10 = !flag;
		int num5;
		object obj18;
		object obj19;
		if (obj10 == null)
		{
			object obj11 = _0024Qyvjnh * 12;
			object obj12 = (object)array2 + obj11;
			float[] array3 = _0024uJNhqb;
			bool flag2 = _0024Qyvjnh < array3.Length;
			object obj13 = !flag2;
			if (obj13 == null)
			{
				object obj14 = array3 + _0024Qyvjnh;
				Vector3[] array4 = _0024qZDnac;
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj15 = 0;
				object obj16 = obj15;
				num5 = velocityHistorySize / 1116733440;
				// not recovered: Unmanaged memory load: [v281 @ X9_v10+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v282 @ X9_v11+8]
				obj18 = 0;
				obj19 = obj17;
				if (num5 <= 0 || array4.Length < 1)
				{
					goto IL_0475;
				}
				float[] array5 = _0024uJNhqb;
				object obj20 = _0024Qyvjnh + array4.Length;
				object obj21 = 1;
				object obj22 = obj17;
				// not recovered: Unmanaged memory load: [v282 @ X9_v11+8]
				object obj23 = 0;
				object obj24 = 0;
				object obj38 = default;
				while (true)
				{
					object obj25 = obj20 / array4.Length;
					object obj26 = obj25 * array4.Length;
					object obj27 = obj20 - obj26;
					bool flag3 = (nint)obj27 < array5.Length;
					object obj28 = !flag3;
					if (obj28 != null)
					{
						break;
					}
					object obj29 = num5 - obj24;
					object obj30 = (object)array5 + obj27;
					// not recovered: Unmanaged memory load: [v250 @ X16_v5+20]
					if (0 < (nint)obj29)
					{
						// not recovered: Unmanaged memory load: [v250 @ X16_v5+20]
						obj29 = 0;
					}
					bool flag4 = (nint)obj29 < 0;
					object obj31 = !flag4;
					bool flag5 = obj29 == null;
					object obj32 = ~obj31;
					object obj33 = obj32 | flag5;
					obj19 = obj22;
					obj18 = obj23;
					obj5 = obj24;
					if (obj33 == null)
					{
						bool flag6 = (nint)obj27 < array4.Length;
						object obj34 = !flag6;
						if (obj34 != null)
						{
							break;
						}
						object obj35 = obj27 * 12;
						object obj36 = (object)array4 + obj35;
						obj5 = obj24 + obj29;
						obj20--;
						// not recovered: Unmanaged memory load: [v311 @ X14_v7+20]
						object obj37 = 0 * obj38;
						object obj39 = obj29;
						// not recovered: Unmanaged memory load: [v311 @ X14_v7+28]
						object obj40 = obj39 * 0;
						bool flag7;
						bool flag8;
						if ((nint)obj5 < num5)
						{
							object obj41 = obj21 - array4.Length;
							flag7 = (nint)obj41 < 0;
							object obj42 = obj21 ^ array4.Length;
							object obj43 = obj21 ^ obj41;
							object obj44 = obj42 & obj43;
							flag8 = (nint)obj44 < 0;
						}
						else
						{
							flag8 = false;
							flag7 = false;
						}
						obj21++;
						obj19 = obj22 + obj37;
						obj18 = obj23 + obj40;
						bool flag9 = flag7 == flag8;
						object obj45 = !flag9;
						obj22 = obj19;
						obj23 = obj18;
						obj24 = obj5;
						if (obj45 != null)
						{
							continue;
						}
					}
					goto IL_0475;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
		IL_0475:
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		int num6 = obj18 / num5;
		Vector3 vector = (Vector3)(obj19 / obj5);
		_0024NRaMBF = vector;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		_0024JotOpT = (Vector3)num6;
	}

	[Token(Token = "0x6001298")]
	[Address(RVA = "0x1A65ED8", Offset = "0x1A61ED8", Length = "0x2C")]
	public Player()
	{
		// not recovered: Unmanaged memory load: [A1CBF0]
		maxArmLength = 0f;
		// not recovered: Unmanaged memory load: [A1C5F0]
		minimumRaycastDistance = 0f;
		defaultPrecision = 0.995f;
		base._002Ector();
	}
}
