using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;
using UnityEngine;

[Token(Token = "0x2000139")]
public static class _0024vVOYcM
{
	[Token(Token = "0x4000A86")]
	private static readonly string[] _0024UtvyeN;

	[Token(Token = "0x4000A87")]
	private static readonly string[] _0024thYexg;

	[Token(Token = "0x4000A88")]
	private static readonly string[] _0024PklyRD;

	[Token(Token = "0x4000A89")]
	private static readonly string[] _0024OANsOn;

	[Token(Token = "0x4000A8A")]
	private static readonly Dictionary<Collider, Feel> _0024qeCgDI;

	[Token(Token = "0x6000895")]
	[Address(RVA = "0x1B08B14", Offset = "0x1B04B14", Length = "0x88")]
	private static bool _0024FqueKg(string _1, string[] _2)
	{
		if (_2 == null)
		{
			goto IL_0221;
		}
		bool flag = _2.Length < 0;
		bool flag2 = _2.Length == 0;
		object obj = _2.Length ^ _2.Length;
		object obj2 = _2.Length & obj;
		bool flag3 = (nint)obj2 < 0;
		bool flag4 = flag == flag3;
		object obj3 = !flag2;
		object obj4 = flag4 & obj3;
		bool flag5 = _2.Length < 1;
		object obj5 = obj4;
		if (flag5)
		{
			goto IL_020e;
		}
		object obj6 = _2.Length & 0xFFFFFFFFL;
		object obj7 = _2 + 32;
		object obj8 = 0;
		object obj9 = obj4;
		while (true)
		{
			bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj10 = !flag6;
			if (obj10 != null)
			{
				break;
			}
			if (_1 != null)
			{
				// not recovered: Unmanaged memory load: [v49 @ X23_v5+v51 @ X22_v6*8]
				bool flag7 = _1.Contains((string)0);
				bool flag8 = !flag7;
				object obj11 = !flag8;
				obj5 = obj9;
				if (obj11 == null)
				{
					obj6 = _2.Length;
					obj8++;
					object obj12 = obj8 - _2.Length;
					bool flag9 = (nint)obj12 < 0;
					object obj13 = obj8 ^ _2.Length;
					object obj14 = obj8 ^ obj12;
					object obj15 = obj13 & obj14;
					bool flag10 = (nint)obj15 < 0;
					bool flag11 = flag9 == flag10;
					object obj16 = !flag11;
					bool flag12 = (nint)obj8 < _2.Length;
					obj5 = obj16;
					obj9 = obj16;
					if (flag12)
					{
						continue;
					}
				}
				goto IL_020e;
			}
			goto IL_0221;
		}
		goto IL_022f;
		IL_020e:
		return (byte)(obj5 & 1) != 0;
		IL_0221:
		NullReferenceException ex = new NullReferenceException();
		goto IL_022f;
		IL_022f:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000896")]
	[Address(RVA = "0x1B08B9C", Offset = "0x1B04B9C", Length = "0xEC")]
	private static Feel _0024WVAewR(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4EC8]
			object obj = 0;
			string _2 = _1.ToLowerInvariant();
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v49 @ X8_v4+98]
			object _3 = 0;
			if (_0024FqueKg(_2, (string[])_3))
			{
				return Feel.Cloth;
			}
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v89 @ X8_v7+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v91 @ X8_v8+8]
			if (_0024FqueKg(_2, (string[])0))
			{
				return Feel.Concrete;
			}
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v111 @ X8_v9+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v108 @ X8_v10+10]
			if (_0024FqueKg(_2, (string[])0))
			{
				return Feel.Grass;
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v115 @ X8_v11+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v117 @ X8_v12+18]
			bool flag = _0024FqueKg(_2, (string[])0);
			bool flag2 = !flag;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				return Feel.Concrete;
			}
			return Feel.Wood;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Feel)ex;
	}

	[Token(Token = "0x6000897")]
	[Address(RVA = "0x1B08C88", Offset = "0x1B04C88", Length = "0x1A4")]
	private static Feel _0024UYUuRX(Collider _1)
	{
		if ((object)_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4968]
			object obj = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj2 = default;
			bool flag = obj2;
			bool flag2 = !flag;
			UnityEngine.Object obj3 = null;
			if (!flag2)
			{
				if ((object)obj2 == null)
				{
					goto IL_025d;
				}
				Material sharedMaterial = ((Renderer)obj2).sharedMaterial;
				obj3 = sharedMaterial;
			}
			UnityEngine.Object obj9;
			if ((bool)obj3)
			{
				// not recovered: Unmanaged memory load: [3CD4EB8]
				object obj4 = 0;
				// not recovered: Method not found @1E45D68
				UnityEngine.Object obj5 = default;
				if ((bool)obj5)
				{
					if ((object)obj5 == null)
					{
						goto IL_025d;
					}
					// not recovered: Unmanaged memory load: [v136 @ X0_v21 (UnityEngine.Object)+30]
					int num = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)obj3);
					int num2 = (int)(num & 0x80000000L);
					bool flag3 = num2 == 0;
					object obj6 = !flag3;
					if (obj6 == null)
					{
						return Feel.Cloth;
					}
					// not recovered: Unmanaged memory load: [v136 @ X0_v21 (UnityEngine.Object)+38]
					int num3 = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)obj3);
					int num4 = (int)(num3 & 0x80000000L);
					bool flag4 = num4 == 0;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						return Feel.Wood;
					}
					// not recovered: Unmanaged memory load: [v136 @ X0_v21 (UnityEngine.Object)+40]
					int num5 = Array.IndexOf((System.__Canon[])0, (System.__Canon)(object)obj3);
					int num6 = (int)(num5 & 0x80000000L);
					bool flag5 = num6 == 0;
					object obj8 = !flag5;
					if (obj8 == null)
					{
						return Feel.Grass;
					}
				}
				if ((object)obj3 == null)
				{
					goto IL_025d;
				}
				obj9 = obj3;
			}
			else
			{
				obj9 = _1;
			}
			string name = obj9.name;
			return _0024WVAewR(name);
		}
		goto IL_025d;
		IL_025d:
		NullReferenceException ex = new NullReferenceException();
		return (Feel)ex;
	}

	[Token(Token = "0x6000898")]
	[Address(RVA = "0x1B08E2C", Offset = "0x1B04E2C", Length = "0x118")]
	public static Feel _0024viGKRG(Collider _1)
	{
		// not recovered: Unmanaged memory load: [3CD4EC8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+20]
		Feel feel = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v50 @ X8_v4+20]
			bool flag = ((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0).TryGetValue((System.__Canon)(object)_1, out var _);
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				goto IL_0176;
			}
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v112 @ X8_v9+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v10+20]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @26BEC84
				object obj7 = default;
				if ((nint)obj7 >= 801)
				{
					object obj8 = obj;
					// not recovered: Unmanaged memory load: [v165 @ X8_v15+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v106 @ X8_v16+20]
					if ((nint)0 == 0)
					{
						goto IL_017b;
					}
					// not recovered: Method not found @26BF84C
				}
				feel = _0024UYUuRX(_1);
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v171 @ X8_v12+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v172 @ X8_v13+20]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v172 @ X8_v13+20]
					((Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0)[(System.__Canon)(object)_1] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)feel;
					goto IL_0176;
				}
			}
		}
		goto IL_017b;
		IL_0176:
		return feel;
		IL_017b:
		NullReferenceException ex = new NullReferenceException();
		return (Feel)ex;
	}

	[Token(Token = "0x6000899")]
	[Address(RVA = "0x1B08F44", Offset = "0x1B04F44", Length = "0x2BC")]
	public unsafe static Feel _0024hLRzML(RaycastHit _1)
	{
		Collider collider = ((RaycastHit*)_1)->collider;
		if ((object)collider != null)
		{
			// not recovered: Unmanaged memory load: [3CDB5F0]
			object obj = 0;
			// not recovered: Method not found @1E45870
			UnityEngine.Object obj2 = default;
			if ((bool)obj2)
			{
				int num = (int)((int)_1.m_FaceID & 0x80000000L);
				bool flag = num == 0;
				object obj3 = !flag;
				if (obj3 == null)
				{
					if ((object)obj2 != null)
					{
						// not recovered: Unmanaged memory load: [v54 @ X0_v8 (UnityEngine.Object)+20]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [v54 @ X0_v8 (UnityEngine.Object)+20]
						if ((nint)0 != 0)
						{
							uint faceID = _1.m_FaceID;
							// not recovered: Unmanaged memory load: [v126 @ X9_v20+18]
							if ((nint)(int)faceID < (nint)0)
							{
								// not recovered: Unmanaged memory load: [v54 @ X0_v8 (UnityEngine.Object)+20]
								object obj5 = (nint)0 + (nint)(int)_1.m_FaceID;
								// not recovered: Unmanaged memory load: [v316 @ X8_v24+20]
								return Feel.Grass;
							}
							goto IL_013a;
						}
					}
					goto IL_0613;
				}
			}
			goto IL_013a;
		}
		goto IL_0613;
		IL_0621:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Feel)ex;
		IL_013a:
		Collider collider2 = ((RaycastHit*)_1)->collider;
		if ((object)collider2 == null)
		{
			goto IL_0613;
		}
		// not recovered: Unmanaged memory load: [3CD4EB8]
		object obj6 = 0;
		// not recovered: Method not found @1E45D68
		Collider collider3 = ((RaycastHit*)_1)->collider;
		UnityEngine.Object obj11;
		if ((object)collider3 != null)
		{
			// not recovered: Unmanaged memory load: [3CDB5F8]
			object obj7 = 0;
			nint num2 = (nint)collider3;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v326 @ X9_v16 (Il2CppClass<UnityEngine.Collider>)+128]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v327 @ X8_v22+128]
			bool flag2 = num3 < 0;
			object obj9 = !flag2;
			if (obj9 != null)
			{
				// not recovered: Unmanaged memory load: [v326 @ X9_v16 (Il2CppClass<UnityEngine.Collider>)+A8]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [v327 @ X8_v22+128]
				object obj10 = num4 + 0;
				// not recovered: Unmanaged memory load: [v353 @ X9_v18-8]
				obj11 = ((0 != (nint)obj8) ? null : collider3);
				goto IL_0659;
			}
		}
		obj11 = null;
		goto IL_0659;
		IL_0613:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0621;
		IL_0659:
		UnityEngine.Object obj12 = default;
		if ((bool)obj12)
		{
			if ((object)obj12 == null)
			{
				goto IL_0613;
			}
			// not recovered: Unmanaged memory load: [v311 @ X0_v15 (UnityEngine.Object)+48]
			if ((bool)(UnityEngine.Object)0 && (bool)obj11)
			{
				if ((object)obj11 == null)
				{
					goto IL_0613;
				}
				Mesh sharedMesh = ((MeshCollider)obj11).sharedMesh;
				if ((bool)sharedMesh)
				{
					Mesh sharedMesh2 = ((MeshCollider)obj11).sharedMesh;
					if ((object)sharedMesh2 == null)
					{
						goto IL_0613;
					}
					if (sharedMesh2.isReadable)
					{
						// not recovered: Unmanaged memory load: [3CD4968]
						object obj13 = 0;
						// not recovered: Method not found @1E45870
						UnityEngine.Object obj14 = default;
						if ((bool)obj14)
						{
							if ((object)obj14 == null)
							{
								goto IL_0613;
							}
							Material sharedMaterial = ((Renderer)obj14).sharedMaterial;
							// not recovered: Unmanaged memory load: [v311 @ X0_v15 (UnityEngine.Object)+48]
							bool flag3 = sharedMaterial != (UnityEngine.Object)0;
							bool flag4 = !flag3;
							object obj15 = !flag4;
							if (obj15 == null)
							{
								Vector2 textureCoord = ((RaycastHit*)_1)->textureCoord;
								// not recovered: Unmanaged memory load: [v311 @ X0_v15 (UnityEngine.Object)+50]
								object obj16 = 0;
								object obj17 = default;
								double num5 = 1.0 - (double)obj17;
								double num7 = default;
								double num6 = num7 - 3.0;
								bool flag5 = num6 < 0.0;
								object obj18 = num7 ^ 3;
								object obj19 = num7 ^ num6;
								object obj20 = obj18 & obj19;
								bool flag6 = (nint)obj20 < 0;
								bool flag7 = flag5 == flag6;
								object obj21 = !flag7;
								object obj22 = ~obj21;
								double num8 = ((obj22 != null) ? 3.0 : num7);
								double num9 = num5 - 3.0;
								bool flag8 = num9 < 0.0;
								object obj23 = num5 ^ 3;
								object obj24 = num5 ^ num9;
								object obj25 = obj23 & obj24;
								bool flag9 = (nint)obj25 < 0;
								bool flag10 = flag8 == flag9;
								object obj26 = !flag10;
								object obj27 = ~obj26;
								double num10 = ((obj27 != null) ? 3.0 : num5);
								// not recovered: Unmanaged memory load: [v311 @ X0_v15 (UnityEngine.Object)+50]
								if ((nint)0 == 0)
								{
									goto IL_0613;
								}
								object obj28 = ~num8;
								object obj29 = num8 & obj28;
								object obj30 = ~num10;
								object obj31 = num10 & obj30;
								object obj32 = obj29 | obj31;
								// not recovered: Unmanaged memory load: [v160 @ X8_v17+18]
								bool flag11 = (nint)obj32 < 0;
								object obj33 = !flag11;
								// not recovered: Unmanaged memory load: [v160 @ X8_v17+18]
								if ((nint)obj32 < 0)
								{
									if (obj33 == null)
									{
										// not recovered: Unmanaged memory load: [v311 @ X0_v15 (UnityEngine.Object)+50]
										object obj34 = 0 + obj32;
										// not recovered: Unmanaged memory load: [v322 @ X8_v18+20]
										return Feel.Grass;
									}
									goto IL_0621;
								}
							}
						}
					}
				}
			}
		}
		Collider collider4 = ((RaycastHit*)_1)->collider;
		return _0024viGKRG(collider4);
	}

	[Token(Token = "0x600089A")]
	[Address(RVA = "0x1B09200", Offset = "0x1B05200", Length = "0x69C")]
	static _0024vVOYcM()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CDB640]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v152 @ X20_v4-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CDB688]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v307 @ X20_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v307 @ X20_v6-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CDB620]
					object obj12 = 0;
					object obj13 = obj4 + 48;
					obj13 = obj12;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v308 @ X20_v8-18]
					object obj14 = 0 & 0xFFFFFFFCL;
					if (obj14 != null)
					{
						// not recovered: Unmanaged memory load: [3CDB610]
						object obj15 = 0;
						object obj16 = obj4 + 56;
						obj16 = obj15;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v309 @ X20_v10-20]
						bool flag3 = (nint)0 < (nint)4;
						object obj17 = !flag3;
						// not recovered: Unmanaged memory load: [v309 @ X20_v10-20]
						object obj18 = -4;
						bool flag4 = obj18 == null;
						object obj19 = ~obj17;
						object obj20 = obj19 | flag4;
						if (obj20 == null)
						{
							// not recovered: Unmanaged memory load: [3CDB690]
							object obj21 = 0;
							object obj22 = obj4 + 64;
							obj22 = obj21;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v122 @ X20_v12-28]
							bool flag5 = (nint)0 < (nint)5;
							object obj23 = !flag5;
							// not recovered: Unmanaged memory load: [v122 @ X20_v12-28]
							object obj24 = -5;
							bool flag6 = obj24 == null;
							object obj25 = ~obj23;
							object obj26 = obj25 | flag6;
							if (obj26 == null)
							{
								// not recovered: Unmanaged memory load: [3CDB630]
								object obj27 = 0;
								// not recovered: Unmanaged memory load: [3CD4EC8]
								object obj28 = 0;
								object obj29 = obj4 + 72;
								obj29 = obj27;
								// not recovered: Method not found @1833880
								object obj30 = obj28;
								// not recovered: Unmanaged memory load: [v474 @ X8_v23+98]
								object obj31 = 0;
								obj31 = obj4;
								object obj32 = obj28;
								// not recovered: Method not found @1833880
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [v127 @ X0_v24+18]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [3CDB628]
									object obj33 = 0;
									object obj35 = default;
									object obj34 = obj35 + 32;
									obj34 = obj33;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v310 @ X20_v14-8]
									object obj36 = 0 & 0xFFFFFFFEL;
									if (obj36 != null)
									{
										// not recovered: Unmanaged memory load: [3CDB660]
										object obj37 = 0;
										object obj38 = obj35 + 40;
										obj38 = obj37;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v311 @ X20_v16-10]
										bool flag7 = (nint)0 < (nint)2;
										object obj39 = !flag7;
										// not recovered: Unmanaged memory load: [v311 @ X20_v16-10]
										object obj40 = -2;
										bool flag8 = obj40 == null;
										object obj41 = ~obj39;
										object obj42 = obj41 | flag8;
										if (obj42 == null)
										{
											// not recovered: Unmanaged memory load: [3CDB648]
											object obj43 = 0;
											object obj44 = obj35 + 48;
											obj44 = obj43;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v312 @ X20_v18-18]
											object obj45 = 0 & 0xFFFFFFFCL;
											if (obj45 != null)
											{
												// not recovered: Unmanaged memory load: [3CDB678]
												object obj46 = 0;
												object obj47 = obj35 + 56;
												obj47 = obj46;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v313 @ X20_v20-20]
												bool flag9 = (nint)0 < (nint)4;
												object obj48 = !flag9;
												// not recovered: Unmanaged memory load: [v313 @ X20_v20-20]
												object obj49 = -4;
												bool flag10 = obj49 == null;
												object obj50 = ~obj48;
												object obj51 = obj50 | flag10;
												if (obj51 == null)
												{
													// not recovered: Unmanaged memory load: [3CDB6A8]
													object obj52 = 0;
													object obj53 = obj35 + 64;
													obj53 = obj52;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v314 @ X20_v22-28]
													bool flag11 = (nint)0 < (nint)5;
													object obj54 = !flag11;
													// not recovered: Unmanaged memory load: [v314 @ X20_v22-28]
													object obj55 = -5;
													bool flag12 = obj55 == null;
													object obj56 = ~obj54;
													object obj57 = obj56 | flag12;
													if (obj57 == null)
													{
														// not recovered: Unmanaged memory load: [3CDB668]
														object obj58 = 0;
														object obj59 = obj35 + 72;
														obj59 = obj58;
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [v123 @ X20_v24-30]
														bool flag13 = (nint)0 < (nint)6;
														object obj60 = !flag13;
														// not recovered: Unmanaged memory load: [v123 @ X20_v24-30]
														object obj61 = -6;
														bool flag14 = obj61 == null;
														object obj62 = ~obj60;
														object obj63 = obj62 | flag14;
														if (obj63 == null)
														{
															// not recovered: Unmanaged memory load: [3CDB6A0]
															object obj64 = 0;
															object obj65 = obj35 + 80;
															obj65 = obj64;
															// not recovered: Method not found @1833880
															object obj66 = obj28;
															// not recovered: Unmanaged memory load: [v562 @ X8_v47+98]
															object obj67 = 0;
															// not recovered: Unmanaged memory load: [v562 @ X8_v47+98]
															object obj68 = (nint)0 + (nint)8;
															// not recovered: Method not found @1833880
															// not recovered: Unknown call target operand: "SzArrayNew"
															// not recovered: Unmanaged memory load: [v128 @ X0_v43+18]
															if ((nint)0 != 0)
															{
																// not recovered: Unmanaged memory load: [3CD6928]
																object obj69 = 0;
																object obj71 = default;
																object obj70 = obj71 + 32;
																obj70 = obj69;
																// not recovered: Method not found @1833880
																// not recovered: Unmanaged memory load: [v315 @ X20_v26-8]
																object obj72 = 0 & 0xFFFFFFFEL;
																if (obj72 != null)
																{
																	// not recovered: Unmanaged memory load: [3CD6918]
																	object obj73 = 0;
																	object obj74 = obj71 + 40;
																	obj74 = obj73;
																	// not recovered: Method not found @1833880
																	// not recovered: Unmanaged memory load: [v316 @ X20_v28-10]
																	bool flag15 = (nint)0 < (nint)2;
																	object obj75 = !flag15;
																	// not recovered: Unmanaged memory load: [v316 @ X20_v28-10]
																	object obj76 = -2;
																	bool flag16 = obj76 == null;
																	object obj77 = ~obj75;
																	object obj78 = obj77 | flag16;
																	if (obj78 == null)
																	{
																		// not recovered: Unmanaged memory load: [3CD68D0]
																		object obj79 = 0;
																		object obj80 = obj71 + 48;
																		obj80 = obj79;
																		// not recovered: Method not found @1833880
																		// not recovered: Unmanaged memory load: [v317 @ X20_v30-18]
																		object obj81 = 0 & 0xFFFFFFFCL;
																		if (obj81 != null)
																		{
																			// not recovered: Unmanaged memory load: [3CDB658]
																			object obj82 = 0;
																			object obj83 = obj71 + 56;
																			obj83 = obj82;
																			// not recovered: Method not found @1833880
																			// not recovered: Unmanaged memory load: [v318 @ X20_v32-20]
																			bool flag17 = (nint)0 < (nint)4;
																			object obj84 = !flag17;
																			// not recovered: Unmanaged memory load: [v318 @ X20_v32-20]
																			object obj85 = -4;
																			bool flag18 = obj85 == null;
																			object obj86 = ~obj84;
																			object obj87 = obj86 | flag18;
																			if (obj87 == null)
																			{
																				// not recovered: Unmanaged memory load: [3CDB650]
																				object obj88 = 0;
																				object obj89 = obj71 + 64;
																				obj89 = obj88;
																				// not recovered: Method not found @1833880
																				// not recovered: Unmanaged memory load: [v124 @ X20_v34-28]
																				bool flag19 = (nint)0 < (nint)5;
																				object obj90 = !flag19;
																				// not recovered: Unmanaged memory load: [v124 @ X20_v34-28]
																				object obj91 = -5;
																				bool flag20 = obj91 == null;
																				object obj92 = ~obj90;
																				object obj93 = obj92 | flag20;
																				if (obj93 == null)
																				{
																					// not recovered: Unmanaged memory load: [3CDB698]
																					object obj94 = 0;
																					object obj95 = obj71 + 72;
																					obj95 = obj94;
																					// not recovered: Method not found @1833880
																					object obj96 = obj28;
																					// not recovered: Unmanaged memory load: [v599 @ X8_v67+98]
																					object obj97 = 0;
																					// not recovered: Unmanaged memory load: [v599 @ X8_v67+98]
																					object obj98 = (nint)0 + (nint)16;
																					// not recovered: Method not found @1833880
																					// not recovered: Unknown call target operand: "SzArrayNew"
																					// not recovered: Unmanaged memory load: [v129 @ X0_v60+18]
																					if ((nint)0 != 0)
																					{
																						// not recovered: Unmanaged memory load: [3CD68F8]
																						object obj99 = 0;
																						object obj101 = default;
																						object obj100 = obj101 + 32;
																						obj100 = obj99;
																						// not recovered: Method not found @1833880
																						// not recovered: Unmanaged memory load: [v319 @ X20_v36-8]
																						object obj102 = 0 & 0xFFFFFFFEL;
																						if (obj102 != null)
																						{
																							// not recovered: Unmanaged memory load: [3CDB638]
																							object obj103 = 0;
																							object obj104 = obj101 + 40;
																							obj104 = obj103;
																							// not recovered: Method not found @1833880
																							// not recovered: Unmanaged memory load: [v320 @ X20_v38-10]
																							bool flag21 = (nint)0 < (nint)2;
																							object obj105 = !flag21;
																							// not recovered: Unmanaged memory load: [v320 @ X20_v38-10]
																							object obj106 = -2;
																							bool flag22 = obj106 == null;
																							object obj107 = ~obj105;
																							object obj108 = obj107 | flag22;
																							if (obj108 == null)
																							{
																								// not recovered: Unmanaged memory load: [3CD6908]
																								object obj109 = 0;
																								object obj110 = obj101 + 48;
																								obj110 = obj109;
																								// not recovered: Method not found @1833880
																								// not recovered: Unmanaged memory load: [v321 @ X20_v40-18]
																								object obj111 = 0 & 0xFFFFFFFCL;
																								if (obj111 != null)
																								{
																									// not recovered: Unmanaged memory load: [3CD68D8]
																									object obj112 = 0;
																									object obj113 = obj101 + 56;
																									obj113 = obj112;
																									// not recovered: Method not found @1833880
																									// not recovered: Unmanaged memory load: [v322 @ X20_v42-20]
																									bool flag23 = (nint)0 < (nint)4;
																									object obj114 = !flag23;
																									// not recovered: Unmanaged memory load: [v322 @ X20_v42-20]
																									object obj115 = -4;
																									bool flag24 = obj115 == null;
																									object obj116 = ~obj114;
																									object obj117 = obj116 | flag24;
																									if (obj117 == null)
																									{
																										// not recovered: Unmanaged memory load: [3CDB618]
																										object obj118 = 0;
																										object obj119 = obj101 + 64;
																										obj119 = obj118;
																										// not recovered: Method not found @1833880
																										// not recovered: Unmanaged memory load: [v323 @ X20_v44-28]
																										bool flag25 = (nint)0 < (nint)5;
																										object obj120 = !flag25;
																										// not recovered: Unmanaged memory load: [v323 @ X20_v44-28]
																										object obj121 = -5;
																										bool flag26 = obj121 == null;
																										object obj122 = ~obj120;
																										object obj123 = obj122 | flag26;
																										if (obj123 == null)
																										{
																											// not recovered: Unmanaged memory load: [3CDB670]
																											object obj124 = 0;
																											object obj125 = obj101 + 72;
																											obj125 = obj124;
																											// not recovered: Method not found @1833880
																											// not recovered: Unmanaged memory load: [v324 @ X20_v46-30]
																											bool flag27 = (nint)0 < (nint)6;
																											object obj126 = !flag27;
																											// not recovered: Unmanaged memory load: [v324 @ X20_v46-30]
																											object obj127 = -6;
																											bool flag28 = obj127 == null;
																											object obj128 = ~obj126;
																											object obj129 = obj128 | flag28;
																											if (obj129 == null)
																											{
																												// not recovered: Unmanaged memory load: [3CDB680]
																												object obj130 = 0;
																												// not recovered: Unmanaged memory load: [3CDB608]
																												object obj131 = 0;
																												object obj132 = obj101 + 80;
																												obj132 = obj130;
																												// not recovered: Method not found @1833880
																												object obj133 = obj28;
																												// not recovered: Unmanaged memory load: [v646 @ X8_v90+98]
																												object obj134 = 0;
																												// not recovered: Unmanaged memory load: [v646 @ X8_v90+98]
																												object obj135 = (nint)0 + (nint)24;
																												// not recovered: Method not found @1833880
																												Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<System.__Canon, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
																												object obj136 = obj28;
																												// not recovered: Unmanaged memory load: [v656 @ X8_v92+98]
																												object obj137 = 0;
																												// not recovered: Unmanaged memory load: [v656 @ X8_v92+98]
																												object obj138 = (nint)0 + (nint)32;
																												// not recovered: Method not found @1833880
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
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
