using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000B7 RID: 183
public static class ConfigManager1
{
	// Token: 0x06000368 RID: 872 RVA: 0x000300DC File Offset: 0x0002E2DC
	public static void CheckFolders()
	{
		bool flag = !Directory.Exists(Application.dataPath + "/gameconfigs/");
		if (flag)
		{
			Directory.CreateDirectory(Application.dataPath + "/gameconfigs/");
		}
	}

	// Token: 0x06000369 RID: 873 RVA: 0x0003011C File Offset: 0x0002E31C
	public static void RefreshConfigs()
	{
		ConfigManager1.DCWFzWppRHTiIdAYsvxB4pa21.Clear();
		foreach (FileInfo fileInfo in new DirectoryInfo(Application.dataPath + "/gameconfigs/").GetFiles())
		{
			bool flag = fileInfo.Name.EndsWith(".conf");
			if (flag)
			{
				ConfigManager1.DCWFzWppRHTiIdAYsvxB4pa21.Add(fileInfo.Name);
			}
		}
	}

	// Token: 0x0600036A RID: 874 RVA: 0x0003018C File Offset: 0x0002E38C
	public static void Initialize()
	{
		ConfigManager1.CheckFolders();
		ConfigManager1.RefreshConfigs();
		ConfigManager1.Dk1TZWFJUTCnmMCo3qgr012eK = typeof(MenuConfigurationGraphicsUI).GetMethod("updateAll", BindingFlags.Static | BindingFlags.NonPublic);
		ConfigManager1.DwGEM89YQgvVbLKkuU0fulNLz = typeof(MenuConfigurationOptionsUI).GetMethod("updateAll", BindingFlags.Static | BindingFlags.NonPublic);
		ConfigManager1.DsjUTP1FJYuFttxRv3yoYgnam = typeof(MenuConfigurationControlsUI).GetMethod("updateAll", BindingFlags.Static | BindingFlags.NonPublic);
	}

	// Token: 0x0600036B RID: 875 RVA: 0x000301F8 File Offset: 0x0002E3F8
	public static void LoadConfig(string fileName)
	{
		ConfigManager1.CheckFolders();
		try
		{
			NetReader netReader = new NetReader(File.ReadAllBytes(Application.dataPath + "/gameconfigs/" + fileName));
			byte b = netReader.ReadByte();
			GraphicsSettings.anisotropicFilteringMode = netReader.ReadByte();
			GraphicsSettings.antiAliasingType = netReader.ReadByte();
			GraphicsSettings.blast = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.blend = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.bloom = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.buffer = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.chromaticAberration = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.debris = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.effectQuality = netReader.ReadByte();
			GraphicsSettings.filmGrain = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.foliageFocus = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.foliageQuality = netReader.ReadByte();
			GraphicsSettings.fullscreenMode = netReader.ReadByte();
			GraphicsSettings.glitter = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.grassDisplacement = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.isAmbientOcclusionEnabled = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.IsItemIconAntiAliasingEnabled = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.landmarkQuality = netReader.ReadByte();
			GraphicsSettings.lightingQuality = netReader.ReadByte();
			GraphicsSettings.normalizedDrawDistance = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			GraphicsSettings.NormalizedFarClipDistance = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			GraphicsSettings.normalizedLandmarkDrawDistance = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			GraphicsSettings.outlineQuality = netReader.ReadByte();
			GraphicsSettings.planarReflectionQuality = netReader.ReadByte();
			GraphicsSettings.puddle = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.ragdolls = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.reflectionQuality = netReader.ReadByte();
			GraphicsSettings.renderMode = netReader.ReadByte();
			GraphicsSettings.scopeQuality = netReader.ReadByte();
			GraphicsSettings.skyboxReflection = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.sunShaftsQuality = netReader.ReadByte();
			GraphicsSettings.TargetFrameRate = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
			GraphicsSettings.terrainQuality = netReader.ReadByte();
			bool flag = b <= 1;
			if (flag)
			{
				netReader.DhcoaeEI57R7i3pdZjgNumCQm++;
			}
			GraphicsSettings.triplanar = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.uncapLandmarks = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.UnfocusedTargetFrameRate = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
			GraphicsSettings.userInterfaceScale = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			GraphicsSettings.UseTargetFrameRate = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.UseUnfocusedTargetFrameRate = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			GraphicsSettings.waterQuality = netReader.ReadByte();
			GraphicsSettings.IsWindEnabled = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			try
			{
				GraphicsSettings.save();
			}
			catch
			{
			}
			ConfigManager1.Dk1TZWFJUTCnmMCo3qgr012eK.Invoke(null, new object[0]);
			OptionsSettings.backgroundColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.badColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.cursorColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.fontColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.foregroundColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.fov = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			OptionsSettings.gameVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			OptionsSettings.metric = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.proUI = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.shadowColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.ShouldHitmarkersFollowWorldPosition = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.UnfocusedVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			OptionsSettings.VoiceAlwaysRecording = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.voiceVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			OptionsSettings.ambience = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.chatText = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.chatVoiceIn = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.chatVoiceOut = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.criticalHitmarkerColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.crosshairColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.crosshairShape = netReader.ReadByte();
			OptionsSettings.debug = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.enableScreenshotsOnLoadingScreen = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.enableScreenshotSupersampling = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.featuredWorkshop = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.filter = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.gore = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.hints = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.hitmarkerColor = netReader.DdipDGIN8VP39Dq8xgcOCtz6H();
			OptionsSettings.hitmarkerStyle = netReader.ReadByte();
			OptionsSettings.loadingScreenMusicVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			bool flag2 = b == 0;
			if (flag2)
			{
				netReader.DhcoaeEI57R7i3pdZjgNumCQm++;
			}
			else
			{
				OptionsSettings.MusicMasterVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				OptionsSettings.MainMenuMusicVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				OptionsSettings.ambientMusicVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				OptionsSettings.deathMusicVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
				OptionsSettings.loadingScreenMusicVolume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			}
			OptionsSettings.pauseWhenUnfocused = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.screenshotSizeMultiplier = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
			OptionsSettings.shouldNametagFadeOut = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.showHotbar = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.splashscreen = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.staticCrosshairSize = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			OptionsSettings.streamer = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.talk = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.timer = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.useStaticCrosshair = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			OptionsSettings.vehicleThirdPersonCameraMode = netReader.ReadByte();
			OptionsSettings.volume = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			try
			{
				OptionsSettings.save();
			}
			catch
			{
			}
			ConfigManager1.DwGEM89YQgvVbLKkuU0fulNLz.Invoke(null, new object[0]);
			ControlsSettings.aiming = netReader.ReadByte();
			ControlsSettings.crouching = netReader.ReadByte();
			ControlsSettings.invert = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			ControlsSettings.invertFlight = netReader.D4mFXIBCMfyd2AM67fB00vZA5();
			ControlsSettings.leaning = netReader.ReadByte();
			ControlsSettings.mouseAimSensitivity = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			ControlsSettings.projectionRatioCoefficient = netReader.D0GzlKm8NiLQLYBKecJPq3sP4();
			ControlsSettings.proning = netReader.ReadByte();
			ControlsSettings.sensitivityScalingMode = netReader.ReadByte();
			ControlsSettings.sprinting = netReader.ReadByte();
			ushort num = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
			bool flag3 = ControlsSettings.bindings.Length == (int)num;
			if (flag3)
			{
				for (ushort num2 = 0; num2 < num; num2 += 1)
				{
					ControlsSettings.bindings[(int)num2].key = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
				}
			}
			try
			{
				ControlsSettings.save();
			}
			catch
			{
			}
			ConfigManager1.DsjUTP1FJYuFttxRv3yoYgnam.Invoke(null, new object[0]);
			ConfigManager1.DWtgMOX5K431uyMoXRQ9YG8rI = fileName.Substring(0, fileName.Length - ".conf".Length);
		}
		catch (Exception ex)
		{
			Debug.Log(ex.Message);
			Debug.Log(ex.StackTrace);
		}
	}

	// Token: 0x0600036C RID: 876 RVA: 0x00030828 File Offset: 0x0002EA28
	public static void SaveConfig(string name)
	{
		ConfigManager1.CheckFolders();
		D4soAwnVvYcjgFUTr60bhekNa d4soAwnVvYcjgFUTr60bhekNa = new D4soAwnVvYcjgFUTr60bhekNa();
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(2);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.anisotropicFilteringMode);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.antiAliasingType);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.blast);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.blend);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.bloom);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.buffer);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.chromaticAberration);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.debris);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.effectQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.filmGrain);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.foliageFocus);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.foliageQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.fullscreenMode);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.glitter);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.grassDisplacement);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.isAmbientOcclusionEnabled);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.IsItemIconAntiAliasingEnabled);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.landmarkQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.lightingQuality);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(GraphicsSettings.normalizedDrawDistance);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(GraphicsSettings.NormalizedFarClipDistance);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(GraphicsSettings.normalizedLandmarkDrawDistance);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.outlineQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.planarReflectionQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.puddle);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.ragdolls);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.reflectionQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.renderMode);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.scopeQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.skyboxReflection);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.sunShaftsQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(GraphicsSettings.TargetFrameRate);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.terrainQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.triplanar);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.uncapLandmarks);
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(GraphicsSettings.UnfocusedTargetFrameRate);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(GraphicsSettings.userInterfaceScale);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.UseTargetFrameRate);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.UseUnfocusedTargetFrameRate);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(GraphicsSettings.waterQuality);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(GraphicsSettings.IsWindEnabled);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.backgroundColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.badColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.cursorColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.fontColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.foregroundColor);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.fov);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.gameVolume);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.metric);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.proUI);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.shadowColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.ShouldHitmarkersFollowWorldPosition);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.UnfocusedVolume);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.VoiceAlwaysRecording);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.voiceVolume);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.ambience);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.chatText);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.chatVoiceIn);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.chatVoiceOut);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.criticalHitmarkerColor);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.crosshairColor);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(OptionsSettings.crosshairShape);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.debug);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.enableScreenshotsOnLoadingScreen);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.enableScreenshotSupersampling);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.featuredWorkshop);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.filter);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.gore);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.hints);
		d4soAwnVvYcjgFUTr60bhekNa.DHwY9NXJQUW4548DR99wNu86C(OptionsSettings.hitmarkerColor);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(OptionsSettings.hitmarkerStyle);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.loadingScreenMusicVolume);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.MusicMasterVolume);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.MainMenuMusicVolume);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.ambientMusicVolume);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.deathMusicVolume);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.loadingScreenMusicVolume);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.pauseWhenUnfocused);
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(OptionsSettings.screenshotSizeMultiplier);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.shouldNametagFadeOut);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.showHotbar);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.splashscreen);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.staticCrosshairSize);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.streamer);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.talk);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.timer);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(OptionsSettings.useStaticCrosshair);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(OptionsSettings.vehicleThirdPersonCameraMode);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(OptionsSettings.volume);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.aiming);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.crouching);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(ControlsSettings.invert);
		d4soAwnVvYcjgFUTr60bhekNa.DHfaCEQ3LqpbAtu3fZPPhDruj(ControlsSettings.invertFlight);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.leaning);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(ControlsSettings.mouseAimSensitivity);
		d4soAwnVvYcjgFUTr60bhekNa.D3RXAgXUk0CR7zVVyFY6Y2kkG(ControlsSettings.projectionRatioCoefficient);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.proning);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.sensitivityScalingMode);
		d4soAwnVvYcjgFUTr60bhekNa.DA92Z0JQbTVNQ6pTYuWSa1sAx(ControlsSettings.sprinting);
		d4soAwnVvYcjgFUTr60bhekNa.D7S5DWN4TMcrCPV0ETBrLe6iv((ushort)ControlsSettings.bindings.Length);
		foreach (ControlBinding controlBinding in ControlsSettings.bindings)
		{
			d4soAwnVvYcjgFUTr60bhekNa.D7S5DWN4TMcrCPV0ETBrLe6iv(controlBinding.key);
		}
		File.WriteAllBytes(Application.dataPath + "/gameconfigs/" + name + ".conf", d4soAwnVvYcjgFUTr60bhekNa.Dsekrgzy98p7aJ9OnzCKjfiOU.ToArray());
	}

	// Token: 0x04000393 RID: 915
	public static List<string> DCWFzWppRHTiIdAYsvxB4pa21 = new List<string>();

	// Token: 0x04000394 RID: 916
	public static string DWtgMOX5K431uyMoXRQ9YG8rI = "config save name here";

	// Token: 0x04000395 RID: 917
	private const byte DjkbQYmBn0VNIpULSM2cs3HFe = 2;

	// Token: 0x04000396 RID: 918
	private const string DS47d8eII3P3DHJqxTcDxHUda = ".conf";

	// Token: 0x04000397 RID: 919
	private static MethodInfo DwGEM89YQgvVbLKkuU0fulNLz;

	// Token: 0x04000398 RID: 920
	private static MethodInfo Dk1TZWFJUTCnmMCo3qgr012eK;

	// Token: 0x04000399 RID: 921
	private static MethodInfo DsjUTP1FJYuFttxRv3yoYgnam;
}
