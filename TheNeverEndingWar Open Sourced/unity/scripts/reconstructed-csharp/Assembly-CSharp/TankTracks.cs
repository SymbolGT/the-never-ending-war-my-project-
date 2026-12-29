using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200014B")]
public class TankTracks : MonoBehaviour
{
	[Token(Token = "0x200014C")]
	private class _0024Sffzdy
	{
		[Token(Token = "0x4000C39")]
		[FieldOffset(Offset = "0x10")]
		public SkinnedMeshRenderer _0024ARmIyF;

		[Token(Token = "0x4000C3A")]
		[FieldOffset(Offset = "0x18")]
		public float _0024DFNxcq;

		[Token(Token = "0x4000C3B")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024ybDkeH;

		[Token(Token = "0x4000C3C")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] _0024wuFoff;

		[Token(Token = "0x4000C3D")]
		[FieldOffset(Offset = "0x28")]
		public Quaternion[] _0024HOozzU;

		[Token(Token = "0x4000C3E")]
		[FieldOffset(Offset = "0x30")]
		public float[] _0024oieVVe;

		[Token(Token = "0x4000C3F")]
		[FieldOffset(Offset = "0x38")]
		public float[] _0024SaGudn;

		[Token(Token = "0x6000999")]
		[Address(RVA = "0x1B2076C", Offset = "0x1B1C76C", Length = "0x8")]
		public _0024Sffzdy()
		{
		}
	}

	[Token(Token = "0x4000C33")]
	[FieldOffset(Offset = "0x20")]
	public float leftSpeed;

	[Token(Token = "0x4000C34")]
	[FieldOffset(Offset = "0x24")]
	public float rightSpeed;

	[Token(Token = "0x4000C35")]
	[FieldOffset(Offset = "0x28")]
	public float freezeDistance = 60f;

	[Token(Token = "0x4000C36")]
	[FieldOffset(Offset = "0x30")]
	private _0024Sffzdy _0024eMAAzl;

	[Token(Token = "0x4000C37")]
	[FieldOffset(Offset = "0x38")]
	private _0024Sffzdy _0024wsciEm;

	[Token(Token = "0x4000C38")]
	[FieldOffset(Offset = "0x40")]
	private float _0024sGHIhm = 1.2f;

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x1B1FC14", Offset = "0x1B1BC14", Length = "0x4")]
	private void Awake()
	{
		_0024EeLtfN();
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x1B1FD70", Offset = "0x1B1BD70", Length = "0x118")]
	private void Update()
	{
		Camera main = Camera.main;
		if ((bool)main)
		{
			Transform transform = main.transform;
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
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
			float num = freezeDistance * freezeDistance;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num))
			{
				return;
			}
		}
		float deltaTime = Time.deltaTime;
		_0024LvZsCC(deltaTime);
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x1B1B8F8", Offset = "0x1B178F8", Length = "0x50")]
	public void _0024XAnCoK(float _1, float _2)
	{
		bool flag = _0024eMAAzl == null;
		object obj = !flag;
		if (obj == null)
		{
			_0024EeLtfN();
		}
		float num = _2;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num2 = num * 0f;
		float num3 = num2 * _0024sGHIhm;
		float num4 = num3 + _1;
		float num5 = _1 - num3;
		leftSpeed = num4;
		rightSpeed = num5;
	}

	[Token(Token = "0x6000994")]
	[Address(RVA = "0x1B1FC18", Offset = "0x1B1BC18", Length = "0x158")]
	private void _0024EeLtfN()
	{
		// not recovered: Unmanaged memory load: [3CDB8E0]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CDB8E8]
		object _2 = 0;
		_0024Sffzdy obj = _0024gFSvdO((string)_);
		object obj2 = this + 48;
		obj2 = obj;
		// not recovered: Method not found @1833880
		_0024Sffzdy obj3 = _0024gFSvdO((string)_2);
		object obj4 = this + 56;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v66 @ X8_v3+10]
		if ((bool)(UnityEngine.Object)0)
		{
			object obj6 = obj4;
			// not recovered: Unmanaged memory load: [v97 @ X8_v6+10]
			if ((bool)(UnityEngine.Object)0)
			{
				object obj7 = obj2;
				// not recovered: Unmanaged memory load: [v98 @ X8_v7+10]
				Bounds localBounds = ((Renderer)0).localBounds;
				object obj8 = obj4;
				// not recovered: Unmanaged memory load: [v99 @ X8_v9+10]
				Bounds localBounds2 = ((Renderer)0).localBounds;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				object obj9 = default;
				double num = (double)obj9 * 0.5;
				_0024sGHIhm = (float)num;
			}
		}
	}

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x1B1FE88", Offset = "0x1B1BE88", Length = "0x38")]
	private void _0024LvZsCC(float _1)
	{
		float _2 = leftSpeed * _1;
		_0024TqSyLa(_0024eMAAzl, _2);
		float _3 = rightSpeed * _1;
		_0024TqSyLa(_0024wsciEm, _3);
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0x1B1FEC0", Offset = "0x1B1BEC0", Length = "0x614")]
	private _0024Sffzdy _0024gFSvdO(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDB8F0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5088]
		object obj2 = 0;
		object obj3 = new object();
		List<System.__Canon> list = new List<System.__Canon>();
		list._002Ector();
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CD53A0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Method not found @1E46280
			object obj6 = default;
			if (obj6 != null)
			{
				// not recovered: Unmanaged memory load: [v95 @ X0_v11+18]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v95 @ X0_v11+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_0530;
				}
				// not recovered: Unmanaged memory load: [3CDB910]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [3CD7B48]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [3CDB900]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [3CD5070]
				object obj11 = 0;
				object obj12 = 0;
				UnityEngine.Object obj17 = default;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
					object obj13 = !flag;
					if (obj13 != null)
					{
						break;
					}
					object obj14 = obj6 + obj12;
					// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
						string text = ((UnityEngine.Object)0).name;
						string text2 = (string)obj8 + _1;
						if (text == text2)
						{
							// not recovered: Method not found @1E45870
							if (obj3 != null)
							{
								object obj15 = obj3 + 16;
								obj5 = 0;
								UnityEngine.Object obj16 = obj17;
								goto IL_0b0a;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
							string text3 = ((UnityEngine.Object)0).name;
							string value = (string)obj10 + _1;
							if (text3 != null)
							{
								bool flag2 = text3.StartsWith(value);
								bool flag3 = !flag2;
								object obj18 = !flag3;
								object obj19 = 0;
								if (obj18 == null)
								{
									// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
									string text4 = ((UnityEngine.Object)0).name;
									// not recovered: Unmanaged memory load: [3CDB8F8]
									object obj20 = 0;
									string text5 = (string)obj20 + _1;
									bool flag4 = text4 == text5;
									bool flag5 = !flag4;
									object obj21 = !flag5;
									obj19 = 0;
									if (obj21 == null)
									{
										// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
										string text6 = ((UnityEngine.Object)0).name;
										// not recovered: Unmanaged memory load: [3CDB908]
										object obj22 = 0;
										string text7 = (string)obj22 + _1;
										bool flag6 = text6 == text7;
										bool flag7 = !flag6;
										obj19 = 0;
										obj5 = 0;
										if (flag7)
										{
											goto IL_04ee;
										}
									}
								}
								if (list != null)
								{
									System.__Canon[] items = list._items;
									object obj23 = obj11;
									int version = list._version + 1;
									list._version = version;
									if (list._items != null)
									{
										bool flag8 = list._size < items.Length;
										object obj24 = !flag8;
										if (obj24 == null)
										{
											int size = list._size + 1;
											list._size = size;
											obj23 = items.Length;
											bool flag9 = list._size < items.Length;
											object obj25 = !flag9;
											if (obj25 != null)
											{
												break;
											}
											object obj26 = list._items + list._size;
											object obj15 = obj26 + 32;
											// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
											obj15 = 0;
											obj5 = obj19;
											// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
											UnityEngine.Object obj16 = (UnityEngine.Object)0;
											goto IL_0b0a;
										}
										// not recovered: Unmanaged memory load: [v415 @ X9_v10+38]
										object obj27 = 0;
										// not recovered: Unmanaged memory load: [v692 @ X8_v40+58]
										obj5 = 0;
										// not recovered: Unmanaged memory load: [v308 @ X8_v32+20]
										list.AddWithResize((System.__Canon)0);
										goto IL_04ee;
									}
								}
							}
						}
					}
					goto IL_0ad6;
					IL_04ee:
					// not recovered: Unmanaged memory load: [v95 @ X0_v11+18]
					obj7 = 0;
					obj12++;
					object obj28 = obj12;
					// not recovered: Unmanaged memory load: [v95 @ X0_v11+18]
					if ((nint)obj28 < 0)
					{
						continue;
					}
					goto IL_0530;
					IL_0b0a:
					// not recovered: Method not found @1833880
					goto IL_04ee;
				}
				goto IL_0ae4;
			}
		}
		goto IL_0ad6;
		IL_0ad6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0ae4;
		IL_0b40:
		// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+18]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+18]
		bool flag10 = (nint)0 < (nint)0;
		object obj30 = !flag10;
		// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+18]
		bool flag11 = (nint)0 == 0;
		object obj31 = !flag11;
		object obj32 = obj30 & obj31;
		if (obj32 == null)
		{
			// not recovered: Unmanaged memory load: [3CDB918]
			object obj33 = 0;
			string message = (string)obj33 + _1;
			Debug.LogWarning(message, this);
			object obj5 = 0;
		}
		if (list != null)
		{
			// not recovered: Unmanaged memory load: [3CD4D30]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [3CD47E0]
			object obj35 = 0;
			System.__Canon[] array = list.ToArray();
			object obj36 = obj3 + 32;
			obj36 = array;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj37 = obj3 + 40;
			object obj38 = default;
			obj37 = obj38;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj39 = obj3 + 48;
			object obj40 = default;
			obj39 = obj40;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj41 = obj3 + 56;
			object obj42 = default;
			obj41 = obj42;
			// not recovered: Method not found @1833880
			if (list._size < 1)
			{
				goto IL_0ad1;
			}
			// not recovered: Unmanaged memory load: [3CD5D98]
			object obj43 = 0;
			int num = list._size << 2;
			object obj44 = 0;
			int num2 = 0;
			UnityEngine.Object obj49 = default;
			object obj50 = default;
			while (true)
			{
				object obj45 = obj37;
				System.__Canon _Canon = list[num2];
				if (_Canon == null)
				{
					break;
				}
				Quaternion localRotation = ((Transform)(object)_Canon).localRotation;
				if (obj37 == null)
				{
					break;
				}
				int num3 = num2;
				// not recovered: Unmanaged memory load: [v302 @ X24_v10+18]
				bool flag12 = (nint)num3 < (nint)0;
				object obj46 = !flag12;
				if (obj46 == null)
				{
					object obj47 = obj37 + obj44;
					// not recovered: Unmanaged memory load: [A1DF90]
					_ = 0;
					System.__Canon _Canon2 = list[num2];
					if (_Canon2 == null)
					{
						break;
					}
					// not recovered: Method not found @1E45870
					object obj48 = obj39;
					bool flag13 = obj49;
					bool flag14 = !flag13;
					// not recovered: Unmanaged memory load: [A1DE08]
					obj29 = 0;
					if (!flag14)
					{
						if ((object)obj49 == null)
						{
							break;
						}
						Mesh sharedMesh = ((MeshFilter)obj49).sharedMesh;
						if ((object)sharedMesh == null)
						{
							break;
						}
						Bounds bounds = sharedMesh.bounds;
						// not recovered: Unmanaged memory load: [A1DBBC]
						if ((nint)obj50 < 0)
						{
							// not recovered: Unmanaged memory load: [A1DBBC]
							obj29 = 0;
						}
						else
						{
							obj29 = obj50;
						}
					}
					if (obj39 == null)
					{
						break;
					}
					int num4 = num2;
					// not recovered: Unmanaged memory load: [v143 @ X28_v7+18]
					bool flag15 = (nint)num4 < (nint)0;
					object obj51 = !flag15;
					if (obj51 == null)
					{
						object obj52 = obj39 + obj44;
						obj44 += 4;
						num2++;
						if (num != (nint)obj44)
						{
							continue;
						}
						goto IL_0ad1;
					}
				}
				goto IL_0ae4;
			}
		}
		goto IL_0ad6;
		IL_0530:
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+10]
			if (!(UnityEngine.Object)0)
			{
				goto IL_0b40;
			}
			// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+10]
				Mesh sharedMesh2 = ((SkinnedMeshRenderer)0).sharedMesh;
				if ((object)sharedMesh2 != null)
				{
					int blendShapeCount = sharedMesh2.blendShapeCount;
					if (blendShapeCount < 1)
					{
						goto IL_0b40;
					}
					// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v66 @ X0_v3 (System.Object)+10]
						Mesh sharedMesh3 = ((SkinnedMeshRenderer)0).sharedMesh;
						if ((object)sharedMesh3 != null)
						{
							string blendShapeName = sharedMesh3.GetBlendShapeName(0);
							if (blendShapeName != null)
							{
								int num5 = blendShapeName.LastIndexOf('_');
								int startIndex = num5 + 1;
								string s = blendShapeName.Substring(startIndex);
								bool flag16 = int.TryParse(s, out var result);
								bool flag17 = !flag16;
								object obj5 = 0;
								if (!flag17)
								{
									int num6 = result;
									// not recovered: Unmanaged memory load: [A1DF90]
									int num7 = (int)((nint)num6 / (nint)0);
									obj5 = 0;
								}
								goto IL_0b40;
							}
						}
					}
				}
			}
		}
		goto IL_0ad6;
		IL_0ad1:
		return (_0024Sffzdy)obj3;
		IL_0ae4:
		return (_0024Sffzdy)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000997")]
	[Address(RVA = "0x1B204D4", Offset = "0x1B1C4D4", Length = "0x298")]
	private static void _0024TqSyLa(_0024Sffzdy _1, float _2)
	{
		if (_2 == 0f)
		{
			return;
		}
		if (_1 != null)
		{
			if (_1._0024DFNxcq > 0f)
			{
				float num = _2 / _1._0024DFNxcq;
				// not recovered: Unmanaged memory load: [A1D7FC]
				float num2 = 0f;
				// not recovered: Unmanaged memory load: [A1D7FC]
				if (!(num < 0f))
				{
					// not recovered: Unmanaged memory load: [A1DF3C]
					bool flag = !(num > 0f);
					num2 = num;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [A1DF3C]
						num2 = 0f;
					}
				}
				float num3 = num2 + _1._0024ybDkeH;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				float num4 = num3 - _1._0024ybDkeH;
				bool flag2 = num4 < 0f;
				double num5 = 0.0;
				if (!flag2)
				{
					bool flag3 = !((double)num4 > 1.0);
					num5 = num4;
					if (!flag3)
					{
						num5 = 1.0;
					}
				}
				_1._0024ybDkeH = (float)num5;
				if ((object)_1._0024ARmIyF == null)
				{
					goto IL_061d;
				}
				float value = (float)num5 * 1.1204035E+09f;
				_1._0024ARmIyF.SetBlendShapeWeight(0, value);
			}
			Transform[] array = _1._0024wuFoff;
			if (_1._0024wuFoff != null)
			{
				object obj = 0;
				Vector3 euler = default;
				float num17 = default;
				while (true)
				{
					if ((nint)obj >= array.Length)
					{
						return;
					}
					float[] array2 = _1._0024SaGudn;
					if (_1._0024SaGudn == null)
					{
						break;
					}
					bool flag4 = (nint)obj < array2.Length;
					object obj2 = !flag4;
					if (obj2 == null)
					{
						float[] array3 = _1._0024oieVVe;
						if (_1._0024oieVVe == null)
						{
							break;
						}
						bool flag5 = (nint)obj < array3.Length;
						object obj3 = !flag5;
						if (obj3 == null)
						{
							object obj4 = (object)_1._0024oieVVe + obj;
							object obj5 = (object)_1._0024SaGudn + obj;
							object obj6 = obj5 + 32;
							float num6 = _2;
							// not recovered: Unmanaged memory load: [v530 @ X10_v6+20]
							float num7 = num6 / 0f;
							float num8 = num7;
							// not recovered: Unmanaged memory load: [A1DB54]
							float num9 = num8 * 0f;
							float num10 = (float)obj6 + num9;
							float num11 = num10 / 1.13587E+09f;
							// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
							float num12 = num11 * 1.13587E+09f;
							float num13 = num10 - num12;
							bool flag6 = num13 < 0f;
							float num14 = 0f;
							if (!flag6)
							{
								bool flag7 = !(num13 > 1.13587E+09f);
								num14 = num13;
								if (!flag7)
								{
									num14 = 1.13587E+09f;
								}
							}
							obj6 = num14;
							Transform[] array4 = _1._0024wuFoff;
							if (_1._0024wuFoff == null)
							{
								break;
							}
							bool flag8 = (nint)obj < array4.Length;
							object obj7 = !flag8;
							if (obj7 == null)
							{
								Quaternion[] array5 = _1._0024HOozzU;
								if (_1._0024HOozzU == null)
								{
									break;
								}
								bool flag9 = (nint)obj < array5.Length;
								object obj8 = !flag9;
								if (obj8 == null)
								{
									float[] array6 = _1._0024SaGudn;
									if (_1._0024SaGudn == null)
									{
										break;
									}
									bool flag10 = (nint)obj < array6.Length;
									object obj9 = !flag10;
									if (obj9 == null)
									{
										object obj10 = (object)_1._0024SaGudn + obj;
										object obj11 = (object)_1._0024wuFoff + obj;
										object obj12 = (object)_1._0024HOozzU + obj;
										// not recovered: Unmanaged memory load: [v292 @ X11_v6+20]
										nint num15 = 0;
										// not recovered: Unmanaged memory load: [A1DFD0]
										Vector3 vector = (Vector3)(num15 * 0);
										Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
										// not recovered: Unmanaged memory load: [v299 @ X9_v9+20]
										if ((nint)0 == 0)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+2C]
										float num16 = 0f * num17;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+20]
										object obj13 = 0 * vector;
										obj++;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+2C]
										object obj14 = 0 * vector;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+20]
										float num18 = 0f * num17;
										float num19 = num16 - (float)obj13;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+24]
										float num20 = 0f * num13;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+28]
										float num21 = 0f * num13;
										float num22 = (float)obj14 + num18;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+24]
										float num23 = 0f * num11;
										// not recovered: Unmanaged memory load: [v317 @ X8_v10+28]
										float num24 = 0f * num11;
										float num25 = num19 - num20;
										float num26 = num23 + num22;
										num17 = num25 - num24;
										Quaternion localRotation = (Quaternion)(num26 - num21);
										// not recovered: Unmanaged memory load: [v299 @ X9_v9+20]
										((Transform)0).localRotation = localRotation;
										array = _1._0024wuFoff;
										bool flag11 = _1._0024wuFoff == null;
										object obj15 = !flag11;
										euler = vector;
										if (obj15 == null)
										{
											break;
										}
										continue;
									}
								}
							}
						}
					}
					goto IL_062b;
				}
			}
		}
		goto IL_061d;
		IL_061d:
		NullReferenceException ex = new NullReferenceException();
		goto IL_062b;
		IL_062b:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000998")]
	[Address(RVA = "0x1B20774", Offset = "0x1B1C774", Length = "0x1C")]
	public TankTracks()
	{
	}
}
