using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000BB RID: 187
public class ConfigManager
{
	// Token: 0x06000388 RID: 904 RVA: 0x00031D90 File Offset: 0x0002FF90
	public static void EnsureConfigDirectory()
	{
		bool flag = !Directory.Exists(Application.dataPath + "/configs/");
		if (flag)
		{
			Directory.CreateDirectory(Application.dataPath + "/configs/");
		}
	}

	// Token: 0x06000389 RID: 905 RVA: 0x00031DD0 File Offset: 0x0002FFD0
	public static void RefreshConfigList()
	{
		ConfigManager.ConfigFiles.Clear();
		foreach (FileInfo fileInfo in new DirectoryInfo(Application.dataPath + "/configs/").GetFiles())
		{
			bool flag = fileInfo.Name.EndsWith(".conf");
			if (flag)
			{
				ConfigManager.ConfigFiles.Add(fileInfo.Name);
			}
		}
		ConfigManager.ConfigSelector.DBC80mQint9TTMWhmiuoz7Pcr = (from s in ConfigManager.ConfigFiles.ToArray()
		select s.Replace(".conf", "")).ToArray<string>();
	}

	// Token: 0x0600038A RID: 906 RVA: 0x00031E7C File Offset: 0x0003007C
	public static void InitializeConfigSystem()
	{
		ConfigManager.EnsureConfigDirectory();
		ConfigManager.RefreshConfigList();
		foreach (FieldInfo fieldInfo in AttributeManager.D7Il2GHNnvXq7HJVbHL9QaBHO[typeof(SaveAttribute)])
		{
			SaveAttribute saveAttribute = (SaveAttribute)fieldInfo.GetCustomAttribute(typeof(SaveAttribute));
			string text = saveAttribute.saveableName;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				bool flag2 = fieldInfo.IsDefined(typeof(BinddableAttribute));
				if (flag2)
				{
					text = ((BinddableAttribute)fieldInfo.GetCustomAttribute(typeof(BinddableAttribute))).variableName;
				}
				else
				{
					text = fieldInfo.Name;
				}
			}
			bool flag3 = !ConfigManager.ConfigVariables.ContainsKey(text);
			if (flag3)
			{
				ConfigManager.ConfigVariables.Add(text, new ConfigVarData(ConfigManager.GetVarType(fieldInfo.FieldType), fieldInfo.DeclaringType, fieldInfo.Name, text, false));
			}
			else
			{
				Logger.LogDHack("Saveable with name " + text + " have a several saves atributes");
			}
		}
		foreach (PropertyInfo propertyInfo in AttributeManager.Dz8tFix1RoDwOI9oOqpiijIsb[typeof(SaveAttribute)])
		{
			SaveAttribute saveAttribute2 = (SaveAttribute)propertyInfo.GetCustomAttribute(typeof(SaveAttribute));
			string text2 = saveAttribute2.saveableName;
			bool flag4 = string.IsNullOrEmpty(text2);
			if (flag4)
			{
				bool flag5 = propertyInfo.IsDefined(typeof(BinddableAttribute));
				if (flag5)
				{
					text2 = ((BinddableAttribute)propertyInfo.GetCustomAttribute(typeof(BinddableAttribute))).variableName;
				}
				else
				{
					text2 = propertyInfo.Name;
				}
			}
			bool flag6 = !ConfigManager.ConfigVariables.ContainsKey(text2);
			if (flag6)
			{
				ConfigManager.ConfigVariables.Add(text2, new ConfigVarData(ConfigManager.GetVarType(propertyInfo.PropertyType), propertyInfo.DeclaringType, propertyInfo.Name, text2, true));
			}
			else
			{
				Logger.LogDHack("Saveable with name " + text2 + " have a several saves atributes");
			}
		}
		bool flag7 = File.Exists(Application.dataPath + "/pseudohwids");
		if (flag7)
		{
			NetReader netReader = new NetReader(File.ReadAllBytes(Application.dataPath + "/pseudohwids"));
			MiscOptions.DDaLwy5UckMvphXGvZkZ5cq0h = netReader.DreowTsq6F6ez7Wrq4aKzHi0z();
			MiscOptions.DHqZP4qKCh04WpF9RahqMEPgn = netReader.DreowTsq6F6ez7Wrq4aKzHi0z();
			MiscOptions.D7HsvUJa1UU0n4oAckrBZ8IwK = netReader.DreowTsq6F6ez7Wrq4aKzHi0z();
		}
	}

	// Token: 0x0600038B RID: 907 RVA: 0x00032124 File Offset: 0x00030324
	public static void LoadConfig(string fileName)
	{
		ConfigManager.EnsureConfigDirectory();
		try
		{
			NetReader netReader = new NetReader(File.ReadAllBytes(Application.dataPath + "/configs/" + fileName));
			byte b = netReader.ReadByte();
			bool flag = b > 190;
			byte b2;
			if (flag)
			{
				b2 = b;
				b = 0;
			}
			else
			{
				b2 = netReader.ReadByte();
			}
			ConfigManager.LoadedConfigVersion = b;
			Logger.LogDHack(string.Format("Loads {0} values", b2));
			for (int i = 0; i < (int)b2; i++)
			{
				VarType varType = (VarType)netReader.ReadByte();
				string key = netReader.DXPYodJ7aHxG0xi5YWau4aAiO();
				object o = null;
				switch (varType)
				{
				case VarType.Bool:
					o = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
					break;
				case VarType.String:
					o = netReader.DXPYodJ7aHxG0xi5YWau4aAiO();
					break;
				case VarType.Int:
					o = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
					break;
				case VarType.Float:
					o = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
					break;
				case VarType.Enum:
				{
					bool flag2 = ConfigManager.ConfigVariables.ContainsKey(key);
					if (flag2)
					{
						try
						{
							byte value = netReader.ReadByte();
							o = ConfigManager.ConvertByteToEnum(ConfigManager.ConfigVariables[key].D60RveHJfYlHBGX9Rqer4wTX5(), value);
						}
						catch
						{
						}
					}
					else
					{
						netReader.DhcoaeEI57R7i3pdZjgNumCQm++;
					}
					break;
				}
				case VarType.Byte:
					o = netReader.ReadByte();
					break;
				case VarType.ByteArray:
					o = netReader.DreowTsq6F6ez7Wrq4aKzHi0z();
					break;
				case VarType.Rect:
					o = netReader.DZ5GKUmjh4fqJjsDJS6AFcLr7();
					break;
				case VarType.Vector2:
					o = netReader.DZ5GKUmjh4fqJjsDJS6AFcLr7();
					break;
				default:
					Logger.LogDHack("Couldn't read unexcepted value");
					break;
				}
				bool flag3 = ConfigManager.ConfigVariables.ContainsKey(key);
				if (flag3)
				{
					ConfigManager.ConfigVariables[key].DRhiR86GoWJR3UtwaWWVc9ySA(o);
				}
			}
			byte b3 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} colors", b3));
			for (int j = (b == 0) ? 5 : 0; j < (int)(b3 + ((b == 0) ? 6 : 0)); j++)
			{
				DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[j].isGradient = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
				DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[j].settedColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			}
			byte b4 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} esp categories settings", b4));
			for (int k = 0; k < (int)b4; k++)
			{
				ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[k].DxoyH7GQL0iOziklbenij8nHg(netReader);
			}
			byte b5 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} binds", b5));
			for (int l = 0; l < (int)b5; l++)
			{
				string varNameForBinding = netReader.DXPYodJ7aHxG0xi5YWau4aAiO();
				KeyCode key2 = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
				D4uMyuIGmU030VdhRN0u7Djpz bindType = D4uMyuIGmU030VdhRN0u7Djpz.Keyboard;
				bool flag4 = b >= 3;
				if (flag4)
				{
					bindType = (D4uMyuIGmU030VdhRN0u7Djpz)netReader.ReadByte();
				}
				CheatBinder.DFLtD6YCZtoK8Hh8qbYZFYKo4(key2, bindType, varNameForBinding);
			}
			SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Clear();
			byte b6 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} skins", b6));
			for (int m = 0; m < (int)b6; m++)
			{
				SkinType skinType = (SkinType)netReader.ReadByte();
				try
				{
					SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Add(skinType, SkinManager.Du38Fsvw6aBNU0hW0mzA5ypXI(skinType, netReader.DfLqN3i7hEqvTsgks5gfMjSIk()));
				}
				catch
				{
				}
			}
			bool flag5 = Provider.isConnected && Player.player != null;
			if (flag5)
			{
				SkinManager.DQrnDzx9kitKdykLgceoEzg8d(Player.player);
			}
			byte b7 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} windows positions", b7));
			for (int n = 0; n < (int)b7; n++)
			{
				Vector2 dwsfWfDAEr7R8tawJ5VAMf8Lf = netReader.DVU9tjqGF7DAxAIxVRvUkCk9g();
				try
				{
					DvFctM02OCz5ImxW7Fo4KjXkI.D4MtePSSPS8qtsUHxkuwkEWhk[n].DWsfWfDAEr7R8tawJ5VAMf8Lf = dwsfWfDAEr7R8tawJ5VAMf8Lf;
				}
				catch
				{
				}
			}
			DmKmue3Jp0et8DFF1DuPOCNGD.itemsToESP.Clear();
			ushort num = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
			Logger.LogDHack(string.Format("Loads {0} esp items", num));
			for (int num2 = 0; num2 < (int)num; num2++)
			{
				ushort num3 = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
				Asset asset = Assets.find(1, num3);
				bool flag6 = asset != null && asset is ItemAsset && (asset as ItemAsset).itemName.ToLower() != "name";
				if (flag6)
				{
					DmKmue3Jp0et8DFF1DuPOCNGD.itemsToESP.Add(num3, new CheatItem(num3, asset.name));
				}
			}
			MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Clear();
			ushort num4 = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
			Logger.LogDHack(string.Format("Loads {0} auto pickup items", num4));
			for (int num5 = 0; num5 < (int)num4; num5++)
			{
				ushort num6 = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
				Asset asset2 = Assets.find(1, num6);
				bool flag7 = asset2 != null && asset2 is ItemAsset && (asset2 as ItemAsset).itemName.ToLower() != "name";
				if (flag7)
				{
					MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Add(num6, new CheatItem(num6, asset2.name));
				}
			}
			byte b8 = netReader.ReadByte();
			Logger.LogDHack(string.Format("Loads {0} aim fovs", b8));
			for (byte b9 = 0; b9 < b8; b9 += 1)
			{
				bool flag8 = DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK.Length > (int)b9;
				if (flag8)
				{
					DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[(int)b9] = DLRg3z6FYJbM2GDo0bgVvb1gt.De5HO9dfhemSfWYZMKswyNYJ0(DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK[(int)b9], netReader);
				}
			}
			bool flag9 = b >= 1;
			if (flag9)
			{
				AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Clear();
				byte b10 = netReader.ReadByte();
				Logger.LogDHack(string.Format("Loads {0} aim spheres", b10));
				for (byte b11 = 0; b11 < b10; b11 += 1)
				{
					int sphereSegments = (int)netReader.ReadByte();
					int sphereSize = (int)netReader.ReadByte();
					AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Add(new AimSphereOptions(sphereSize, sphereSegments));
				}
				DQmFrQb7bXrXViVZ9jMDQgCuI.DpuzqIgkNreUdSrT576NqV4iS();
			}
			bool flag10 = b >= 2;
			if (flag10)
			{
				DvFctM02OCz5ImxW7Fo4KjXkI.D3PYZQCdopxukaXEBOpVigVTj = new Rect(netReader.DVU9tjqGF7DAxAIxVRvUkCk9g(), new Vector2(DvFctM02OCz5ImxW7Fo4KjXkI.D3PYZQCdopxukaXEBOpVigVTj.width, DvFctM02OCz5ImxW7Fo4KjXkI.D3PYZQCdopxukaXEBOpVigVTj.height));
			}
			bool flag11 = b >= 4;
			if (flag11)
			{
				Logger.LogDHack("Loads preference data");
				Provider.preferenceData.Viewmodel.Field_Of_View_Aim = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				Provider.preferenceData.Viewmodel.Field_Of_View_Hip = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				Provider.preferenceData.Viewmodel.Offset_Depth = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				Provider.preferenceData.Viewmodel.Offset_Horizontal = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				Provider.preferenceData.Viewmodel.Offset_Vertical = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			}
			ConfigManager.CurrentConfigName = fileName.Substring(0, fileName.Length - ".conf".Length);
			ConfigManager.ConfigSelector.DIfmWLpgUpPHGJIK4TzUdKAaL = ConfigManager.CurrentConfigName;
			Logger.LogUserMessage("[+] Loaded a " + ConfigManager.CurrentConfigName + " config");
		}
		catch (Exception ex)
		{
			Logger.LogUserMessage("[-] Unable to load a " + fileName.Substring(0, fileName.Length - ".conf".Length) + " config");
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x000328EC File Offset: 0x00030AEC
	public static Enum ConvertByteToEnum(Type type, byte value)
	{
		Array values = Enum.GetValues(type);
		bool flag = value < 0 || (int)value >= values.Length;
		if (flag)
		{
			throw new ArgumentOutOfRangeException("value", "Value must be a valid enum value");
		}
		return (Enum)values.GetValue((int)value);
	}

	// Token: 0x0600038D RID: 909 RVA: 0x0003293C File Offset: 0x00030B3C
	public static void SaveConfig(string name)
	{
		ConfigManager.EnsureConfigDirectory();
		D4soAwnVvYcjgFUTr60bhekNa d4soAwnVvYcjgFUTr60bhekNa = new D4soAwnVvYcjgFUTr60bhekNa();
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(5);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)ConfigManager.ConfigVariables.Values.Count);
		foreach (ConfigVarData configVarData in ConfigManager.ConfigVariables.Values)
		{
			d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)configVarData.DZ5PUFmtMeO1pF31TB5u1mno2);
			d4soAwnVvYcjgFUTr60bhekNa.D753vdnmmHreLs0WXEhK1uIuV(configVarData.Dv5v1LppCo3LAespTk6VtHeHq);
			switch (configVarData.DZ5PUFmtMeO1pF31TB5u1mno2)
			{
			case VarType.Bool:
				d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<bool>());
				break;
			case VarType.String:
				d4soAwnVvYcjgFUTr60bhekNa.D753vdnmmHreLs0WXEhK1uIuV(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<string>());
				break;
			case VarType.Int:
				d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<int>());
				break;
			case VarType.Float:
				d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<float>());
				break;
			case VarType.Enum:
				d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(Convert.ToByte(configVarData.DNA4stm9ommAOz0hErY1f61Hk()));
				break;
			case VarType.Byte:
				d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<byte>());
				break;
			case VarType.ByteArray:
				d4soAwnVvYcjgFUTr60bhekNa.DbEsXfd2XCc0PrymEB0INL0b4(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<byte[]>());
				break;
			case VarType.Rect:
				d4soAwnVvYcjgFUTr60bhekNa.DAwVGrM5B8ktP9WQa7EzpZitJ(configVarData.DebzPT8R8XWOBgKnYyx7gicNv<Rect>());
				break;
			default:
				Logger.LogDHack("Couldn't write unexcepted value");
				break;
			}
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl.Length);
		for (int i = 0; i < DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl.Length; i++)
		{
			d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[i].isGradient);
			d4soAwnVvYcjgFUTr60bhekNa.DYM9f9J6g6UmUpgZraSnVFhh0(DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[i].settedColor);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B.Length);
		for (int j = 0; j < ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B.Length; j++)
		{
			ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[j].DGTLejKCh1CI5zSRRb01ykvMa(d4soAwnVvYcjgFUTr60bhekNa);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb.Count);
		foreach (DknRM6hRQzgnbdQW0QjbA9GRV dknRM6hRQzgnbdQW0QjbA9GRV in CheatBinder.D7HQM76XNucF8TRtJ6tid2mDb)
		{
			d4soAwnVvYcjgFUTr60bhekNa.D753vdnmmHreLs0WXEhK1uIuV(dknRM6hRQzgnbdQW0QjbA9GRV.Dn37dIis6URVaoy1MbruUtJ5j);
			d4soAwnVvYcjgFUTr60bhekNa.D7S5DWN4TMcrCPV0ETBrLe6iv(dknRM6hRQzgnbdQW0QjbA9GRV.DumB0nxsijactGnVpgz8BQtlx);
			d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)dknRM6hRQzgnbdQW0QjbA9GRV.DA0rYMeu6h9sbwVvOztuO64lY);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Count);
		foreach (SkinType skinType in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
		{
			d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)skinType);
			d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[skinType].skinID);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)DvFctM02OCz5ImxW7Fo4KjXkI.D4MtePSSPS8qtsUHxkuwkEWhk.Length);
		for (int k = 0; k < DvFctM02OCz5ImxW7Fo4KjXkI.D4MtePSSPS8qtsUHxkuwkEWhk.Length; k++)
		{
			d4soAwnVvYcjgFUTr60bhekNa.DJQsYvaNbJkXkDVkA9r3iH01R(DvFctM02OCz5ImxW7Fo4KjXkI.D4MtePSSPS8qtsUHxkuwkEWhk[k].DWsfWfDAEr7R8tawJ5VAMf8Lf);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DzyIrFSvVl5BMLXvMbtMerXiD(DmKmue3Jp0et8DFF1DuPOCNGD.itemsToESP.Count);
		foreach (CheatItem cheatItem in DmKmue3Jp0et8DFF1DuPOCNGD.itemsToESP.Values)
		{
			d4soAwnVvYcjgFUTr60bhekNa.D7S5DWN4TMcrCPV0ETBrLe6iv(cheatItem.Dt1CjZLlMAUb3fWF0uAXajp4P);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DzyIrFSvVl5BMLXvMbtMerXiD(MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Count);
		foreach (CheatItem cheatItem2 in MiscOptions.DdeMtj1aJLI9nhwMy8C7SZ9DY.Values)
		{
			d4soAwnVvYcjgFUTr60bhekNa.D7S5DWN4TMcrCPV0ETBrLe6iv(cheatItem2.Dt1CjZLlMAUb3fWF0uAXajp4P);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK.Length);
		foreach (DLRg3z6FYJbM2GDo0bgVvb1gt dlrg3z6FYJbM2GDo0bgVvb1gt in DDWev8uWZ9QQDsDot3dEHFGf5.DSm31hJ4tjCKANQKT4xTu1AhK)
		{
			dlrg3z6FYJbM2GDo0bgVvb1gt.DZRcTYqJPoaDUjpVBbpGxIQhP(d4soAwnVvYcjgFUTr60bhekNa);
		}
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Count);
		byte b = 0;
		while ((int)b < AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r.Count)
		{
			d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[(int)b].DguxqjAyUjNlttutFX87140WZ);
			d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx((byte)AimOptions.Dp2vDOp1CbULLDExtNhWOLP7r[(int)b].DX97UWwzffybLv4qwGMNOpuvW);
			b += 1;
		}
		d4soAwnVvYcjgFUTr60bhekNa.DJQsYvaNbJkXkDVkA9r3iH01R(new Vector2(DvFctM02OCz5ImxW7Fo4KjXkI.D3PYZQCdopxukaXEBOpVigVTj.x, DvFctM02OCz5ImxW7Fo4KjXkI.D3PYZQCdopxukaXEBOpVigVTj.y));
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(Provider.preferenceData.Viewmodel.Field_Of_View_Aim);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(Provider.preferenceData.Viewmodel.Field_Of_View_Hip);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(Provider.preferenceData.Viewmodel.Offset_Depth);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(Provider.preferenceData.Viewmodel.Offset_Horizontal);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(Provider.preferenceData.Viewmodel.Offset_Vertical);
		File.WriteAllBytes(Application.dataPath + "/configs/" + name + ".conf", d4soAwnVvYcjgFUTr60bhekNa.Dsekrgzy98p7aJ9OnzCKjfiOU.ToArray());
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00032ECC File Offset: 0x000310CC
	public static VarType GetVarType(Type t)
	{
		VarType varType;
		bool flag = ConfigManager.TypeToVarTypeMap.TryGetValue(t, out varType);
		VarType result;
		if (flag)
		{
			result = varType;
		}
		else
		{
			bool isEnum = t.IsEnum;
			if (isEnum)
			{
				result = VarType.Enum;
			}
			else
			{
				Logger.LogDHack(string.Format("returned {0}", VarType.Unknown));
				result = VarType.Unknown;
			}
		}
		return result;
	}

	// Token: 0x040003A3 RID: 931
	public const byte ConfigVersion = 5;

	// Token: 0x040003A4 RID: 932
	public static Dictionary<Type, VarType> TypeToVarTypeMap = new Dictionary<Type, VarType>
	{
		{
			typeof(int),
			VarType.Int
		},
		{
			typeof(float),
			VarType.Float
		},
		{
			typeof(bool),
			VarType.Bool
		},
		{
			typeof(string),
			VarType.String
		},
		{
			typeof(byte),
			VarType.Byte
		},
		{
			typeof(byte[]),
			VarType.ByteArray
		},
		{
			typeof(Rect),
			VarType.Rect
		},
		{
			typeof(Vector2),
			VarType.Vector2
		}
	};

	// Token: 0x040003A5 RID: 933
	public static Dictionary<string, ConfigVarData> ConfigVariables = new Dictionary<string, ConfigVarData>();

	// Token: 0x040003A6 RID: 934
	public static List<string> ConfigFiles = new List<string>();

	// Token: 0x040003A7 RID: 935
	public static DnrMp5JmlCfX5CPUjp4psR8EY ConfigSelector = new DnrMp5JmlCfX5CPUjp4psR8EY(new string[0], "config name here");

	// Token: 0x040003A8 RID: 936
	public const string ConfigFileExtension = ".conf";

	// Token: 0x040003A9 RID: 937
	public static string CurrentConfigName = "config save name here";

	// Token: 0x040003AA RID: 938
	public static byte LoadedConfigVersion = byte.MaxValue;
}
