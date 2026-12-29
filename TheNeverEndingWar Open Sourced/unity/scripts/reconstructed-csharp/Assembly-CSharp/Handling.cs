using System;

[Serializable]
[Token(Token = "0x2000143")]
public class Handling
{
	[Token(Token = "0x4000B08")]
	[FieldOffset(Offset = "0x10")]
	public float grip;

	[Token(Token = "0x4000B09")]
	[FieldOffset(Offset = "0x14")]
	public float brakingGrip;

	[Token(Token = "0x4000B0A")]
	[FieldOffset(Offset = "0x18")]
	public float turnResponse;

	[Token(Token = "0x4000B0B")]
	[FieldOffset(Offset = "0x1C")]
	public float overturn;

	[Token(Token = "0x4000B0C")]
	[FieldOffset(Offset = "0x20")]
	public float drag;

	[Token(Token = "0x4000B0D")]
	[FieldOffset(Offset = "0x24")]
	public float scrub;

	[Token(Token = "0x4000B0E")]
	[FieldOffset(Offset = "0x28")]
	public float bounce;

	[Token(Token = "0x4000B0F")]
	[FieldOffset(Offset = "0x2C")]
	public float scrape;

	[NonSerialized]
	[Token(Token = "0x4000B10")]
	[FieldOffset(Offset = "0x30")]
	public float forward;

	[NonSerialized]
	[Token(Token = "0x4000B11")]
	[FieldOffset(Offset = "0x34")]
	public float side;

	[NonSerialized]
	[Token(Token = "0x4000B12")]
	[FieldOffset(Offset = "0x38")]
	public float turn;

	[NonSerialized]
	[Token(Token = "0x4000B13")]
	[FieldOffset(Offset = "0x3C")]
	public float push;

	[NonSerialized]
	[Token(Token = "0x4000B14")]
	[FieldOffset(Offset = "0x40")]
	public float lean;

	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x1B0EA1C", Offset = "0x1B0AA1C", Length = "0xC")]
	public void _0024jhSkYG()
	{
		forward = 0f;
		turn = 0f;
		lean = 0f;
	}

	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x1B0EA28", Offset = "0x1B0AA28", Length = "0x90")]
	public void _0024ppZwIv(float _1)
	{
		push = 0f;
		lean = 0f;
		float num = _1 * 20f;
		float num2 = _1 * 20f;
		float num3 = 0f - num2;
		float num4 = 0f - turn;
		bool flag = num4 < 0f;
		object obj = num4 ^ num4;
		object obj2 = num4 & obj;
		bool flag2 = (nint)obj2 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag3 = flag == flag2;
		object obj3 = !flag3;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num3 = num;
		}
		bool flag4 = num4 < num;
		object obj5 = !flag4;
		float num5 = num4 - num;
		bool flag5 = num5 == 0f;
		float num6 = turn + num3;
		object obj6 = !flag5;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		float num7 = ((obj8 != null) ? 0f : num6);
		float num8 = num7 * _1;
		turn = num7;
		float num9 = num8;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num10 = num9 * 0f;
		// not recovered: Method not found @3AE3E00
		object obj9 = default;
		float num11 = forward * (float)obj9;
		object obj10 = default;
		float num12 = forward * (float)obj10;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		float num13 = num12 + num11;
		forward = num13;
	}

	[Token(Token = "0x60008E0")]
	[Address(RVA = "0x1B0EB0C", Offset = "0x1B0AB0C", Length = "0x4B8")]
	public void _0024SVwZFV(float _1, Jeep _2, float _3, float _4, float _5, float _6, bool _7, float _8, float _9)
	{
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num = _6 / 6f;
		float num2 = num - 1f;
		bool flag = num2 < 0f;
		bool flag2 = num2 == 0f;
		object obj = (double)num ^ 1.0;
		object obj2 = num ^ num2;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			num = 1f;
		}
		float num4 = default;
		float num3 = num * num4;
		bool flag5 = num3 < 0f;
		double num5 = 0.0;
		if (!flag5)
		{
			bool flag6 = !((double)num3 > 1.0);
			num5 = num3;
			if (!flag6)
			{
				num5 = 1.0;
			}
		}
		double num6 = (double)brakingGrip + -1.0;
		double num7 = num6 * num5;
		double num8 = num7 + 1.0;
		float num9 = grip;
		// not recovered: Unmanaged memory load: [A1D844]
		float num10 = num9 * 0f;
		double num11 = (double)num10 * num8;
		double num12 = ((!((double)_2.pull < num11)) ? num11 : ((double)_2.pull));
		double num13 = ((!((double)_2.brakes < num11)) ? num11 : ((double)_2.brakes));
		float num14 = _3;
		// not recovered: Unmanaged memory load: [A1DE4C]
		float num15 = num14 - 0f;
		bool flag7 = num15 < 0f;
		object obj7 = !flag7;
		float num16 = num4;
		// not recovered: Unmanaged memory load: [A1DE4C]
		object obj8 = ((!(num16 < 0f)) ? ((object)1) : obj7);
		// not recovered: Unmanaged memory load: [A1DE4C]
		bool flag8 = !(_3 > 0f);
		float num17 = forward;
		if (!flag8)
		{
			if ((double)forward > -0.5)
			{
				float num18 = ((!(forward < 0f)) ? forward : 0f);
				float num19 = num18 / _2.topSpeed;
				float num20 = num19 * num19;
				double num21 = 1.0 - (double)num20;
				bool flag9 = num21 < 0.0;
				double num22 = 0.0;
				if (!flag9)
				{
					bool flag10 = !(num21 > 1.0);
					num22 = num21;
					if (!flag10)
					{
						num22 = 1.0;
					}
				}
				double num23 = num12 * (double)_3;
				double num24 = num23 * num22;
				double num25 = num24 * (double)_1;
				num17 = forward + (float)num25;
			}
			else
			{
				double num26 = num13 * (double)_3;
				float num27 = 0f - forward;
				double num28 = num26 * (double)_1;
				double num29 = num26 * (double)_1;
				double num30 = 0.0 - num29;
				bool flag11 = num27 < 0f;
				object obj9 = num27 ^ num27;
				object obj10 = num27 & obj9;
				bool flag12 = (nint)obj10 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag13 = flag11 == flag12;
				object obj11 = !flag13;
				object obj12 = ~obj11;
				if (obj12 != null)
				{
					num30 = num28;
				}
				bool flag14 = (double)num27 < num28;
				object obj13 = !flag14;
				float num31 = num27 - (float)num28;
				bool flag15 = num31 == 0f;
				float num32 = forward + (float)num30;
				object obj14 = !flag15;
				object obj15 = obj13 & obj14;
				object obj16 = ~obj15;
				num17 = ((obj16 != null) ? 0f : num32);
			}
			forward = num17;
		}
		float num33 = num4;
		// not recovered: Unmanaged memory load: [A1DE4C]
		if (num33 > 0f)
		{
			float num34 = num17;
			// not recovered: Unmanaged memory load: [A1DF3C]
			double num35;
			float num36;
			if (num34 > 0f)
			{
				num35 = num13 * (double)num4;
				num36 = 0f;
			}
			else
			{
				float num37 = _2.reverseSpeed * num4;
				num36 = 0f - num37;
				double num38 = num12;
				// not recovered: Unmanaged memory load: [A1D90C]
				num35 = num38 * 0.0;
			}
			num12 = (double)num36 - (double)num17;
			num13 = num35 * (double)_1;
			double num39 = num35 * (double)_1;
			double num40 = 0.0 - num39;
			bool flag16 = num12 < 0.0;
			object obj17 = num12 ^ num12;
			object obj18 = num12 & obj17;
			bool flag17 = (nint)obj18 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag18 = flag16 == flag17;
			object obj19 = !flag18;
			object obj20 = ~obj19;
			if (obj20 != null)
			{
				num40 = num13;
			}
			bool flag19 = num12 < num13;
			object obj21 = !flag19;
			double num41 = num12 - num13;
			bool flag20 = num41 == 0.0;
			num4 = num17 + (float)num40;
			object obj22 = !flag20;
			object obj23 = obj21 & obj22;
			object obj24 = ~obj23;
			num17 = (forward = ((obj24 != null) ? num36 : num4));
		}
		object obj25 = !_7;
		object obj26 = obj8 | obj25;
		object obj27 = obj26 & 1;
		double num42;
		if (obj27 != null)
		{
			bool flag21 = !_7;
			object obj28 = !flag21;
			num42 = num12;
			if (obj28 == null)
			{
				goto IL_045d;
			}
		}
		else
		{
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			// not recovered: Unmanaged memory load: [A1D90C]
			num12 = 0.0;
			float num43 = num4;
			// not recovered: Unmanaged memory load: [A1D90C]
			bool flag22 = num43 < 0f;
			// not recovered: Unmanaged memory load: [A1D90C]
			num42 = 0.0;
			if (flag22)
			{
				goto IL_045d;
			}
		}
		float num45 = default;
		float num44 = num45;
		// not recovered: Unmanaged memory load: [A1D844]
		float num46 = num44 * 0f;
		float num47 = num46 * _2.weight;
		float num48 = num47 * _1;
		float num49 = num17 - num48;
		object obj29 = 1;
		goto IL_12dd;
		IL_045d:
		bool flag23 = !_7;
		object obj30 = !flag23;
		object obj31 = ~obj30;
		double num50 = ((obj31 != null) ? 5.0 : 2.0);
		float num51 = 0f - num17;
		num45 = (float)num50 * _1;
		double num52 = num50 * (double)_1;
		float num53 = (float)(0.0 - num52);
		bool flag24 = num51 < 0f;
		object obj32 = num51 ^ num51;
		object obj33 = num51 & obj32;
		bool flag25 = (nint)obj33 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag26 = flag24 == flag25;
		object obj34 = !flag26;
		object obj35 = ~obj34;
		if (obj35 != null)
		{
			num53 = num45;
		}
		bool flag27 = num51 < num45;
		object obj36 = !flag27;
		float num54 = num51 - num45;
		bool flag28 = num54 == 0f;
		float num55 = num17 + num53;
		object obj37 = !flag28;
		object obj38 = obj36 & obj37;
		object obj39 = ~obj38;
		num49 = ((obj39 != null) ? 0f : num55);
		obj29 = 0;
		num42 = num12;
		goto IL_12dd;
		IL_12dd:
		bool flag29 = obj8 == null;
		float num56 = num49;
		// not recovered: Unmanaged memory load: [A1DF3C]
		float num57 = num56 * 0f;
		float num58 = num57 * _1;
		object obj40 = !flag29;
		object obj41 = ~obj40;
		if (obj41 == null)
		{
			num58 = 0f;
		}
		float num59 = num49 - num58;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num60 = num59 * num49;
		float num61 = drag * num60;
		float num62 = num61 * _1;
		float num63 = num59 - num62;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		float num64 = _5;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num65 = num64 * 0f;
		// not recovered: Method not found @3AE3E60
		float num66 = num63 / _6;
		double num67 = num11 * (double)overturn;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		double num68 = num67 / (double)_5;
		float num69 = num65 * num66;
		float num70 = num69;
		// not recovered: Unmanaged memory load: [A1DB54]
		float num71 = num70 * 0f;
		double num72 = num68;
		// not recovered: Unmanaged memory load: [A1DB54]
		double num73 = num72 * 0.0;
		float num74 = (float)(0.0 - num73);
		if (!(num71 < num74))
		{
			double num75 = num68;
			// not recovered: Unmanaged memory load: [A1DB54]
			num68 = num75 * 0.0;
			bool flag30 = !((double)num71 > num68);
			num74 = num71;
			if (!flag30)
			{
				num74 = (float)num68;
			}
		}
		float num76 = turnResponse * _1;
		object obj42 = 0f - num76;
		// not recovered: Method not found @3AE3DA0
		double num77 = 1.0 - (double)obj42;
		bool flag31 = num77 < 0.0;
		double num78 = 0.0;
		if (!flag31)
		{
			bool flag32 = !(num77 > 1.0);
			num78 = num77;
			num68 = 1.0;
			if (!flag32)
			{
				num78 = 1.0;
				num68 = 1.0;
			}
		}
		float num79 = num74 - turn;
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		float num80 = num79 * (float)num78;
		float num81 = turn + num80;
		double num82 = num68;
		// not recovered: Unmanaged memory load: [A1DBBC]
		bool flag33;
		if (num82 < 0.0)
		{
			// not recovered: Unmanaged memory load: [A1DBBC]
			object obj44 = default;
			object obj43 = obj44 - 0;
			flag33 = (nint)obj43 < 0;
		}
		else
		{
			flag33 = false;
		}
		object obj45 = !flag33;
		float num83 = ((obj45 != null) ? num81 : 0f);
		float num84 = num83 * _1;
		turn = num83;
		float num85 = num84;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num86 = num85 * 0f;
		// not recovered: Method not found @3AE3E00
		object obj46 = default;
		float num87 = num63 * (float)obj46;
		object obj47 = default;
		float num88 = side * (float)obj47;
		float num89 = side * (float)obj46;
		float num90 = num63 * (float)obj47;
		float num91 = num87 + num88;
		float num92 = num89 - num90;
		forward = num91;
		side = num92;
		if (obj29 != null)
		{
			float num93 = _9;
			// not recovered: Unmanaged memory load: [A1DDF8]
			float num94 = num93 * 0f;
			float num95 = num94 * _2.weight;
			num89 = num95 * _1;
			num92 += num89;
		}
		// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
		double num96 = num11 * (double)_1;
		if ((double)num89 < num96)
		{
			num96 = num89;
		}
		bool flag34 = num92 < 0f;
		object obj48 = num92 ^ num92;
		object obj49 = num92 & obj48;
		bool flag35 = (nint)obj49 < 0;
		double num97 = 0.0 - num96;
		bool flag36 = flag34 == flag35;
		object obj50 = !flag36;
		object obj51 = ~obj50;
		if (obj51 == null)
		{
			num96 = num97;
		}
		float num98 = num92 - (float)num96;
		side = num98;
		if ((double)num89 > 1.0)
		{
			float num99 = num89 + -1f;
			float num100 = num99 * scrub;
			double num101 = num11 * (double)num100;
			double num102 = num101 * 0.25;
			float num103 = 0f - num91;
			num97 = num102 * (double)_1;
			double num104 = num102 * (double)_1;
			double num105 = 0.0 - num104;
			bool flag37 = num103 < 0f;
			object obj52 = num103 ^ num103;
			object obj53 = num103 & obj52;
			bool flag38 = (nint)obj53 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag39 = flag37 == flag38;
			object obj54 = !flag39;
			object obj55 = ~obj54;
			if (obj55 != null)
			{
				num105 = num97;
			}
			bool flag40 = (double)num103 < num97;
			object obj56 = !flag40;
			float num106 = num103 - (float)num97;
			bool flag41 = num106 == 0f;
			float num107 = num91 + (float)num105;
			object obj57 = !flag41;
			object obj58 = obj56 & obj57;
			object obj59 = ~obj58;
			num91 = (forward = ((obj59 != null) ? 0f : num107));
			num96 = 0.0;
		}
		float num108 = _1 * -12f;
		// not recovered: Not implemented instruction: "Instruction FMAXNM not yet implemented."
		// not recovered: Method not found @3AE3DA0
		double num109 = 1.0 - (double)num108;
		float num110 = num91 - forward;
		float num111 = num110 / side;
		object obj61;
		double num115;
		object obj60;
		if (num109 < 0.0)
		{
			float num112 = num111 - push;
			float num113 = num112 * 0f;
			float num114 = push + num113;
			obj60 = this + 64;
			obj61 = obj60;
			num115 = 0.0;
		}
		else
		{
			float num116 = num111 - push;
			double num117 = num109 - 1.0;
			bool flag42 = num117 < 0.0;
			bool flag43 = num117 == 0.0;
			object obj62 = num109 ^ 1.0;
			object obj63 = num109 ^ num117;
			object obj64 = obj62 & obj63;
			bool flag44 = (nint)obj64 < 0;
			bool flag45 = flag42 == flag44;
			object obj65 = !flag43;
			object obj66 = flag45 & obj65;
			object obj67 = ~obj66;
			double num118 = ((obj67 != null) ? num109 : 1.0);
			float num119 = num116 * (float)num118;
			float num120 = push + num119;
			obj60 = this + 64;
			obj61 = obj60;
			bool flag46 = num109 > 1.0;
			num115 = 1.0;
			if (!flag46)
			{
				num115 = num109;
			}
		}
		float num121 = num83;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num122 = num121 * 0f;
		float num123 = num122 * num91;
		float num124 = num123 - (float)obj61;
		float num125 = num124 * (float)num115;
		float num126 = (float)obj61 + num125;
		obj60 = num126;
	}

	[Token(Token = "0x60008E1")]
	[Address(RVA = "0x1B0EAB8", Offset = "0x1B0AAB8", Length = "0x54")]
	private void _0024sTGYck(float _1)
	{
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float num2 = num * 0f;
		// not recovered: Method not found @3AE3E00
		object obj = default;
		float num3 = forward * (float)obj;
		object obj2 = default;
		float num4 = forward * (float)obj2;
		// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
		float num5 = num4 + num3;
		forward = num5;
	}

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x1B0EFC4", Offset = "0x1B0AFC4", Length = "0x5C")]
	public float _0024TejLbp(float _1, float _2)
	{
		float num = _1 * forward;
		object obj = default;
		float num2 = _2 * (float)obj;
		float num3 = num + num2;
		bool flag = !(num3 < 0f);
		float result = 0f;
		if (!flag)
		{
			result = 0f - num3;
			object obj2 = default;
			float num4 = _1 * (float)obj2;
			float num5 = forward + num4;
			object obj3 = default;
			float num6 = num4 * (float)obj3;
			object obj4 = default;
			float num7 = num5 * (float)obj4;
			float num8 = num7 + num6;
			float num9 = turn;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num10 = num9 * 0f;
			forward = num8;
			turn = num10;
		}
		return result;
	}

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x1B0F020", Offset = "0x1B0B020", Length = "0x1C")]
	public Handling()
	{
		// not recovered: Unmanaged memory load: [A1E270]
		grip = 0f;
		// not recovered: Unmanaged memory load: [A20860]
		drag = 0f;
		base._002Ector();
	}
}
