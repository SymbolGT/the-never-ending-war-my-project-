using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Deloadify;
using Epic.OnlineServices;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Reports;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x20000C2")]
public static class _0024lPEDlQ
{
	[Serializable]
	[Token(Token = "0x20000C3")]
	public class Report
	{
		[Token(Token = "0x400072C")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x400072D")]
		[FieldOffset(Offset = "0x18")]
		public string target;

		[Token(Token = "0x400072E")]
		[FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x400072F")]
		[FieldOffset(Offset = "0x28")]
		public int reason;

		[Token(Token = "0x4000730")]
		[FieldOffset(Offset = "0x30")]
		public long time;

		[Token(Token = "0x4000731")]
		[FieldOffset(Offset = "0x38")]
		public string room;

		[Token(Token = "0x4000732")]
		[FieldOffset(Offset = "0x40")]
		public string by;

		[Token(Token = "0x4000733")]
		[FieldOffset(Offset = "0x48")]
		public bool auto;

		[Token(Token = "0x4000734")]
		[FieldOffset(Offset = "0x50")]
		public string version;

		[Token(Token = "0x4000735")]
		[FieldOffset(Offset = "0x58")]
		public bool proof;

		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x1AC4554", Offset = "0x1AC0554", Length = "0x58")]
		public Report()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 80;
			obj2 = obj;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000C4")]
	public class Case
	{
		[Token(Token = "0x4000736")]
		[FieldOffset(Offset = "0x10")]
		public string target;

		[Token(Token = "0x4000737")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000738")]
		[FieldOffset(Offset = "0x20")]
		public int[] counts;

		[Token(Token = "0x4000739")]
		[FieldOffset(Offset = "0x28")]
		public long last;

		[Token(Token = "0x400073A")]
		[FieldOffset(Offset = "0x30")]
		public string room;

		[Token(Token = "0x400073B")]
		[FieldOffset(Offset = "0x38")]
		public string version;

		[Token(Token = "0x400073C")]
		[FieldOffset(Offset = "0x40")]
		public long stamp;

		[Token(Token = "0x400073D")]
		[FieldOffset(Offset = "0x48")]
		public List<string> from;

		[Token(Token = "0x400073E")]
		[FieldOffset(Offset = "0x50")]
		public List<string> who;

		[Token(Token = "0x400073F")]
		[FieldOffset(Offset = "0x58")]
		public List<string> hands;

		[Token(Token = "0x4000740")]
		[FieldOffset(Offset = "0x60")]
		public List<string> tags;

		[Token(Token = "0x4000741")]
		[FieldOffset(Offset = "0x68")]
		public List<string> checks;

		[Token(Token = "0x4000742")]
		[FieldOffset(Offset = "0x70")]
		public List<string> rooms;

		[Token(Token = "0x4000743")]
		[FieldOffset(Offset = "0x78")]
		public List<string> proofs;

		[Token(Token = "0x170000CB")]
		public unsafe bool Proven
		{
			[Token(Token = "0x60005A2")]
			[Address(RVA = "0x1AC71C4", Offset = "0x1AC31C4", Length = "0x160")]
			get
			{
				List<string> list = checks;
				bool flag = checks == null;
				int num = 66646016;
				List<System.__Canon>.Enumerator enumerator2 = default;
				object obj4 = default;
				object obj5 = default;
				NullReferenceException ex = default;
				NullReferenceException ex2;
				nint num2 = default;
				if (!flag)
				{
					bool flag2 = proofs == null;
					num = 66646016;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [3CD4DB0]
						object obj = 0;
						num = list._size;
						List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)proofs).GetEnumerator();
						while (enumerator2.MoveNext())
						{
							if (checks != null)
							{
								bool flag3 = ((List<System.__Canon>)(object)checks).Contains((System.__Canon)null);
								object obj2 = !flag3;
								object obj3 = 1 & obj2;
								num += obj3;
								continue;
							}
							goto IL_01a5;
						}
						// not recovered: Method not found @277284C
						obj4 = 0;
						obj5 = 0;
						ex = (NullReferenceException)(&enumerator2);
						num2 = unchecked((nint)null);
						ex2 = (NullReferenceException)(&enumerator2);
						goto IL_00ef;
					}
				}
				goto IL_01d3;
				IL_01a5:
				NullReferenceException ex3 = new NullReferenceException();
				obj4 = 0;
				obj5 = 0;
				ex = (NullReferenceException)(&enumerator2);
				num2 = unchecked((nint)null);
				goto IL_01d3;
				IL_01d3:
				ex2 = new NullReferenceException();
				goto IL_01e1;
				IL_01e1:
				// not recovered: Method not found @186C100
				object obj6;
				OutOfMemoryException ex4;
				if (num2 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj4 = 1;
					obj6 = obj5;
				}
				else
				{
					bool flag4 = num2 != 1;
					OutOfMemoryException ex5 = default;
					ex4 = ex5;
					if (flag4)
					{
						goto IL_0345;
					}
					// not recovered: Method not found @3AE3D70
					object obj7 = default;
					obj6 = obj7;
					// not recovered: Method not found @3AE3D80
					obj5 = obj7;
				}
				// not recovered: Method not found @277284C
				bool flag5 = obj6 == null;
				num2 = unchecked((nint)null);
				ex2 = ex;
				if (flag5)
				{
					goto IL_00ef;
				}
				OutOfMemoryException ex6 = new OutOfMemoryException();
				num2 = unchecked((nint)null);
				ex4 = ex6;
				goto IL_0345;
				IL_00ef:
				bool flag6 = obj4 == null;
				object obj8 = !flag6;
				if (obj8 == null)
				{
					object obj9 = num - 1;
					bool flag7 = (nint)obj9 < 0;
					bool flag8 = obj9 == null;
					int num3 = num ^ 1;
					int num4 = num ^ obj9;
					int num5 = num3 & num4;
					bool flag9 = num5 < 0;
					bool flag10 = flag7 == flag9;
					object obj10 = !flag8;
					return (byte)((flag10 & obj10) ? 1 : 0) != 0;
				}
				goto IL_01e1;
				IL_0345:
				// not recovered: Method not found @15D4A5C
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result = default;
				return result;
			}
		}

		[Token(Token = "0x170000CC")]
		public int People
		{
			[Token(Token = "0x60005A3")]
			[Address(RVA = "0x1AC70D8", Offset = "0x1AC30D8", Length = "0xEC")]
			get
			{
				List<string> list = who;
				bool flag = who == null;
				IntPtr intPtr = default;
				int num = (int)(nint)intPtr;
				int num2 = 66646016;
				if (flag)
				{
					goto IL_01f5;
				}
				// not recovered: Unmanaged memory load: [3CD7F08]
				object obj = 0;
				object obj3 = default;
				object obj2 = obj3;
				int num3 = (int)(nint)intPtr;
				int num4 = 0;
				int num5 = 0;
				while (true)
				{
					bool flag2 = num4 >= list._size;
					obj3 = obj2;
					num = num3;
					int num6 = num4;
					num2 = num5;
					if (flag2)
					{
						break;
					}
					bool flag3 = hands == null;
					obj3 = obj2;
					num = num3;
					num6 = num4;
					num2 = num5;
					object obj4;
					string text;
					if (!flag3)
					{
						System.__Canon _Canon = ((List<System.__Canon>)(object)hands)[num4];
						bool flag4 = _Canon == null;
						obj3 = 0;
						num = num4;
						num6 = num4;
						num2 = num5;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v117 @ X0_v8 (System.__Canon)+10]
							bool flag5 = (nint)0 == 0;
							obj4 = 0;
							text = (string)num4;
							if (flag5)
							{
								goto IL_01d2;
							}
							bool flag6 = hands == null;
							obj3 = 0;
							num = num4;
							num6 = num4;
							num2 = num5;
							if (!flag6)
							{
								obj3 = obj;
								int num7 = ((List<System.__Canon>)(object)hands).IndexOf(_Canon);
								bool flag7 = num4 != num7;
								num = (int)_Canon;
								if (!flag7)
								{
									bool flag8 = _0024zCGjMh((string)(object)_Canon);
									bool flag9 = !flag8;
									object obj5 = !flag9;
									obj4 = obj;
									text = (string)(object)_Canon;
									num = (int)_Canon;
									if (obj5 == null)
									{
										goto IL_01d2;
									}
								}
								goto IL_02b6;
							}
						}
					}
					goto IL_01f5;
					IL_01d2:
					num5++;
					obj3 = obj4;
					num = (int)text;
					goto IL_02b6;
					IL_02b6:
					list = who;
					num6 = num4 + 1;
					bool flag10 = who == null;
					object obj6 = !flag10;
					num2 = num5;
					obj2 = obj3;
					num3 = num;
					num4 = num6;
					if (obj6 != null)
					{
						continue;
					}
					goto IL_01f5;
				}
				goto IL_0203;
				IL_0203:
				if (num2 <= 0)
				{
					List<string> list2 = checks;
					if (checks == null)
					{
						goto IL_01f5;
					}
					if (list2._size < 1)
					{
						num2 = 1;
					}
				}
				return num2;
				IL_01f5:
				NullReferenceException ex = new NullReferenceException();
				goto IL_0203;
			}
		}

		[Token(Token = "0x170000CD")]
		public bool Solid
		{
			[Token(Token = "0x60005A5")]
			[Address(RVA = "0x1AC8670", Offset = "0x1AC4670", Length = "0x54")]
			get
			{
				int num = People;
				if (num > 2)
				{
					return true;
				}
				int num2 = People;
				if (num2 < 2)
				{
					return false;
				}
				List<string> list = rooms;
				if (rooms != null)
				{
					object obj = list._size - 1;
					bool flag = (nint)obj < 0;
					bool flag2 = obj == null;
					int num3 = list._size ^ 1;
					int num4 = list._size ^ obj;
					int num5 = num3 & num4;
					bool flag3 = num5 < 0;
					bool flag4 = flag == flag3;
					object obj2 = !flag2;
					return (byte)((flag4 & obj2) ? 1 : 0) != 0;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}

		[Token(Token = "0x170000CE")]
		public int Reason
		{
			[Token(Token = "0x60005A6")]
			[Address(RVA = "0x1AC40B4", Offset = "0x1AC00B4", Length = "0xB0")]
			get
			{
				List<string> list = who;
				int num;
				if (who != null)
				{
					if (list._size == 0)
					{
						List<string> list2 = checks;
						if (checks == null)
						{
							goto IL_033c;
						}
						if (list2._size > 0)
						{
							num = 3;
							goto IL_039b;
						}
					}
					int[] array = counts;
					if (counts != null)
					{
						bool flag = array.Length < 1;
						object obj = !flag;
						object obj2 = array.Length - 1;
						bool flag2 = (nint)obj2 < 0;
						bool flag3 = obj2 == null;
						object obj3 = array.Length ^ 1;
						object obj4 = array.Length ^ obj2;
						object obj5 = obj3 & obj4;
						bool flag4 = (nint)obj5 < 0;
						bool flag5 = flag2 == flag4;
						object obj6 = !flag3;
						object obj7 = flag5 & obj6;
						object obj8 = ~obj7;
						object obj9 = ((obj8 != null) ? ((object)1) : ((object)array.Length));
						object obj10 = !flag3;
						object obj11 = obj & obj10;
						object obj12 = ~obj11;
						object obj13 = ((obj12 != null) ? ((object)1) : ((object)array.Length));
						if (array.Length < 2)
						{
							num = 0;
							goto IL_039b;
						}
						object obj14 = obj9 - 1;
						object obj15 = counts + 36;
						object obj16 = obj13 - 1;
						int num2 = 0;
						num = 0;
						while ((nint)obj16 != num2)
						{
							bool flag6 = num < array.Length;
							object obj17 = !flag6;
							if (obj17 != null)
							{
								break;
							}
							object obj18 = counts + num;
							num2++;
							// not recovered: Unmanaged memory load: [v14 @ X12_v3+v17 @ X10_v4 (System.Int32)*4]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v229 @ X14_v4+20]
							bool flag7;
							bool flag8;
							if (num3 >= 0)
							{
								// not recovered: Unmanaged memory load: [v14 @ X12_v3+v17 @ X10_v4 (System.Int32)*4]
								object obj19 = -1;
								flag7 = (nint)obj19 < 0;
								// not recovered: Unmanaged memory load: [v14 @ X12_v3+v17 @ X10_v4 (System.Int32)*4]
								object obj20 = (nint)0 ^ (nint)1;
								// not recovered: Unmanaged memory load: [v14 @ X12_v3+v17 @ X10_v4 (System.Int32)*4]
								object obj21 = 0 ^ obj19;
								object obj22 = obj20 & obj21;
								flag8 = (nint)obj22 < 0;
							}
							else
							{
								flag8 = false;
								flag7 = true;
							}
							bool flag9 = flag7 == flag8;
							object obj23 = !flag9;
							object obj24 = ~obj23;
							if (obj24 != null)
							{
								num = num2;
							}
							if ((nint)obj14 != num2)
							{
								continue;
							}
							goto IL_039b;
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
					}
				}
				goto IL_033c;
				IL_033c:
				NullReferenceException ex2 = new NullReferenceException();
				return (int)ex2;
				IL_039b:
				return num;
			}
		}

		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x1AC85E4", Offset = "0x1AC45E4", Length = "0x8C")]
		public bool _0024zCGjMh(string _1)
		{
			if (who != null)
			{
				int num = ((List<System.__Canon>)(object)who).IndexOf((System.__Canon)(object)_1);
				int num2 = (int)(num & 0x80000000L);
				bool flag = num2 == 0;
				object obj = !flag;
				if (obj != null)
				{
					return false;
				}
				if (hands != null)
				{
					System.__Canon _Canon = ((List<System.__Canon>)(object)hands)[num];
					if (_Canon != null)
					{
						// not recovered: Unmanaged memory load: [v50 @ X0_v9 (System.__Canon)+10]
						return (nint)0 == 0;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x1AC6F1C", Offset = "0x1AC2F1C", Length = "0x1BC")]
		public Case()
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj3 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj4 = this + 32;
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @1833880
			object obj6 = this + 56;
			obj6 = obj2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list = new List<System.__Canon>();
			object obj7 = this + 72;
			obj7 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj8 = this + 80;
			obj8 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj9 = this + 88;
			obj9 = list3;
			// not recovered: Method not found @1833880
			List<System.__Canon> list4 = new List<System.__Canon>();
			object obj10 = this + 96;
			obj10 = list4;
			// not recovered: Method not found @1833880
			List<System.__Canon> list5 = new List<System.__Canon>();
			object obj11 = this + 104;
			obj11 = list5;
			// not recovered: Method not found @1833880
			List<System.__Canon> list6 = new List<System.__Canon>();
			object obj12 = this + 112;
			obj12 = list6;
			// not recovered: Method not found @1833880
			List<System.__Canon> list7 = new List<System.__Canon>();
			object obj13 = this + 120;
			obj13 = list7;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000C5")]
	private class Sent
	{
		[Token(Token = "0x4000744")]
		[FieldOffset(Offset = "0x10")]
		public List<Report> list;

		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x1AC86C4", Offset = "0x1AC46C4", Length = "0x88")]
		public Sent()
		{
			// not recovered: Unmanaged memory load: [3CDA278]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 16;
			obj2 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000C6")]
	private class Inbox
	{
		[Token(Token = "0x4000745")]
		[FieldOffset(Offset = "0x10")]
		public List<Case> cases;

		[Token(Token = "0x4000746")]
		[FieldOffset(Offset = "0x18")]
		public List<string> seen;

		[Token(Token = "0x4000747")]
		[FieldOffset(Offset = "0x20")]
		public List<string> wrong;

		[Token(Token = "0x4000748")]
		[FieldOffset(Offset = "0x28")]
		public int turn;

		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x1AC874C", Offset = "0x1AC474C", Length = "0x100")]
		public Inbox()
		{
			// not recovered: Unmanaged memory load: [3CDA288]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj2 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj3 = this + 16;
			obj3 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj4 = this + 24;
			obj4 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj5 = this + 32;
			obj5 = list3;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x20000C7")]
	private class Carried
	{
		[Token(Token = "0x4000749")]
		[FieldOffset(Offset = "0x10")]
		public List<string> lines;

		[Token(Token = "0x400074A")]
		[FieldOffset(Offset = "0x18")]
		public List<bool> posted;

		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x1AC884C", Offset = "0x1AC484C", Length = "0xDC")]
		public Carried()
		{
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CDA298]
			object obj2 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj3 = this + 16;
			obj3 = list;
			// not recovered: Method not found @1833880
			List<bool> list2 = new List<bool>();
			object obj4 = this + 24;
			obj4 = list2;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x20000C8")]
	public class _0024dEKtnL
	{
		[Token(Token = "0x400074B")]
		[FieldOffset(Offset = "0x10")]
		public string _0024piUAzS;

		[Token(Token = "0x400074C")]
		[FieldOffset(Offset = "0x18")]
		public string _0024uHYyJm;

		[Token(Token = "0x400074D")]
		[FieldOffset(Offset = "0x20")]
		public float _0024NXlGFu;

		[Token(Token = "0x400074E")]
		[FieldOffset(Offset = "0x24")]
		public float _0024TsLlxJ;

		[Token(Token = "0x400074F")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024vTNgQT;

		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x1AC44C0", Offset = "0x1AC04C0", Length = "0x8")]
		public _0024dEKtnL()
		{
		}
	}

	[Token(Token = "0x400070E")]
	public const byte _0024rStOrT = 43;

	[Token(Token = "0x400070F")]
	public static readonly string[] _0024dalYKP;

	[Token(Token = "0x4000710")]
	private static readonly string[] _0024IveVSh;

	[Token(Token = "0x4000711")]
	private const string _0024VemeJe = "";

	[Token(Token = "0x4000712")]
	private const string _0024aeJczw = "";

	[Token(Token = "0x4000713")]
	private const string _0024vyFEdR = "";

	[Token(Token = "0x4000714")]
	private const int _0024iSfOyv = 8;

	[Token(Token = "0x4000715")]
	private const int _0024oStaPm = 60;

	[Token(Token = "0x4000716")]
	private const int _0024yFDdxU = 24;

	[Token(Token = "0x4000717")]
	private const int _0024PVbepE = 8;

	[Token(Token = "0x4000718")]
	private const int _0024VLKPej = 2;

	[Token(Token = "0x4000719")]
	private const long _0024UPFJUS = 345600L;

	[Token(Token = "0x400071A")]
	private const long _0024RAZKps = 86400L;

	[Token(Token = "0x400071B")]
	private const long _0024wXBdOD = 43200L;

	[Token(Token = "0x400071C")]
	private const int _0024ZgSFJz = 5;

	[Token(Token = "0x400071D")]
	private const float _0024phJMeV = 60f;

	[Token(Token = "0x400071E")]
	private const int _0024NnCjqv = 20;

	[Token(Token = "0x400071F")]
	private static Sent _0024JAtQKN;

	[Token(Token = "0x4000720")]
	private static Inbox _0024QnzHWa;

	[Token(Token = "0x4000721")]
	private static Carried _0024mjODaw;

	[Token(Token = "0x4000722")]
	private static Dictionary<string, int> _0024iIFfCF;

	[Token(Token = "0x4000723")]
	private static readonly Queue<KeyValuePair<string, string>> _0024lOkIaM;

	[Token(Token = "0x4000724")]
	private static readonly HashSet<ulong> _0024igwUdp;

	[Token(Token = "0x4000725")]
	private static readonly HashSet<string> _0024LCUxSk;

	[Token(Token = "0x4000726")]
	private static readonly Dictionary<string, int> _0024KMBOQg;

	[Token(Token = "0x4000727")]
	private static long _0024DciKCw;

	[Token(Token = "0x4000728")]
	private static readonly Stopwatch _0024rcwrti;

	[Token(Token = "0x4000729")]
	private static string _0024mRvFVV;

	[Token(Token = "0x400072A")]
	public static readonly List<_0024dEKtnL> _0024LbtzEX;

	[CompilerGenerated]
	[Token(Token = "0x400072B")]
	private static int _0024dBFjSs;

	[Token(Token = "0x170000C8")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x1AC35EC", Offset = "0x1ABF5EC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8318]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+70]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x1AC3644", Offset = "0x1ABF644", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8318]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x170000C9")]
	private static long _0024TuhcKq
	{
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x1AC382C", Offset = "0x1ABF82C", Length = "0x6C")]
		get
		{
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset dateTimeOffset = default;
			return dateTimeOffset.ToUnixTimeSeconds();
		}
	}

	[Token(Token = "0x170000CA")]
	public static List<Case> _0024RNniif
	{
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x1AC4164", Offset = "0x1AC0164", Length = "0x5C")]
		get
		{
			Inbox inbox = _0024dzUqyH();
			if (inbox != null)
			{
				return inbox.cases;
			}
			return (List<Case>)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x600057E")]
	[Address(RVA = "0x1AC36A0", Offset = "0x1ABF6A0", Length = "0x18C")]
	public static void _0024EQKfAZ()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+98]
		object obj7 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj9 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj10 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v10+98]
		object obj12 = 0;
		// not recovered: Method not found @26BF84C
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X8_v13+98]
		object obj14 = 0;
		// not recovered: Method not found @229316C
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v135 @ X8_v15+98]
		object obj16 = 0;
		// not recovered: Method not found @29106C8
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v136 @ X8_v17+98]
		object obj18 = 0;
		// not recovered: Method not found @29106C8
		object obj19 = obj;
		// not recovered: Unmanaged memory load: [v137 @ X8_v19+98]
		object obj20 = 0;
		// not recovered: Method not found @26BF84C
		object obj21 = obj;
		// not recovered: Unmanaged memory load: [v138 @ X8_v21+98]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v139 @ X8_v22+68]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v23+1C]
		object obj24 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v85 @ X8_v23+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v85 @ X8_v23+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v85 @ X8_v23+18]
			Array.Clear((Array)num, 0, 0);
		}
		object obj25 = obj;
		// not recovered: Unmanaged memory load: [v126 @ X0_v20+98]
		object obj26 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000580")]
	[Address(RVA = "0x1DA7EDC", Offset = "0x1DA3EDC", Length = "0xFC")]
	private static T _0024HDZHzv<T>(string _1) where T : class, new()
	{
		string json = Saves._0024DQyVbm(_1);
		T val = (T)(object)JsonUtility.FromJson<System.__Canon>(json);
		if (val != null)
		{
			return val;
		}
		return (T)(object)Activator.CreateInstance<System.__Canon>();
	}

	[Token(Token = "0x6000581")]
	[Address(RVA = "0x1AC3898", Offset = "0x1ABF898", Length = "0xF0")]
	private static void _0024JStfVL(string _1, object _2)
	{
		// not recovered: Unmanaged memory load: [3CDA100]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD7FB0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA108]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = _2;
		// not recovered: Method not found @1833880
		Func<System.__Canon> _3 = new Func<System.__Canon>(obj2, (IntPtr)obj4);
		Saves._0024LdrHIc(_1, (Func<string>)(object)_3);
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x1AC3B34", Offset = "0x1ABFB34", Length = "0xD0")]
	private static Sent _0024WdBLpQ()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+10]
		Sent result = (Sent)0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+10]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			string text = _0024heeIMv._0024GSIWlx(314);
			// not recovered: Unmanaged memory load: [3CDA130]
			object obj5 = 0;
			// not recovered: Method not found @1DA7EDC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v80 @ X8_v11+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v80 @ X8_v11+98]
			object obj8 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v84 @ X8_v13+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X8_v14+10]
			result = (Sent)0;
		}
		return result;
	}

	[Token(Token = "0x6000583")]
	[Address(RVA = "0x1AC3C04", Offset = "0x1ABFC04", Length = "0x4B0")]
	private unsafe static Inbox _0024dzUqyH()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+18]
		Inbox inbox = (Inbox)0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+18]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		Case obj12;
		object obj15;
		object obj17;
		object obj18;
		int num;
		int num2 = default;
		Case obj20;
		Case obj21 = default;
		Case obj22;
		object obj23;
		object obj24 = default;
		object obj25;
		object obj26 = default;
		object obj27;
		object obj28 = default;
		List<System.__Canon>.Enumerator enumerator2;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj29;
		object obj30 = default;
		int num3;
		int num4 = default;
		object obj31;
		object obj34 = default;
		object obj35 = default;
		Case obj39;
		Inbox inbox2 = default;
		int num6;
		object obj19 = default;
		object obj44;
		object obj13;
		if (obj4 == null)
		{
			string text = _0024heeIMv._0024GSIWlx(315);
			// not recovered: Unmanaged memory load: [3CDA138]
			object obj5 = 0;
			// not recovered: Method not found @1DA7EDC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v259 @ X8_v11+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v259 @ X8_v11+98]
			object obj8 = (nint)0 + (nint)24;
			// not recovered: Method not found @1833880
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v439 @ X8_v39+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v266 @ X9_v3+18]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v266 @ X9_v3+18]
			bool flag2 = (nint)0 == 0;
			obj12 = null;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			object obj14 = default;
			obj13 = obj14;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v358 @ X9_v16+28]
				obj15 = 0;
				// not recovered: Unmanaged memory load: [v358 @ X9_v16+28]
				object obj16 = -1;
				bool flag3 = obj16 == null;
				obj17 = !flag3;
				// not recovered: Unmanaged memory load: [v358 @ X9_v16+28]
				bool flag4 = (nint)0 > (nint)1;
				obj18 = obj19;
				num = num2;
				obj20 = obj21;
				obj22 = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj23 = obj24;
				obj25 = obj26;
				obj27 = obj28;
				enumerator2 = enumerator3;
				obj29 = obj30;
				num3 = num4;
				obj31 = obj14;
				if (flag4)
				{
					goto IL_0a35;
				}
				int num8 = 2;
				// not recovered: Unmanaged memory load: [v439 @ X8_v39+98]
				object obj32 = 0;
				// not recovered: Unmanaged memory load: [v387 @ X9_v18+18]
				object obj33 = 0;
				// not recovered: Unmanaged memory load: [v387 @ X9_v18+18]
				bool flag5 = (nint)0 == 0;
				obj12 = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj34 = obj17;
				obj35 = 2;
				obj13 = obj14;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v355 @ X9_v19+18]
					object obj36 = 0;
					// not recovered: Unmanaged memory load: [v355 @ X9_v19+18]
					bool flag6 = (nint)0 == 0;
					obj12 = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj34 = obj17;
					obj35 = 2;
					obj13 = obj14;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v356 @ X9_v20+18]
						num4 = 0;
						// not recovered: Unmanaged memory load: [v356 @ X9_v20+1C]
						obj35 = (nint)0 + (nint)1;
						int num9 = 0;
						// not recovered: Unmanaged memory load: [v356 @ X9_v20+18]
						bool flag7 = (nint)0 < (nint)1;
						obj13 = obj14;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v356 @ X9_v20+10]
							nint num5 = 0;
							// not recovered: Unmanaged memory load: [v356 @ X9_v20+18]
							Array.Clear((Array)num5, 0, 0);
							obj9 = obj;
							obj30 = 0;
							obj13 = null;
						}
						// not recovered: Unmanaged memory load: [v439 @ X8_v39+98]
						object obj37 = 0;
						// not recovered: Unmanaged memory load: [v441 @ X8_v40+18]
						object obj38 = 0;
						// not recovered: Unmanaged memory load: [v441 @ X8_v40+18]
						bool flag8 = (nint)0 == 0;
						obj12 = null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						obj34 = obj17;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [v380 @ X8_v41+10]
							bool flag9 = (nint)0 == 0;
							obj12 = null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							obj34 = obj17;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [v380 @ X8_v41+10]
								List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)0).GetEnumerator();
								// not recovered: Unmanaged memory load: [3CD4B30]
								obj26 = 0;
								List<System.__Canon>.Enumerator enumerator5 = default;
								object obj40 = default;
								while (enumerator.MoveNext())
								{
									bool flag10 = obj21 == null;
									obj39 = null;
									obj22 = obj21;
									enumerator = enumerator5;
									obj23 = 1;
									obj28 = 0;
									enumerator2 = enumerator5;
									inbox2 = (Inbox)(&enumerator);
									num6 = 0;
									if (flag10)
									{
										goto IL_0c21;
									}
									int num7 = obj21.Reason;
									// not recovered: Unknown call target operand: "SzArrayNew"
									obj19 = obj21 + 32;
									obj19 = obj40;
									// not recovered: Method not found @1833880
									object obj41 = obj19;
									bool flag11 = obj19 == null;
									num2 = num7;
									obj39 = null;
									obj22 = obj21;
									enumerator = enumerator5;
									obj23 = 1;
									obj28 = 0;
									enumerator2 = enumerator5;
									inbox2 = (Inbox)(&enumerator);
									obj13 = obj40;
									if (flag11)
									{
										goto IL_0c37;
									}
									// not recovered: Unmanaged memory load: [v774 @ X8_v46+18]
									bool flag12 = (nint)num7 < (nint)0;
									object obj42 = !flag12;
									num2 = num7;
									obj39 = null;
									obj22 = obj21;
									enumerator = enumerator5;
									obj23 = 1;
									obj28 = 0;
									enumerator2 = enumerator5;
									inbox2 = (Inbox)(&enumerator);
									obj13 = obj40;
									if (obj42 == null)
									{
										object obj43 = obj19 + num7;
										int num10 = 1;
										List<string> who = obj21.who;
										bool flag13 = obj21.who == null;
										obj18 = obj19;
										num = num7;
										obj39 = null;
										obj22 = obj21;
										enumerator = enumerator5;
										obj23 = 1;
										obj25 = obj26;
										obj28 = 0;
										enumerator2 = enumerator5;
										inbox2 = (Inbox)(&enumerator);
										obj29 = obj30;
										num3 = num4;
										obj15 = obj35;
										num6 = (int)obj40;
										if (flag13)
										{
											goto IL_0bd5;
										}
										num3 = who._size;
										int version = who._version + 1;
										who._size = 0;
										who._version = version;
										bool flag14 = who._size < 1;
										num6 = (int)obj40;
										if (!flag14)
										{
											Array.Clear(who._items, 0, who._size);
											obj30 = 0;
											num6 = 0;
										}
										List<string> hands = obj21.hands;
										bool flag15 = obj21.hands == null;
										obj18 = obj19;
										num = num7;
										obj39 = null;
										obj22 = obj21;
										enumerator = enumerator5;
										obj23 = 1;
										obj25 = obj26;
										obj28 = 0;
										enumerator2 = enumerator5;
										inbox2 = (Inbox)(&enumerator);
										obj29 = obj30;
										obj15 = obj35;
										if (!flag15)
										{
											num3 = hands._size;
											int version2 = hands._version + 1;
											hands._size = 0;
											hands._version = version2;
											if (hands._size >= 1)
											{
												Array.Clear(hands._items, 0, hands._size);
												obj30 = 0;
												num6 = 0;
											}
											List<string> tags = obj21.tags;
											bool flag16 = obj21.tags == null;
											obj18 = obj19;
											num = num7;
											obj39 = null;
											obj22 = obj21;
											enumerator = enumerator5;
											obj23 = 1;
											obj25 = obj26;
											obj28 = 0;
											enumerator2 = enumerator5;
											inbox2 = (Inbox)(&enumerator);
											obj29 = obj30;
											obj15 = obj35;
											if (!flag16)
											{
												num4 = tags._size;
												int version3 = tags._version + 1;
												tags._size = 0;
												tags._version = version3;
												bool flag17 = tags._size < 1;
												num2 = num7;
												if (!flag17)
												{
													Array.Clear(tags._items, 0, tags._size);
													num2 = num7;
													obj30 = 0;
												}
												continue;
											}
											goto IL_0bc7;
										}
										goto IL_0be3;
									}
									goto IL_0c45;
								}
								// not recovered: Method not found @277284C
								obj20 = null;
								obj12 = obj21;
								enumerator = enumerator5;
								obj24 = 1;
								obj28 = 0;
								enumerator3 = enumerator5;
								inbox2 = (Inbox)(&enumerator);
								obj34 = obj17;
								obj13 = null;
								inbox = (Inbox)(&enumerator);
								obj44 = 6;
								goto IL_0f0e;
							}
						}
					}
				}
			}
			goto IL_0c7b;
		}
		goto IL_0dbf;
		IL_0f0e:
		bool flag18 = obj20 == null;
		object obj45 = !flag18;
		obj21 = obj20;
		NullReferenceException ex = (NullReferenceException)(object)inbox;
		if (obj45 == null)
		{
			if ((nint)obj44 != 6)
			{
				bool flag19 = obj44 == null;
				object obj46 = !flag19;
				if (obj46 != null)
				{
					goto IL_0dbf;
				}
			}
			string _ = _0024heeIMv._0024GSIWlx(315);
			object obj47 = obj;
			// not recovered: Unmanaged memory load: [v784 @ X8_v15+98]
			object obj48 = 0;
			// not recovered: Unmanaged memory load: [v785 @ X8_v16+18]
			obj31 = 0;
			// not recovered: Unmanaged memory load: [v785 @ X8_v16+18]
			_0024JStfVL(_, 0);
			object obj49 = obj;
			// not recovered: Unmanaged memory load: [v786 @ X8_v17+98]
			object obj50 = 0;
			// not recovered: Unmanaged memory load: [v381 @ X8_v18+18]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v381 @ X8_v18+18]
			bool flag20 = (nint)0 == 0;
			obj18 = obj19;
			num = num2;
			obj22 = obj12;
			obj23 = obj24;
			obj25 = obj26;
			obj27 = obj28;
			enumerator2 = enumerator3;
			obj29 = obj30;
			num3 = num4;
			obj17 = obj34;
			obj15 = obj35;
			obj21 = obj20;
			// not recovered: Unmanaged memory load: [v785 @ X8_v16+18]
			obj13 = 0;
			if (!flag20)
			{
				goto IL_0a35;
			}
			goto IL_0c7b;
		}
		goto IL_0c89;
		IL_0c89:
		// not recovered: Method not found @186C100
		object obj51;
		OutOfMemoryException ex2;
		if ((nint)obj13 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = (Case)1;
			obj51 = obj28;
		}
		else
		{
			bool flag21 = (nint)obj13 != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag21)
			{
				goto IL_0eeb;
			}
			// not recovered: Method not found @3AE3D70
			object obj52 = default;
			obj51 = obj52;
			// not recovered: Method not found @3AE3D80
			obj28 = obj52;
		}
		// not recovered: Method not found @277284C
		bool flag22 = obj51 == null;
		object obj53 = !flag22;
		if (obj53 == null)
		{
			obj20 = obj21;
			obj13 = null;
			inbox = inbox2;
			obj44 = 0;
			goto IL_0f0e;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		obj13 = null;
		ex2 = ex4;
		goto IL_0eeb;
		IL_0eeb:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		Inbox result = default;
		return result;
		IL_0c45:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		obj21 = obj39;
		obj12 = obj22;
		obj24 = obj23;
		enumerator3 = enumerator2;
		obj34 = obj17;
		goto IL_0c7b;
		IL_0a35:
		// not recovered: Unmanaged memory load: [v358 @ X9_v16+18]
		bool flag23 = (nint)0 == 0;
		obj19 = obj18;
		num2 = num;
		obj21 = obj20;
		obj12 = obj22;
		obj24 = obj23;
		obj26 = obj25;
		obj28 = obj27;
		enumerator3 = enumerator2;
		obj30 = obj29;
		num4 = num3;
		obj34 = obj17;
		obj35 = obj15;
		obj13 = obj31;
		if (flag23)
		{
			goto IL_0c7b;
		}
		// not recovered: Unmanaged memory load: [v358 @ X9_v16+18]
		List<System.__Canon>.Enumerator enumerator6 = ((List<System.__Canon>)0).GetEnumerator();
		// not recovered: Unmanaged memory load: [3CD7D38]
		object obj54 = 0;
		List<System.__Canon>.Enumerator enumerator7 = default;
		while (enumerator7.MoveNext())
		{
			object obj55 = obj;
			// not recovered: Unmanaged memory load: [v496 @ X8_v37+98]
			object obj56 = 0;
			// not recovered: Unmanaged memory load: [v450 @ X8_v38+40]
			if ((nint)0 != 0)
			{
				num3 = (int)obj54;
				// not recovered: Unmanaged memory load: [v450 @ X8_v38+40]
				bool flag24 = ((HashSet<System.__Canon>)0).Add(null);
				continue;
			}
			goto IL_0b9a;
		}
		// not recovered: Method not found @277284C
		obj19 = obj18;
		num2 = num;
		obj21 = null;
		obj12 = obj22;
		obj24 = obj23;
		obj26 = obj25;
		obj28 = 0;
		enumerator3 = enumerator2;
		inbox2 = (Inbox)(&enumerator7);
		obj30 = obj29;
		num4 = num3;
		obj34 = obj17;
		obj35 = obj15;
		obj13 = null;
		ex = (NullReferenceException)(&enumerator7);
		goto IL_0c89;
		IL_0dbf:
		return inbox;
		IL_0c37:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0c45;
		IL_0c21:
		NullReferenceException ex7 = new NullReferenceException();
		obj13 = num6;
		goto IL_0c37;
		IL_0bc7:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0bd5;
		IL_0bd5:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0be3;
		IL_0be3:
		NullReferenceException ex10 = new NullReferenceException();
		obj19 = obj18;
		num2 = num;
		obj26 = obj25;
		obj30 = obj29;
		num4 = num3;
		obj35 = obj15;
		goto IL_0c21;
		IL_0c7b:
		ex = new NullReferenceException();
		goto IL_0c89;
		IL_0b9a:
		NullReferenceException ex11 = new NullReferenceException();
		obj39 = null;
		obj28 = 0;
		inbox2 = (Inbox)(&enumerator7);
		num6 = 0;
		goto IL_0bc7;
	}

	[Token(Token = "0x6000585")]
	[Address(RVA = "0x1AC41C0", Offset = "0x1AC01C0", Length = "0xF0")]
	public static Case _0024lrDfyk(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA140]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			Inbox inbox = _0024dzUqyH();
			if (inbox != null)
			{
				// not recovered: Unmanaged memory load: [3CDA148]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CDA150]
				object obj5 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
				if (inbox.cases != null)
				{
					return (Case)(object)((List<System.__Canon>)(object)inbox.cases).Find(match);
				}
			}
		}
		return (Case)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000586")]
	[Address(RVA = "0x1AC42B8", Offset = "0x1AC02B8", Length = "0x200")]
	public static void _0024uMtqJG(string _1, string _2, float _3, bool _4)
	{
		// not recovered: Unmanaged memory load: [3CDA158]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA090]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA170]
		object obj5 = 0;
		object obj6 = obj2 + 16;
		obj6 = _1;
		// not recovered: Method not found @1833880
		object obj7 = obj3;
		// not recovered: Unmanaged memory load: [v131 @ X0_v9+98]
		object obj8 = 0;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
		// not recovered: Unmanaged memory load: [3CDA168]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+68]
		int num = ((List<System.__Canon>)0).RemoveAll(match);
		object obj10 = obj3;
		// not recovered: Unmanaged memory load: [v206 @ X8_v6+98]
		object obj11 = 0;
		object obj12 = new object();
		object obj13 = obj12 + 16;
		obj13 = obj6;
		// not recovered: Method not found @1833880
		object obj14 = obj12 + 24;
		obj14 = _2;
		// not recovered: Method not found @1833880
		float time = Time.time;
		// not recovered: Unmanaged memory load: [v114 @ X8_v7+68]
		((List<System.__Canon>)0).Insert(0, (System.__Canon)obj12);
		object obj15 = obj3;
		// not recovered: Unmanaged memory load: [v218 @ X8_v10+98]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v115 @ X8_v11+68]
		List<System.__Canon> list = (List<System.__Canon>)0;
		if (list._size >= 41)
		{
			int index = list._size - 1;
			list.RemoveAt(index);
		}
	}

	[Token(Token = "0x6000587")]
	[Address(RVA = "0x1AC1B2C", Offset = "0x1ABDB2C", Length = "0xF8")]
	public static bool _0024pEzvlL(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA068]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			long num = _0024TuhcKq;
			Sent sent = _0024WdBLpQ();
			if (sent != null)
			{
				// not recovered: Unmanaged memory load: [3CDA070]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CDA078]
				object obj5 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
				if (sent.list != null)
				{
					return ((List<System.__Canon>)(object)sent.list).Exists(match);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x1AC2648", Offset = "0x1ABE648", Length = "0x428")]
	public static string _0024tFyDxg(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CDA080]
		object obj = 0;
		object obj2 = new object();
		object obj3;
		int _3;
		UnityEngine.Object obj7;
		float num2;
		object obj16;
		object obj17;
		bool flag3;
		if (obj2 != null)
		{
			obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			string text = SessionRules._0024ticQTo();
			if (text != null)
			{
				if (text._stringLength >= 1 && _0024asCRaI._0024IjIKnw(text))
				{
					_3 = 316;
					goto IL_0429;
				}
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj4 = 0;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v325 @ X0_v21+98]
				object obj6 = 0;
				bool flag = (UnityEngine.Object)obj6;
				bool flag2 = !flag;
				obj7 = null;
				if (!flag2)
				{
					object obj8 = obj4;
					// not recovered: Unmanaged memory load: [v419 @ X0_v60+98]
					object obj9 = 0;
					if (obj9 == null)
					{
						goto IL_043d;
					}
					RemotePlayer remotePlayer = ((PlayerNetwork)obj9)._0024AynqvE((string)obj3);
					obj7 = remotePlayer;
				}
				// not recovered: Unmanaged memory load: [3CD8318]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [3CDA090]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [3CDA0A0]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v415 @ X0_v27+98]
				object obj14 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj13);
				// not recovered: Unmanaged memory load: [v171 @ X8_v16+68]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v171 @ X8_v16+68]
					System.__Canon _Canon = ((List<System.__Canon>)0).Find(match);
					if ((bool)obj7)
					{
						float time = Time.time;
						if ((object)obj7 == null)
						{
							goto IL_043d;
						}
						float num = time;
						// not recovered: Unmanaged memory load: [v167 @ X22_v10 (UnityEngine.Object)+C8]
						num2 = num - 0f;
					}
					else
					{
						if (_Canon == null)
						{
							flag3 = obj7;
							bool flag4 = !flag3;
							object obj15 = !flag4;
							num2 = 0f;
							if (obj15 != null)
							{
								goto IL_01e7;
							}
							obj16 = 0;
							goto IL_02aa;
						}
						// not recovered: Unmanaged memory load: [v423 @ X0_v31 (System.__Canon)+24]
						num2 = 0f;
					}
					if (!obj7)
					{
						if (_Canon != null)
						{
							// not recovered: Unmanaged memory load: [v423 @ X0_v31 (System.__Canon)+28]
							obj17 = 0;
						}
						else
						{
							obj17 = 0;
						}
						goto IL_04f8;
					}
					goto IL_01e7;
				}
			}
		}
		goto IL_043d;
		IL_0429:
		return _0024heeIMv._0024GSIWlx(_3);
		IL_043d:
		return (string)(object)new NullReferenceException();
		IL_04f8:
		bool flag5 = obj17 == null;
		object obj18 = !flag5;
		bool flag6 = !(num2 < 1.1146363E+09f);
		obj16 = obj18;
		object obj19 = obj18;
		if (!flag6)
		{
			goto IL_02aa;
		}
		goto IL_0325;
		IL_0325:
		long num3 = _0024TuhcKq;
		Sent sent = _0024WdBLpQ();
		if (sent != null)
		{
			// not recovered: Unmanaged memory load: [3CDA070]
			object obj20 = 0;
			object obj21 = default;
			Predicate<System.__Canon> match2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj21);
			// not recovered: Unmanaged memory load: [3CDA098]
			obj21 = 0;
			if (sent.list != null)
			{
				List<System.__Canon> list = ((List<System.__Canon>)(object)sent.list).FindAll(match2);
				if (list != null)
				{
					if (list._size >= 5)
					{
						_3 = 319;
						goto IL_0429;
					}
					return null;
				}
			}
		}
		goto IL_043d;
		IL_02aa:
		flag3 = _0024uJNaVh._0024YrXLtI((string)obj3);
		bool flag7 = !flag3;
		obj19 = obj16;
		if (!flag7)
		{
			goto IL_0325;
		}
		_3 = 317;
		goto IL_0429;
		IL_01e7:
		if ((object)obj7 == null)
		{
			goto IL_043d;
		}
		// not recovered: Unmanaged memory load: [v167 @ X22_v10 (UnityEngine.Object)+CC]
		obj17 = 0;
		goto IL_04f8;
	}

	[Token(Token = "0x6000589")]
	[Address(RVA = "0x1AC44D8", Offset = "0x1AC04D8", Length = "0x74")]
	private static bool _0024HuZGnx(string _1, int _2)
	{
		if (_2 == 3)
		{
			return _0024uJNaVh._0024YrXLtI(_1);
		}
		return false;
	}

	[Token(Token = "0x600058A")]
	[Address(RVA = "0x1AC2A70", Offset = "0x1ABEA70", Length = "0xA28")]
	public unsafe static void _0024eJHNFm(string _1, string _2, int _3, bool _4 = false)
	{
		// not recovered: Unmanaged memory load: [3CDA0A8]
		object obj = 0;
		object obj2 = new object();
		bool flag = obj2 == null;
		Predicate<System.__Canon> predicate = null;
		Guid guid = (Guid)0;
		int num = _3;
		bool flag2 = _4;
		string text = null;
		string _5 = _1;
		string text2 = _2;
		object obj3 = 66646016;
		string text3 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8318]
			obj3 = 0;
			text3 = (string)(obj2 + 16);
			text3 = _1;
			// not recovered: Method not found @1833880
			_5 = text3;
			bool flag3 = _0024pEzvlL(text3);
			bool flag4 = !flag3;
			object obj4 = !flag4;
			if (obj4 != null)
			{
				return;
			}
			bool flag5 = !_4;
			flag2 = _4;
			if (flag5)
			{
				goto IL_14e5;
			}
			Sent sent = _0024WdBLpQ();
			bool flag6 = sent == null;
			predicate = null;
			guid = (Guid)0;
			num = _3;
			flag2 = _4;
			text = _1;
			text2 = _2;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [3CDA070]
				object obj5 = 0;
				_5 = (string)(object)sent.list;
				object obj6 = default;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDA0C0]
				obj6 = 0;
				bool flag7 = sent.list == null;
				predicate = null;
				guid = (Guid)0;
				num = (int)obj6;
				flag2 = false;
				text = (string)obj2;
				text2 = _2;
				if (!flag7)
				{
					bool flag8 = ((List<System.__Canon>)(object)sent.list).Exists(match);
					bool flag9 = !flag8;
					object obj7 = !flag9;
					flag2 = false;
					if (obj7 == null)
					{
						goto IL_14e5;
					}
					return;
				}
			}
		}
		goto IL_13a3;
		IL_13bf:
		OutOfMemoryException ex = new OutOfMemoryException();
		goto IL_13cd;
		IL_1927:
		object obj9 = default;
		object obj8 = obj9;
		if (obj9 == null)
		{
			goto IL_1887;
		}
		object obj10 = obj8;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v858 @ X8_v7+126]
		int num2 = 0;
		// not recovered: Unmanaged memory load: [v858 @ X8_v7+126]
		if ((nint)0 == 0)
		{
			goto IL_1118;
		}
		// not recovered: Unmanaged memory load: [v858 @ X8_v7+90]
		object obj12 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v919 @ X10_v9-8]
			if (0 == (nint)obj11)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v858 @ X8_v7+126]
			num2 = (int)(-1);
			obj11 = obj12 + 16;
			bool flag10 = num2 != 1;
			obj12 = obj11;
			if (flag10)
			{
				continue;
			}
			goto IL_1118;
		}
		num2 = (int)obj12;
		object obj13 = obj10 + obj12;
		object obj14 = obj13 + 304;
		obj11 = obj12;
		goto IL_18d3;
		IL_11e5:
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj15 = 0;
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v263 @ X0_v41+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v1002 @ X8_v25+2A]
		int num3;
		if ((nint)0 != 0)
		{
			text3 = text3;
			string text5;
			if (_4)
			{
				string text4 = _0024heeIMv._0024GSIWlx(320);
				text5 = text4;
			}
			else
			{
				object obj18 = obj3;
				// not recovered: Unmanaged memory load: [v1033 @ X8_v32+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v1034 @ X8_v33+8]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v1034 @ X8_v33+8]
				if ((nint)0 == 0)
				{
					goto IL_13a3;
				}
				// not recovered: Unmanaged memory load: [v309 @ X8_v34+18]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v309 @ X8_v34+18]
				bool flag11 = (nint)0 < (nint)num3;
				object obj21 = !flag11;
				// not recovered: Unmanaged memory load: [v309 @ X8_v34+18]
				object obj22 = -num3;
				bool flag12 = obj22 == null;
				object obj23 = ~obj21;
				object obj24 = obj23 | flag12;
				if (obj24 != null)
				{
					goto IL_13b1;
				}
				// not recovered: Unmanaged memory load: [v1034 @ X8_v33+8]
				object obj25 = (nint)0 + (nint)num3;
				// not recovered: Unmanaged memory load: [v1050 @ X8_v35+20]
				text5 = (string)0;
			}
			Guard.Report(text3, text5);
			text = text5;
		}
		_0024YMMuzt((Report)(object)_5);
		return;
		IL_1118:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_18d3;
		IL_13cd:
		// not recovered: Method not found @186C100
		goto IL_13dc;
		IL_14e5:
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v735 @ X8_v43+98]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [3CDA0B8]
		object obj29 = 0;
		Report report = new Report();
		Guid guid2 = Guid.NewGuid();
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj30 = 0;
		object obj31 = obj30;
		// not recovered: Unmanaged memory load: [v777 @ X0_v69+DC]
		num2 = 0;
		string text6 = _0024heeIMv._0024GSIWlx(148);
		string text7 = guid.ToString(text6);
		bool flag13 = text7 == null;
		predicate = null;
		num = 0;
		text = text6;
		_5 = (string)(object)report;
		text2 = _2;
		bool flag20;
		object obj61;
		string text13 = default;
		Array array2;
		object obj63;
		nint num7;
		if (!flag13)
		{
			string text8 = text7.Substring(0, 8);
			bool flag14 = report == null;
			predicate = null;
			num = 8;
			flag2 = false;
			text = null;
			_5 = (string)(object)report;
			text2 = _2;
			if (!flag14)
			{
				object obj32 = report + 16;
				obj32 = text8;
				// not recovered: Method not found @1833880
				object obj33 = report + 24;
				obj33 = text3;
				// not recovered: Method not found @1833880
				string text9 = _0024JiuSZU._0024bENowp(_2);
				text2 = (string)(report + 32);
				text2 = text9;
				// not recovered: Method not found @1833880
				long num4 = _0024TuhcKq;
				// not recovered: Unmanaged memory load: [3CD47C0]
				num2 = 0;
				text2._stringLength = (int)num4;
				object obj34;
				if ((bool)(UnityEngine.Object)obj28)
				{
					bool flag15 = obj28 == null;
					predicate = null;
					num = 8;
					flag2 = false;
					text = null;
					_5 = (string)(object)report;
					if (flag15)
					{
						goto IL_13a3;
					}
					obj34 = obj28 + 80;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					obj34 = 0;
				}
				object obj35 = report + 56;
				obj35 = obj34;
				// not recovered: Method not found @1833880
				object _6;
				if ((bool)(UnityEngine.Object)obj28)
				{
					bool flag16 = obj28 == null;
					predicate = null;
					num = 8;
					flag2 = false;
					text = null;
					_5 = (string)(object)report;
					if (flag16)
					{
						goto IL_13a3;
					}
					_6 = obj28 + 96;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					_6 = 0;
				}
				string text10 = _0024JiuSZU._0024bENowp((string)_6);
				object obj36 = report + 64;
				obj36 = text10;
				// not recovered: Method not found @1833880
				string text11 = RoomManager._0024nlBMfZ;
				object obj37 = report + 80;
				obj37 = text11;
				// not recovered: Method not found @1833880
				if (_4)
				{
					text = text11;
					bool flag17 = true;
				}
				else
				{
					bool flag17 = _0024HuZGnx(text3, _3);
					text = (string)_3;
				}
				Sent sent2 = _0024WdBLpQ();
				bool flag18 = sent2 == null;
				predicate = null;
				num = 8;
				flag2 = false;
				_5 = (string)(object)report;
				if (!flag18)
				{
					// not recovered: Unmanaged memory load: [3CDA070]
					object obj38 = 0;
					text2 = (string)(object)sent2.list;
					object obj39 = default;
					Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj39);
					// not recovered: Unmanaged memory load: [3CDA0C8]
					obj39 = 0;
					bool flag19 = sent2.list == null;
					predicate = null;
					num = (int)obj39;
					flag2 = false;
					text = (string)obj2;
					_5 = (string)(object)report;
					if (!flag19)
					{
						int num5 = ((List<System.__Canon>)(object)sent2.list).RemoveAll(predicate2);
						// not recovered: Unmanaged memory load: [v291 @ X25_v10 (System.String)+18]
						object obj40 = 0;
						// not recovered: Unmanaged memory load: [v291 @ X25_v10 (System.String)+18]
						flag20 = (nint)0 < (nint)8;
						num = 0;
						text = (string)(object)predicate2;
						if (!flag20)
						{
							do
							{
								((List<System.__Canon>)(object)text2).RemoveAt(0);
								// not recovered: Unmanaged memory load: [v291 @ X25_v10 (System.String)+18]
								obj40 = 0;
								// not recovered: Unmanaged memory load: [v291 @ X25_v10 (System.String)+18]
								flag20 = (nint)0 > (nint)7;
								num = 0;
								text = null;
							}
							while (flag20);
						}
						// not recovered: Unmanaged memory load: [3CDA0B0]
						object obj41 = 0;
						num2 = text2._stringLength;
						obj11 = obj41;
						// not recovered: Unmanaged memory load: [v291 @ X25_v10 (System.String)+1C]
						object obj42 = (nint)0 + (nint)1;
						bool flag21 = text2._stringLength == 0;
						predicate = null;
						flag2 = false;
						_5 = (string)(object)report;
						if (!flag21)
						{
							// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
							obj42 = 0;
							object obj43 = obj40;
							// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
							bool flag22 = (nint)obj43 < 0;
							object obj44 = !flag22;
							object obj45 = obj40;
							// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
							object obj46 = obj45 - 0;
							bool flag23 = obj46 == null;
							if (obj44 == null)
							{
								object obj47 = obj40 + 1;
								// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
								obj11 = 0;
								object obj48 = obj40;
								// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
								bool flag24 = (nint)obj48 < 0;
								obj44 = !flag24;
								object obj49 = obj40;
								// not recovered: Unmanaged memory load: [v199 @ X9_v15 (System.Int32)+18]
								obj46 = obj49 - 0;
								flag23 = obj46 == null;
								predicate = null;
								flag2 = false;
								_5 = (string)(object)report;
								if (obj44 != null)
								{
									goto IL_13b1;
								}
								object obj50 = text2._stringLength + obj40;
								object obj51 = obj50 + 32;
								obj51 = report;
								// not recovered: Method not found @1833880
							}
							else
							{
								// not recovered: Unmanaged memory load: [v614 @ X10_v28+38]
								object obj52 = 0;
								// not recovered: Unmanaged memory load: [v1160 @ X8_v103+58]
								num = 0;
								((List<System.__Canon>)(object)text2).AddWithResize((System.__Canon)(object)report);
							}
							string _7 = _0024heeIMv._0024GSIWlx(314);
							object obj53 = obj3;
							// not recovered: Unmanaged memory load: [v1174 @ X8_v61+98]
							object obj54 = 0;
							// not recovered: Unmanaged memory load: [v1175 @ X8_v62+10]
							_0024JStfVL(_7, 0);
							object obj55 = obj3;
							// not recovered: Unmanaged memory load: [v1210 @ X0_v122+98]
							object obj56 = 0;
							// not recovered: Unmanaged memory load: [3F8FDCC]
							num2 = 0;
							// not recovered: Unmanaged memory load: [v1194 @ X8_v66+70]
							object obj57 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [3CD4C58]
							object obj58 = 0;
							// not recovered: Unmanaged memory load: [v1210 @ X0_v122+98]
							object obj59 = 0;
							object obj60 = obj58;
							// not recovered: Unmanaged memory load: [v1235 @ X0_v127+98]
							obj61 = 0;
							bool flag25 = (UnityEngine.Object)obj61;
							bool flag26 = !flag25;
							predicate = null;
							flag2 = false;
							text = null;
							_5 = (string)(object)report;
							num3 = _3;
							if (flag26)
							{
								goto IL_11e5;
							}
							Encoding uTF = Encoding.UTF8;
							string text12 = _0024TbmRRk(report);
							bool flag27 = uTF == null;
							predicate = null;
							flag2 = false;
							text = null;
							_5 = (string)(object)report;
							if (!flag27)
							{
								nint num6 = (nint)uTF;
								// not recovered: Unmanaged memory load: [v306 @ X8_v76 (Il2CppClass<System.String>)+240]
								num2 = 0;
								// not recovered: Unmanaged memory load: [v306 @ X8_v76 (Il2CppClass<System.String>)+248]
								num = 0;
								// not recovered: Indirect call: [v306 @ X8_v76 (Il2CppClass<System.String>)+240] (should have been resolved before IL gen)
								Array array = default;
								bool flag28 = array == null;
								predicate = null;
								flag2 = false;
								text = text12;
								_5 = (string)(object)report;
								if (!flag28)
								{
									// not recovered: Unmanaged memory load: [3CD48C8]
									object obj62 = 0;
									// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
									num2 = 0;
									// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
									text = (string)((nint)0 + (nint)1);
									// not recovered: Unknown call target operand: "SzArrayNew"
									bool flag29 = text13 == null;
									predicate = null;
									flag2 = false;
									_5 = (string)(object)report;
									if (!flag29)
									{
										// not recovered: Unmanaged memory load: [v260 @ X0_v137 (System.String)+18]
										bool flag30 = (nint)0 == 0;
										predicate = null;
										flag2 = false;
										_5 = (string)(object)report;
										if (flag30)
										{
											goto IL_13b1;
										}
										_ = 43;
										// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
										Buffer.BlockCopy(array, 0, (Array)(object)text13, 1, 0);
										bool flag31 = obj61 == null;
										predicate = null;
										obj63 = 0;
										// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
										num7 = 0;
										num = (int)text13;
										flag2 = true;
										text = null;
										_5 = (string)(object)report;
										if (!flag31)
										{
											IEnumerable<RemotePlayer> enumerable = ((PlayerNetwork)obj61)._0024IVYkWz;
											bool flag32 = enumerable == null;
											predicate = null;
											obj63 = 0;
											// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
											num7 = 0;
											num = (int)text13;
											flag2 = true;
											text = null;
											_5 = (string)(object)report;
											if (!flag32)
											{
												nint num8 = (nint)enumerable;
												// not recovered: Unmanaged memory load: [3CD5130]
												obj11 = 0;
												// not recovered: Unmanaged memory load: [v1247 @ X8_v81 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
												num2 = 0;
												// not recovered: Unmanaged memory load: [v1247 @ X8_v81 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
												if ((nint)0 == 0)
												{
													goto IL_0bf2;
												}
												// not recovered: Unmanaged memory load: [v1247 @ X8_v81 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+90]
												object obj64 = (nint)0 + (nint)8;
												bool flag33 = flag20;
												while (true)
												{
													// not recovered: Unmanaged memory load: [v1283 @ X10_v42-8]
													obj42 = 0;
													// not recovered: Unmanaged memory load: [v1283 @ X10_v42-8]
													bool flag34 = 0 < (nint)obj11;
													obj44 = !flag34;
													// not recovered: Unmanaged memory load: [v1283 @ X10_v42-8]
													obj46 = 0 - obj11;
													// not recovered: Unmanaged memory load: [v1283 @ X10_v42-8]
													if (0 == (nint)obj11)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [v1247 @ X8_v81 (Il2CppClass<System.Collections.Generic.IEnumerable`1<RemotePlayer>>)+126]
													num2 = (int)(-1);
													bool flag35 = num2 < 1;
													obj44 = !flag35;
													obj46 = num2 - 1;
													flag23 = obj46 == null;
													obj11 = obj64 + 16;
													flag20 = num2 != 1;
													obj64 = obj11;
													flag33 = flag20;
													if (flag20)
													{
														continue;
													}
													goto IL_0bf2;
												}
												num2 = (int)obj64;
												object obj65 = num8 + obj64;
												object obj66 = obj65 + 304;
												obj11 = obj64;
												flag20 = flag33;
												array2 = (Array)(object)text13;
												goto IL_164d;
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
		goto IL_13a3;
		IL_164d:
		// not recovered: Unmanaged memory load: [v1320 @ X0_v141+8]
		text = (string)0;
		// not recovered: Indirect call: [v1320 @ X0_v141] (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj67 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj68 = 0;
		obj63 = 0;
		// not recovered: Unmanaged memory load: [v259 @ X0_v135 (System.Array)+18]
		num7 = 0;
		flag2 = true;
		object obj69 = 0;
		Predicate<System.__Canon> predicate3 = default;
		object obj74 = default;
		UnityEngine.Object obj78 = default;
		OutOfMemoryException ex3 = default;
		object obj79 = default;
		int num11 = default;
		while (true)
		{
			if (predicate3 != null)
			{
				nint num9 = (nint)predicate3;
				// not recovered: Unmanaged memory load: [v1371 @ X8_v87 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1371 @ X8_v87 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0d36;
				}
				// not recovered: Unmanaged memory load: [v1371 @ X8_v87 (Il2CppClass<System.Predicate`1<System.__Canon>>)+90]
				object obj70 = (nint)0 + (nint)8;
				bool flag36 = flag20;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1409 @ X10_v37-8]
					object obj42 = 0;
					// not recovered: Unmanaged memory load: [v1409 @ X10_v37-8]
					bool flag37 = 0 < (nint)obj67;
					object obj44 = !flag37;
					// not recovered: Unmanaged memory load: [v1409 @ X10_v37-8]
					object obj46 = 0 - obj67;
					// not recovered: Unmanaged memory load: [v1409 @ X10_v37-8]
					if (0 == (nint)obj67)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1371 @ X8_v87 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
					num2 = (int)(-1);
					bool flag38 = num2 < 1;
					obj44 = !flag38;
					obj46 = num2 - 1;
					bool flag23 = obj46 == null;
					obj11 = obj70 + 16;
					flag20 = num2 != 1;
					obj70 = obj11;
					flag36 = flag20;
					if (flag20)
					{
						continue;
					}
					goto IL_0d36;
				}
				num2 = (int)obj70;
				object obj71 = num9 + obj70;
				object obj72 = obj71 + 304;
				obj11 = obj70;
				flag20 = flag36;
				num = (int)array2;
				goto IL_1726;
			}
			NullReferenceException ex2 = new NullReferenceException();
			num = (int)array2;
			goto IL_136f;
			IL_1726:
			// not recovered: Unmanaged memory load: [v1433 @ X0_v148+8]
			text = (string)0;
			// not recovered: Indirect call: [v1433 @ X0_v148] (should have been resolved before IL gen)
			object obj73 = obj74 & 1;
			if (obj73 == null)
			{
				break;
			}
			if (predicate3 == null)
			{
				goto IL_136f;
			}
			nint num10 = (nint)predicate3;
			// not recovered: Unmanaged memory load: [v1437 @ X8_v90 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
			num2 = 0;
			// not recovered: Unmanaged memory load: [v1437 @ X8_v90 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0e9b;
			}
			// not recovered: Unmanaged memory load: [v1437 @ X8_v90 (Il2CppClass<System.Predicate`1<System.__Canon>>)+90]
			object obj75 = (nint)0 + (nint)8;
			bool flag39 = flag20;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1471 @ X10_v32-8]
				bool flag40 = 0 < (nint)obj68;
				object obj44 = !flag40;
				// not recovered: Unmanaged memory load: [v1471 @ X10_v32-8]
				object obj46 = 0 - obj68;
				// not recovered: Unmanaged memory load: [v1471 @ X10_v32-8]
				if (0 == (nint)obj68)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1437 @ X8_v90 (Il2CppClass<System.Predicate`1<System.__Canon>>)+126]
				num2 = (int)(-1);
				bool flag41 = num2 < 1;
				obj44 = !flag41;
				obj46 = num2 - 1;
				bool flag23 = obj46 == null;
				obj11 = obj75 + 16;
				flag20 = num2 != 1;
				obj75 = obj11;
				flag39 = flag20;
				if (flag20)
				{
					continue;
				}
				goto IL_0e9b;
			}
			num2 = (int)obj75;
			object obj76 = num10 + obj75;
			object obj77 = obj76 + 304;
			obj11 = obj75;
			flag20 = flag39;
			goto IL_17ca;
			IL_0e9b:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_17ca;
			IL_17ca:
			// not recovered: Indirect call: [v1495 @ X0_v151] (should have been resolved before IL gen)
			bool flag42 = obj78;
			bool flag43 = !flag42;
			array2 = (Array)num;
			text = null;
			if (flag43)
			{
				continue;
			}
			bool flag44 = (object)obj78 == null;
			obj9 = (object)(&predicate);
			predicate = predicate3;
			ex3 = null;
			obj79 = 0;
			num11 = _3;
			text = null;
			_5 = (string)(object)report;
			if (!flag44)
			{
				bool flag45 = obj69 == null;
				object obj80 = !flag45;
				if (obj80 == null)
				{
					obj69 = 1;
				}
				// not recovered: Unmanaged memory load: [v1499 @ X0_v153 (UnityEngine.Object)+20]
				Badge badge = _0024bBlagq._0024YSajSS((string)0);
				bool flag46 = badge < Badge.Owner;
				object obj44 = !flag46;
				object obj46 = badge - 1;
				if (badge != Badge.Owner)
				{
					// not recovered: Unmanaged memory load: [v1499 @ X0_v153 (UnityEngine.Object)+20]
					Badge _8 = _0024bBlagq._0024YSajSS((string)0);
					bool flag47 = _0024bBlagq._0024pBMqOa(_8);
					bool flag48 = !flag47;
					array2 = (Array)num;
					text = null;
					if (flag48)
					{
						continue;
					}
				}
				// not recovered: Unmanaged memory load: [v1499 @ X0_v153 (UnityEngine.Object)+20]
				text = (string)0;
				// not recovered: Unmanaged memory load: [v1499 @ X0_v153 (UnityEngine.Object)+20]
				nint num12 = 0;
				// not recovered: Unmanaged memory load: [v260 @ X0_v137 (System.String)+18]
				((PlayerNetwork)obj61)._0024QVlDOa((string)num12, (byte[])(object)text13, 0, true);
				obj63 = 0;
				num7 = 1;
				array2 = (Array)(object)text13;
				// not recovered: Unmanaged memory load: [v260 @ X0_v137 (System.String)+18]
				flag2 = false;
				continue;
			}
			goto IL_13dc;
			IL_136f:
			NullReferenceException ex4 = new NullReferenceException();
			obj9 = (object)(&predicate);
			ex3 = null;
			obj79 = 0;
			num11 = _3;
			_5 = (string)(object)report;
			goto IL_13a3;
			IL_0d36:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_1726;
		}
		obj9 = (object)(&predicate);
		ex3 = null;
		obj79 = 0;
		num11 = _3;
		_5 = (string)(object)report;
		object obj81 = 12;
		goto IL_1927;
		IL_13b1:
		IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
		goto IL_13bf;
		IL_1887:
		bool flag49 = ex3 == null;
		object obj82 = !flag49;
		if (obj82 != null)
		{
			goto IL_13bf;
		}
		bool flag50 = obj79 == null;
		object obj83 = !flag50;
		ex = ex3;
		if (obj83 == null)
		{
			bool flag51 = (nint)obj81 == 12;
			num3 = num11;
			if (!flag51)
			{
				bool flag52 = obj81 == null;
				object obj84 = !flag52;
				num3 = num11;
				if (obj84 != null)
				{
					return;
				}
			}
			goto IL_11e5;
		}
		goto IL_13cd;
		IL_18d3:
		// not recovered: Unmanaged memory load: [v951 @ X0_v7+8]
		text = (string)0;
		// not recovered: Indirect call: [v951 @ X0_v7] (should have been resolved before IL gen)
		goto IL_1887;
		IL_13dc:
		NullReferenceException ex6 = new NullReferenceException();
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj79 = 1;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj85 = default;
			ex3 = (OutOfMemoryException)obj85;
		}
		obj81 = 0;
		goto IL_1927;
		IL_13a3:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_13b1;
		IL_0bf2:
		// not recovered: Method not found @186D9C8
		array2 = null;
		goto IL_164d;
	}

	[Token(Token = "0x600058B")]
	[Address(RVA = "0x1AC4A28", Offset = "0x1AC0A28", Length = "0x4B0")]
	private unsafe static void _0024YMMuzt(Report _1)
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if (!(UnityEngine.Object)obj3)
		{
			return;
		}
		Handle handle;
		if (obj3 != null)
		{
			if (!((RoomManager)obj3)._0024yOjqiO)
			{
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				if (instance2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v431 @ X0_v82+98]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v268 @ X8_v50+38]
					bool flag = (Handle)0 != null;
					bool flag2 = !flag;
					handle = null;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v268 @ X8_v50+38]
						if ((nint)0 == 0)
						{
							goto IL_05be;
						}
						// not recovered: Unmanaged memory load: [v268 @ X8_v50+38]
						ReportsInterface reportsInterface = ((PlatformInterface)0).GetReportsInterface();
						handle = reportsInterface;
					}
					goto IL_014e;
				}
			}
			else
			{
				bool flag3 = (Handle)(object)instance != null;
				bool flag4 = !flag3;
				object obj8 = !flag4;
				handle = null;
				if (obj8 == null)
				{
					goto IL_014e;
				}
			}
		}
		goto IL_05be;
		IL_05be:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05cc;
		IL_05cc:
		throw new IndexOutOfRangeException();
		IL_014e:
		bool flag5 = handle == null;
		bool flag6 = !flag5;
		object obj9 = !flag6;
		if (obj9 != null)
		{
			return;
		}
		if (_1 != null)
		{
			Utf8String productUserIdString = _1.target;
			ProductUserId productUserId = ProductUserId.FromString(productUserIdString);
			bool flag7 = productUserId == null;
			bool flag8 = !flag7;
			object obj10 = !flag8;
			if (obj10 != null)
			{
				return;
			}
			// not recovered: Method not found @1833880
			SendPlayerBehaviorReportOptions sendPlayerBehaviorReportOptions = default;
			object obj11 = (nint)(&sendPlayerBehaviorReportOptions) | (nint)8;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj12 = 0;
			object obj13 = ((_1.reason != 0) ? ((object)4) : ((object)7));
			object obj14 = _1.reason - 3;
			bool flag9 = obj14 == null;
			object obj15 = !flag9;
			object obj16 = ~obj15;
			if (obj16 == null)
			{
				object obj17 = obj13;
			}
			else
			{
				object obj17 = 1;
			}
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD8318]
			object obj18 = 0;
			object obj19 = obj18;
			// not recovered: Unmanaged memory load: [v487 @ X8_v22+98]
			object obj20 = 0;
			object obj21 = obj20;
			if (obj20 != null)
			{
				int reason = _1.reason;
				// not recovered: Unmanaged memory load: [v269 @ X8_v24+18]
				bool flag10 = (nint)reason < (nint)0;
				object obj22 = !flag10;
				if (obj22 == null)
				{
					string[] array = default;
					if (array == null)
					{
						goto IL_05be;
					}
					object obj23 = obj20 + _1.reason;
					object obj24 = array + 32;
					// not recovered: Unmanaged memory load: [v491 @ X8_v25+20]
					obj24 = 0;
					// not recovered: Method not found @1833880
					string text = _0024heeIMv._0024GSIWlx(136);
					object obj25 = array + 40;
					obj25 = text;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v362 @ X22_v11-10]
					bool flag11 = (nint)0 < (nint)2;
					object obj26 = !flag11;
					// not recovered: Unmanaged memory load: [v362 @ X22_v11-10]
					object obj27 = -2;
					bool flag12 = obj27 == null;
					object obj28 = ~obj26;
					object obj29 = obj28 | flag12;
					if (obj29 == null)
					{
						object obj30 = array + 48;
						obj30 = _1.name;
						// not recovered: Method not found @1833880
						string text2 = _0024heeIMv._0024GSIWlx(136);
						object obj31 = array + 56;
						obj31 = text2;
						// not recovered: Method not found @1833880
						string text3 = _0024CCyOOM._0024qoUIpY(_1.target);
						bool flag13 = array.Length < 4;
						object obj32 = !flag13;
						object obj33 = array.Length - 4;
						bool flag14 = obj33 == null;
						object obj34 = ~obj32;
						object obj35 = obj34 | flag14;
						if (obj35 == null)
						{
							object obj36 = array + 64;
							obj36 = text3;
							// not recovered: Method not found @1833880
							string text4 = string.Concat(array);
							Utf8String utf8String = text4;
							object obj37 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendPlayerBehaviorReportOptions, 24));
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CDA188]
							object obj38 = 0;
							object obj39 = obj38;
							// not recovered: Unmanaged memory load: [v548 @ X0_v63+98]
							object obj40 = 0;
							// not recovered: Unmanaged memory load: [v550 @ X8_v38+8]
							OnSendPlayerBehaviorReportCompleteCallback completionDelegate = (OnSendPlayerBehaviorReportCompleteCallback)0;
							// not recovered: Unmanaged memory load: [v550 @ X8_v38+8]
							bool flag15 = (nint)0 == 0;
							object obj41 = !flag15;
							if (obj41 == null)
							{
								// not recovered: Unmanaged memory load: [3CDA178]
								object obj42 = 0;
								object obj43 = default;
								OnSendPlayerBehaviorReportCompleteCallback onSendPlayerBehaviorReportCompleteCallback = new OnSendPlayerBehaviorReportCompleteCallback(obj40, (IntPtr)obj43);
								// not recovered: Unmanaged memory load: [3CDA180]
								obj43 = 0;
								object obj44 = obj38;
								// not recovered: Unmanaged memory load: [v569 @ X8_v42+98]
								object obj45 = 0;
								// not recovered: Unmanaged memory load: [v569 @ X8_v42+98]
								object obj46 = (nint)0 + (nint)8;
								// not recovered: Method not found @1833880
								completionDelegate = onSendPlayerBehaviorReportCompleteCallback;
							}
							if ((object)handle != null)
							{
								SendPlayerBehaviorReportOptions options = default;
								((ReportsInterface)handle).SendPlayerBehaviorReport(ref options, (object)null, completionDelegate);
								return;
							}
							goto IL_05be;
						}
					}
				}
				goto IL_05cc;
			}
		}
		goto IL_05be;
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x1AC4ED8", Offset = "0x1AC0ED8", Length = "0x464")]
	public unsafe static List<string> _0024pNLqVo()
	{
		// not recovered: Unmanaged memory load: [3CDA190]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4DB8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj4 = 0;
		object obj5 = new object();
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = obj3;
		list._002Ector();
		Sent sent = _0024WdBLpQ();
		bool flag = sent == null;
		int value = 0;
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)66646016;
		nint num2 = default;
		object obj9 = default;
		object obj12;
		object obj13;
		nint num4;
		Report report;
		Report report2 = default;
		List<System.__Canon>.Enumerator enumerator = default;
		IndexOutOfRangeException ex;
		if (!flag)
		{
			long num = _0024TuhcKq;
			bool flag2 = obj5 == null;
			value = 0;
			predicate = (Predicate<System.__Canon>)66646016;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CDA070]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CDA198]
				object obj8 = 0;
				Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj5, (IntPtr)obj8);
				num2 = (nint)obj8;
				bool flag3 = sent.list == null;
				value = 0;
				obj9 = 0;
				obj6 = obj5;
				predicate = predicate2;
				if (!flag3)
				{
					int num3 = ((List<System.__Canon>)(object)sent.list).RemoveAll(predicate2);
					bool flag4 = num3 < 1;
					obj6 = predicate2;
					string text = (string)num3;
					if (!flag4)
					{
						text = _0024heeIMv._0024GSIWlx(314);
						object obj10 = obj4;
						// not recovered: Unmanaged memory load: [v580 @ X8_v39+98]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v524 @ X8_v40+10]
						obj6 = 0;
						string _ = text;
						// not recovered: Unmanaged memory load: [v524 @ X8_v40+10]
						_0024JStfVL(_, 0);
					}
					Carried carried = _0024czAVBi();
					List<string> lines = carried.lines;
					bool flag5 = carried.lines == null;
					value = 0;
					obj9 = 0;
					num2 = 0;
					predicate = predicate2;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CD4DA8]
						obj12 = 0;
						predicate = (Predicate<System.__Canon>)(lines._size - 1);
						bool flag6 = lines._size < 1;
						value = 0;
						obj13 = 0;
						num4 = 0;
						if (flag6)
						{
							goto IL_083a;
						}
						// not recovered: Unmanaged memory load: [3CD91C0]
						object obj14 = 0;
						object obj16 = default;
						object obj15 = obj16;
						int num6 = default;
						int num5 = num6;
						object obj18 = default;
						object obj17 = obj18;
						value = 0;
						Dictionary<System.__Canon, int> dictionary2 = default;
						Dictionary<System.__Canon, int> dictionary = dictionary2;
						object obj19 = 0;
						obj9 = 0;
						num2 = 0;
						int num7 = (int)predicate;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+10]
							bool flag7 = (nint)0 == 0;
							obj16 = obj15;
							num6 = num5;
							obj18 = obj17;
							dictionary2 = dictionary;
							predicate = (Predicate<System.__Canon>)num7;
							if (flag7)
							{
								break;
							}
							object obj20 = obj4;
							// not recovered: Unmanaged memory load: [v658 @ X8_v27+98]
							object obj21 = 0;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+10]
							System.__Canon _Canon = ((List<System.__Canon>)0)[num7];
							// not recovered: Unmanaged memory load: [v230 @ X8_v28+28]
							bool flag8 = (nint)0 == 0;
							obj16 = obj15;
							num6 = num5;
							obj18 = obj17;
							num2 = 0;
							obj6 = num7;
							predicate = (Predicate<System.__Canon>)num7;
							if (flag8)
							{
								break;
							}
							obj9 = obj14;
							// not recovered: Unmanaged memory load: [v230 @ X8_v28+28]
							bool flag9 = ((Dictionary<System.__Canon, int>)0).TryGetValue(_Canon, out value);
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							bool flag10 = (nint)0 == 0;
							obj16 = obj15;
							num6 = num5;
							obj18 = obj17;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							dictionary2 = (Dictionary<System.__Canon, int>)0;
							num2 = (nint)(&value);
							obj6 = _Canon;
							predicate = (Predicate<System.__Canon>)num7;
							if (flag10)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							bool flag11 = ((List<bool>)0)[num7];
							bool flag12 = !flag11;
							object obj22 = !flag12;
							obj18 = ~obj22;
							object obj23 = ((obj18 != null) ? ((object)2) : ((object)4));
							object obj24 = value - obj23;
							bool flag13 = (nint)obj24 < 0;
							int num8 = value ^ obj23;
							int num9 = value ^ obj24;
							int num10 = num8 & num9;
							bool flag14 = num10 < 0;
							bool flag15 = flag13 == flag14;
							bool flag16 = !flag15;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							((List<bool>)0)[num7] = flag16;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							bool flag17 = (nint)0 == 0;
							obj16 = obj15;
							num6 = num5;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							dictionary2 = (Dictionary<System.__Canon, int>)0;
							obj9 = 0;
							num2 = (flag16 ? 1 : 0);
							obj6 = num7;
							predicate = (Predicate<System.__Canon>)num7;
							if (flag17)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							bool flag18 = ((List<bool>)0)[num7];
							bool flag19 = !flag18;
							num4 = 0;
							obj6 = num7;
							if (!flag19)
							{
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+10]
								bool flag20 = (nint)0 == 0;
								obj16 = obj15;
								num6 = num5;
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
								dictionary2 = (Dictionary<System.__Canon, int>)0;
								obj9 = 0;
								num2 = 0;
								obj6 = num7;
								predicate = (Predicate<System.__Canon>)num7;
								if (flag20)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+10]
								System.__Canon _Canon2 = ((List<System.__Canon>)0)[num7];
								bool flag21 = list == null;
								obj16 = obj15;
								num6 = num5;
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
								dictionary2 = (Dictionary<System.__Canon, int>)0;
								obj9 = 0;
								num2 = 0;
								obj6 = num7;
								predicate = (Predicate<System.__Canon>)num7;
								if (flag21)
								{
									break;
								}
								System.__Canon[] items = list._items;
								ex = (IndexOutOfRangeException)obj12;
								num6 = list._version + 1;
								list._version = num6;
								bool flag22 = list._items == null;
								obj16 = obj15;
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
								dictionary2 = (Dictionary<System.__Canon, int>)0;
								obj9 = 0;
								num2 = 0;
								obj6 = num7;
								predicate = (Predicate<System.__Canon>)num7;
								if (flag22)
								{
									break;
								}
								num6 = list._size;
								obj16 = items.Length;
								bool flag23 = list._size < items.Length;
								object obj25 = !flag23;
								if (obj25 == null)
								{
									int size = list._size + 1;
									list._size = size;
									ex = (IndexOutOfRangeException)items.Length;
									bool flag24 = list._size < items.Length;
									object obj26 = !flag24;
									report = report2;
									enumerator = (List<System.__Canon>.Enumerator)0;
									// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
									dictionary2 = (Dictionary<System.__Canon, int>)0;
									obj9 = 0;
									num2 = 0;
									obj6 = _Canon2;
									predicate = (Predicate<System.__Canon>)num7;
									if (obj26 != null)
									{
										goto IL_0b4d;
									}
									object obj27 = list._items + list._size;
									object obj28 = obj27 + 32;
									obj28 = _Canon2;
									// not recovered: Method not found @1833880
									num4 = 0;
								}
								else
								{
									object stackTrace = ((Exception)ex)._stackTrace;
									// not recovered: Unmanaged memory load: [v800 @ X8_v33 (System.Object)+58]
									num4 = 0;
									list.AddWithResize(_Canon2);
								}
								obj19++;
								obj15 = obj16;
								num5 = num6;
								obj6 = _Canon2;
							}
							predicate = (Predicate<System.__Canon>)(num7 - 1);
							bool flag25 = (nint)predicate < 1;
							obj16 = obj15;
							num6 = num5;
							// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
							dictionary2 = (Dictionary<System.__Canon, int>)0;
							obj13 = 0;
							if (!flag25)
							{
								bool flag26 = (nint)obj19 < 8;
								obj16 = obj15;
								num6 = num5;
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
								dictionary2 = (Dictionary<System.__Canon, int>)0;
								obj13 = 0;
								obj17 = obj18;
								// not recovered: Unmanaged memory load: [v208 @ X0_v43 ($lPEDlQ+Carried)+18]
								dictionary = (Dictionary<System.__Canon, int>)0;
								obj9 = 0;
								num2 = num4;
								num7 = (int)predicate;
								if (flag26)
								{
									continue;
								}
							}
							goto IL_083a;
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		report = report2;
		enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_0b31;
		IL_0e46:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		List<string> result = default;
		return result;
		IL_0ad4:
		bool flag27 = report == null;
		object obj29 = !flag27;
		obj9 = obj13;
		num2 = num4;
		if (obj29 == null)
		{
			return (List<string>)(object)list;
		}
		goto IL_0b5b;
		IL_0b31:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0b3f;
		IL_0b5b:
		// not recovered: Method not found @186C100
		object obj30;
		object obj31 = default;
		OutOfMemoryException ex4;
		if ((nint)obj6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			report = (Report)1;
			obj30 = obj31;
		}
		else
		{
			bool flag28 = (nint)obj6 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag28)
			{
				goto IL_0e46;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj30 = obj32;
			// not recovered: Method not found @3AE3D80
			obj31 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag29 = obj30 == null;
		obj13 = obj9;
		num4 = num2;
		obj6 = null;
		IndexOutOfRangeException ex7 = default;
		IndexOutOfRangeException ex6 = ex7;
		if (flag29)
		{
			goto IL_0ad4;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		obj6 = null;
		ex4 = ex8;
		goto IL_0e46;
		IL_0b4d:
		ex6 = new IndexOutOfRangeException();
		goto IL_0b5b;
		IL_0b3f:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		goto IL_0b4d;
		IL_083a:
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)sent.list).GetEnumerator();
		ex = (IndexOutOfRangeException)(&enumerator);
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator4;
		while (enumerator.MoveNext())
		{
			string text2 = _0024TbmRRk(report2);
			bool flag30 = list == null;
			report = null;
			enumerator = enumerator3;
			obj31 = 0;
			enumerator4 = enumerator3;
			ex7 = (IndexOutOfRangeException)(&enumerator);
			obj9 = obj13;
			num2 = num4;
			obj6 = text2;
			if (!flag30)
			{
				System.__Canon[] items2 = list._items;
				ex = (IndexOutOfRangeException)obj12;
				int num6 = list._version + 1;
				list._version = num6;
				bool flag31 = list._items == null;
				report = null;
				enumerator = enumerator3;
				obj31 = 0;
				enumerator4 = enumerator3;
				ex7 = (IndexOutOfRangeException)(&enumerator);
				obj9 = obj13;
				num2 = num4;
				obj6 = text2;
				if (!flag31)
				{
					num6 = list._size;
					bool flag32 = list._size < items2.Length;
					object obj33 = !flag32;
					if (obj33 == null)
					{
						int size2 = list._size + 1;
						list._size = size2;
						ex = (IndexOutOfRangeException)items2.Length;
						bool flag33 = list._size < items2.Length;
						object obj34 = !flag33;
						report = null;
						enumerator = enumerator3;
						obj31 = 0;
						enumerator4 = enumerator3;
						ex7 = (IndexOutOfRangeException)(&enumerator);
						obj9 = obj13;
						num2 = num4;
						obj6 = text2;
						if (obj34 == null)
						{
							object obj35 = list._items + list._size;
							object obj36 = obj35 + 32;
							obj36 = text2;
							// not recovered: Method not found @1833880
							continue;
						}
						goto IL_0b3f;
					}
					object stackTrace2 = ((Exception)ex)._stackTrace;
					// not recovered: Unmanaged memory load: [v673 @ X8_v25 (System.Object)+58]
					num4 = 0;
					list.AddWithResize((System.__Canon)(object)text2);
					continue;
				}
			}
			goto IL_0b31;
		}
		// not recovered: Method not found @277284C
		report = null;
		enumerator = enumerator3;
		obj31 = 0;
		enumerator4 = enumerator3;
		ex7 = (IndexOutOfRangeException)(&enumerator);
		obj6 = null;
		ex6 = (IndexOutOfRangeException)(&enumerator);
		goto IL_0ad4;
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x1AC5344", Offset = "0x1AC1344", Length = "0x178")]
	private static Carried _0024czAVBi()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+20]
		Carried carried = (Carried)0;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+20]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			string text = _0024heeIMv._0024GSIWlx(321);
			// not recovered: Unmanaged memory load: [3CDA1A8]
			object obj5 = 0;
			// not recovered: Method not found @1DA7EDC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v162 @ X8_v22+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v162 @ X8_v22+98]
			object obj8 = (nint)0 + (nint)32;
			// not recovered: Method not found @1833880
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v189 @ X8_v24+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v190 @ X8_v25+20]
			carried = (Carried)0;
			// not recovered: Unmanaged memory load: [v190 @ X8_v25+20]
			bool flag2 = (nint)0 == 0;
			// not recovered: Unmanaged memory load: [v190 @ X8_v25+20]
			Carried carried2 = (Carried)0;
			if (flag2)
			{
				goto IL_02d0;
			}
		}
		object obj18;
		do
		{
			List<bool> posted = carried.posted;
			bool flag3 = carried.posted == null;
			Carried carried2 = carried;
			if (flag3)
			{
				break;
			}
			List<string> lines = carried.lines;
			bool flag4 = carried.lines == null;
			carried2 = carried;
			if (flag4)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+18]
			bool flag5 = (nint)0 >= (nint)lines._size;
			carried2 = carried;
			if (!flag5)
			{
				// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+10]
				carried2 = (Carried)0;
				// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+1C]
				object obj11 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+10]
				if ((nint)0 == 0)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+18]
				bool flag6 = 0 < (nint)carried2.posted;
				object obj12 = !flag6;
				if (obj12 == null)
				{
					// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+18]
					object obj13 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+18]
					bool flag7 = 0 < (nint)carried2.posted;
					object obj14 = !flag7;
					if (obj14 != null)
					{
						return (Carried)(object)new IndexOutOfRangeException();
					}
					// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+10]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v119 @ X0_v10 (System.Collections.Generic.List`1<System.Boolean>)+18]
					object obj15 = num + 0;
					_ = 0;
				}
				else
				{
					carried.posted.AddWithResize(false);
				}
				object obj16 = obj;
				// not recovered: Unmanaged memory load: [v238 @ X8_v12+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v239 @ X8_v13+20]
				carried2 = (Carried)0;
				// not recovered: Unmanaged memory load: [v239 @ X8_v13+20]
				bool flag8 = (nint)0 == 0;
				obj18 = !flag8;
				// not recovered: Unmanaged memory load: [v239 @ X8_v13+20]
				carried = (Carried)0;
				continue;
			}
			return carried2;
		}
		while (obj18 != null);
		goto IL_02d0;
		IL_02d0:
		throw new NullReferenceException();
	}

	[Token(Token = "0x600058E")]
	[Address(RVA = "0x1AC54BC", Offset = "0x1AC14BC", Length = "0x568")]
	public unsafe static void _0024poRTAn(List<string> _1)
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v67 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v4+28]
		bool flag = (nint)0 == 0;
		Carried _2 = (Carried)66646016;
		Carried carried;
		string text;
		int num2;
		long num3 = default;
		long num4;
		int num5 = default;
		int num7 = default;
		long num8 = default;
		object obj6 = default;
		object obj8;
		int num9;
		long num10;
		object obj4;
		nint num = default;
		if (!flag)
		{
			// not recovered: Method not found @26BF84C
			carried = _0024czAVBi();
			text = SessionRules._0024ticQTo();
			List<string> lines = carried.lines;
			bool flag2 = carried.lines == null;
			num = unchecked((nint)null);
			_2 = carried;
			if (!flag2)
			{
				num2 = lines._size;
				if (lines._size >= 1)
				{
					num3 = 0L;
					num = unchecked((nint)null);
					while (true)
					{
						num4 = _0024TuhcKq;
						bool flag3 = carried.lines == null;
						obj4 = 345600;
						num5 = num2;
						_2 = carried;
						if (flag3)
						{
							break;
						}
						num5 = num2 - 1;
						System.__Canon _3 = ((List<System.__Canon>)(object)carried.lines)[num5];
						long num6 = _0024ebuTcU((string)(object)_3);
						object obj5 = num4 - num6;
						bool flag4 = (nint)obj5 < 345600;
						num7 = 0;
						num = num5;
						if (!flag4)
						{
							bool flag5 = carried.lines == null;
							num7 = 0;
							num8 = num4;
							obj4 = 345600;
							num = num5;
							_2 = carried;
							if (flag5)
							{
								break;
							}
							((List<System.__Canon>)(object)carried.lines).RemoveAt(num5);
							bool flag6 = carried.posted == null;
							num7 = 0;
							num8 = num4;
							obj4 = 345600;
							num = num5;
							_2 = carried;
							if (flag6)
							{
								break;
							}
							carried.posted.RemoveAt(num5);
							num7 = 0;
							num3 = 1L;
							num = num5;
						}
						bool flag7 = num5 == 0;
						obj6 = !flag7;
						bool flag8 = num5 > 0;
						num8 = num4;
						num2 = num5;
						if (flag8)
						{
							continue;
						}
						goto IL_0203;
					}
				}
				else
				{
					bool flag9 = _1 == null;
					object obj7 = !flag9;
					obj8 = obj6;
					num9 = num7;
					num10 = 0L;
					num3 = 0L;
					num5 = lines._size;
					num = unchecked((nint)null);
					_2 = carried;
					if (obj7 != null)
					{
						goto IL_0259;
					}
				}
			}
		}
		goto IL_118d;
		IL_11b6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_11c4;
		IL_11c4:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_11d2;
		IL_11fc:
		// not recovered: Method not found @186C100
		goto IL_120b;
		IL_11d2:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_11e0;
		IL_120b:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_1219;
		IL_1227:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1235;
		IL_11ee:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		goto IL_11fc;
		IL_1235:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1243;
		IL_1243:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_1251;
		IL_1090:
		List<string> list;
		bool flag10 = list == null;
		object obj9 = !flag10;
		obj6 = obj8;
		num7 = num9;
		num3 = num10;
		num5 = num2;
		if (obj9 == null)
		{
			long num11 = num8 & 1;
			if (num11 != 0)
			{
				string _4 = _0024heeIMv._0024GSIWlx(321);
				_0024JStfVL(_4, _2);
			}
			return;
		}
		goto IL_11fc;
		IL_0203:
		bool flag11 = _1 == null;
		obj8 = obj6;
		num9 = num7;
		num10 = num3;
		num2 = num5;
		num8 = num4;
		obj4 = 345600;
		_2 = carried;
		if (!flag11)
		{
			goto IL_0259;
		}
		goto IL_118d;
		IL_118d:
		NullReferenceException ex9 = new NullReferenceException();
		int value = 0;
		List<string> list2 = default;
		list = list2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_11b6;
		IL_0259:
		// not recovered: Unmanaged memory load: [3CD91C0]
		obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD6230]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [3CD4DB0]
		object obj11 = 0;
		List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
		value = 0;
		IndexOutOfRangeException ex10 = (IndexOutOfRangeException)(&enumerator);
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj14 = default;
		IndexOutOfRangeException ex11 = default;
		List<System.__Canon>.Enumerator enumerator4;
		while (enumerator.MoveNext())
		{
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v808 @ X8_v33+98]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v303 @ X8_v34+28]
			bool flag12 = (nint)0 == 0;
			obj6 = obj8;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = num9;
			num8 = num10;
			num3 = num10;
			num5 = num2;
			num = unchecked((nint)null);
			_2 = carried;
			if (flag12)
			{
				goto IL_11c4;
			}
			object obj15 = obj4;
			// not recovered: Unmanaged memory load: [v303 @ X8_v34+28]
			bool flag13 = ((Dictionary<System.__Canon, int>)0).TryGetValue((System.__Canon)(object)list2, out value);
			object obj16 = obj;
			// not recovered: Unmanaged memory load: [v936 @ X8_v35+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v349 @ X8_v36+28]
			bool flag14 = (nint)0 == 0;
			obj6 = obj8;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = (int)(&value);
			num8 = num10;
			num3 = num10;
			num5 = num2;
			num = (nint)list2;
			_2 = carried;
			if (flag14)
			{
				goto IL_11d2;
			}
			obj15 = obj10;
			num7 = value + 1;
			// not recovered: Unmanaged memory load: [v349 @ X8_v36+28]
			((Dictionary<System.__Canon, int>)0)[(System.__Canon)(object)list2] = num7;
			bool flag15 = list2 == null;
			obj6 = obj8;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num8 = num10;
			num3 = num10;
			num5 = num2;
			num = (nint)list2;
			_2 = carried;
			if (flag15)
			{
				goto IL_11b6;
			}
			string[] array = ((string)(object)list2).Split('|', StringSplitOptions.None);
			bool flag16 = value == 0;
			obj8 = !flag16;
			bool flag17 = value > 0;
			obj15 = 0;
			num9 = 0;
			if (flag17)
			{
				continue;
			}
			object obj18 = list2._items - 240;
			bool flag18 = obj18 == null;
			obj8 = !flag18;
			bool flag19 = (nint)list2._items > 240;
			obj15 = 0;
			num9 = 0;
			if (flag19)
			{
				continue;
			}
			bool flag20 = array == null;
			obj6 = obj8;
			obj15 = 0;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = 0;
			num8 = num10;
			num3 = num10;
			num5 = (int)array;
			num = 124;
			_2 = carried;
			if (flag20)
			{
				goto IL_11e0;
			}
			bool flag21 = array.Length < 8;
			obj15 = 0;
			num9 = 0;
			num2 = (int)array;
			if (flag21)
			{
				continue;
			}
			bool flag22 = array[7] == text;
			bool flag23 = !flag22;
			object obj19 = !flag23;
			obj15 = 0;
			num9 = 0;
			num2 = (int)array;
			if (obj19 != null)
			{
				continue;
			}
			object obj20 = array.Length & 0xFFFFFFFEL;
			bool flag24 = obj20 == null;
			obj6 = obj8;
			obj15 = 0;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = 0;
			num8 = num10;
			num3 = num10;
			num5 = (int)array;
			num = (nint)text;
			_2 = carried;
			if (flag24)
			{
				goto IL_11ee;
			}
			bool flag25 = array[1] == text;
			bool flag26 = !flag25;
			object obj21 = !flag26;
			obj15 = 0;
			num9 = 0;
			num2 = (int)array;
			if (obj21 != null)
			{
				continue;
			}
			bool flag27 = carried.lines == null;
			obj6 = obj8;
			obj15 = 0;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = 0;
			num8 = num10;
			num3 = num10;
			num5 = (int)array;
			num = (nint)text;
			_2 = carried;
			if (flag27)
			{
				goto IL_120b;
			}
			num9 = (int)obj11;
			bool flag28 = ((List<System.__Canon>)(object)carried.lines).Contains((System.__Canon)(object)list2);
			bool flag29 = !flag28;
			object obj22 = !flag29;
			obj15 = 0;
			num2 = (int)array;
			if (obj22 != null)
			{
				continue;
			}
			long num12 = _0024TuhcKq;
			long num13 = _0024ebuTcU((string)(object)list2);
			object obj23 = num12 + -21521;
			object obj24 = obj23 - num13;
			object obj25 = obj24 + 3600;
			bool flag30 = (nint)obj25 < -21521;
			object obj26 = !flag30;
			object obj27 = ~obj26;
			obj15 = 0;
			num2 = (int)num12;
			if (obj27 != null)
			{
				continue;
			}
			List<System.__Canon> lines2 = (List<System.__Canon>)(object)carried.lines;
			bool flag31 = carried.lines == null;
			obj6 = obj8;
			obj15 = 0;
			list = null;
			enumerator = enumerator3;
			obj14 = 0;
			enumerator4 = enumerator3;
			ex11 = (IndexOutOfRangeException)(&enumerator);
			num7 = (int)obj11;
			num8 = num10;
			num3 = num10;
			num5 = (int)num12;
			num = (nint)list2;
			_2 = carried;
			if (!flag31)
			{
				bool flag32 = lines2._size < 24;
				nint num14 = (nint)list2;
				List<System.__Canon> lines3 = (List<System.__Canon>)(object)carried.lines;
				if (!flag32)
				{
					((List<System.__Canon>)(object)carried.lines).RemoveAt(0);
					bool flag33 = carried.posted == null;
					obj6 = obj8;
					obj15 = 0;
					list = null;
					enumerator = enumerator3;
					obj14 = 0;
					enumerator4 = enumerator3;
					ex11 = (IndexOutOfRangeException)(&enumerator);
					num7 = 0;
					num8 = num10;
					num3 = num10;
					num5 = (int)num12;
					num = unchecked((nint)null);
					_2 = carried;
					if (flag33)
					{
						goto IL_1243;
					}
					carried.posted.RemoveAt(0);
					lines3 = (List<System.__Canon>)(object)carried.lines;
					bool flag34 = carried.lines == null;
					num9 = 0;
					num14 = unchecked((nint)null);
					obj6 = obj8;
					obj15 = 0;
					list = null;
					enumerator = enumerator3;
					obj14 = 0;
					enumerator4 = enumerator3;
					ex11 = (IndexOutOfRangeException)(&enumerator);
					num7 = 0;
					num8 = num10;
					num3 = num10;
					num5 = (int)num12;
					num = unchecked((nint)null);
					_2 = carried;
					if (flag34)
					{
						goto IL_1227;
					}
				}
				System.__Canon[] items = lines3._items;
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj28 = 0;
				int version = lines3._version + 1;
				ex10 = (IndexOutOfRangeException)obj28;
				lines3._version = version;
				bool flag35 = lines3._items == null;
				obj6 = obj8;
				obj15 = 0;
				list = null;
				enumerator = enumerator3;
				obj14 = 0;
				enumerator4 = enumerator3;
				ex11 = (IndexOutOfRangeException)(&enumerator);
				num7 = num9;
				num8 = num10;
				num3 = num10;
				num5 = (int)num12;
				num = num14;
				_2 = carried;
				if (!flag35)
				{
					version = lines3._size;
					bool flag36 = lines3._size < items.Length;
					object obj29 = !flag36;
					if (obj29 == null)
					{
						int size = lines3._size + 1;
						lines3._size = size;
						ex10 = (IndexOutOfRangeException)items.Length;
						bool flag37 = lines3._size < items.Length;
						object obj30 = !flag37;
						obj6 = obj8;
						obj15 = 0;
						list = null;
						enumerator = enumerator3;
						obj14 = 0;
						enumerator4 = enumerator3;
						ex11 = (IndexOutOfRangeException)(&enumerator);
						num7 = num9;
						num8 = num10;
						num3 = num10;
						num5 = (int)num12;
						num = num14;
						_2 = carried;
						if (obj30 != null)
						{
							goto IL_1251;
						}
						object obj31 = lines3._items + lines3._size;
						object obj32 = obj31 + 32;
						obj32 = list2;
						// not recovered: Method not found @1833880
						num = (nint)list2;
					}
					else
					{
						object stackTrace = ((Exception)ex10)._stackTrace;
						// not recovered: Unmanaged memory load: [v1162 @ X8_v51 (System.Object)+58]
						num9 = 0;
						lines3.AddWithResize((System.__Canon)(object)list2);
						num = (nint)list2;
					}
					List<bool> posted = carried.posted;
					bool flag38 = carried.posted == null;
					obj6 = obj8;
					obj15 = 0;
					list = null;
					enumerator = enumerator3;
					obj14 = 0;
					enumerator4 = enumerator3;
					ex11 = (IndexOutOfRangeException)(&enumerator);
					num7 = num9;
					num8 = num10;
					num3 = num10;
					num5 = (int)num12;
					_2 = carried;
					if (!flag38)
					{
						// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+10]
						object obj33 = 0;
						// not recovered: Unmanaged memory load: [3CDA1A0]
						object obj34 = 0;
						// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+1C]
						version = (int)((nint)0 + (nint)1);
						ex10 = (IndexOutOfRangeException)obj34;
						// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+10]
						bool flag39 = (nint)0 == 0;
						obj6 = obj8;
						obj15 = 0;
						list = null;
						enumerator = enumerator3;
						obj14 = 0;
						enumerator4 = enumerator3;
						ex11 = (IndexOutOfRangeException)(&enumerator);
						num7 = num9;
						num8 = num10;
						num3 = num10;
						num5 = (int)num12;
						_2 = carried;
						if (!flag39)
						{
							// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+18]
							version = 0;
							// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+18]
							nint num15 = 0;
							// not recovered: Unmanaged memory load: [v742 @ X8_v48+18]
							bool flag40 = num15 < 0;
							object obj35 = !flag40;
							if (obj35 == null)
							{
								// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+18]
								object obj36 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v742 @ X8_v48+18]
								ex10 = (IndexOutOfRangeException)0;
								// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+18]
								nint num16 = 0;
								// not recovered: Unmanaged memory load: [v742 @ X8_v48+18]
								bool flag41 = num16 < 0;
								object obj37 = !flag41;
								obj6 = obj8;
								obj15 = 0;
								list = null;
								enumerator = enumerator3;
								obj14 = 0;
								enumerator4 = enumerator3;
								ex11 = (IndexOutOfRangeException)(&enumerator);
								num7 = num9;
								num8 = num10;
								num3 = num10;
								num5 = (int)num12;
								_2 = carried;
								if (obj37 == null)
								{
									// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+10]
									nint num17 = 0;
									// not recovered: Unmanaged memory load: [v680 @ X0_v83 (System.Collections.Generic.List`1<System.Boolean>)+18]
									object obj38 = num17 + 0;
									_ = 0;
									obj15 = 0;
									num10 = 1L;
									num2 = (int)num12;
									continue;
								}
								goto IL_125f;
							}
							object stackTrace2 = ((Exception)ex10)._stackTrace;
							// not recovered: Unmanaged memory load: [v691 @ X8_v49 (System.Object)+58]
							num9 = 0;
							carried.posted.AddWithResize(false);
							obj15 = 0;
							num10 = 1L;
							num2 = (int)num12;
							continue;
						}
					}
					goto IL_1219;
				}
				goto IL_1227;
			}
			goto IL_1235;
		}
		// not recovered: Method not found @277284C
		list = null;
		enumerator = enumerator3;
		obj14 = 0;
		enumerator4 = enumerator3;
		ex11 = (IndexOutOfRangeException)(&enumerator);
		num8 = num10;
		num = unchecked((nint)null);
		ex6 = (IndexOutOfRangeException)(&enumerator);
		_2 = carried;
		goto IL_1090;
		IL_1251:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		goto IL_125f;
		IL_11e0:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_11ee;
		IL_125f:
		IndexOutOfRangeException ex14 = new IndexOutOfRangeException();
		object obj39;
		IndexOutOfRangeException ex15;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			list = (List<string>)1;
			obj39 = obj14;
		}
		else
		{
			bool flag42 = num != 1;
			ex15 = ex14;
			if (flag42)
			{
				goto IL_1400;
			}
			// not recovered: Method not found @3AE3D70
			object obj40 = default;
			obj39 = obj40;
			// not recovered: Method not found @3AE3D80
			obj14 = obj40;
		}
		// not recovered: Method not found @277284C
		bool flag43 = obj39 == null;
		obj8 = obj6;
		num9 = num7;
		num10 = num3;
		num2 = num5;
		num = unchecked((nint)null);
		ex6 = ex11;
		if (flag43)
		{
			goto IL_1090;
		}
		OutOfMemoryException ex16 = new OutOfMemoryException();
		ex15 = (IndexOutOfRangeException)(object)ex16;
		num = unchecked((nint)null);
		goto IL_1400;
		IL_1400:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1219:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_1227;
	}

	[Token(Token = "0x600058F")]
	[Address(RVA = "0x1AC5A24", Offset = "0x1AC1A24", Length = "0x58")]
	private static long _0024ebuTcU(string _1)
	{
		if (_1 != null)
		{
			string[] array = _1.Split('|');
			if (array != null)
			{
				if (array.Length < 5)
				{
					return 0L;
				}
				bool flag = long.TryParse(array[4], out var result);
				bool flag2 = !flag;
				object obj = !flag2;
				object obj2 = ~obj;
				if (obj2 == null)
				{
					return result;
				}
				return 0L;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (long)ex;
	}

	[Token(Token = "0x6000590")]
	[Address(RVA = "0x1AC45AC", Offset = "0x1AC05AC", Length = "0x47C")]
	private unsafe static string _0024TbmRRk(Report _1)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		if (_1 != null && array != null)
		{
			if (array.Length != 0)
			{
				object obj2 = array + 32;
				obj2 = _1.id;
				// not recovered: Method not found @1833880
				string text = _0024heeIMv._0024GSIWlx(270);
				object obj3 = array.Length & 0xFFFFFFFEL;
				if (obj3 != null)
				{
					object obj4 = array + 40;
					obj4 = text;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v352 @ X21_v8-10]
					bool flag = (nint)0 < (nint)2;
					object obj5 = !flag;
					// not recovered: Unmanaged memory load: [v352 @ X21_v8-10]
					object obj6 = -2;
					bool flag2 = obj6 == null;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag2;
					if (obj8 == null)
					{
						object obj9 = array + 48;
						obj9 = _1.target;
						// not recovered: Method not found @1833880
						string text2 = _0024heeIMv._0024GSIWlx(270);
						// not recovered: Unmanaged memory load: [v353 @ X21_v10-18]
						object obj10 = 0 & 0xFFFFFFFCL;
						if (obj10 != null)
						{
							object obj11 = array + 56;
							obj11 = text2;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v354 @ X21_v12-20]
							bool flag3 = (nint)0 < (nint)4;
							object obj12 = !flag3;
							// not recovered: Unmanaged memory load: [v354 @ X21_v12-20]
							object obj13 = -4;
							bool flag4 = obj13 == null;
							object obj14 = ~obj12;
							object obj15 = obj14 | flag4;
							if (obj15 == null)
							{
								object obj16 = array + 64;
								obj16 = _1.name;
								// not recovered: Method not found @1833880
								string text3 = _0024heeIMv._0024GSIWlx(270);
								// not recovered: Unmanaged memory load: [v355 @ X21_v14-28]
								bool flag5 = (nint)0 < (nint)5;
								object obj17 = !flag5;
								// not recovered: Unmanaged memory load: [v355 @ X21_v14-28]
								object obj18 = -5;
								bool flag6 = obj18 == null;
								object obj19 = ~obj17;
								object obj20 = obj19 | flag6;
								if (obj20 == null)
								{
									object obj21 = array + 72;
									obj21 = text3;
									// not recovered: Method not found @1833880
									int num = _1 + 40;
									string text4 = ((int*)num)->ToString();
									// not recovered: Unmanaged memory load: [v356 @ X21_v16-30]
									bool flag7 = (nint)0 < (nint)6;
									object obj22 = !flag7;
									// not recovered: Unmanaged memory load: [v356 @ X21_v16-30]
									object obj23 = -6;
									bool flag8 = obj23 == null;
									object obj24 = ~obj22;
									object obj25 = obj24 | flag8;
									if (obj25 == null)
									{
										object obj26 = array + 80;
										obj26 = text4;
										// not recovered: Method not found @1833880
										string text5 = _0024heeIMv._0024GSIWlx(270);
										// not recovered: Unmanaged memory load: [v357 @ X21_v18-38]
										object obj27 = 0 & 0xFFFFFFF8L;
										if (obj27 != null)
										{
											object obj28 = array + 88;
											obj28 = text5;
											// not recovered: Method not found @1833880
											long num2 = _1 + 48;
											string text6 = ((long*)num2)->ToString();
											// not recovered: Unmanaged memory load: [v358 @ X21_v20-40]
											bool flag9 = (nint)0 < (nint)8;
											object obj29 = !flag9;
											// not recovered: Unmanaged memory load: [v358 @ X21_v20-40]
											object obj30 = -8;
											bool flag10 = obj30 == null;
											object obj31 = ~obj29;
											object obj32 = obj31 | flag10;
											if (obj32 == null)
											{
												object obj33 = array + 96;
												obj33 = text6;
												// not recovered: Method not found @1833880
												string text7 = _0024heeIMv._0024GSIWlx(270);
												// not recovered: Unmanaged memory load: [v359 @ X21_v22-48]
												bool flag11 = (nint)0 < (nint)9;
												object obj34 = !flag11;
												// not recovered: Unmanaged memory load: [v359 @ X21_v22-48]
												object obj35 = -9;
												bool flag12 = obj35 == null;
												object obj36 = ~obj34;
												object obj37 = obj36 | flag12;
												if (obj37 == null)
												{
													object obj38 = array + 104;
													obj38 = text7;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v360 @ X21_v24-50]
													bool flag13 = (nint)0 < (nint)10;
													object obj39 = !flag13;
													// not recovered: Unmanaged memory load: [v360 @ X21_v24-50]
													object obj40 = -10;
													bool flag14 = obj40 == null;
													object obj41 = ~obj39;
													object obj42 = obj41 | flag14;
													if (obj42 == null)
													{
														object obj43 = array + 112;
														obj43 = _1.room;
														// not recovered: Method not found @1833880
														string text8 = _0024heeIMv._0024GSIWlx(270);
														// not recovered: Unmanaged memory load: [v361 @ X21_v26-58]
														bool flag15 = (nint)0 < (nint)11;
														object obj44 = !flag15;
														// not recovered: Unmanaged memory load: [v361 @ X21_v26-58]
														object obj45 = -11;
														bool flag16 = obj45 == null;
														object obj46 = ~obj44;
														object obj47 = obj46 | flag16;
														if (obj47 == null)
														{
															object obj48 = array + 120;
															obj48 = text8;
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [v362 @ X21_v28-60]
															bool flag17 = (nint)0 < (nint)12;
															object obj49 = !flag17;
															// not recovered: Unmanaged memory load: [v362 @ X21_v28-60]
															object obj50 = -12;
															bool flag18 = obj50 == null;
															object obj51 = ~obj49;
															object obj52 = obj51 | flag18;
															if (obj52 == null)
															{
																object obj53 = array + 128;
																obj53 = _1.by;
																// not recovered: Method not found @1833880
																string text9 = _0024heeIMv._0024GSIWlx(270);
																// not recovered: Unmanaged memory load: [v363 @ X21_v30-68]
																bool flag19 = (nint)0 < (nint)13;
																object obj54 = !flag19;
																// not recovered: Unmanaged memory load: [v363 @ X21_v30-68]
																object obj55 = -13;
																bool flag20 = obj55 == null;
																object obj56 = ~obj54;
																object obj57 = obj56 | flag20;
																if (obj57 == null)
																{
																	object obj58 = array + 136;
																	obj58 = text9;
																	// not recovered: Method not found @1833880
																	string text10 = SessionRules._0024ticQTo();
																	// not recovered: Unmanaged memory load: [v364 @ X21_v32-70]
																	bool flag21 = (nint)0 < (nint)14;
																	object obj59 = !flag21;
																	// not recovered: Unmanaged memory load: [v364 @ X21_v32-70]
																	object obj60 = -14;
																	bool flag22 = obj60 == null;
																	object obj61 = ~obj59;
																	object obj62 = obj61 | flag22;
																	if (obj62 == null)
																	{
																		object obj63 = array + 144;
																		obj63 = text10;
																		// not recovered: Method not found @1833880
																		string text11 = _0024heeIMv._0024GSIWlx(270);
																		// not recovered: Unmanaged memory load: [v365 @ X21_v34-78]
																		object obj64 = 0 & 0xFFFFFFF0L;
																		if (obj64 != null)
																		{
																			object obj65 = array + 152;
																			obj65 = text11;
																			// not recovered: Method not found @1833880
																			string text12 = _0024ouJYqF(_1.target);
																			bool flag23 = array.Length < 16;
																			object obj66 = !flag23;
																			object obj67 = array.Length - 16;
																			bool flag24 = obj67 == null;
																			object obj68 = ~obj66;
																			object obj69 = obj68 | flag24;
																			if (obj69 == null)
																			{
																				object obj70 = array + 160;
																				obj70 = text12;
																				// not recovered: Method not found @1833880
																				string text13 = _0024heeIMv._0024GSIWlx(270);
																				// not recovered: Unmanaged memory load: [v367 @ X21_v39-88]
																				bool flag25 = (nint)0 < (nint)17;
																				object obj71 = !flag25;
																				// not recovered: Unmanaged memory load: [v367 @ X21_v39-88]
																				object obj72 = -17;
																				bool flag26 = obj72 == null;
																				object obj73 = ~obj71;
																				object obj74 = obj73 | flag26;
																				if (obj74 == null)
																				{
																					object obj75 = array + 168;
																					obj75 = text13;
																					// not recovered: Method not found @1833880
																					string text15;
																					if (~(_1.auto ? 1u : 0u) == 0)
																					{
																						string text14 = _0024heeIMv._0024GSIWlx(322);
																						text15 = text14;
																					}
																					else
																					{
																						// not recovered: Unmanaged memory load: [3CD4A78]
																						object obj76 = 0;
																						text15 = (string)obj76;
																					}
																					bool flag27 = array.Length < 18;
																					object obj77 = !flag27;
																					object obj78 = array.Length - 18;
																					bool flag28 = obj78 == null;
																					object obj79 = ~obj77;
																					object obj80 = obj79 | flag28;
																					if (obj80 == null)
																					{
																						object obj81 = array + 176;
																						obj81 = text15;
																						// not recovered: Method not found @1833880
																						string text16 = _0024heeIMv._0024GSIWlx(270);
																						// not recovered: Unmanaged memory load: [v368 @ X21_v41-98]
																						bool flag29 = (nint)0 < (nint)19;
																						object obj82 = !flag29;
																						// not recovered: Unmanaged memory load: [v368 @ X21_v41-98]
																						object obj83 = -19;
																						bool flag30 = obj83 == null;
																						object obj84 = ~obj82;
																						object obj85 = obj84 | flag30;
																						if (obj85 == null)
																						{
																							object obj86 = array + 184;
																							obj86 = text16;
																							// not recovered: Method not found @1833880
																							// not recovered: Unmanaged memory load: [v369 @ X21_v43-A0]
																							bool flag31 = (nint)0 < (nint)20;
																							object obj87 = !flag31;
																							// not recovered: Unmanaged memory load: [v369 @ X21_v43-A0]
																							object obj88 = -20;
																							bool flag32 = obj88 == null;
																							object obj89 = ~obj87;
																							object obj90 = obj89 | flag32;
																							if (obj90 == null)
																							{
																								object obj91 = array + 192;
																								obj91 = _1.version;
																								// not recovered: Method not found @1833880
																								string text17 = _0024heeIMv._0024GSIWlx(270);
																								// not recovered: Unmanaged memory load: [v370 @ X21_v45-A8]
																								bool flag33 = (nint)0 < (nint)21;
																								object obj92 = !flag33;
																								// not recovered: Unmanaged memory load: [v370 @ X21_v45-A8]
																								object obj93 = -21;
																								bool flag34 = obj93 == null;
																								object obj94 = ~obj92;
																								object obj95 = obj94 | flag34;
																								if (obj95 == null)
																								{
																									object obj96 = array + 200;
																									obj96 = text17;
																									// not recovered: Method not found @1833880
																									string text19;
																									if (~(_1.proof ? 1u : 0u) == 0)
																									{
																										string text18 = _0024heeIMv._0024GSIWlx(292);
																										text19 = text18;
																									}
																									else
																									{
																										// not recovered: Unmanaged memory load: [3CD4A78]
																										object obj97 = 0;
																										text19 = (string)obj97;
																									}
																									bool flag35 = array.Length < 22;
																									object obj98 = !flag35;
																									object obj99 = array.Length - 22;
																									bool flag36 = obj99 == null;
																									object obj100 = ~obj98;
																									object obj101 = obj100 | flag36;
																									if (obj101 == null)
																									{
																										object obj102 = array + 208;
																										obj102 = text19;
																										// not recovered: Method not found @1833880
																										return string.Concat(array);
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
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0x1AC5A7C", Offset = "0x1AC1A7C", Length = "0x150")]
	private static string _0024ouJYqF(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+60]
		string text = (string)0;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+60]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			string deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v79 @ X8_v13+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v13+98]
			object obj7 = (nint)0 + (nint)96;
			// not recovered: Method not found @1833880
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v87 @ X8_v15+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v70 @ X8_v16+60]
			text = (string)0;
		}
		string text2 = _0024heeIMv._0024GSIWlx(81);
		if (text == text2)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X8_v7+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v106 @ X8_v8+60]
		string _2 = (string)0 + _1;
		return _0024CCyOOM._0024qoUIpY(_2);
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1AC5BCC", Offset = "0x1AC1BCC", Length = "0xBC")]
	public static void _0024APVxhr(string _1, byte[] _2, int _3)
	{
		object obj = _3 - 2;
		bool flag = (nint)obj < 397;
		object obj2 = !flag;
		object obj3 = obj - 397;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 == null)
		{
			Encoding uTF = Encoding.UTF8;
			nint num = (nint)uTF;
			object obj6 = _3 - 1;
			// not recovered: Indirect call: [v88 @ X8_v4 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
			string _4 = default;
			_0024sBZtPP(_1, _4, _3: true);
		}
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0x1AC67CC", Offset = "0x1AC27CC", Length = "0xC4")]
	private static ulong _0024pEqQhB(string _1, string _2)
	{
		if (_1 != null)
		{
			bool flag = _1._stringLength < 1;
			ulong num = 14695981039346656037uL;
			if (!flag)
			{
				int num2 = 0;
				do
				{
					char c = _1[num2];
					int num3 = c & 0xFFFF;
					num2++;
					int num4 = (int)(-3750763034362895579L ^ num3);
					num = (ulong)(num4 * 1099511628211L);
				}
				while (num2 < _1._stringLength);
			}
			if (_2 != null)
			{
				if (_2._stringLength >= 1)
				{
					int num5 = 0;
					do
					{
						char c2 = _2[num5];
						int num6 = c2 & 0xFFFF;
						num5++;
						int num7 = (int)((long)num ^ (long)num6);
						num = (ulong)(num7 * 1099511628211L);
					}
					while (num5 < _2._stringLength);
				}
				return num;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x6000594")]
	[Address(RVA = "0x1AC6890", Offset = "0x1AC2890", Length = "0x238")]
	public unsafe static void _0024XRUsLe(string _1, List<string> _2)
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4+38]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4+38]
		bool flag = (nint)0 == 0;
		List<string> list2 = default;
		List<string> list = list2;
		List<string> list3 = _2;
		object obj12 = default;
		NullReferenceException ex5 = default;
		NullReferenceException ex6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v57 @ X0_v4+20]
			bool flag2 = (nint)0 < (nint)20001;
			list3 = _2;
			if (!flag2)
			{
				// not recovered: Method not found @29106C8
				list3 = null;
			}
			bool flag3 = _2 == null;
			list = list2;
			NullReferenceException ex = (NullReferenceException)20001;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD7E98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CDA1F0]
				object obj6 = 0;
				List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_2).GetEnumerator();
				List<System.__Canon>.Enumerator enumerator2 = default;
				ex = (NullReferenceException)(&enumerator2);
				List<System.__Canon>.Enumerator enumerator3 = default;
				List<System.__Canon>.Enumerator enumerator4;
				while (enumerator2.MoveNext())
				{
					object obj7 = obj;
					// not recovered: Unmanaged memory load: [v340 @ X8_v16+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v279 @ X8_v17+30]
					ex = (NullReferenceException)0;
					// not recovered: Unmanaged memory load: [v279 @ X8_v17+30]
					ulong num2;
					if ((nint)0 != 0)
					{
						ex = (NullReferenceException)((Exception)ex)._data;
						if ((nint)((Exception)ex)._data > 1999)
						{
							continue;
						}
						ulong num = _0024pEqQhB(_1, (string)(object)list2);
						// not recovered: Unmanaged memory load: [v279 @ X8_v17+38]
						bool flag4 = (nint)0 == 0;
						num2 = num;
						if (!flag4)
						{
							nint num3 = (nint)obj5;
							// not recovered: Unmanaged memory load: [v279 @ X8_v17+38]
							if (!((HashSet<ulong>)0).Add(num))
							{
								continue;
							}
							object obj9 = obj;
							// not recovered: Unmanaged memory load: [v428 @ X8_v19+98]
							object obj10 = 0;
							KeyValuePair<System.__Canon, System.__Canon> keyValuePair = new KeyValuePair<System.__Canon, System.__Canon>((System.__Canon)(object)_1, (System.__Canon)(object)list2);
							// not recovered: Unmanaged memory load: [v280 @ X8_v20+30]
							bool flag5 = (nint)0 == 0;
							object obj11 = 0;
							num3 = (nint)list2;
							list3 = (List<string>)(object)_1;
							if (!flag5)
							{
								obj11 = obj6;
								// not recovered: Method not found @2293498
								num3 = unchecked((nint)null);
								continue;
							}
							goto IL_02d9;
						}
					}
					else
					{
						NullReferenceException ex2 = new NullReferenceException();
						num2 = 0uL;
					}
					NullReferenceException ex3 = new NullReferenceException();
					list3 = (List<string>)num2;
					goto IL_02d9;
					IL_02d9:
					NullReferenceException ex4 = new NullReferenceException();
					list = null;
					enumerator2 = enumerator3;
					obj12 = 0;
					enumerator4 = enumerator3;
					ex5 = (NullReferenceException)(&enumerator2);
					goto IL_030d;
				}
				// not recovered: Method not found @277284C
				list = null;
				enumerator2 = enumerator3;
				obj12 = 0;
				enumerator4 = enumerator3;
				ex5 = (NullReferenceException)(&enumerator2);
				list3 = null;
				ex6 = (NullReferenceException)(&enumerator2);
				goto IL_0283;
			}
		}
		goto IL_030d;
		IL_0456:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0283:
		bool flag6 = list == null;
		object obj13 = !flag6;
		if (obj13 == null)
		{
			return;
		}
		goto IL_031b;
		IL_030d:
		ex6 = new NullReferenceException();
		goto IL_031b;
		IL_031b:
		// not recovered: Method not found @186C100
		object obj14;
		OutOfMemoryException ex7;
		if ((nint)list3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			list = (List<string>)1;
			obj14 = obj12;
		}
		else
		{
			bool flag7 = (nint)list3 != 1;
			OutOfMemoryException ex8 = default;
			ex7 = ex8;
			if (flag7)
			{
				goto IL_0456;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj12 = obj15;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj14 == null;
		list3 = null;
		ex6 = ex5;
		if (flag8)
		{
			goto IL_0283;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		list3 = null;
		ex7 = ex9;
		goto IL_0456;
	}

	[Token(Token = "0x6000595")]
	[Address(RVA = "0x1AC6AC8", Offset = "0x1AC2AC8", Length = "0x150")]
	public static void _0024GYqiPF()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+30]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X9_v1+20]
		if ((nint)0 == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+58]
		((Stopwatch)0).Restart();
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v172 @ X8_v7+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v135 @ X8_v9+30]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CDA1F8]
		object _ = 0;
		object obj8 = 0;
		TimeSpan timeSpan = default;
		string _2 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v185 @ X9_v6+20]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v135 @ X8_v9+58]
				TimeSpan elapsed = ((Stopwatch)0).Elapsed;
				bool flag = obj8 == null;
				object obj9 = !flag;
				if (obj9 == null)
				{
					obj8 = 1;
				}
				double totalMilliseconds = timeSpan.TotalMilliseconds;
				if (totalMilliseconds < 0.5)
				{
					object obj10 = obj;
					// not recovered: Unmanaged memory load: [v201 @ X8_v11+98]
					object obj11 = 0;
					// not recovered: Method not found @22935F8
					_0024sBZtPP(_2, (string)_);
					object obj12 = obj;
					// not recovered: Unmanaged memory load: [v202 @ X8_v13+98]
					obj6 = 0;
					// not recovered: Unmanaged memory load: [v135 @ X8_v9+30]
					obj7 = 0;
					// not recovered: Unmanaged memory load: [v135 @ X8_v9+30]
					bool flag2 = (nint)0 == 0;
					object obj13 = !flag2;
					if (obj13 == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				break;
			}
			break;
		}
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x1AC5C88", Offset = "0x1AC1C88", Length = "0xB44")]
	private static void _0024sBZtPP(string _1, string _2, bool _3 = false)
	{
		// not recovered: Unmanaged memory load: [3CDA1B0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD94E8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v87 @ X8_v7+98]
		object obj5 = 0;
		if (!(UnityEngine.Object)obj5)
		{
			return;
		}
		string[] array;
		int result;
		long result2;
		object obj17;
		string text3;
		object obj31;
		string text7;
		string text9;
		if (obj5 != null)
		{
			if (!((SessionRules)obj5)._0024yOjqiO)
			{
				return;
			}
			bool flag = string.IsNullOrEmpty(_1);
			if (_2 == null)
			{
				return;
			}
			bool flag2 = !flag;
			object obj6 = !flag2;
			if (obj6 != null)
			{
				return;
			}
			array = _2.Split('|');
			if (array != null)
			{
				if (array.Length < 7)
				{
					return;
				}
				string text = array[0];
				if (array[0] != null)
				{
					if (text._stringLength > 12)
					{
						return;
					}
					string text2 = array[1];
					if (array[1] != null)
					{
						object obj7 = text2._stringLength - 8;
						bool flag3 = (nint)obj7 < 56;
						object obj8 = !flag3;
						object obj9 = obj7 - 56;
						bool flag4 = obj9 == null;
						object obj10 = !flag4;
						object obj11 = obj8 & obj10;
						if (obj11 != null)
						{
							return;
						}
						bool flag5 = array[1] == _1;
						bool flag6 = !flag5;
						object obj12 = !flag6;
						if (obj12 != null || !int.TryParse(array[3], out result))
						{
							return;
						}
						bool flag7 = array.Length < 4;
						object obj13 = !flag7;
						object obj14 = array.Length - 4;
						bool flag8 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag8;
						if (obj16 != null)
						{
							goto IL_1796;
						}
						if (!long.TryParse(array[4], out result2))
						{
							return;
						}
						// not recovered: Unmanaged memory load: [3CD8318]
						obj17 = 0;
						long num = _0024TuhcKq;
						object obj18 = num - result2;
						if ((nint)obj18 > 691200)
						{
							return;
						}
						if (array.Length < 8)
						{
							bool flag9 = array.Length < 1;
							object obj19 = !flag9;
							object obj20 = array.Length - 1;
							bool flag10 = obj20 == null;
							object obj21 = !flag10;
							object obj22 = obj19 & obj21;
							text3 = _1;
							if (obj22 == null)
							{
								goto IL_1796;
							}
						}
						else
						{
							string text4 = array[7];
							if (array[7] == null)
							{
								goto IL_1788;
							}
							object obj23 = text4._stringLength - 8;
							bool flag11 = (nint)obj23 < 57;
							object obj24 = !flag11;
							object obj25 = ~obj24;
							object obj26 = ~obj25;
							text3 = ((obj26 != null) ? _1 : array[7]);
						}
						bool flag12 = text3 == array[1];
						bool flag13 = !flag12;
						object obj27 = !flag13;
						if (obj27 != null)
						{
							return;
						}
						string text5 = SessionRules._0024ticQTo();
						bool flag14 = array[1] == text5;
						bool flag15 = !flag14;
						object obj28 = !flag15;
						if (obj28 != null)
						{
							return;
						}
						bool flag16 = !_3;
						object obj29 = 0;
						if (!flag16)
						{
							bool flag17 = text3 != _1;
							bool flag18 = !flag17;
							object obj30 = !flag18;
							obj29 = 0;
							if (obj30 != null)
							{
								return;
							}
						}
						string text6 = _0024CCyOOM._0024qoUIpY(text3);
						if (obj2 != null)
						{
							obj31 = obj2 + 16;
							obj31 = text6;
							// not recovered: Method not found @1833880
							if (text3 == _1)
							{
								// not recovered: Unmanaged memory load: [3CD4A78]
								object obj32 = 0;
								text7 = (string)obj32;
							}
							else
							{
								string text8 = _0024CCyOOM._0024qoUIpY(_1);
								text7 = text8;
							}
							if (array.Length >= 9)
							{
								text9 = array[8];
								if (array[8] == null)
								{
									goto IL_1788;
								}
								if (text9._stringLength < 12)
								{
									goto IL_183b;
								}
							}
							// not recovered: Unmanaged memory load: [3CD4A78]
							object obj33 = 0;
							text9 = (string)obj33;
							goto IL_183b;
						}
					}
				}
			}
		}
		goto IL_1788;
		IL_0ada:
		// not recovered: Unmanaged memory load: [3CD9040]
		object obj34 = 0;
		object obj35 = default;
		Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj35);
		// not recovered: Unmanaged memory load: [3CDA1E0]
		obj35 = 0;
		Inbox inbox;
		object obj37;
		object obj38;
		Case obj39;
		Case obj40;
		if (inbox.wrong != null)
		{
			// not recovered: Unmanaged memory load: [3CDA1C0]
			object obj36 = 0;
			string text10 = (string)obj36;
			List<System.__Canon> list = ((List<System.__Canon>)(object)inbox.wrong).FindAll(predicate);
			if (list != null)
			{
				bool flag19 = list._size > 1;
				obj37 = obj38;
				if (flag19)
				{
					goto IL_16fc;
				}
				List<System.__Canon> cases = (List<System.__Canon>)(object)inbox.cases;
				if (obj39 != null)
				{
					if (inbox.cases != null)
					{
						bool flag20 = ((List<System.__Canon>)(object)inbox.cases).Remove((System.__Canon)(object)obj39);
						string text11 = null;
						obj40 = obj39;
						goto IL_0e55;
					}
				}
				else if (inbox.cases != null)
				{
					bool flag21 = cases._size < 60;
					string text11 = null;
					int num2 = (int)predicate;
					if (!flag21)
					{
						// not recovered: Unmanaged memory load: [3CDA188]
						object obj41 = 0;
						object obj42 = obj41;
						// not recovered: Unmanaged memory load: [v1271 @ X0_v148+98]
						object obj43 = 0;
						// not recovered: Unmanaged memory load: [v1273 @ X8_v122+10]
						Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
						// not recovered: Unmanaged memory load: [v1273 @ X8_v122+10]
						bool flag22 = (nint)0 == 0;
						object obj44 = !flag22;
						text11 = null;
						if (obj44 == null)
						{
							// not recovered: Unmanaged memory load: [3CDA148]
							object obj45 = 0;
							object obj46 = default;
							Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj43, (IntPtr)obj46);
							// not recovered: Unmanaged memory load: [3CDA1E8]
							obj46 = 0;
							object obj47 = obj41;
							// not recovered: Unmanaged memory load: [v1317 @ X8_v128+98]
							object obj48 = 0;
							// not recovered: Unmanaged memory load: [v1317 @ X8_v128+98]
							object obj49 = (nint)0 + (nint)16;
							// not recovered: Method not found @1833880
							text11 = null;
							match = predicate2;
						}
						int num3 = ((List<System.__Canon>)(object)inbox.cases).FindLastIndex(match);
						List<System.__Canon> cases2 = (List<System.__Canon>)(object)inbox.cases;
						int num4 = (int)(num3 & 0x80000000L);
						bool flag23 = num4 == 0;
						object obj50 = !flag23;
						if (obj50 == null)
						{
							bool flag24 = inbox.cases == null;
							object obj51 = !flag24;
							num2 = num3;
							if (obj51 == null)
							{
								goto IL_1788;
							}
						}
						else
						{
							if (inbox.cases == null)
							{
								goto IL_1788;
							}
							num2 = cases2._size - 1;
						}
						((List<System.__Canon>)(object)inbox.cases).RemoveAt(num2);
						text10 = null;
					}
					// not recovered: Unmanaged memory load: [3CDA1B8]
					object obj52 = 0;
					Case obj53 = new Case();
					if (obj53 != null)
					{
						object obj54 = obj53 + 16;
						obj54 = array[1];
						// not recovered: Method not found @1833880
						obj40 = obj53;
						goto IL_0e55;
					}
				}
			}
		}
		goto IL_1788;
		IL_1788:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1796;
		IL_1796:
		throw new IndexOutOfRangeException();
		IL_16fc:
		bool flag25 = obj37 == null;
		object obj55 = !flag25;
		if (obj55 != null)
		{
		}
		goto IL_172b;
		IL_156b:
		int num6;
		bool flag28;
		if (inbox.cases != null)
		{
			((List<System.__Canon>)(object)inbox.cases).Insert(0, (System.__Canon)(object)obj40);
			string text10;
			if (obj40.last != 0)
			{
				int num5 = obj40.People;
				if (num5 <= num6)
				{
					bool flag26 = obj40.Proven;
					bool flag27 = flag28 == flag26;
					text10 = (string)(object)obj40;
					if (flag27)
					{
						goto IL_16fc;
					}
				}
			}
			bool flag29;
			if (obj40.Proven)
			{
				flag29 = true;
			}
			else
			{
				int num7 = obj40.People;
				object obj56 = num7 - 1;
				bool flag30 = (nint)obj56 < 0;
				bool flag31 = obj56 == null;
				int num8 = num7 ^ 1;
				int num9 = num7 ^ obj56;
				int num10 = num8 & num9;
				bool flag32 = num10 < 0;
				bool flag33 = flag30 == flag32;
				object obj57 = !flag31;
				bool flag34 = (byte)((flag33 & obj57) ? 1 : 0) != 0;
				flag29 = flag34;
			}
			((SessionRules)obj5)._0024xHDuUM(obj40, flag29);
			text10 = (string)flag29;
			goto IL_16fc;
		}
		goto IL_1788;
		IL_0fd9:
		// not recovered: Unmanaged memory load: [v1396 @ X0_v82 (System.Boolean)+18]
		if ((nint)0 <= (nint)19)
		{
			// not recovered: Unmanaged memory load: [3CD4DA8]
			object obj58 = 0;
			// not recovered: Method not found @15D4C9C
		}
		goto IL_1154;
		IL_183b:
		object obj59;
		if (array.Length < 10)
		{
			obj59 = 0;
			obj38 = 0;
		}
		else
		{
			string text12 = _0024heeIMv._0024GSIWlx(322);
			bool flag35 = array[9] == text12;
			obj59 = flag35;
			obj38 = 1;
		}
		string text13;
		if (text7 != null)
		{
			bool flag36 = text7._stringLength > 0;
			text13 = text7;
			if (!flag36)
			{
				text13 = (string)obj31;
			}
			string item = (string)obj31 + array[0];
			inbox = _0024dzUqyH();
			obj39 = _0024lrDfyk(array[1]);
			object obj60 = obj17;
			// not recovered: Unmanaged memory load: [v1054 @ X8_v34+98]
			object obj61 = 0;
			// not recovered: Unmanaged memory load: [v1055 @ X8_v35+40]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v1055 @ X8_v35+40]
				if (((HashSet<System.__Canon>)0).Contains((System.__Canon)(object)item))
				{
					if (obj39 != null)
					{
						bool flag37 = obj59 == null;
						object obj62 = !flag37;
						if (obj62 == null && _0024qeMpxs(obj39, (string)obj31, text7))
						{
							bool flag38 = array.Length <= 9;
							string text10 = text7;
							if (flag38)
							{
							}
							goto IL_172b;
						}
						return;
					}
					return;
				}
				bool flag39 = obj39 == null;
				object obj63 = !flag39;
				if (obj63 == null && !_0024vQqGAq(text13))
				{
					return;
				}
				if (inbox != null && inbox.seen != null)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj64 = 0;
					// not recovered: Method not found @15D4C9C
					object obj65 = obj17;
					// not recovered: Unmanaged memory load: [v1084 @ X8_v44+98]
					object obj66 = 0;
					// not recovered: Unmanaged memory load: [v693 @ X8_v45+40]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v693 @ X8_v45+40]
						bool flag40 = ((HashSet<System.__Canon>)0).Add((System.__Canon)(object)item);
						List<string> seen = inbox.seen;
						if (inbox.seen != null)
						{
							if (seen._size < 3001)
							{
								goto IL_0ada;
							}
							int num11 = 0;
							while (inbox.seen != null)
							{
								object obj67 = obj17;
								// not recovered: Unmanaged memory load: [v1186 @ X8_v133+98]
								object obj68 = 0;
								System.__Canon item2 = ((List<System.__Canon>)(object)inbox.seen)[num11];
								// not recovered: Unmanaged memory load: [v696 @ X8_v134+40]
								if ((nint)0 == 0)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v696 @ X8_v134+40]
								bool flag41 = ((HashSet<System.__Canon>)0).Remove(item2);
								num11++;
								if (num11 != 500)
								{
									continue;
								}
								goto IL_0a9b;
							}
						}
					}
				}
			}
		}
		goto IL_1788;
		IL_0e55:
		bool flag42 = array.Length < 2;
		object obj69 = !flag42;
		object obj70 = array.Length - 2;
		bool flag43 = obj70 == null;
		object obj71 = ~obj69;
		object obj72 = obj71 | flag43;
		if (obj72 == null)
		{
			string text14 = _0024JiuSZU._0024uYBCaN(array[2], array[1]);
			object obj73 = obj40 + 24;
			obj73 = text14;
			// not recovered: Method not found @1833880
			num6 = obj40.People;
			flag28 = obj40.Proven;
			bool flag44;
			if (obj59 != null)
			{
				if (obj40.checks != null)
				{
					flag44 = ((List<System.__Canon>)(object)obj40.checks).Contains((System.__Canon)(object)text13);
					bool flag45 = !flag44;
					object obj74 = !flag45;
					obj37 = obj38;
					if (obj74 != null)
					{
						goto IL_1154;
					}
					flag44 = (byte)(int)obj40.checks != 0;
					bool flag46 = (byte)(int)(~obj40.checks) != 0;
					obj37 = obj38;
					if (!flag46)
					{
						goto IL_0fd9;
					}
				}
				goto IL_1788;
			}
			object obj75 = result - 3;
			bool flag47 = (nint)obj75 < 0;
			int num12 = result ^ 3;
			int num13 = result ^ obj75;
			int num14 = num12 & num13;
			bool flag48 = num14 < 0;
			bool flag49 = flag47 == flag48;
			object obj76 = !flag49;
			object obj77 = ~obj76;
			int num15 = ((obj77 != null) ? 3 : result);
			int num16 = ~num15;
			int _4 = num15 & num16;
			_0024EvBMRP(obj40, (string)obj31, text7, text9, _4);
			bool flag50 = array.Length < 12;
			obj37 = obj38;
			string text11 = text9;
			flag44 = (byte)(int)obj40 != 0;
			if (!flag50)
			{
				bool flag51 = array.Length > 9;
				obj37 = obj38;
				if (!flag51)
				{
					obj37 = 1;
				}
				string text15 = _0024heeIMv._0024GSIWlx(292);
				flag44 = array[11] == text15;
				bool flag52 = !flag44;
				text11 = text9;
				if (!flag52)
				{
					if (obj40.proofs != null)
					{
						flag44 = ((List<System.__Canon>)(object)obj40.proofs).Contains((System.__Canon)(object)text13);
						bool flag53 = !flag44;
						text11 = text9;
						if (!flag53)
						{
							goto IL_1154;
						}
						flag44 = (byte)(int)obj40.proofs != 0;
						bool flag54 = (byte)(int)(~obj40.proofs) != 0;
						object obj78 = !flag54;
						text11 = text9;
						if (obj78 != null)
						{
							goto IL_0fd9;
						}
					}
					goto IL_1788;
				}
			}
			goto IL_1154;
		}
		goto IL_1796;
		IL_0a9b:
		if (inbox.seen != null)
		{
			((List<System.__Canon>)(object)inbox.seen).RemoveRange(0, 500);
			goto IL_0ada;
		}
		goto IL_1788;
		IL_172b:
		string _5 = _0024heeIMv._0024GSIWlx(315);
		_0024JStfVL(_5, inbox);
		return;
		IL_1154:
		long val = _0024TuhcKq;
		long last = Math.Min(result2, val);
		obj40.last = last;
		bool flag55 = array.Length < 5;
		object obj79 = !flag55;
		object obj80 = array.Length - 5;
		bool flag56 = obj80 == null;
		object obj81 = ~obj79;
		object obj82 = obj81 | flag56;
		if (obj82 != null)
		{
			goto IL_1796;
		}
		string text16 = _0024JiuSZU._0024bENowp(array[5]);
		object obj83 = obj40 + 48;
		obj83 = text16;
		// not recovered: Method not found @1833880
		object obj84 = obj40 + 56;
		object obj85 = obj84;
		if (obj84 != null)
		{
			// not recovered: Unmanaged memory load: [v1464 @ X8_v71+10]
			if ((nint)0 != 0 && result2 < obj40.stamp)
			{
				goto IL_19c1;
			}
		}
		string version;
		if (array.Length > 10)
		{
			string text17 = _0024KlAWMF(array[10]);
			version = text17;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj86 = 0;
			version = (string)obj86;
		}
		obj40.version = version;
		// not recovered: Method not found @1833880
		obj40.stamp = result2;
		goto IL_19c1;
		IL_19c1:
		System.__Canon _Canon = (System.__Canon)obj83;
		if (obj83 != null)
		{
			// not recovered: Unmanaged memory load: [v618 @ X1_v40 (System.__Canon)+10]
			if ((nint)0 >= (nint)1)
			{
				if (obj40.rooms == null)
				{
					goto IL_1788;
				}
				bool flag57 = ((List<System.__Canon>)(object)obj40.rooms).Contains((System.__Canon)obj83);
				bool flag58 = !flag57;
				object obj87 = !flag58;
				if (obj87 == null)
				{
					List<string> rooms = obj40.rooms;
					if (obj40.rooms == null)
					{
						goto IL_1788;
					}
					if (rooms._size <= 19)
					{
						// not recovered: Unmanaged memory load: [3CD4DA8]
						object obj88 = 0;
						// not recovered: Method not found @15D4C9C
					}
				}
			}
			bool flag59 = obj59 == null;
			object obj89 = !flag59;
			if (obj89 != null)
			{
				goto IL_156b;
			}
			bool flag60 = array.Length < 6;
			object obj90 = !flag60;
			object obj91 = array.Length - 6;
			bool flag61 = obj91 == null;
			object obj92 = ~obj90;
			object obj93 = obj92 | flag61;
			if (obj93 != null)
			{
				goto IL_1796;
			}
			string item3 = _0024JiuSZU._0024uYBCaN(array[6], text3);
			if (obj40.from != null)
			{
				bool flag62 = ((List<System.__Canon>)(object)obj40.from).Remove((System.__Canon)(object)item3);
				if (obj40.from != null)
				{
					((List<System.__Canon>)(object)obj40.from).Insert(0, (System.__Canon)(object)item3);
					List<System.__Canon> list2 = (List<System.__Canon>)(object)obj40.from;
					if (obj40.from != null)
					{
						if (list2._size >= 6)
						{
							((List<System.__Canon>)(object)obj40.from).RemoveAt(5);
						}
						goto IL_156b;
					}
				}
			}
		}
		goto IL_1788;
	}

	[Token(Token = "0x6000597")]
	[Address(RVA = "0x1AC6DF8", Offset = "0x1AC2DF8", Length = "0x124")]
	private static bool _0024vQqGAq(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		long num = _0024TuhcKq;
		object obj2 = obj;
		// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
		// not recovered: Unmanaged memory load: [v53 @ X9_v1+98]
		object obj3 = 0;
		object obj5 = default;
		object obj4 = obj5 >> 10;
		object obj6 = obj4 + obj5;
		// not recovered: Unmanaged memory load: [v78 @ X8_v9+50]
		if (obj6 != null)
		{
			// not recovered: Unmanaged memory load: [v53 @ X9_v1+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v71 @ X8_v18+48]
			if ((nint)0 == 0)
			{
				goto IL_01d5;
			}
			// not recovered: Method not found @26BF84C
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v19+98]
			obj3 = 0;
		}
		// not recovered: Unmanaged memory load: [v78 @ X8_v9+48]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v78 @ X8_v9+48]
			bool flag = ((Dictionary<System.__Canon, int>)0).TryGetValue((System.__Canon)(object)_1, out var value);
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v101 @ X8_v12+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v95 @ X8_v13+48]
			if ((nint)0 != 0)
			{
				int value2 = value + 1;
				// not recovered: Unmanaged memory load: [v95 @ X8_v13+48]
				((Dictionary<System.__Canon, int>)0)[(System.__Canon)(object)_1] = value2;
				object obj11 = value - 20;
				bool flag2 = (nint)obj11 < 0;
				int num2 = value ^ 0x14;
				int num3 = value ^ obj11;
				int num4 = num2 & num3;
				bool flag3 = num4 < 0;
				bool flag4 = flag2 == flag3;
				return !flag4;
			}
		}
		goto IL_01d5;
		IL_01d5:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000598")]
	[Address(RVA = "0x1AC75D0", Offset = "0x1AC35D0", Length = "0x10C")]
	private static string _0024KlAWMF(string _1)
	{
		string result;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			result = (string)obj;
			if (_1._stringLength < 1)
			{
				goto IL_010b;
			}
			int num = 0;
			object obj2 = 0;
			string text = (string)obj;
			char c2 = default;
			while (true)
			{
				char c = _1[num];
				if (text == null)
				{
					break;
				}
				if (text._stringLength <= 7)
				{
					bool flag = obj2 == null;
					object obj3 = !flag;
					if (obj3 == null)
					{
						obj2 = 1;
					}
					bool flag2 = char.IsDigit(c);
					bool flag3 = !flag2;
					object obj4 = !flag3;
					if (obj4 != null || c == '.')
					{
						string text2 = c2.ToString();
						string text3 = text + text2;
						text = text3;
					}
				}
				num++;
				bool flag4 = num < _1._stringLength;
				result = text;
				if (flag4)
				{
					continue;
				}
				goto IL_010b;
			}
		}
		return (string)(object)new NullReferenceException();
		IL_010b:
		return result;
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0x1AC7324", Offset = "0x1AC3324", Length = "0x2AC")]
	private static void _0024EvBMRP(Case _1, string _2, string _3, string _4, int _5)
	{
		if (_1 != null && _1.who != null)
		{
			// not recovered: Unmanaged memory load: [3CD4DB0]
			object obj = 0;
			object obj2 = obj;
			if (((List<System.__Canon>)(object)_1.who).Contains((System.__Canon)(object)_2))
			{
				bool flag = _0024qeMpxs(_1, _2, _3);
				return;
			}
			if (_4 != null)
			{
				if (_4._stringLength >= 1)
				{
					if (_1.tags == null)
					{
						goto IL_06f9;
					}
					obj2 = obj;
					bool flag2 = ((List<System.__Canon>)(object)_1.tags).Contains((System.__Canon)(object)_4);
					bool flag3 = !flag2;
					object obj3 = !flag3;
					if (obj3 != null)
					{
						return;
					}
				}
				List<System.__Canon> list = (List<System.__Canon>)(object)_1.who;
				if (_1.who != null)
				{
					if (list._size > 59)
					{
						return;
					}
					bool flag4 = list._size == 0;
					object obj4 = !flag4;
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4B30]
						object obj5 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						object obj6 = _1 + 32;
						object obj7 = default;
						obj6 = obj7;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v182 @ X24_v12+30]
						list = (List<System.__Canon>)0;
						// not recovered: Unmanaged memory load: [v182 @ X24_v12+30]
						if ((nint)0 == 0)
						{
							goto IL_06f9;
						}
					}
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj8 = 0;
					System.__Canon[] items = list._items;
					object obj9 = obj8;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag5 = list._size < items.Length;
						object obj10 = !flag5;
						if (obj10 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag6 = list._size < items.Length;
							object obj11 = !flag6;
							if (obj11 != null)
							{
								goto IL_0707;
							}
							object obj12 = list._items + list._size;
							object obj13 = obj12 + 32;
							obj13 = _2;
							// not recovered: Method not found @1833880
						}
						else
						{
							// not recovered: Unmanaged memory load: [v60 @ X9_v4+38]
							object obj14 = 0;
							// not recovered: Unmanaged memory load: [v360 @ X8_v19+58]
							obj2 = 0;
							list.AddWithResize((System.__Canon)(object)_2);
						}
						List<System.__Canon> hands = (List<System.__Canon>)(object)_1.hands;
						if (_1.hands != null)
						{
							System.__Canon[] items2 = hands._items;
							object obj15 = obj8;
							int version2 = hands._version + 1;
							hands._version = version2;
							if (hands._items != null)
							{
								bool flag7 = hands._size < items2.Length;
								object obj16 = !flag7;
								if (obj16 == null)
								{
									int size2 = hands._size + 1;
									hands._size = size2;
									bool flag8 = hands._size < items2.Length;
									object obj17 = !flag8;
									if (obj17 != null)
									{
										goto IL_0707;
									}
									object obj18 = hands._items + hands._size;
									object obj19 = obj18 + 32;
									obj19 = _3;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v62 @ X9_v6+38]
									object obj20 = 0;
									// not recovered: Unmanaged memory load: [v380 @ X8_v18+58]
									obj2 = 0;
									((List<System.__Canon>)(object)_1.hands).AddWithResize((System.__Canon)(object)_3);
								}
								List<System.__Canon> tags = (List<System.__Canon>)(object)_1.tags;
								if (_1.tags != null)
								{
									System.__Canon[] items3 = tags._items;
									int version3 = tags._version + 1;
									tags._version = version3;
									if (tags._items != null)
									{
										bool flag9 = tags._size < items3.Length;
										object obj21 = !flag9;
										if (obj21 == null)
										{
											int size3 = tags._size + 1;
											tags._size = size3;
											bool flag10 = tags._size < items3.Length;
											object obj22 = !flag10;
											if (obj22 != null)
											{
												goto IL_0707;
											}
											object obj23 = tags._items + tags._size;
											object obj24 = obj23 + 32;
											obj24 = _4;
											// not recovered: Method not found @1833880
										}
										else
										{
											((List<System.__Canon>)(object)_1.tags).AddWithResize((System.__Canon)(object)_4);
										}
										int[] counts = _1.counts;
										if (_1.counts != null)
										{
											bool flag11 = counts.Length < _5;
											object obj25 = !flag11;
											object obj26 = counts.Length - _5;
											bool flag12 = obj26 == null;
											object obj27 = ~obj25;
											object obj28 = obj27 | flag12;
											if (obj28 == null)
											{
												object obj29 = _1.counts + _5;
												// not recovered: Unmanaged memory load: [v335 @ X8_v16+20]
												object obj30 = (nint)0 + (nint)1;
												return;
											}
											goto IL_0707;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_06f9;
		IL_06f9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0707;
		IL_0707:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x1AC6C20", Offset = "0x1AC2C20", Length = "0x1D8")]
	private static bool _0024qeMpxs(Case _1, string _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CDA200]
		object obj = 0;
		object obj2 = new object();
		object obj3;
		if (obj2 != null)
		{
			obj3 = obj2 + 16;
			obj3 = _1;
			// not recovered: Method not found @1833880
			object obj4 = obj3;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v153 @ X8_v4+50]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v153 @ X8_v4+50]
					int num = ((List<System.__Canon>)0).IndexOf((System.__Canon)(object)_2);
					int num2 = (int)(num & 0x80000000L);
					bool flag = num2 == 0;
					object obj5 = !flag;
					if (obj5 != null)
					{
						goto IL_039b;
					}
					object obj6 = obj3;
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v154 @ X8_v9+58]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v154 @ X8_v9+58]
							System.__Canon _Canon = ((List<System.__Canon>)0)[num];
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v125 @ X0_v14 (System.__Canon)+10]
								if ((nint)0 == 0)
								{
									goto IL_039b;
								}
								if (_3 != null)
								{
									if (_3._stringLength < 1)
									{
										goto IL_0322;
									}
									object obj7 = obj3;
									if (obj3 != null)
									{
										// not recovered: Unmanaged memory load: [v156 @ X8_v14+58]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v156 @ X8_v14+58]
											bool flag2 = ((List<System.__Canon>)0).Contains((System.__Canon)(object)_3);
											bool flag3 = !flag2;
											object obj8 = !flag3;
											if (obj8 != null)
											{
												goto IL_039b;
											}
											object obj9 = obj3;
											if (obj3 != null)
											{
												// not recovered: Unmanaged memory load: [3CD9040]
												object obj10 = 0;
												object obj11 = default;
												Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj11);
												// not recovered: Unmanaged memory load: [3CDA208]
												obj11 = 0;
												// not recovered: Unmanaged memory load: [v157 @ X8_v17+58]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v157 @ X8_v17+58]
													List<System.__Canon> list = ((List<System.__Canon>)0).FindAll(match);
													if (list != null)
													{
														if (list._size >= 2)
														{
															goto IL_0322;
														}
														goto IL_039b;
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
		goto IL_03a9;
		IL_03a9:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_039b:
		return false;
		IL_0322:
		object obj12 = obj3;
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v160 @ X8_v13+58]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v160 @ X8_v13+58]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Object)+18]
				((List<System.__Canon>)num3)[0] = (System.__Canon)(object)_3;
				return true;
			}
		}
		goto IL_03a9;
	}

	[Token(Token = "0x600059B")]
	[Address(RVA = "0x1AC76E4", Offset = "0x1AC36E4", Length = "0x150")]
	public static void _0024mFbxSW(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA218]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj3 = 0;
		object obj4 = obj2 + 16;
		obj4 = _1;
		// not recovered: Method not found @1833880
		Inbox inbox = _0024dzUqyH();
		// not recovered: Unmanaged memory load: [3CDA148]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDA220]
		object obj6 = 0;
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj6);
		int num = ((List<System.__Canon>)(object)inbox.cases).RemoveAll(match);
		if (num >= 1)
		{
			string _2 = _0024heeIMv._0024GSIWlx(315);
			object obj7 = obj3;
			// not recovered: Unmanaged memory load: [v160 @ X8_v10+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v134 @ X8_v11+18]
			_0024JStfVL(_2, 0);
		}
	}

	[Token(Token = "0x600059C")]
	[Address(RVA = "0x1AC783C", Offset = "0x1AC383C", Length = "0x460")]
	public unsafe static void _0024LrUuEK(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDA228]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj2 = 0;
		object obj3 = new object();
		Case obj4 = _0024lrDfyk(_1);
		object obj5 = obj3 + 16;
		obj5 = obj4;
		// not recovered: Method not found @1833880
		object obj6 = obj5;
		if (obj5 == null)
		{
			return;
		}
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)(obj3 + 24);
		Predicate<System.__Canon> match = predicate;
		// not recovered: Unmanaged memory load: [3CD9040]
		object obj7 = 0;
		bool flag = predicate == null;
		object obj8 = !flag;
		if (obj8 == null)
		{
			object obj9 = default;
			Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj3, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CDA230]
			obj9 = 0;
			// not recovered: Method not found @1833880
			object obj10 = 0;
			match = predicate2;
		}
		// not recovered: Unmanaged memory load: [3CDA1C0]
		object obj11 = 0;
		nint num = (nint)obj11;
		// not recovered: Unmanaged memory load: [v229 @ X8_v5+50]
		List<System.__Canon> list = ((List<System.__Canon>)0).FindAll(match);
		// not recovered: Unmanaged memory load: [3CDA240]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [3CD4DA8]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [3CDA238]
		object obj14 = 0;
		List<System.__Canon>.Enumerator enumerator = list.GetEnumerator();
		System.__Canon[] array2 = default;
		System.__Canon[] array = array2;
		object obj15 = 0;
		object obj16 = obj3;
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj31 = default;
		object obj32 = default;
		while (true)
		{
			System.__Canon _Canon;
			object obj18;
			if (enumerator2.MoveNext())
			{
				object obj17 = new object();
				bool flag2 = obj17 == null;
				_Canon = null;
				if (flag2)
				{
					goto IL_0633;
				}
				obj16 = obj17 + 16;
				obj16 = array2;
				// not recovered: Method not found @1833880
				Inbox inbox = _0024dzUqyH();
				bool flag3 = inbox == null;
				obj18 = array2;
				if (!flag3)
				{
					List<System.__Canon> wrong = (List<System.__Canon>)(object)inbox.wrong;
					bool flag4 = inbox.wrong == null;
					_Canon = (System.__Canon)(object)array2;
					if (!flag4)
					{
						array = wrong._items;
						_Canon = (System.__Canon)obj16;
						object obj19 = obj13;
						int version = wrong._version + 1;
						wrong._version = version;
						if (wrong._items != null)
						{
							version = wrong._size;
							bool flag5 = wrong._size < array.Length;
							object obj20 = !flag5;
							if (obj20 == null)
							{
								int size = wrong._size + 1;
								wrong._size = size;
								bool flag6 = wrong._size < array.Length;
								object obj21 = !flag6;
								obj18 = obj16;
								if (obj21 != null)
								{
									goto IL_0673;
								}
								object obj22 = wrong._items + wrong._size;
								object obj23 = obj22 + 32;
								obj23 = obj16;
								// not recovered: Method not found @1833880
							}
							else
							{
								// not recovered: Unmanaged memory load: [v699 @ X9_v19+38]
								object obj24 = 0;
								// not recovered: Unmanaged memory load: [v750 @ X8_v43+58]
								num = 0;
								((List<System.__Canon>)(object)inbox.wrong).AddWithResize((System.__Canon)obj16);
							}
							object obj25 = obj2;
							// not recovered: Unmanaged memory load: [v757 @ X8_v35+98]
							object obj26 = 0;
							// not recovered: Unmanaged memory load: [v758 @ X8_v36+18]
							array = (System.__Canon[])0;
							// not recovered: Unmanaged memory load: [v758 @ X8_v36+18]
							if ((nint)0 == 0)
							{
								goto IL_0625;
							}
							Predicate<System.__Canon> predicate3 = new Predicate<System.__Canon>(obj17, (IntPtr)obj14);
							num = (nint)obj14;
							bool flag7 = array[0] == null;
							object obj10 = 0;
							obj18 = obj17;
							if (flag7)
							{
								goto IL_0657;
							}
							num = (nint)obj11;
							List<System.__Canon> list2 = ((List<System.__Canon>)(object)array[0]).FindAll(predicate3);
							bool flag8 = list2 == null;
							obj10 = 0;
							obj18 = predicate3;
							if (!flag8)
							{
								int num2 = list2._size;
								bool flag9 = list2._size < 2;
								obj10 = 0;
								array = (System.__Canon[])list2._size;
								if (!flag9)
								{
									obj16 = obj16;
									bool flag10 = obj15 == null;
									object obj27 = !flag10;
									if (obj27 == null)
									{
										// not recovered: Unmanaged memory load: [3CD7CB0]
										object obj28 = 0;
										object obj29 = obj28;
										// not recovered: Unmanaged memory load: [v769 @ X0_v70+DC]
										num2 = 0;
										obj15 = 1;
									}
									_0024asCRaI._0024LHJIxW((string)obj16);
									obj10 = 0;
									array = (System.__Canon[])num2;
								}
								continue;
							}
							goto IL_0665;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					goto IL_0625;
				}
				goto IL_0649;
			}
			// not recovered: Method not found @277284C
			System.__Canon[] array3 = null;
			object obj30 = null;
			int num3 = 0;
			IndexOutOfRangeException ex2 = (IndexOutOfRangeException)(&enumerator2);
			array = (System.__Canon[])6;
			string _2 = _1;
			goto IL_08e5;
			IL_07c4:
			((List<System.__Canon>)(object)array[0]).RemoveAt(0);
			num3 = 0;
			goto IL_07ea;
			IL_068b:
			// not recovered: Method not found @186C100
			int num4;
			if ((nint)obj18 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				array3 = (System.__Canon[])1;
				array = (System.__Canon[])1;
				obj16 = obj30;
			}
			else
			{
				bool flag11 = (nint)obj18 != 1;
				num4 = (int)obj18;
				obj16 = obj31;
				if (flag11)
				{
					goto IL_08ba;
				}
				// not recovered: Method not found @3AE3D70
				obj16 = obj32;
				// not recovered: Method not found @3AE3D80
				obj30 = obj32;
			}
			// not recovered: Method not found @277284C
			bool flag12 = obj16 == null;
			object obj33 = !flag12;
			if (obj33 == null)
			{
				num3 = 0;
				ex2 = (IndexOutOfRangeException)(&enumerator2);
				array = null;
				_2 = _1;
				goto IL_08e5;
			}
			OutOfMemoryException ex3 = new OutOfMemoryException();
			num4 = 0;
			obj16 = ex3;
			goto IL_08ba;
			IL_08ba:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			_2 = _1;
			goto IL_07c4;
			IL_0625:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0633;
			IL_0633:
			NullReferenceException ex5 = new NullReferenceException();
			obj18 = _Canon;
			goto IL_0649;
			IL_0657:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0665;
			IL_0673:
			ex2 = new IndexOutOfRangeException();
			array3 = null;
			obj30 = null;
			goto IL_068b;
			IL_0665:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0673;
			IL_0649:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0657;
			IL_07ea:
			object obj34 = obj2;
			// not recovered: Unmanaged memory load: [v592 @ X8_v16+98]
			object obj35 = 0;
			// not recovered: Unmanaged memory load: [v593 @ X8_v17+18]
			array = (System.__Canon[])0;
			System.__Canon _Canon2 = array[0];
			// not recovered: Unmanaged memory load: [v157 @ X9_v8 (System.__Canon)+18]
			if ((nint)0 <= (nint)200)
			{
				_0024mFbxSW(_2);
				break;
			}
			goto IL_07c4;
			IL_08e5:
			bool flag13 = array3 == null;
			object obj36 = !flag13;
			obj18 = num3;
			if (obj36 != null)
			{
				goto IL_068b;
			}
			if ((nint)array != 6)
			{
				bool flag14 = array == null;
				object obj37 = !flag14;
				if (obj37 == null)
				{
					object obj38 = obj2;
					// not recovered: Unmanaged memory load: [v628 @ X8_v12+98]
					object obj39 = 0;
					// not recovered: Unmanaged memory load: [v629 @ X8_v13+18]
					array = (System.__Canon[])0;
					goto IL_07c4;
				}
				break;
			}
			goto IL_07ea;
		}
	}

	[Token(Token = "0x600059D")]
	[Address(RVA = "0x1AC7CAC", Offset = "0x1AC3CAC", Length = "0x168")]
	public static void _0024WdmTvR()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		Inbox inbox = _0024dzUqyH();
		// not recovered: Unmanaged memory load: [3CDA188]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v92 @ X0_v8+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v94 @ X8_v6+18]
		Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v94 @ X8_v6+18]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [3CDA148]
			object obj6 = 0;
			object obj7 = default;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj4, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CDA248]
			obj7 = 0;
			object obj8 = obj2;
			// not recovered: Unmanaged memory load: [v173 @ X8_v15+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v173 @ X8_v15+98]
			object obj10 = (nint)0 + (nint)24;
			// not recovered: Method not found @1833880
			match = predicate;
		}
		int num = ((List<System.__Canon>)(object)inbox.cases).RemoveAll(match);
		if (num >= 1)
		{
			string _ = _0024heeIMv._0024GSIWlx(315);
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v186 @ X8_v11+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v162 @ X8_v12+18]
			_0024JStfVL(_, 0);
		}
	}

	[Token(Token = "0x600059E")]
	[Address(RVA = "0x1AC7E14", Offset = "0x1AC3E14", Length = "0x170")]
	public static int _0024uIDtxU()
	{
		// not recovered: Unmanaged memory load: [3CD8318]
		object obj = 0;
		Inbox inbox = _0024dzUqyH();
		if (inbox != null)
		{
			// not recovered: Unmanaged memory load: [3CDA188]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v92 @ X0_v8+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
			Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
			bool flag = (nint)0 == 0;
			object obj5 = !flag;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [3CDA148]
				object obj6 = 0;
				object obj7 = default;
				Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj4, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CDA250]
				obj7 = 0;
				object obj8 = obj2;
				// not recovered: Unmanaged memory load: [v168 @ X8_v16+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v168 @ X8_v16+98]
				object obj10 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				match = predicate;
			}
			if (inbox.cases != null)
			{
				int num = ((List<System.__Canon>)(object)inbox.cases).RemoveAll(match);
				int result;
				if (num >= 1)
				{
					int num2 = ~num;
					result = num & num2;
					string _ = _0024heeIMv._0024GSIWlx(315);
					object obj11 = obj;
					// not recovered: Unmanaged memory load: [v191 @ X8_v12+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v189 @ X8_v13+18]
					_0024JStfVL(_, 0);
				}
				else
				{
					result = num & num;
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x600059F")]
	[Address(RVA = "0x1AC7F84", Offset = "0x1AC3F84", Length = "0x1E8")]
	public static string _0024BJOAFD(long _1)
	{
		long num = _0024TuhcKq;
		object obj = num - _1;
		// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
		object obj2 = -8608480567731124087L + obj;
		object obj3 = obj2 >> 5;
		long val = (long)(obj3 + obj2);
		long num2 = Math.Max(0L, val);
		if (num2 >= 1)
		{
			bool flag = num2 < 60;
			object obj4 = !flag;
			int _2;
			string text2;
			if (obj4 == null)
			{
				long num3 = default;
				string text = num3.ToString();
				_2 = 325;
				text2 = text;
			}
			else
			{
				bool flag2 = num2 < 1440;
				object obj5 = !flag2;
				long num4 = default;
				if (obj5 == null)
				{
					string text3 = num4.ToString();
					_2 = 324;
					text2 = text3;
				}
				else
				{
					// not recovered: Not implemented instruction: "Instruction UMULH not yet implemented."
					string text4 = num4.ToString();
					_2 = 323;
					text2 = text4;
				}
			}
			string text5 = _0024heeIMv._0024GSIWlx(_2);
			return text2 + text5;
		}
		return _0024heeIMv._0024GSIWlx(326);
	}

	[Token(Token = "0x60005A0")]
	[Address(RVA = "0x1AC816C", Offset = "0x1AC416C", Length = "0x478")]
	static _0024lPEDlQ()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string text = _0024heeIMv._0024GSIWlx(327);
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			object obj3 = default;
			object obj2 = obj3 + 32;
			obj2 = text;
			// not recovered: Method not found @1833880
			string text2 = _0024heeIMv._0024GSIWlx(328);
			// not recovered: Unmanaged memory load: [v148 @ X20_v5-8]
			object obj4 = 0 & 0xFFFFFFFEL;
			if (obj4 != null)
			{
				object obj5 = obj3 + 40;
				obj5 = text2;
				// not recovered: Method not found @1833880
				string text3 = _0024heeIMv._0024GSIWlx(329);
				// not recovered: Unmanaged memory load: [v201 @ X20_v7-10]
				bool flag = (nint)0 < (nint)2;
				object obj6 = !flag;
				// not recovered: Unmanaged memory load: [v201 @ X20_v7-10]
				object obj7 = -2;
				bool flag2 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag2;
				if (obj9 == null)
				{
					object obj10 = obj3 + 48;
					obj10 = text3;
					// not recovered: Method not found @1833880
					string text4 = _0024heeIMv._0024GSIWlx(330);
					// not recovered: Unmanaged memory load: [v141 @ X20_v9-18]
					object obj11 = 0 & 0xFFFFFFFCL;
					if (obj11 != null)
					{
						// not recovered: Unmanaged memory load: [3CD8318]
						object obj12 = 0;
						object obj13 = obj3 + 56;
						obj13 = text4;
						// not recovered: Method not found @1833880
						object obj14 = obj12;
						// not recovered: Unmanaged memory load: [v288 @ X8_v10+98]
						object obj15 = 0;
						obj15 = obj3;
						object obj16 = obj12;
						// not recovered: Method not found @1833880
						// not recovered: Unknown call target operand: "SzArrayNew"
						string text5 = _0024heeIMv._0024GSIWlx(331);
						// not recovered: Unmanaged memory load: [v295 @ X0_v29+18]
						if ((nint)0 != 0)
						{
							object obj18 = default;
							object obj17 = obj18 + 32;
							obj17 = text5;
							// not recovered: Method not found @1833880
							string text6 = _0024heeIMv._0024GSIWlx(332);
							// not recovered: Unmanaged memory load: [v202 @ X20_v11-8]
							object obj19 = 0 & 0xFFFFFFFEL;
							if (obj19 != null)
							{
								object obj20 = obj18 + 40;
								obj20 = text6;
								// not recovered: Method not found @1833880
								string text7 = _0024heeIMv._0024GSIWlx(333);
								// not recovered: Unmanaged memory load: [v203 @ X20_v13-10]
								bool flag3 = (nint)0 < (nint)2;
								object obj21 = !flag3;
								// not recovered: Unmanaged memory load: [v203 @ X20_v13-10]
								object obj22 = -2;
								bool flag4 = obj22 == null;
								object obj23 = ~obj21;
								object obj24 = obj23 | flag4;
								if (obj24 == null)
								{
									object obj25 = obj18 + 48;
									obj25 = text7;
									// not recovered: Method not found @1833880
									string text8 = _0024heeIMv._0024GSIWlx(0);
									// not recovered: Unmanaged memory load: [v204 @ X20_v15-18]
									object obj26 = 0 & 0xFFFFFFFCL;
									if (obj26 != null)
									{
										// not recovered: Unmanaged memory load: [3CD6328]
										object obj27 = 0;
										// not recovered: Unmanaged memory load: [3CDA270]
										object obj28 = 0;
										// not recovered: Unmanaged memory load: [3CDA268]
										object obj29 = 0;
										// not recovered: Unmanaged memory load: [3CD7F80]
										object obj30 = 0;
										// not recovered: Unmanaged memory load: [3CD7DD0]
										object obj31 = 0;
										// not recovered: Unmanaged memory load: [3CD9178]
										object obj32 = 0;
										object obj33 = obj18 + 56;
										obj33 = text8;
										// not recovered: Method not found @1833880
										object obj34 = obj12;
										// not recovered: Unmanaged memory load: [v336 @ X8_v17+98]
										object obj35 = 0;
										// not recovered: Unmanaged memory load: [v336 @ X8_v17+98]
										object obj36 = (nint)0 + (nint)8;
										// not recovered: Method not found @1833880
										Dictionary<System.__Canon, int> dictionary = new Dictionary<System.__Canon, int>();
										object obj37 = obj12;
										// not recovered: Unmanaged memory load: [v346 @ X8_v19+98]
										object obj38 = 0;
										// not recovered: Unmanaged memory load: [v346 @ X8_v19+98]
										object obj39 = (nint)0 + (nint)40;
										// not recovered: Method not found @1833880
										object obj40 = null;
										// not recovered: Method not found @2293044
										object obj41 = obj12;
										// not recovered: Unmanaged memory load: [v356 @ X8_v21+98]
										object obj42 = 0;
										// not recovered: Unmanaged memory load: [v356 @ X8_v21+98]
										object obj43 = (nint)0 + (nint)48;
										// not recovered: Method not found @1833880
										HashSet<ulong> hashSet = new HashSet<ulong>();
										object obj44 = obj12;
										// not recovered: Unmanaged memory load: [v366 @ X8_v23+98]
										object obj45 = 0;
										// not recovered: Unmanaged memory load: [v366 @ X8_v23+98]
										object obj46 = (nint)0 + (nint)56;
										// not recovered: Method not found @1833880
										HashSet<System.__Canon> hashSet2 = new HashSet<System.__Canon>();
										object obj47 = obj12;
										// not recovered: Unmanaged memory load: [v376 @ X8_v25+98]
										object obj48 = 0;
										// not recovered: Unmanaged memory load: [v376 @ X8_v25+98]
										object obj49 = (nint)0 + (nint)64;
										// not recovered: Method not found @1833880
										Dictionary<System.__Canon, int> dictionary2 = new Dictionary<System.__Canon, int>();
										object obj50 = obj12;
										// not recovered: Unmanaged memory load: [v386 @ X8_v27+98]
										object obj51 = 0;
										// not recovered: Unmanaged memory load: [v386 @ X8_v27+98]
										object obj52 = (nint)0 + (nint)72;
										// not recovered: Method not found @1833880
										Stopwatch stopwatch = new Stopwatch();
										object obj53 = obj12;
										// not recovered: Unmanaged memory load: [v396 @ X8_v29+98]
										object obj54 = 0;
										// not recovered: Unmanaged memory load: [v396 @ X8_v29+98]
										object obj55 = (nint)0 + (nint)88;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CDA260]
										object obj56 = 0;
										List<System.__Canon> list = new List<System.__Canon>();
										object obj57 = obj12;
										// not recovered: Unmanaged memory load: [v410 @ X8_v35+98]
										object obj58 = 0;
										// not recovered: Unmanaged memory load: [v410 @ X8_v35+98]
										object obj59 = (nint)0 + (nint)104;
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
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
