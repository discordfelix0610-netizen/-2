using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class D9GvFjjLoOBB5Fw1bmxdO6sfl
{
	// Token: 0x1700001D RID: 29
	// (get) Token: 0x06000206 RID: 518 RVA: 0x00004D02 File Offset: 0x00002F02
	// (set) Token: 0x06000207 RID: 519 RVA: 0x0001F5DC File Offset: 0x0001D7DC
	public bool enabled
	{
		get
		{
			return this.D0iuWkjUsmj1WdOdGl0kNbZuG;
		}
		set
		{
			bool flag = this.D0iuWkjUsmj1WdOdGl0kNbZuG != value;
			if (flag)
			{
				bool flag2 = !value;
				if (flag2)
				{
					ColorSettings.Dm1yU0WDHZZ9CX71UzqkoDhsS.Remove(this);
					for (int i = 0; i < this.D5dLoAJyh2PhB55ElYyLrrj9X.Count; i++)
					{
						bool flag3 = this.D5dLoAJyh2PhB55ElYyLrrj9X[i] == null;
						if (!flag3)
						{
							try
							{
								this.D5dLoAJyh2PhB55ElYyLrrj9X[i].DfBTNJvHDQyo4zQWvjx5EgBo3();
								Object.Destroy(this.D5dLoAJyh2PhB55ElYyLrrj9X[i]);
							}
							catch
							{
							}
						}
					}
					this.D5dLoAJyh2PhB55ElYyLrrj9X.Clear();
				}
				else
				{
					ColorSettings.Dm1yU0WDHZZ9CX71UzqkoDhsS.Add(this);
				}
			}
			this.D0iuWkjUsmj1WdOdGl0kNbZuG = value;
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0001F6B0 File Offset: 0x0001D8B0
	public D9GvFjjLoOBB5Fw1bmxdO6sfl(string categoryName, string formattedText, DtK3ETzpzX4STe9txI0wPlDw7 refreshAction, DtK3ETzpzX4STe9txI0wPlDw7 drawAction, ValueTuple<Color32, string>[] lineLists, params Db7LMfGN3qNdUXegSbXXoe3kI[] options)
	{
		this.DEmIczK0PPseLkRpSBnn0uBIr = formattedText;
		this.DinJU1EYdbLhv3JOAxO6tSQP3 = categoryName;
		this.DAdUnEDD1xygBeoQ5U2nqwq5p = new List<DKwHx0Bo0ms0niJyNKQlDGRly>
		{
			new DKwHx0Bo0ms0niJyNKQlDGRly(formattedText)
		};
		this.DvFgRgB50ic2604keVSU9QZ4F = refreshAction;
		this.DAc7p3d7rKzslkvzIq6oa8NiC = drawAction;
		this.D1l0CzUeyUpMw4g82r5fdoNBf = options;
		this.DE93z3Ws7yae2CBBNvY8vXyYj = new DDSkC4O7mhA7NaljJrQwqFpAI[lineLists.Length];
		for (int i = 0; i < lineLists.Length; i++)
		{
			this.DE93z3Ws7yae2CBBNvY8vXyYj[i] = new DDSkC4O7mhA7NaljJrQwqFpAI(lineLists[i].Item1, lineLists[i].Item2, false);
		}
		this.DJDAp637PPa54Epfs5AKTKUiP = new Material(Shader.Find("Hidden/Internal-Colored"))
		{
			hideFlags = 61,
			color = Color.white
		};
		this.DJDAp637PPa54Epfs5AKTKUiP.SetInt("_SrcBlend", 5);
		this.DJDAp637PPa54Epfs5AKTKUiP.SetInt("_DstBlend", 10);
		this.DJDAp637PPa54Epfs5AKTKUiP.SetInt("_Cull", 0);
		this.DJDAp637PPa54Epfs5AKTKUiP.SetInt("_ZWrite", 0);
		this.DJDAp637PPa54Epfs5AKTKUiP.SetInt("_ZTest", 0);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0001F878 File Offset: 0x0001DA78
	public void DGTLejKCh1CI5zSRRb01ykvMa(D4soAwnVvYcjgFUTr60bhekNa writer)
	{
		writer.DA92Z0JQbTVNQ6pTYuWSa1sAx(8);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.D0iuWkjUsmj1WdOdGl0kNbZuG);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DZveacby5XpptfZdupAKrHAJ4);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.D0a8JTIoKJ7lPCc6c17JLYMrh);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DmUOjk8o6ylkuFtF6ouaHvyj0);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DUw3490iGxa0GAutX0Wx9v9sY);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DNiHmwwp23pmc0wf4eYKxHN7r);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DGcVQewpzEvBqParu3nJEo04l);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DZP2VefcfuxE7nK8c3HoYJ20v);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DJi9Oirz8AVJBYpI2Cj3e3GL3);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DjXmQWDMu2MxnzWFuvmFxSQbI);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.Dg0uOWZFgqqRnqN6o3YqNdT0T);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.Dpe143xKmPi4lmfFl2ps3Qm2q);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.Dcl3yt0AQic3GDMaAr01SxiLL);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DR2mNUWRZLoCqzNHsFFIcqLsX);
		writer.DJQsYvaNbJkXkDVkA9r3iH01R(this.DGj170GdCDg8SYpbz1a5KyhK3);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DvG8xDNGQcZXoiwBRSmX5JGcA);
		writer.DEmUP5iYpcFYMJQdelMOP2C1N(this.DNUVxlEKDV9ukgUnKRGMEIn39);
		writer.DHfaCEQ3LqpbAtu3fZPPhDruj(this.DkAQpnCh9XTSBw1Dj2ZSJH1KH);
		writer.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)this.DAdUnEDD1xygBeoQ5U2nqwq5p.Count);
		foreach (DKwHx0Bo0ms0niJyNKQlDGRly dkwHx0Bo0ms0niJyNKQlDGRly in this.DAdUnEDD1xygBeoQ5U2nqwq5p)
		{
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.DvM5jEyrw95yf1vKut8jL0vAl);
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.DgheRyb50PVOAs3Z1x0N3QaoR);
			writer.D753vdnmmHreLs0WXEhK1uIuV(dkwHx0Bo0ms0niJyNKQlDGRly.Dahac5uUphe8bFCN3w3H4cC2S);
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.DEYb3E4Qkay0mXg90iZWIRAT8);
			writer.DJQsYvaNbJkXkDVkA9r3iH01R(dkwHx0Bo0ms0niJyNKQlDGRly.DVR6m3Aw5MKzBAN6oeBWGHImk);
			writer.D1bGNGTPgo57eqG87hgby2BFX(dkwHx0Bo0ms0niJyNKQlDGRly.DgK0zGQzAiV2kQf7m0AVLVwb3);
			writer.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)dkwHx0Bo0ms0niJyNKQlDGRly.DB0BSfCgo5oHAEhNo3c3XUoG4._enum);
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.D6UFcd2sshq1n5c1K4afAzwFh);
			writer.DYM9f9J6g6UmUpgZraSnVFhh0(dkwHx0Bo0ms0niJyNKQlDGRly.DQnjmNxVKHKg508PXW1pAQ2dP.D2DHy54YkWoE7T5uh7kiBnUuj);
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.DQnjmNxVKHKg508PXW1pAQ2dP.DxGtToVunpRYHyMRphWXPvoWX);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.DKtJbb1u44Oyv79IjoFrhXe0x);
			writer.DHfaCEQ3LqpbAtu3fZPPhDruj(dkwHx0Bo0ms0niJyNKQlDGRly.DKsBv16BkT776zF0chYdvdNQb);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.DgEQFvO5lz0F18G7VxNEPwusG);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.D2vSUA8EX7ZSZAfJlH06xEovU);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.DXWKBsbD7RgYgzxS9k6Ig0SDe);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.DyDgwl8zfocu9Y5n6yqknENM6);
			writer.DEmUP5iYpcFYMJQdelMOP2C1N(dkwHx0Bo0ms0niJyNKQlDGRly.DSCBUw2j6h0u2D3h8H5oXFZx5);
		}
		writer.D753vdnmmHreLs0WXEhK1uIuV(this.DK7hEAZ45Cb4H9XapE8DgupoJ);
		writer.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)this.D1l0CzUeyUpMw4g82r5fdoNBf.Length);
		writer.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)this.DE93z3Ws7yae2CBBNvY8vXyYj.Length);
		byte b = 0;
		while ((int)b < this.DE93z3Ws7yae2CBBNvY8vXyYj.Length)
		{
			writer.DYM9f9J6g6UmUpgZraSnVFhh0(this.DE93z3Ws7yae2CBBNvY8vXyYj[(int)b].D2DHy54YkWoE7T5uh7kiBnUuj);
			b += 1;
		}
		for (int i = 0; i < this.D1l0CzUeyUpMw4g82r5fdoNBf.Length; i++)
		{
			this.D1l0CzUeyUpMw4g82r5fdoNBf[i].Serialize(writer);
		}
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0001FB54 File Offset: 0x0001DD54
	public void DxoyH7GQL0iOziklbenij8nHg(NetReader reader)
	{
		byte b = reader.ReadByte();
		this.enabled = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		this.DZveacby5XpptfZdupAKrHAJ4 = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		this.D0a8JTIoKJ7lPCc6c17JLYMrh = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		this.DmUOjk8o6ylkuFtF6ouaHvyj0 = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		bool flag = b >= 3;
		if (flag)
		{
			this.DUw3490iGxa0GAutX0Wx9v9sY = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DNiHmwwp23pmc0wf4eYKxHN7r = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DGcVQewpzEvBqParu3nJEo04l = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DZP2VefcfuxE7nK8c3HoYJ20v = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DJi9Oirz8AVJBYpI2Cj3e3GL3 = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DjXmQWDMu2MxnzWFuvmFxSQbI = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.Dg0uOWZFgqqRnqN6o3YqNdT0T = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		}
		this.Dpe143xKmPi4lmfFl2ps3Qm2q = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		bool flag2 = b >= 3;
		if (flag2)
		{
			this.Dcl3yt0AQic3GDMaAr01SxiLL = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		}
		bool flag3 = b >= 8;
		if (flag3)
		{
			this.DR2mNUWRZLoCqzNHsFFIcqLsX = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		}
		this.DGj170GdCDg8SYpbz1a5KyhK3 = reader.DVU9tjqGF7DAxAIxVRvUkCk9g();
		this.DvG8xDNGQcZXoiwBRSmX5JGcA = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		this.DNUVxlEKDV9ukgUnKRGMEIn39 = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
		this.DkAQpnCh9XTSBw1Dj2ZSJH1KH = reader.D4mFXIBCMfyd2AM67fB00vZA5();
		bool flag4 = b >= 3;
		if (flag4)
		{
			this.DAdUnEDD1xygBeoQ5U2nqwq5p.Clear();
			byte b2 = reader.ReadByte();
			for (byte b3 = 0; b3 < b2; b3 += 1)
			{
				this.DAdUnEDD1xygBeoQ5U2nqwq5p.Add(new DKwHx0Bo0ms0niJyNKQlDGRly(""));
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DvM5jEyrw95yf1vKut8jL0vAl = reader.D4mFXIBCMfyd2AM67fB00vZA5();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DgheRyb50PVOAs3Z1x0N3QaoR = reader.D4mFXIBCMfyd2AM67fB00vZA5();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].Dahac5uUphe8bFCN3w3H4cC2S = reader.DXPYodJ7aHxG0xi5YWau4aAiO();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DEYb3E4Qkay0mXg90iZWIRAT8 = reader.D4mFXIBCMfyd2AM67fB00vZA5();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DVR6m3Aw5MKzBAN6oeBWGHImk = reader.DVU9tjqGF7DAxAIxVRvUkCk9g();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DgK0zGQzAiV2kQf7m0AVLVwb3 = reader.DZw6G8Qzndjv6u4XGXtoNQTo5();
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DB0BSfCgo5oHAEhNo3c3XUoG4 = (D0AV781xWWtYY2qCFm7HkKkVd)reader.ReadByte();
				bool flag5 = b >= 4;
				if (flag5)
				{
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].D6UFcd2sshq1n5c1K4afAzwFh = reader.D4mFXIBCMfyd2AM67fB00vZA5();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DQnjmNxVKHKg508PXW1pAQ2dP.settedColor = reader.DwlApjQ46O17H4wklqqu6uEjE();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DQnjmNxVKHKg508PXW1pAQ2dP.isGradient = reader.D4mFXIBCMfyd2AM67fB00vZA5();
				}
				this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DKtJbb1u44Oyv79IjoFrhXe0x = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
				bool flag6 = b >= 5;
				if (flag6)
				{
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DKsBv16BkT776zF0chYdvdNQb = reader.D4mFXIBCMfyd2AM67fB00vZA5();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DgEQFvO5lz0F18G7VxNEPwusG = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].D2vSUA8EX7ZSZAfJlH06xEovU = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DXWKBsbD7RgYgzxS9k6Ig0SDe = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DyDgwl8zfocu9Y5n6yqknENM6 = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
				}
				bool flag7 = b >= 7;
				if (flag7)
				{
					this.DAdUnEDD1xygBeoQ5U2nqwq5p[(int)b3].DSCBUw2j6h0u2D3h8H5oXFZx5 = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
				}
			}
		}
		else
		{
			this.DAdUnEDD1xygBeoQ5U2nqwq5p = new List<DKwHx0Bo0ms0niJyNKQlDGRly>
			{
				new DKwHx0Bo0ms0niJyNKQlDGRly("")
			};
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DgheRyb50PVOAs3Z1x0N3QaoR = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].Dahac5uUphe8bFCN3w3H4cC2S = reader.DXPYodJ7aHxG0xi5YWau4aAiO();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DEYb3E4Qkay0mXg90iZWIRAT8 = reader.D4mFXIBCMfyd2AM67fB00vZA5();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DVR6m3Aw5MKzBAN6oeBWGHImk = reader.DVU9tjqGF7DAxAIxVRvUkCk9g();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DgK0zGQzAiV2kQf7m0AVLVwb3 = reader.DZw6G8Qzndjv6u4XGXtoNQTo5();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DB0BSfCgo5oHAEhNo3c3XUoG4 = (D0AV781xWWtYY2qCFm7HkKkVd)reader.ReadByte();
			this.DAdUnEDD1xygBeoQ5U2nqwq5p[0].DKtJbb1u44Oyv79IjoFrhXe0x = reader.DfLqN3i7hEqvTsgks5gfMjSIk();
		}
		bool flag8 = b >= 6;
		if (flag8)
		{
			string text = reader.DXPYodJ7aHxG0xi5YWau4aAiO();
			this.DK7hEAZ45Cb4H9XapE8DgupoJ = text;
			bool flag9 = !string.IsNullOrEmpty(text);
			if (flag9)
			{
				this.D7wu0lUlD50UQOQfEo0KXyPgc.font = DtspLD0gSY0htmCw0UOQ07Ye6.DYZg83zXo3uwCnq3eVdMuISLp[text];
				this.DpRdlqKPqKAf19Mg8HvkrGtuo.font = DtspLD0gSY0htmCw0UOQ07Ye6.DYZg83zXo3uwCnq3eVdMuISLp[text];
			}
			else
			{
				this.D7wu0lUlD50UQOQfEo0KXyPgc.font = AssetManager.DOCQvyKmKcvR651piWB4dIShe.font;
				this.DpRdlqKPqKAf19Mg8HvkrGtuo.font = AssetManager.DsDQ6Yxb9S1ELJHNqQpkN3wAl.font;
			}
		}
		byte b4 = reader.ReadByte();
		bool flag10 = b >= 2;
		if (flag10)
		{
			byte b5 = reader.ReadByte();
			byte b6 = 0;
			while ((int)b6 < Mathf.Min((int)b5, this.DE93z3Ws7yae2CBBNvY8vXyYj.Length))
			{
				this.DE93z3Ws7yae2CBBNvY8vXyYj[(int)b6].settedColor = reader.DwlApjQ46O17H4wklqqu6uEjE();
				b6 += 1;
			}
		}
		for (int i = 0; i < (int)b4; i++)
		{
			this.D1l0CzUeyUpMw4g82r5fdoNBf[i].Deserialize(reader);
		}
	}

	// Token: 0x04000217 RID: 535
	private const byte DxjPMGdkv6v1tKIBTAVn7j9X4 = 8;

	// Token: 0x04000218 RID: 536
	public bool D0iuWkjUsmj1WdOdGl0kNbZuG = false;

	// Token: 0x04000219 RID: 537
	public string DinJU1EYdbLhv3JOAxO6tSQP3;

	// Token: 0x0400021A RID: 538
	public bool DZveacby5XpptfZdupAKrHAJ4 = false;

	// Token: 0x0400021B RID: 539
	public bool DUw3490iGxa0GAutX0Wx9v9sY = false;

	// Token: 0x0400021C RID: 540
	public bool DNiHmwwp23pmc0wf4eYKxHN7r = false;

	// Token: 0x0400021D RID: 541
	public bool DGcVQewpzEvBqParu3nJEo04l = false;

	// Token: 0x0400021E RID: 542
	public bool D0a8JTIoKJ7lPCc6c17JLYMrh = true;

	// Token: 0x0400021F RID: 543
	public bool DZP2VefcfuxE7nK8c3HoYJ20v = false;

	// Token: 0x04000220 RID: 544
	public bool DJi9Oirz8AVJBYpI2Cj3e3GL3 = false;

	// Token: 0x04000221 RID: 545
	public bool DmUOjk8o6ylkuFtF6ouaHvyj0 = false;

	// Token: 0x04000222 RID: 546
	public bool DjXmQWDMu2MxnzWFuvmFxSQbI = false;

	// Token: 0x04000223 RID: 547
	public bool Dg0uOWZFgqqRnqN6o3YqNdT0T = false;

	// Token: 0x04000224 RID: 548
	public bool DR2mNUWRZLoCqzNHsFFIcqLsX = false;

	// Token: 0x04000225 RID: 549
	public bool DvG8xDNGQcZXoiwBRSmX5JGcA = true;

	// Token: 0x04000226 RID: 550
	public int DNUVxlEKDV9ukgUnKRGMEIn39 = 360;

	// Token: 0x04000227 RID: 551
	public bool DkAQpnCh9XTSBw1Dj2ZSJH1KH = true;

	// Token: 0x04000228 RID: 552
	public List<DKwHx0Bo0ms0niJyNKQlDGRly> DAdUnEDD1xygBeoQ5U2nqwq5p;

	// Token: 0x04000229 RID: 553
	public Vector2 D0gCteu6Yr9ZAdHclaBVH4wvx;

	// Token: 0x0400022A RID: 554
	public bool Dpe143xKmPi4lmfFl2ps3Qm2q = true;

	// Token: 0x0400022B RID: 555
	public bool Dcl3yt0AQic3GDMaAr01SxiLL = false;

	// Token: 0x0400022C RID: 556
	public Vector2 DGj170GdCDg8SYpbz1a5KyhK3 = new Vector2(0.5f, 1f);

	// Token: 0x0400022D RID: 557
	public DDSkC4O7mhA7NaljJrQwqFpAI[] DE93z3Ws7yae2CBBNvY8vXyYj;

	// Token: 0x0400022E RID: 558
	public Vector2 DceYyFQUn9QKW5mdZG0ziudM6;

	// Token: 0x0400022F RID: 559
	public Material DJDAp637PPa54Epfs5AKTKUiP;

	// Token: 0x04000230 RID: 560
	public List<DMsVO5JLoc7dN9jPgvt7WNPB8> D5dLoAJyh2PhB55ElYyLrrj9X = new List<DMsVO5JLoc7dN9jPgvt7WNPB8>();

	// Token: 0x04000231 RID: 561
	public Db7LMfGN3qNdUXegSbXXoe3kI[] D1l0CzUeyUpMw4g82r5fdoNBf;

	// Token: 0x04000232 RID: 562
	public DtK3ETzpzX4STe9txI0wPlDw7 DvFgRgB50ic2604keVSU9QZ4F;

	// Token: 0x04000233 RID: 563
	public DtK3ETzpzX4STe9txI0wPlDw7 DAc7p3d7rKzslkvzIq6oa8NiC;

	// Token: 0x04000234 RID: 564
	public GUIStyle D7wu0lUlD50UQOQfEo0KXyPgc;

	// Token: 0x04000235 RID: 565
	public GUIStyle DpRdlqKPqKAf19Mg8HvkrGtuo;

	// Token: 0x04000236 RID: 566
	public string DEmIczK0PPseLkRpSBnn0uBIr;

	// Token: 0x04000237 RID: 567
	public string DK7hEAZ45Cb4H9XapE8DgupoJ = "";
}
