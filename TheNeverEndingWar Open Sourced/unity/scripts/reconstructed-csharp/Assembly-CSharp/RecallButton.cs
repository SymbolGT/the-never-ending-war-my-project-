using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000146")]
public class RecallButton : MonoBehaviour
{
	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x20")]
	public Vehicles vehicles;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x28")]
	public Vehicle[] targets;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x30")]
	public int side;

	[Token(Token = "0x4000B6A")]
	[FieldOffset(Offset = "0x38")]
	public string title;

	[Token(Token = "0x4000B6B")]
	[FieldOffset(Offset = "0x40")]
	public Transform cap;

	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x48")]
	public Renderer face;

	[Token(Token = "0x4000B6D")]
	[FieldOffset(Offset = "0x50")]
	public Renderer lamp;

	[Token(Token = "0x4000B6E")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro label;

	[Token(Token = "0x4000B6F")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 reach;

	[Token(Token = "0x4000B70")]
	[FieldOffset(Offset = "0x6C")]
	public float travel;

	[Token(Token = "0x4000B71")]
	[FieldOffset(Offset = "0x70")]
	public float wait;

	[Token(Token = "0x4000B72")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip click;

	[Token(Token = "0x4000B73")]
	[FieldOffset(Offset = "0x80")]
	public Color ready;

	[Token(Token = "0x4000B74")]
	[FieldOffset(Offset = "0x90")]
	public Color idle;

	[Token(Token = "0x4000B75")]
	[FieldOffset(Offset = "0xA0")]
	public Color lampOn;

	[Token(Token = "0x4000B76")]
	[FieldOffset(Offset = "0xB0")]
	public Color lampOff;

	[Token(Token = "0x4000B77")]
	[FieldOffset(Offset = "0xC0")]
	private Vector3 _0024uzRZkR;

	[Token(Token = "0x4000B78")]
	[FieldOffset(Offset = "0xCC")]
	private float _0024feVhpN;

	[Token(Token = "0x4000B79")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024gbqfuY;

	[Token(Token = "0x4000B7A")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024iIJSoi;

	[Token(Token = "0x4000B7B")]
	[FieldOffset(Offset = "0xD8")]
	private bool _0024ovtVaY;

	[Token(Token = "0x4000B7C")]
	[FieldOffset(Offset = "0xD9")]
	private bool _0024zlClBM;

	[Token(Token = "0x4000B7D")]
	[FieldOffset(Offset = "0xE0")]
	private string _0024QbredV;

	[Token(Token = "0x4000B7E")]
	[FieldOffset(Offset = "0xE8")]
	private MaterialPropertyBlock _0024WvNzIv;

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x1B135C8", Offset = "0x1B0F5C8", Length = "0x7C")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj = 0;
		Vector3 localPosition = cap.localPosition;
		Vector3 vector = default;
		_0024uzRZkR = vector;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj2 = this + 232;
		obj2 = materialPropertyBlock;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x1B13644", Offset = "0x1B0F644", Length = "0x380")]
	private void Update()
	{
		if (!this.vehicles)
		{
			return;
		}
		Vehicles vehicles = this.vehicles;
		object obj19;
		if ((object)this.vehicles != null)
		{
			if (~(vehicles._0024WaPOCk ? 1u : 0u) != 0)
			{
				return;
			}
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			if ((object)main != null)
			{
				Transform transform = main.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					Transform transform2 = base.transform;
					if ((object)transform2 != null)
					{
						Vector3 position2 = transform2.position;
						object obj2 = default;
						object obj = obj2 - obj2;
						object obj4 = default;
						object obj3 = obj4 - obj4;
						object obj6 = default;
						object obj5 = obj6 - obj6;
						object obj7 = obj * obj;
						object obj8 = obj3 * obj3;
						object obj9 = obj7 + obj8;
						object obj10 = obj5 * obj5;
						object obj11 = obj10 + obj9;
						if ((nint)obj11 > 1137180672)
						{
							return;
						}
						float num = Time.time;
						if (!(num < _0024iIJSoi))
						{
							float time = Time.time;
							num = (_0024iIJSoi = time + 0.25f);
							_0024wtpslQ();
						}
						// not recovered: Unmanaged memory load: [3CD54E0]
						object obj12 = 0;
						object obj13 = obj12;
						// not recovered: Unmanaged memory load: [v386 @ X0_v26+98]
						object obj14 = 0;
						UnityEngine.Object obj15 = (UnityEngine.Object)obj14;
						if (!(UnityEngine.Object)obj14)
						{
							goto IL_058a;
						}
						if (obj14 != null)
						{
							// not recovered: Unmanaged memory load: [v452 @ X20_v15 (UnityEngine.Object)+118]
							object obj16 = 0;
							// not recovered: Unmanaged memory load: [v452 @ X20_v15 (UnityEngine.Object)+118]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v251 @ X21_v9+18]
								object obj17 = 0;
								// not recovered: Unmanaged memory load: [v251 @ X21_v9+20]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v251 @ X21_v9+18]
									if ((nint)0 >= (nint)1)
									{
										// not recovered: Unmanaged memory load: [v452 @ X20_v15 (UnityEngine.Object)+118]
										object obj18 = (nint)0 + (nint)32;
										obj19 = 0;
										object obj20 = 0;
										Vector3 vector = (Vector3)num;
										while (true)
										{
											bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
											object obj21 = !flag;
											if (obj21 != null)
											{
												break;
											}
											// not recovered: Unmanaged memory load: [v151 @ X23_v6+v157 @ X22_v7*8]
											object obj22 = 0;
											// not recovered: Unmanaged memory load: [v151 @ X23_v6+v157 @ X22_v7*8]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v148 @ X25_v7+20]
												if ((bool)(UnityEngine.Object)0)
												{
													Transform transform3 = base.transform;
													// not recovered: Unmanaged memory load: [v148 @ X25_v7+10]
													nint num2 = 0;
													// not recovered: Unmanaged memory load: [v148 @ X25_v7+20]
													Vector3 vector2 = GorillaBodyRig._0024MDzDwd((int)num2, (Transform)0);
													if ((object)transform3 == null)
													{
														goto IL_0623;
													}
													Vector3 vector3 = transform3.InverseTransformPoint(vector);
													// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
													if (vector <= reach)
													{
														// not recovered: Unmanaged memory load: [this @ X0 (RecallButton)+C4]
														vector = (Vector3)0;
														// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
														// not recovered: Unmanaged memory load: [this @ X0 (RecallButton)+C4]
														nint num3 = 0;
														// not recovered: Unmanaged memory load: [this @ X0 (RecallButton)+64]
														if (num3 <= 0)
														{
															// not recovered: Unmanaged memory load: [this @ X0 (RecallButton)+C8]
															vector = (Vector3)(obj5 - 0);
															// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
															Vector3 vector4 = vector;
															// not recovered: Unmanaged memory load: [this @ X0 (RecallButton)+68]
															if (vector4 <= (object)0)
															{
																bool flag2 = (byte)(~(_0024ovtVaY ? 1u : 0u)) != 0;
																object obj23 = !flag2;
																if (obj23 == null)
																{
																	float time2 = Time.time;
																	bool flag3 = time2 < _0024gbqfuY;
																	vector = (Vector3)time2;
																	if (!flag3)
																	{
																		// not recovered: Unmanaged memory load: [v148 @ X25_v7+10]
																		_0024WPAagt(0);
																		vector = (Vector3)time2;
																	}
																}
																obj19 = 1;
															}
														}
													}
												}
												// not recovered: Unmanaged memory load: [v251 @ X21_v9+18]
												obj17 = 0;
												obj20++;
												object obj24 = obj20;
												// not recovered: Unmanaged memory load: [v251 @ X21_v9+18]
												if ((nint)obj24 < 0)
												{
													continue;
												}
												goto IL_0524;
											}
											goto IL_0623;
										}
										goto IL_0631;
									}
								}
								goto IL_058a;
							}
						}
					}
				}
			}
		}
		goto IL_0623;
		IL_0623:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0631;
		IL_079b:
		float deltaTime = Time.deltaTime;
		double num5;
		double num4 = num5 - (double)_0024feVhpN;
		float num6 = deltaTime * 9f;
		float num7 = deltaTime * 9f;
		float num8 = 0f - num7;
		bool flag4 = num4 < 0.0;
		object obj25 = num4 ^ num4;
		object obj26 = num4 & obj25;
		bool flag5 = (nint)obj26 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag6 = flag4 == flag5;
		object obj27 = !flag6;
		object obj28 = ~obj27;
		if (obj28 != null)
		{
			num8 = num6;
		}
		bool flag7 = num4 < (double)num6;
		object obj29 = !flag7;
		float num9 = (float)num4 - num6;
		bool flag8 = num9 == 0f;
		float num10 = _0024feVhpN + num8;
		object obj30 = !flag8;
		object obj31 = obj29 & obj30;
		object obj32 = ~obj31;
		if (obj32 != null)
		{
			num10 = (float)num5;
		}
		_0024feVhpN = num10;
		if ((object)cap != null)
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj33 = 0;
			object obj34 = obj33;
			// not recovered: Unmanaged memory load: [v501 @ X8_v18+98]
			object obj35 = 0;
			// not recovered: Unmanaged memory load: [v323 @ X8_v19+48]
			object obj37 = default;
			object obj36 = 0 * obj37;
			Vector3 localPosition = _0024uzRZkR + obj36;
			cap.localPosition = localPosition;
			return;
		}
		goto IL_0623;
		IL_0524:
		bool flag9 = (byte)(obj19 & 1) != 0;
		bool flag10 = !flag9;
		_0024ovtVaY = flag9;
		object obj38 = !flag10;
		object obj39 = ~obj38;
		num5 = ((obj39 != null) ? 0.0 : 1.0);
		goto IL_079b;
		IL_058a:
		_0024ovtVaY = false;
		num5 = 0.0;
		goto IL_079b;
		IL_0631:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000915")]
	[Address(RVA = "0x1B13D7C", Offset = "0x1B0FD7C", Length = "0x1C4")]
	private void _0024WPAagt(int _1)
	{
		float time = Time.time;
		float num = time + 0.5f;
		_0024gbqfuY = num;
		// not recovered: Unmanaged memory load: [A1D99C]
		GunHands._0024HuNPDX(_1, 0.5f, 0f);
		if ((bool)click)
		{
			if ((object)cap == null)
			{
				goto IL_01f4;
			}
			Vector3 position = cap.position;
			AudioClip clip = click;
			// not recovered: Unmanaged memory load: [A1D960]
			AudioSource.PlayClipAtPoint(clip, (Vector3)0.5, 0f);
		}
		if (~(_0024zlClBM ? 1u : 0u) != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v187 @ X0_v20+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v264 @ X8_v15+10]
		if ((nint)0 != side)
		{
			return;
		}
		float time2 = Time.time;
		Vehicle[] array = targets;
		float num2 = time2 + wait;
		_0024gbqfuY = num2;
		if (targets == null)
		{
			goto IL_01f4;
		}
		if (array.Length < 1)
		{
			goto IL_01e4;
		}
		object obj4 = array.Length & 0xFFFFFFFFL;
		object obj5 = targets + 32;
		object obj6 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
			object obj7 = !flag;
			if (obj7 != null)
			{
				break;
			}
			if ((object)this.vehicles != null)
			{
				Vehicles vehicles = this.vehicles;
				// not recovered: Unmanaged memory load: [v151 @ X22_v8+v154 @ X21_v11*8]
				vehicles._0024XgYQXT((Vehicle)0);
				obj4 = array.Length;
				obj6++;
				if ((nint)obj6 < array.Length)
				{
					continue;
				}
				goto IL_01e4;
			}
			goto IL_01f4;
		}
		goto IL_0202;
		IL_0202:
		throw new IndexOutOfRangeException();
		IL_01e4:
		_0024iIJSoi = 0f;
		return;
		IL_01f4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0202;
	}

	[Token(Token = "0x6000916")]
	[Address(RVA = "0x1B139C4", Offset = "0x1B0F9C4", Length = "0x3B8")]
	private void _0024wtpslQ()
	{
		Vehicle[] array = targets;
		_0024zlClBM = false;
		if (targets == null)
		{
			goto IL_055e;
		}
		object obj3;
		float num2;
		int num;
		if (array.Length >= 1)
		{
			object obj = array.Length & 0xFFFFFFFFL;
			object obj2 = targets + 32;
			num = 0;
			obj3 = 0;
			num2 = 0f;
			while (true)
			{
				bool flag = num < (nint)obj;
				object obj4 = !flag;
				if (obj4 != null)
				{
					break;
				}
				if ((object)this.vehicles != null)
				{
					Vehicles vehicles = this.vehicles;
					// not recovered: Unmanaged memory load: [v134 @ X24_v5+v309 @ X23_v3 (System.Int32)*8]
					bool flag2 = vehicles._0024gBrNlB((Vehicle)0);
					bool flag3 = _0024zlClBM | flag2;
					_0024zlClBM = flag3;
					if ((object)this.vehicles != null)
					{
						Vehicles vehicles2 = this.vehicles;
						// not recovered: Unmanaged memory load: [v134 @ X24_v5+v309 @ X23_v3 (System.Int32)*8]
						bool flag4 = vehicles2._0024pdBxAm((Vehicle)0);
						if ((object)this.vehicles != null)
						{
							obj3 |= flag4;
							Vehicles vehicles3 = this.vehicles;
							// not recovered: Unmanaged memory load: [v134 @ X24_v5+v309 @ X23_v3 (System.Int32)*8]
							float num3 = vehicles3._0024CpTZoP((Vehicle)0);
							float num4 = num3 - num2;
							bool flag5 = num4 < 0f;
							obj = array.Length;
							num++;
							object obj5 = !flag5;
							object obj6 = ~obj5;
							object obj7;
							bool flag7;
							if (obj6 == null)
							{
								bool flag6 = num2 < 0f;
								obj7 = !flag6;
								flag7 = num2 == 0f;
							}
							else
							{
								flag7 = false;
								obj7 = 0;
							}
							object obj8 = ~obj7;
							object obj9 = obj8 | flag7;
							object obj10 = ~obj9;
							bool flag8;
							bool flag9;
							bool flag10;
							if (obj10 == null)
							{
								flag8 = num3 < 0f;
								flag9 = num3 == 0f;
								object obj11 = num3 ^ num3;
								object obj12 = num3 & obj11;
								flag10 = (nint)obj12 < 0;
							}
							else
							{
								flag10 = false;
								flag9 = true;
								flag8 = false;
							}
							bool flag11 = flag8 == flag10;
							object obj13 = !flag9;
							object obj14 = flag11 & obj13;
							object obj15 = ~obj14;
							if (obj15 == null)
							{
								num2 = num3;
							}
							if (num < (nint)obj)
							{
								continue;
							}
							goto IL_062d;
						}
					}
				}
				goto IL_055e;
			}
			goto IL_056c;
		}
		num = 0;
		obj3 = 0;
		num2 = 0f;
		goto IL_062d;
		IL_0657:
		// not recovered: Unmanaged memory load: [3CDB780]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [3CD6268]
		object obj17 = 0;
		float num5 = (_0024zlClBM ? 0f : num2);
		float num7;
		float num6 = num7 - num5;
		bool flag12 = num6 < 0f;
		bool flag13 = num6 == 0f;
		object obj18 = num7 ^ num5;
		object obj19 = num7 ^ num6;
		object obj20 = obj18 & obj19;
		bool flag14 = (nint)obj20 < 0;
		bool flag15 = flag12 == flag14;
		object obj21 = !flag13;
		object obj22 = flag15 & obj21;
		object obj23 = ~obj22;
		if (obj23 != null)
		{
			num7 = num5;
		}
		string text3;
		if (num7 > 0f)
		{
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			int num8 = default;
			string text = num8.ToString();
			// not recovered: Unmanaged memory load: [3CDB798]
			object obj24 = 0;
			string text2 = (string)obj24 + text;
			text3 = text2;
		}
		else
		{
			object obj25;
			if (~(_0024zlClBM ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CDB790]
				obj25 = 0;
			}
			else
			{
				object obj26 = obj3 & 1;
				if (obj26 != null)
				{
					// not recovered: Unmanaged memory load: [3CDB788]
					obj25 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDB778]
					obj25 = 0;
				}
			}
			text3 = (string)obj25;
		}
		string text4 = title + (string)obj16 + text3 + (string)obj17;
		object obj27 = this + 224;
		if (text4 != (string)obj27)
		{
			_0024QbredV = text4;
			// not recovered: Method not found @1833880
			TextMeshPro textMeshPro = label;
			if ((object)label == null)
			{
				goto IL_055e;
			}
			nint num9 = (nint)textMeshPro;
			// not recovered: Indirect call: [v611 @ X8_v18 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		bool flag16 = !_0024zlClBM;
		object obj28 = !flag16;
		object obj29 = ~obj28;
		object obj31;
		object obj30 = ((obj29 != null) ? ((object)1) : obj31);
		object obj32 = (((nint)obj30 != 1) ? ((object)(this + 128)) : ((object)(this + 144)));
		if (_0024WvNzIv != null)
		{
			// not recovered: Unmanaged memory load: [3CD4C28]
			object obj33 = 0;
			_0024WvNzIv.SetColor((string)obj33, (Color)obj32);
			if ((object)face != null)
			{
				face.SetPropertyBlock(_0024WvNzIv);
				object obj34 = ((obj30 == null) ? ((object)(this + 160)) : ((object)(this + 176)));
				if (_0024WvNzIv != null)
				{
					_0024WvNzIv.SetColor((string)obj33, (Color)obj34);
					if ((object)lamp != null)
					{
						lamp.SetPropertyBlock(_0024WvNzIv);
						return;
					}
				}
			}
		}
		goto IL_055e;
		IL_055e:
		NullReferenceException ex = new NullReferenceException();
		goto IL_056c;
		IL_056c:
		throw new IndexOutOfRangeException();
		IL_062d:
		float time = Time.time;
		if (time < _0024gbqfuY)
		{
			float time2 = Time.time;
			float num10 = _0024gbqfuY - time2;
			// not recovered: Unmanaged memory load: [A1D90C]
			if (num10 > 0f)
			{
				float time3 = Time.time;
				num7 = _0024gbqfuY - time3;
				obj31 = 1;
				goto IL_0657;
			}
		}
		obj31 = 0;
		num7 = 0f;
		goto IL_0657;
	}

	[Token(Token = "0x6000917")]
	[Address(RVA = "0x1B14428", Offset = "0x1B10428", Length = "0x94")]
	public RecallButton()
	{
		// not recovered: Unmanaged memory load: [3CDB7A0]
		object obj = 0;
		object obj2 = this + 56;
		obj2 = obj;
		// not recovered: Method not found @1833880
		wait = 10f;
		// not recovered: Unmanaged memory load: [A21900]
		reach = (Vector3)0;
		// not recovered: Unmanaged memory load: [A20370]
		ready = (Color)0;
		// not recovered: Unmanaged memory load: [A1F830]
		idle = (Color)0;
		// not recovered: Unmanaged memory load: [A1FBC0]
		lampOn = (Color)0;
		// not recovered: Unmanaged memory load: [A1FBD0]
		lampOff = (Color)0;
		base._002Ector();
	}
}
