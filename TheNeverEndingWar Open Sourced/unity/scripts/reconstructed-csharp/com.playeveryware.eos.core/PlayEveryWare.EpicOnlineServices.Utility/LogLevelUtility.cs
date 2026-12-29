using System;
using System.Collections.Generic;
using Epic.OnlineServices.Logging;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x200009C")]
public static class LogLevelUtility
{
	[Token(Token = "0x1700003C")]
	public static string[] LogCategoryStringArray
	{
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x1BECA9C", Offset = "0x1BE8A9C", Length = "0x64")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1748]
			object obj = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
			return Enum.GetNames(typeFromHandle);
		}
	}

	[Token(Token = "0x1700003D")]
	public static string[] LogLevelStringArray
	{
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x1BECB00", Offset = "0x1BE8B00", Length = "0x64")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1EA0]
			object obj = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj);
			return Enum.GetNames(typeFromHandle);
		}
	}

	[Token(Token = "0x1700003E")]
	public unsafe static List<LogLevel> LogLevelList
	{
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x1BECB64", Offset = "0x1BE8B64", Length = "0x3A0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1EA8]
			object obj = 0;
			// not recovered: Method not found @1E47F74
			object obj2 = default;
			List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> result;
			int num = default;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [v67 @ X0_v5+38]
				if ((nint)0 == 0)
				{
					goto IL_0703;
				}
				// not recovered: Unmanaged memory load: [3CE1EC8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CE1EC0]
				object obj4 = 0;
				List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> list = new List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
				num = (int)obj4;
				string[] array = LogCategoryStringArray;
				if (array != null)
				{
					// not recovered: Unmanaged memory load: [3CE1EB0]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CE1EB8]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [3CE1ED0]
					object message = 0;
					object obj8 = default;
					object obj7 = obj8;
					object obj9 = 0;
					object obj10 = 0;
					int num2 = 0;
					int num3 = (int)obj4;
					while (true)
					{
						object obj11 = array.Length - 1;
						bool flag = num2 >= (nint)obj11;
						result = list;
						if (flag)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v67 @ X0_v5+38]
						bool flag2 = (nint)0 == 0;
						obj8 = obj7;
						num = num3;
						object obj29;
						if (!flag2)
						{
							// not recovered: Unmanaged memory load: [v67 @ X0_v5+38]
							System.__Canon _Canon = ((List<System.__Canon>)0)[num2];
							bool flag3 = _Canon == null;
							obj8 = 0;
							num = num2;
							if (!flag3)
							{
								bool flag4 = obj10 == null;
								object obj12 = !flag4;
								if (obj12 == null)
								{
									obj10 = 1;
								}
								obj8 = obj5;
								// not recovered: Unmanaged memory load: [v170 @ X0_v53 (System.__Canon)+18]
								if (Enum.TryParse<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>((string)0, out var result2))
								{
									bool flag5 = list == null;
									num = (int)(&result2);
									if (!flag5)
									{
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
										object obj13 = 0;
										object obj14 = obj6;
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]
										object obj15 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
										bool flag6 = (nint)0 == 0;
										num = (int)result2;
										if (!flag6)
										{
											// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
											nint num4 = 0;
											// not recovered: Unmanaged memory load: [v186 @ X8_v34+18]
											bool flag7 = num4 < 0;
											object obj16 = !flag7;
											if (obj16 == null)
											{
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												object obj17 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												nint num5 = 0;
												// not recovered: Unmanaged memory load: [v186 @ X8_v34+18]
												bool flag8 = num5 < 0;
												object obj18 = !flag8;
												num = (int)result2;
												if (obj18 != null)
												{
													goto IL_05aa;
												}
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
												nint num6 = 0;
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												object obj19 = num6 + 0;
												num = (int)result2;
											}
											else
											{
												// not recovered: Unmanaged memory load: [v124 @ X9_v15+38]
												object obj20 = 0;
												// not recovered: Unmanaged memory load: [v499 @ X8_v35+58]
												obj8 = 0;
												list.AddWithResize(result2);
												num = (int)result2;
											}
											goto IL_0545;
										}
									}
								}
								else
								{
									bool flag9 = list == null;
									num = (int)(&result2);
									if (!flag9)
									{
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
										object obj21 = 0;
										object obj22 = obj6;
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+1C]
										object obj23 = (nint)0 + (nint)1;
										// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
										bool flag10 = (nint)0 == 0;
										num = (int)(&result2);
										if (!flag10)
										{
											// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
											nint num7 = 0;
											// not recovered: Unmanaged memory load: [v187 @ X8_v26+18]
											bool flag11 = num7 < 0;
											object obj24 = !flag11;
											if (obj24 == null)
											{
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												object obj25 = (nint)0 + (nint)1;
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												nint num8 = 0;
												// not recovered: Unmanaged memory load: [v187 @ X8_v26+18]
												bool flag12 = num8 < 0;
												object obj26 = !flag12;
												num = (int)(&result2);
												if (obj26 != null)
												{
													goto IL_05aa;
												}
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+10]
												nint num9 = 0;
												// not recovered: Unmanaged memory load: [v198 @ X0_v49 (System.Collections.Generic.List`1<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)+18]
												object obj27 = num9 + 0;
												_ = 400;
												bool flag13 = obj9 == null;
												object obj28 = !flag13;
												if (obj28 == null)
												{
													obj29 = obj8;
													goto IL_052f;
												}
											}
											else
											{
												// not recovered: Unmanaged memory load: [v125 @ X9_v10+38]
												object obj30 = 0;
												// not recovered: Unmanaged memory load: [v504 @ X8_v32+58]
												obj29 = 0;
												list.AddWithResize((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)400);
												bool flag14 = obj9 == null;
												object obj31 = !flag14;
												// not recovered: Unmanaged memory load: [v504 @ X8_v32+58]
												obj8 = 0;
												if (obj31 == null)
												{
													goto IL_052f;
												}
											}
											goto IL_07c3;
										}
									}
								}
							}
						}
						goto IL_059c;
						IL_052f:
						obj8 = obj29;
						obj9 = 1;
						goto IL_07c3;
						IL_0545:
						num2++;
						string[] logCategoryStringArray = LogCategoryStringArray;
						bool flag15 = logCategoryStringArray == null;
						object obj32 = !flag15;
						obj7 = obj8;
						num3 = num;
						array = logCategoryStringArray;
						if (obj32 != null)
						{
							continue;
						}
						goto IL_059c;
						IL_07c3:
						Debug.Log(message);
						num = 0;
						goto IL_0545;
					}
					goto IL_0780;
				}
			}
			goto IL_059c;
			IL_0703:
			result = null;
			goto IL_0780;
			IL_05aa:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			bool flag16 = num != 1;
			IndexOutOfRangeException ex2 = ex;
			if (!flag16)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @18338E0
				object obj34 = default;
				object obj33 = obj34;
				object obj35 = obj33;
				// not recovered: Method not found @1834088
				object obj37 = default;
				object obj36 = obj37 & 1;
				if (obj36 != null)
				{
					// not recovered: Method not found @3AE3D80
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [3CE1ED8]
					object obj38 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj39 = 0;
					object obj40 = obj34;
					// not recovered: Method not found @1834088
					object obj42 = default;
					object obj41 = obj42 & 1;
					if (obj41 == null)
					{
						// not recovered: Method not found @3AE3E10
						object obj43 = obj34;
						num = 61775872 + 568;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						object obj8 = 0;
						IndexOutOfRangeException ex3 = default;
						ex2 = ex3;
						goto IL_075d;
					}
					// not recovered: Method not found @3AE3D80
					// not recovered: Method not found @18338E0
					Debug.LogException((Exception)obj34);
					// not recovered: Unmanaged memory load: [3CE1EE0]
					object obj38 = 0;
					obj35 = 0;
				}
				// not recovered: Method not found @18338E0
				object message2 = default;
				Debug.Log(message2);
				goto IL_0703;
			}
			goto IL_075d;
			IL_075d:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			List<LogLevel> result3 = default;
			return result3;
			IL_059c:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_05aa;
			IL_0780:
			return (List<LogLevel>)(object)result;
		}
	}
}
