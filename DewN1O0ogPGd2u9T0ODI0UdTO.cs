using System;

// Token: 0x02000052 RID: 82
public class DewN1O0ogPGd2u9T0ODI0UdTO : Operand
{
	// Token: 0x060001CB RID: 459 RVA: 0x00004A46 File Offset: 0x00002C46
	public DewN1O0ogPGd2u9T0ODI0UdTO(string varName, DyJHosWPZogKNurb0ABmiiFzw valueProvider) : base(varName, valueProvider)
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0001E9AC File Offset: 0x0001CBAC
	public override void DrawConfigureTab()
	{
		DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr("Value to operand:");
		this.DDHL5dHqsaYl7cayh0CI4Kl5i = int.Parse(DfSnf1reQFNwsau1OeZRd0L7V.DU36E0og0g8UV2SBcoFJK589u(this.DDHL5dHqsaYl7cayh0CI4Kl5i.ToString()));
		bool flag = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(string.Format("{0}->{1}", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i));
		if (flag)
		{
			this.DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Set;
		}
		bool flag2 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(string.Format("{0}.Sum({1})", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i));
		if (flag2)
		{
			this.DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Sum;
		}
		bool flag3 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(string.Format("{0}.Reduce({1})", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i));
		if (flag3)
		{
			this.DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Reduce;
		}
		bool flag4 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(string.Format("{0}.Divide({1})", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i));
		if (flag4)
		{
			this.DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Divide;
		}
		bool flag5 = DfSnf1reQFNwsau1OeZRd0L7V.DkkAdSSbuRb9MN6rdIm2n00Fy(string.Format("{0}.Multiple({1})", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i));
		if (flag5)
		{
			this.DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Multiplie;
		}
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0001EABC File Offset: 0x0001CCBC
	public override string GetOperandValue()
	{
		bool flag = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Set;
		string result;
		if (flag)
		{
			result = string.Format("{0}->{1}", this.valueName, this.DDHL5dHqsaYl7cayh0CI4Kl5i);
		}
		else
		{
			result = string.Format("{0}.{1}({2})", this.valueName, this.DL0bWffU36oGw8klMfzo0EXMi, this.DDHL5dHqsaYl7cayh0CI4Kl5i);
		}
		return result;
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0001EB20 File Offset: 0x0001CD20
	public override void Proceed()
	{
		bool flag = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Set;
		if (flag)
		{
			this.valueProvider.DWdhOIxY9vq3aTAV10jz8zS1w(this.DDHL5dHqsaYl7cayh0CI4Kl5i);
		}
		else
		{
			bool flag2 = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Sum;
			if (flag2)
			{
				this.valueProvider.DWdhOIxY9vq3aTAV10jz8zS1w((int)this.valueProvider.D6iqIJHyo2KCdZmvDWSE0GUi4() + this.DDHL5dHqsaYl7cayh0CI4Kl5i);
			}
			else
			{
				bool flag3 = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Reduce;
				if (flag3)
				{
					this.valueProvider.DWdhOIxY9vq3aTAV10jz8zS1w((int)this.valueProvider.D6iqIJHyo2KCdZmvDWSE0GUi4() - this.DDHL5dHqsaYl7cayh0CI4Kl5i);
				}
				else
				{
					bool flag4 = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Divide;
					if (flag4)
					{
						this.valueProvider.DWdhOIxY9vq3aTAV10jz8zS1w((int)this.valueProvider.D6iqIJHyo2KCdZmvDWSE0GUi4() / this.DDHL5dHqsaYl7cayh0CI4Kl5i);
					}
					else
					{
						bool flag5 = this.DL0bWffU36oGw8klMfzo0EXMi == Du3vHqsXx7WRX1aHq3Q0wy0fA.Multiplie;
						if (flag5)
						{
							this.valueProvider.DWdhOIxY9vq3aTAV10jz8zS1w((int)this.valueProvider.D6iqIJHyo2KCdZmvDWSE0GUi4() * this.DDHL5dHqsaYl7cayh0CI4Kl5i);
						}
					}
				}
			}
		}
	}

	// Token: 0x040001C6 RID: 454
	public Du3vHqsXx7WRX1aHq3Q0wy0fA DL0bWffU36oGw8klMfzo0EXMi = Du3vHqsXx7WRX1aHq3Q0wy0fA.Set;

	// Token: 0x040001C7 RID: 455
	public int DDHL5dHqsaYl7cayh0CI4Kl5i = 0;
}
