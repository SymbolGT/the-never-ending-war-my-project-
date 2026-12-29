using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

[Token(Token = "0x20000AC")]
public class PlayerBoard : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000AD")]
	public class Row
	{
		[Token(Token = "0x40005EC")]
		[FieldOffset(Offset = "0x10")]
		public GameObject root;

		[Token(Token = "0x40005ED")]
		[FieldOffset(Offset = "0x18")]
		public TextMeshPro nameText;

		[Token(Token = "0x40005EE")]
		[FieldOffset(Offset = "0x20")]
		public TextMeshPro valueText;

		[Token(Token = "0x40005EF")]
		[FieldOffset(Offset = "0x28")]
		public Transform track;

		[Token(Token = "0x40005F0")]
		[FieldOffset(Offset = "0x30")]
		public Transform knob;

		[Token(Token = "0x6000481")]
		[Address(RVA = "0x1AAC470", Offset = "0x1AA8470", Length = "0x8")]
		public Row()
		{
		}
	}

	[Token(Token = "0x40005DD")]
	[FieldOffset(Offset = "0x20")]
	public PlayerNetwork network;

	[Token(Token = "0x40005DE")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshPro header;

	[Token(Token = "0x40005DF")]
	[FieldOffset(Offset = "0x30")]
	public Row[] rows;

	[Token(Token = "0x40005E0")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] pressers;

	[Token(Token = "0x40005E1")]
	[FieldOffset(Offset = "0x40")]
	public float trackLength;

	[Token(Token = "0x40005E2")]
	[FieldOffset(Offset = "0x44")]
	public float pressHeight;

	[Token(Token = "0x40005E3")]
	[FieldOffset(Offset = "0x48")]
	public float pressDepth;

	[Token(Token = "0x40005E4")]
	[FieldOffset(Offset = "0x4C")]
	public float maxVolume;

	[Token(Token = "0x40005E5")]
	[FieldOffset(Offset = "0x50")]
	public float hapticStrength;

	[Token(Token = "0x40005E6")]
	[FieldOffset(Offset = "0x58")]
	private int[] _0024qSVYzK;

	[Token(Token = "0x40005E7")]
	[FieldOffset(Offset = "0x60")]
	private bool[] _0024jhxczs;

	[Token(Token = "0x40005E8")]
	[FieldOffset(Offset = "0x68")]
	private int _0024FDmAeL;

	[Token(Token = "0x40005E9")]
	[FieldOffset(Offset = "0x6C")]
	private int _0024JbJehw;

	[Token(Token = "0x40005EA")]
	[FieldOffset(Offset = "0x70")]
	private int _0024HIItED;

	[Token(Token = "0x40005EB")]
	[FieldOffset(Offset = "0x74")]
	private bool _0024caVwFT;

	[Token(Token = "0x600047B")]
	[Address(RVA = "0x1AAB380", Offset = "0x1AA7380", Length = "0x260")]
	private void Start()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		object obj3 = 0;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v157 @ X0_v50+98]
			object obj6 = 0;
			obj3 = obj6;
			obj = obj6;
			// not recovered: Method not found @1833880
		}
		object obj7 = this + 56;
		object obj8 = obj7;
		if (obj7 != null)
		{
			// not recovered: Unmanaged memory load: [v86 @ X8_v5+18]
			bool flag3 = (nint)0 == 0;
			object obj9 = !flag3;
			if (obj9 != null)
			{
				goto IL_0304;
			}
		}
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v154 @ X8_v17+98]
		object obj12 = 0;
		UnityEngine.Object obj13 = (UnityEngine.Object)obj12;
		bool flag4 = (UnityEngine.Object)obj12;
		bool flag5 = !flag4;
		obj3 = 0;
		if (flag5)
		{
			goto IL_0304;
		}
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj14 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool flag6 = obj12 == null;
		obj3 = 2;
		IndexOutOfRangeException ex = default;
		if (!flag6)
		{
			object obj15 = default;
			bool flag7 = obj15 == null;
			obj3 = 2;
			if (!flag7)
			{
				// not recovered: Unmanaged memory load: [v129 @ X22_v7 (UnityEngine.Object)+30]
				bool flag8 = (nint)0 == 0;
				object obj16 = 2;
				if (!flag8)
				{
					object obj17 = obj15;
					// not recovered: Unmanaged memory load: [v232 @ X8_v26+40]
					obj16 = 0;
					// not recovered: Method not found @1833984
					bool flag9 = ex == null;
					// not recovered: Unmanaged memory load: [v232 @ X8_v26+40]
					obj3 = 0;
					if (flag9)
					{
						goto IL_03ff;
					}
				}
				// not recovered: Unmanaged memory load: [v177 @ X0_v27+18]
				bool flag10 = (nint)0 == 0;
				obj3 = obj16;
				if (!flag10)
				{
					object obj18 = obj15 + 32;
					// not recovered: Unmanaged memory load: [v129 @ X22_v7 (UnityEngine.Object)+30]
					obj18 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v129 @ X22_v7 (UnityEngine.Object)+38]
					bool flag11 = (nint)0 == 0;
					// not recovered: Unmanaged memory load: [v129 @ X22_v7 (UnityEngine.Object)+30]
					object obj19 = 0;
					if (!flag11)
					{
						object obj20 = obj15;
						// not recovered: Unmanaged memory load: [v233 @ X8_v25+40]
						obj19 = 0;
						// not recovered: Method not found @1833984
						bool flag12 = ex == null;
						// not recovered: Unmanaged memory load: [v233 @ X8_v25+40]
						obj3 = 0;
						if (flag12)
						{
							goto IL_03ff;
						}
					}
					// not recovered: Unmanaged memory load: [v177 @ X0_v27+18]
					object obj21 = 0 & 0xFFFFFFFEL;
					bool flag13 = obj21 == null;
					obj3 = obj19;
					if (!flag13)
					{
						object obj22 = obj15 + 40;
						// not recovered: Unmanaged memory load: [v129 @ X22_v7 (UnityEngine.Object)+38]
						obj22 = 0;
						// not recovered: Method not found @1833880
						obj7 = obj15;
						// not recovered: Method not found @1833880
						obj3 = obj15;
						goto IL_0304;
					}
				}
				goto IL_03f1;
			}
		}
		goto IL_03e3;
		IL_0304:
		Row[] array = rows;
		if (rows != null)
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj23 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj24 = this + 88;
			object obj25 = default;
			obj24 = obj25;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v187 @ X20_v11-28]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [v187 @ X20_v11-28]
			bool flag14 = (nint)0 == 0;
			obj3 = obj25;
			if (!flag14)
			{
				// not recovered: Unmanaged memory load: [3CD5768]
				object obj27 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj28 = this + 96;
				object obj29 = default;
				obj28 = obj29;
				// not recovered: Method not found @1833880
				return;
			}
		}
		goto IL_03e3;
		IL_03ff:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_03f1:
		ex = new IndexOutOfRangeException();
		goto IL_03ff;
		IL_03e3:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_03f1;
	}

	[Token(Token = "0x600047C")]
	[Address(RVA = "0x1AAB5E0", Offset = "0x1AA75E0", Length = "0xA08")]
	private void Update()
	{
		object obj = this + 32;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v146 @ X0_v124+98]
			object obj5 = 0;
			obj = obj5;
			// not recovered: Method not found @1833880
		}
		object obj7;
		object obj14;
		if ((bool)(UnityEngine.Object)obj)
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v138 @ X8_v105+50]
			obj7 = 0;
			// not recovered: Unmanaged memory load: [v138 @ X8_v105+50]
			if ((nint)0 != 0)
			{
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [3CD4E90]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v643 @ X8_v106+126]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v643 @ X8_v106+126]
				if ((nint)0 == 0)
				{
					goto IL_0164;
				}
				// not recovered: Unmanaged memory load: [v643 @ X8_v106+90]
				object obj11 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v895 @ X10_v34-8]
					if (0 == (nint)obj9)
					{
						break;
					}
					obj10--;
					obj11 += 16;
					if ((nint)obj10 != 1)
					{
						continue;
					}
					goto IL_0164;
				}
				object obj12 = obj8 + obj11;
				object obj13 = obj12 + 304;
				goto IL_127b;
			}
			obj14 = 0;
		}
		else
		{
			obj7 = 0;
			obj14 = 0;
		}
		int num = 0;
		object obj15 = 1;
		goto IL_12b9;
		IL_12b9:
		if (_0024FDmAeL >= num)
		{
			_0024FDmAeL = 0;
		}
		int num4;
		if (num >= 2 && (bool)header)
		{
			int num2 = _0024MMSHLM();
			int num3 = (int)(num2 & 0x80000000L);
			bool flag3 = num3 == 0;
			object obj16 = !flag3;
			num4 = num2;
			if (obj16 == null)
			{
				bool flag4 = (byte)(~(_0024caVwFT ? 1u : 0u)) != 0;
				object obj17 = !flag4;
				num4 = num2;
				if (obj17 == null)
				{
					object obj18 = _0024FDmAeL + 1;
					int num5 = obj18 / num;
					object obj19 = num5 * num;
					int num6 = obj18 - obj19;
					bool[] array = _0024jhxczs;
					_0024FDmAeL = num6;
					object obj20 = 0;
					while ((nint)obj20 < array.Length)
					{
						bool flag5 = (nint)obj20 < array.Length;
						object obj21 = !flag5;
						if (obj21 == null)
						{
							object obj22 = (object)array + obj20;
							obj20++;
							_ = 0;
							array = _0024jhxczs;
							bool flag6 = _0024jhxczs == null;
							object obj23 = !flag6;
							if (obj23 != null)
							{
								continue;
							}
							goto IL_120f;
						}
						goto IL_1232;
					}
					_0024kzXMNz(num2);
					num4 = num2;
				}
			}
		}
		else
		{
			num4 = -1;
		}
		int num7 = ~num4;
		int num8 = num7 >> 31;
		_0024caVwFT = (byte)num8 != 0;
		bool flag7 = header;
		bool flag8 = !flag7;
		int num9 = 0;
		TextMeshPro textMeshPro;
		if (!flag8)
		{
			if (_0024FDmAeL == _0024JbJehw)
			{
				bool flag9 = num == _0024HIItED;
				num9 = 0;
				if (flag9)
				{
					goto IL_134e;
				}
			}
			textMeshPro = header;
			_0024JbJehw = _0024FDmAeL;
			_0024HIItED = num;
			object obj41;
			string text4;
			if (num != 0)
			{
				if (num != 1)
				{
					// not recovered: Unmanaged memory load: [3CD4B68]
					object obj24 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD9C20]
					object obj25 = 0;
					string[] array2 = default;
					object obj26 = array2 + 32;
					obj26 = obj25;
					// not recovered: Method not found @1833880
					int num10 = _0024FDmAeL + 1;
					string text = num9.ToString();
					object obj27 = array2 + 40;
					obj27 = text;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v1073 @ X24_v15-10]
					bool flag10 = (nint)0 < (nint)2;
					object obj28 = !flag10;
					// not recovered: Unmanaged memory load: [v1073 @ X24_v15-10]
					object obj29 = -2;
					bool flag11 = obj29 == null;
					object obj30 = ~obj28;
					object obj31 = obj30 | flag11;
					if (obj31 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4BC8]
						object obj32 = 0;
						object obj33 = array2 + 48;
						obj33 = obj32;
						// not recovered: Method not found @1833880
						int num11 = default;
						string text2 = num11.ToString();
						object obj34 = array2 + 56;
						obj34 = text2;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v255 @ X24_v19-20]
						bool flag12 = (nint)0 < (nint)4;
						object obj35 = !flag12;
						// not recovered: Unmanaged memory load: [v255 @ X24_v19-20]
						object obj36 = -4;
						bool flag13 = obj36 == null;
						object obj37 = ~obj35;
						object obj38 = obj37 | flag13;
						if (obj38 == null)
						{
							// not recovered: Unmanaged memory load: [3CD9C10]
							object obj39 = 0;
							object obj40 = array2 + 64;
							obj40 = obj39;
							// not recovered: Method not found @1833880
							string text3 = string.Concat(array2);
							num9 = num10;
							text4 = text3;
							goto IL_06ce;
						}
					}
					goto IL_1232;
				}
				// not recovered: Unmanaged memory load: [3CD9C28]
				obj41 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD9C18]
				obj41 = 0;
			}
			text4 = (string)obj41;
			bool flag14 = (object)header == null;
			object obj42 = !flag14;
			num9 = 0;
			if (obj42 != null)
			{
				goto IL_06ce;
			}
			goto IL_120f;
		}
		goto IL_134e;
		IL_134e:
		Row[] array3 = rows;
		// not recovered: Unmanaged memory load: [3CD4E98]
		object obj43 = 0;
		object obj44 = 0;
		Vector3 vector = default;
		RemotePlayer remotePlayer = default;
		double num27 = default;
		Vector3 vector5 = default;
		UnityEngine.Object obj74 = default;
		string text8 = default;
		string text9 = default;
		object obj73;
		while (true)
		{
			if ((nint)obj44 >= array3.Length)
			{
				return;
			}
			bool flag15 = (nint)obj44 < array3.Length;
			object obj45 = !flag15;
			if (obj45 != null)
			{
				break;
			}
			object obj46 = _0024FDmAeL * array3.Length;
			object obj47 = obj44 + obj46;
			object obj48 = (object)array3 + obj44;
			// not recovered: Unmanaged memory load: [v610 @ X8_v13+20]
			object obj49 = 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj47) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14))
			{
				bool flag16 = obj15 == null;
				object obj50 = !flag16;
				if (obj50 != null)
				{
					goto IL_120f;
				}
				object obj51 = obj7;
				// not recovered: Unmanaged memory load: [v1140 @ X8_v67+126]
				object obj52 = 0;
				// not recovered: Unmanaged memory load: [v1140 @ X8_v67+126]
				if ((nint)0 == 0)
				{
					goto IL_0852;
				}
				// not recovered: Unmanaged memory load: [v1140 @ X8_v67+90]
				object obj53 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1205 @ X10_v18-8]
					if (0 == (nint)obj43)
					{
						break;
					}
					obj52--;
					obj53 += 16;
					if ((nint)obj52 != 1)
					{
						continue;
					}
					goto IL_0852;
				}
				object obj54 = obj51 + obj53;
				object obj55 = obj54 + 304;
				goto IL_13bd;
			}
			bool flag17 = false;
			goto IL_088f;
			IL_15d8:
			double num13;
			double num12 = (double)vector + num13;
			object obj56 = vector & 1;
			bool flag18 = obj56 == null;
			object obj57 = !flag18;
			if (obj57 != null)
			{
				vector = (Vector3)num12;
			}
			goto IL_1637;
			IL_154e:
			bool[] array4 = _0024jhxczs;
			bool flag19 = (nint)obj44 < array4.Length;
			object obj58 = !flag19;
			if (obj58 != null)
			{
				break;
			}
			object obj59 = (object)array4 + obj44;
			// not recovered: Unmanaged memory load: [v1630 @ X8_v55+20]
			double num15;
			int[] array6;
			if ((nint)0 != 0)
			{
				int[] array5 = _0024qSVYzK;
				bool flag20 = (nint)obj44 < array5.Length;
				object obj60 = !flag20;
				if (obj60 != null)
				{
					break;
				}
				object obj61 = (object)array5 + obj44;
				double num14 = num15;
				// not recovered: Unmanaged memory load: [v1673 @ X9_v31+20]
				bool flag21 = num14 == 0.0;
				array6 = array5;
				if (flag21)
				{
					goto IL_0df6;
				}
			}
			int num16;
			_0024kzXMNz(num16);
			array6 = _0024qSVYzK;
			goto IL_0df6;
			IL_14c7:
			double num18;
			double num17 = num15 + num18;
			object obj62 = num15 & 1;
			bool flag22 = obj62 == null;
			obj57 = !flag22;
			if (obj57 != null)
			{
				num15 = num17;
			}
			goto IL_154e;
			IL_13f1:
			array3 = rows;
			obj44++;
			bool flag23 = rows == null;
			object obj63 = !flag23;
			if (obj63 != null)
			{
				continue;
			}
			goto IL_120f;
			IL_09bc:
			// not recovered: Method not found @186D9C8
			goto IL_1458;
			IL_1458:
			// not recovered: Unmanaged memory load: [v1317 @ X0_v20+8]
			object obj64 = 0;
			// not recovered: Indirect call: [v1317 @ X0_v20] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+28]
			num16 = _0024fnshYb((Transform)0);
			int num19 = (int)(num16 & 0x80000000L);
			bool flag24 = num19 == 0;
			object obj65 = !flag24;
			if (obj65 == null)
			{
				Transform[] array7 = pressers;
				bool flag25 = num16 < array7.Length;
				object obj66 = !flag25;
				if (obj66 != null)
				{
					break;
				}
				object obj67 = array7 + num16;
				// not recovered: Unmanaged memory load: [v614 @ X8_v46+20]
				Vector3 vector2 = GorillaBodyRig._0024MDzDwd(num16, (Transform)0);
				// not recovered: Unmanaged memory load: [v229 @ X29_v2+28]
				Vector3 vector3 = ((Transform)0).InverseTransformPoint(vector);
				double num20 = (double)trackLength * -0.5;
				double num21 = (double)trackLength * 0.5;
				bool flag26 = num20 == num21;
				double num22 = 0.0;
				if (!flag26)
				{
					double num23 = (double)vector - num20;
					num20 = num21 - num20;
					double num24 = num23 / num20;
					bool flag27 = num24 < 0.0;
					num22 = 0.0;
					if (!flag27)
					{
						bool flag28 = !(num24 > 1.0);
						num22 = num24;
						if (!flag28)
						{
							num22 = 1.0;
						}
					}
				}
				double num25 = num22 * (double)maxVolume;
				remotePlayer.Volume = (float)num25;
				network._0024PBYOBn(remotePlayer);
				double num26 = (double)remotePlayer.Volume * 10.0;
				// not recovered: Method not found @3AE3D50
				if (num26 < 0.0)
				{
					if (num26 == -0.5)
					{
						num15 = num27;
						num18 = -1.0;
						goto IL_14c7;
					}
					num15 = num26 + -0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
				}
				else
				{
					if (num26 == 0.5)
					{
						num15 = num27;
						num18 = 1.0;
						goto IL_14c7;
					}
					num15 = num26 + 0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
				}
				goto IL_154e;
			}
			bool[] array8 = _0024jhxczs;
			bool flag29 = (nint)obj44 < array8.Length;
			object obj68 = !flag29;
			if (obj68 != null)
			{
				break;
			}
			object obj69 = (object)array8 + obj44;
			_ = 0;
			bool flag30 = (object)remotePlayer == null;
			object obj70 = !flag30;
			if (obj70 == null)
			{
				goto IL_120f;
			}
			goto IL_150c;
			IL_1637:
			string text5 = num9.ToString();
			// not recovered: Unmanaged memory load: [3CD4BC0]
			object obj71 = 0;
			string text6 = text5 + (string)obj71;
			Vector3 vector4 = vector5;
			string text7 = text6;
			object obj72 = 0;
			goto IL_161d;
			IL_0852:
			// not recovered: Method not found @186D9C8
			goto IL_13bd;
			IL_13bd:
			// not recovered: Unmanaged memory load: [v1223 @ X0_v73+8]
			obj73 = 0;
			// not recovered: Indirect call: [v1223 @ X0_v73] (should have been resolved before IL gen)
			bool flag31 = obj74;
			flag17 = flag31;
			goto IL_088f;
			IL_150c:
			double num28 = (double)remotePlayer.Volume / (double)maxVolume;
			bool flag32 = num28 < 0.0;
			double num29 = 0.0;
			if (!flag32)
			{
				bool flag33 = num28 > 1.0;
				num29 = 1.0;
				if (!flag33)
				{
					num29 = num28;
				}
			}
			double num30 = (double)trackLength * 0.5;
			double num31 = (double)trackLength * -0.5;
			double num32 = num30 - num31;
			double num33 = num32 * num29;
			double num34 = num31 + num33;
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+30]
			Vector3 localPosition = ((Transform)0).localPosition;
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+30]
			((Transform)0).localPosition = (Vector3)num34;
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+18]
			object obj75 = 0;
			object obj76 = obj75;
			// not recovered: Indirect call: [v621 @ X8_v22+520] (should have been resolved before IL gen)
			bool flag34 = text8 != remotePlayer.DisplayName;
			bool flag35 = !flag34;
			obj72 = 0;
			string displayName = remotePlayer.DisplayName;
			if (!flag35)
			{
				// not recovered: Unmanaged memory load: [v229 @ X29_v2+18]
				object obj77 = 0;
				object obj78 = obj77;
				// not recovered: Unmanaged memory load: [v1461 @ X8_v42+538]
				obj72 = 0;
				// not recovered: Indirect call: [v1461 @ X8_v42+530] (should have been resolved before IL gen)
				displayName = remotePlayer.DisplayName;
			}
			float volume = remotePlayer.Volume;
			// not recovered: Unmanaged memory load: [A1DFD4]
			bool flag36 = volume < 0f;
			object obj79 = !flag36;
			float num35 = remotePlayer.Volume;
			// not recovered: Unmanaged memory load: [A1DFD4]
			float num36 = num35 - 0f;
			bool flag37 = num36 == 0f;
			object obj80 = ~obj79;
			object obj81 = obj80 | flag37;
			if (obj81 == null)
			{
				double num26 = (double)remotePlayer.Volume * 1120403456.0;
				// not recovered: Method not found @3AE3D50
				if (num26 < 0.0)
				{
					if (num26 == -0.5)
					{
						vector = vector5;
						num13 = -1.0;
						goto IL_15d8;
					}
					double num37 = num26 + -0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					vector = (Vector3)num37;
					num12 = 0.0;
				}
				else
				{
					if (num26 == 0.5)
					{
						vector = vector5;
						num13 = 1.0;
						goto IL_15d8;
					}
					double num38 = num26 + 0.5;
					// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					vector = (Vector3)num38;
					num12 = 0.0;
				}
				goto IL_1637;
			}
			// not recovered: Unmanaged memory load: [3CD9C30]
			object obj82 = 0;
			text7 = (string)obj82;
			vector4 = (Vector3)num27;
			vector = (Vector3)num34;
			num12 = 0.0;
			goto IL_161d;
			IL_088f:
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+10]
			bool activeSelf = ((GameObject)0).activeSelf;
			if (flag17 != activeSelf)
			{
				// not recovered: Unmanaged memory load: [v229 @ X29_v2+10]
				((GameObject)0).SetActive(flag17);
				obj73 = 0;
			}
			if (!flag17)
			{
				goto IL_13f1;
			}
			bool flag38 = obj15 == null;
			object obj83 = !flag38;
			if (obj83 != null)
			{
				goto IL_120f;
			}
			object obj84 = obj7;
			// not recovered: Unmanaged memory load: [v1254 @ X8_v18+126]
			object obj85 = 0;
			// not recovered: Unmanaged memory load: [v1254 @ X8_v18+126]
			if ((nint)0 == 0)
			{
				goto IL_09bc;
			}
			// not recovered: Unmanaged memory load: [v1254 @ X8_v18+90]
			object obj86 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1300 @ X10_v12-8]
				if (0 == (nint)obj43)
				{
					break;
				}
				obj85--;
				obj86 += 16;
				if ((nint)obj85 != 1)
				{
					continue;
				}
				goto IL_09bc;
			}
			object obj87 = obj84 + obj86;
			object obj88 = obj87 + 304;
			goto IL_1458;
			IL_161d:
			// not recovered: Unmanaged memory load: [v229 @ X29_v2+20]
			object obj89 = 0;
			object obj90 = obj89;
			// not recovered: Indirect call: [v622 @ X8_v25+520] (should have been resolved before IL gen)
			bool flag39 = text9 != text7;
			bool flag40 = !flag39;
			num27 = (double)vector4;
			obj73 = 0;
			if (!flag40)
			{
				// not recovered: Unmanaged memory load: [v229 @ X29_v2+20]
				object obj91 = 0;
				object obj92 = obj91;
				// not recovered: Unmanaged memory load: [v1251 @ X8_v26+538]
				obj73 = 0;
				// not recovered: Indirect call: [v1251 @ X8_v26+530] (should have been resolved before IL gen)
				num27 = (double)vector4;
			}
			goto IL_13f1;
			IL_0df6:
			bool flag41 = (nint)obj44 < array6.Length;
			object obj93 = !flag41;
			if (obj93 != null)
			{
				break;
			}
			object obj94 = (object)array6 + obj44;
			bool[] array9 = _0024jhxczs;
			bool flag42 = (nint)obj44 < array9.Length;
			object obj95 = !flag42;
			if (obj95 != null)
			{
				break;
			}
			object obj96 = (object)array9 + obj44;
			_ = 1;
			obj64 = 0;
			goto IL_150c;
		}
		goto IL_1232;
		IL_0164:
		// not recovered: Method not found @186D9C8
		obj73 = 0;
		goto IL_127b;
		IL_120f:
		throw new NullReferenceException();
		IL_06ce:
		nint num39 = (nint)textMeshPro;
		// not recovered: Unmanaged memory load: [v1008 @ X8_v74 (Il2CppClass<TMPro.TextMeshPro>)+538]
		obj73 = 0;
		// not recovered: Indirect call: [v1008 @ X8_v74 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		goto IL_134e;
		IL_1232:
		throw new IndexOutOfRangeException();
		IL_127b:
		// not recovered: Indirect call: [v919 @ X0_v113] (should have been resolved before IL gen)
		object obj97 = default;
		if (obj97 != null)
		{
			Row[] array10 = rows;
			object obj98 = obj97 + array10.Length;
			object obj99 = obj98 - 1;
			num = obj99 / array10.Length;
			obj15 = 0;
			obj14 = obj97;
		}
		else
		{
			num = 0;
			obj15 = 0;
			obj14 = obj97;
		}
		goto IL_12b9;
	}

	[Token(Token = "0x600047D")]
	[Address(RVA = "0x1AABFE8", Offset = "0x1AA7FE8", Length = "0x1F4")]
	private int _0024MMSHLM()
	{
		int num;
		if (pressers != null)
		{
			RectTransform rectTransform = header.rectTransform;
			Transform[] array = pressers;
			object obj = 0;
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [A1D968]
			Vector3 vector = (Vector3)0;
			num = 0;
			object obj9 = default;
			object obj14 = default;
			object obj16 = default;
			while (num < array.Length)
			{
				bool flag = num < array.Length;
				object obj3 = !flag;
				if (obj3 == null)
				{
					object obj4 = array + num;
					bool flag2 = obj == null;
					object obj5 = !flag2;
					if (obj5 == null)
					{
						obj = 1;
					}
					// not recovered: Unmanaged memory load: [v381 @ X8_v10+20]
					bool flag3 = (UnityEngine.Object)0;
					bool flag4 = !flag3;
					Vector3 vector2 = vector;
					if (!flag4)
					{
						Transform[] array2 = pressers;
						bool flag5 = num < array2.Length;
						object obj6 = !flag5;
						if (obj6 != null)
						{
							goto IL_039c;
						}
						object obj7 = array2 + num;
						int _ = num;
						// not recovered: Unmanaged memory load: [v237 @ X8_v15+20]
						Vector3 vector3 = GorillaBodyRig._0024MDzDwd(_, (Transform)0);
						Vector3 vector4 = rectTransform.InverseTransformPoint(vector);
						Rect rect = rectTransform.rect;
						bool flag6 = obj2 == null;
						object obj8 = !flag6;
						if (obj8 == null)
						{
							obj2 = 1;
						}
						bool flag7 = vector < vector;
						vector2 = vector;
						if (!flag7)
						{
							vector2 = vector + obj9;
							bool flag8 = vector < vector2;
							object obj10 = !flag8;
							object obj11 = vector - vector2;
							bool flag9 = obj11 == null;
							object obj12 = !flag9;
							object obj13 = obj10 & obj12;
							if (obj13 == null)
							{
								// not recovered: Unmanaged memory load: [A1D968]
								vector2 = (Vector3)(obj14 + 0);
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector2))
								{
									object obj15 = obj14 + obj16;
									// not recovered: Unmanaged memory load: [A1DE4C]
									vector2 = (Vector3)(obj15 + 0);
									bool flag10 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector2);
									object obj17 = !flag10;
									object obj18 = obj14 - vector2;
									bool flag11 = obj18 == null;
									object obj19 = !flag11;
									object obj20 = obj17 & obj19;
									if (obj20 == null)
									{
										// not recovered: Unmanaged memory load: [A1DE4C]
										bool flag12 = (nint)obj9 < 0;
										object obj21 = !flag12;
										// not recovered: Unmanaged memory load: [A1DE4C]
										object obj22 = obj9 - 0;
										bool flag13 = obj22 == null;
										object obj23 = !flag13;
										object obj24 = obj21 & obj23;
										if (obj24 == null)
										{
											vector2 = (Vector3)(0f - pressDepth);
											if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector2))
											{
												goto IL_0428;
											}
										}
									}
								}
							}
						}
					}
					array = pressers;
					num++;
					bool flag14 = pressers == null;
					object obj25 = !flag14;
					vector = vector2;
					if (obj25 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				goto IL_039c;
				IL_039c:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (int)ex;
			}
		}
		num = -1;
		goto IL_0428;
		IL_0428:
		return num;
	}

	[Token(Token = "0x600047E")]
	[Address(RVA = "0x1AAC238", Offset = "0x1AA8238", Length = "0x164")]
	private int _0024fnshYb(Transform _1)
	{
		Transform[] array = pressers;
		int num;
		if (pressers != null)
		{
			object obj = 0;
			num = 0;
			Vector3 vector3 = default;
			object obj10 = default;
			object obj15 = default;
			while (num < array.Length)
			{
				bool flag = num < array.Length;
				object obj2 = !flag;
				if (obj2 == null)
				{
					object obj3 = array + num;
					bool flag2 = obj == null;
					object obj4 = !flag2;
					if (obj4 == null)
					{
						obj = 1;
					}
					// not recovered: Unmanaged memory load: [v271 @ X8_v8+20]
					if ((bool)(UnityEngine.Object)0)
					{
						Transform[] array2 = pressers;
						bool flag3 = num < array2.Length;
						object obj5 = !flag3;
						if (obj5 != null)
						{
							goto IL_0307;
						}
						object obj6 = array2 + num;
						int _2 = num;
						// not recovered: Unmanaged memory load: [v206 @ X8_v14+20]
						Vector3 vector = GorillaBodyRig._0024MDzDwd(_2, (Transform)0);
						Vector3 vector2 = _1.InverseTransformPoint(vector3);
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						double num2 = (double)trackLength * 0.5;
						double num3 = num2;
						// not recovered: Unmanaged memory load: [A1DE44]
						double num4 = num3 + 0.0;
						bool flag4 = vector3 < (object)num4;
						object obj7 = !flag4;
						double num5 = (double)vector3 - num4;
						bool flag5 = num5 == 0.0;
						object obj8 = !flag5;
						object obj9 = obj7 & obj8;
						if (obj9 == null)
						{
							// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
							vector3 = (Vector3)((double)pressHeight * 0.5);
							bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector3);
							object obj11 = !flag6;
							object obj12 = obj10 - vector3;
							bool flag7 = obj12 == null;
							object obj13 = !flag7;
							object obj14 = obj11 & obj13;
							if (obj14 == null)
							{
								// not recovered: Unmanaged memory load: [A1DE4C]
								bool flag8 = (nint)obj15 < 0;
								object obj16 = !flag8;
								// not recovered: Unmanaged memory load: [A1DE4C]
								object obj17 = obj15 - 0;
								bool flag9 = obj17 == null;
								object obj18 = !flag9;
								object obj19 = obj16 & obj18;
								if (obj19 == null)
								{
									vector3 = (Vector3)(0f - pressDepth);
									if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15) >= System.Runtime.CompilerServices.Unsafe.As<Vector3, UIntPtr>(ref vector3))
									{
										goto IL_0370;
									}
								}
							}
						}
					}
					array = pressers;
					num++;
					bool flag10 = pressers == null;
					object obj20 = !flag10;
					if (obj20 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				goto IL_0307;
				IL_0307:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				return (int)ex;
			}
		}
		num = -1;
		goto IL_0370;
		IL_0370:
		return num;
	}

	[Token(Token = "0x600047F")]
	[Address(RVA = "0x1AAC1DC", Offset = "0x1AA81DC", Length = "0x5C")]
	private void _0024kzXMNz(int _1)
	{
		bool flag = _1 == 0;
		object obj = !flag;
		object obj2 = ~obj;
		XRNode node = ((obj2 != null) ? XRNode.LeftHand : XRNode.RightHand);
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
		InputDevice inputDevice = default;
		if (inputDevice.isValid)
		{
			float amplitude = hapticStrength;
			// not recovered: Unmanaged memory load: [A1DE4C]
			bool flag2 = inputDevice.SendHapticImpulse(0u, amplitude, 0f);
		}
	}

	[Token(Token = "0x6000480")]
	[Address(RVA = "0x1AAC448", Offset = "0x1AA8448", Length = "0x28")]
	public PlayerBoard()
	{
		// not recovered: Unmanaged memory load: [A1F250]
		trackLength = 0f;
		hapticStrength = 0.15f;
		_0024JbJehw = -1;
		base._002Ector();
	}
}
