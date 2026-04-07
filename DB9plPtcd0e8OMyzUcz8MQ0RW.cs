using System;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class DB9plPtcd0e8OMyzUcz8MQ0RW
{
	// Token: 0x060002AA RID: 682 RVA: 0x00023098 File Offset: 0x00021298
	[Override(typeof(Crosshair), "SetDirectionalArrowsVisible", BindingFlags.Instance | BindingFlags.Public, new Type[]
	{

	})]
	public static void DXdCJQ7krwFiqrwGcW37wXwCJ(Crosshair c, bool isVisible)
	{
		DB9plPtcd0e8OMyzUcz8MQ0RW.DrDDwMpljxzkCOegD2uWTe40C.Set(c, isVisible);
		if (VisualOptions.useCustomCrosshair && VisualOptions.forceDisableDefaultCrosshair)
		{
			DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.Get(c).IsVisible = false;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.Get(c).IsVisible = false;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.Get(c).IsVisible = false;
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.Get(c).IsVisible = false;
			return;
		}
		DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.Get(c).IsVisible = isVisible;
		DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.Get(c).IsVisible = isVisible;
		DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.Get(c).IsVisible = isVisible;
		DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.Get(c).IsVisible = isVisible;
		DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Get(c) && isVisible);
	}

	// Token: 0x060002AB RID: 683 RVA: 0x00023170 File Offset: 0x00021370
	[Override(typeof(Crosshair), "SetGameWantsCenterDotVisible", BindingFlags.Instance | BindingFlags.Public, new Type[]
	{

	})]
	public static void Dg6zxZvtV0uMMrnwDuaEwZpxB(Crosshair c, bool isVisible)
	{
		DB9plPtcd0e8OMyzUcz8MQ0RW.DnFiPYpxQPyO1DdonLL7MVKuL.Set(c, isVisible);
		if (!VisualOptions.forceDisableDefaultCrosshair || !VisualOptions.useCustomCrosshair)
		{
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dl0psTa6qG6b0bN6S3TH4uYzD.Get(c).IsVisible = (isVisible && DB9plPtcd0e8OMyzUcz8MQ0RW.DDO640Zn7OpXEGeWKTI7TOnAA.Get(c));
		}
	}

	// Token: 0x060002AC RID: 684 RVA: 0x000231C4 File Offset: 0x000213C4
	[Override(typeof(Crosshair), "SetPluginAllowsCenterDotVisible", BindingFlags.Instance | BindingFlags.Public, new Type[]
	{

	})]
	public static void DyzUNfFxS1hSN3vivW6ziPFwJ(Crosshair c, bool isVisible)
	{
		DB9plPtcd0e8OMyzUcz8MQ0RW.DDO640Zn7OpXEGeWKTI7TOnAA.Set(c, isVisible);
		if (!VisualOptions.forceDisableDefaultCrosshair || !VisualOptions.useCustomCrosshair)
		{
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dl0psTa6qG6b0bN6S3TH4uYzD.Get(c).IsVisible = (DB9plPtcd0e8OMyzUcz8MQ0RW.DnFiPYpxQPyO1DdonLL7MVKuL.Get(c) && isVisible);
			return;
		}
		DB9plPtcd0e8OMyzUcz8MQ0RW.Dl0psTa6qG6b0bN6S3TH4uYzD.Get(c).IsVisible = false;
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00023228 File Offset: 0x00021428
	[Override(typeof(Crosshair), "OnUpdate", BindingFlags.Instance | BindingFlags.Public, new Type[]
	{

	})]
	public static void D3seM0330ODyA4Ts3B98Uq9f0(Crosshair c)
	{
		if (VisualOptions.useCustomCrosshair && VisualOptions.forceDisableDefaultCrosshair)
		{
			if (!DB9plPtcd0e8OMyzUcz8MQ0RW.DPLJvAg2Uee7hn2WzybnkNYu0)
			{
				if (DB9plPtcd0e8OMyzUcz8MQ0RW.DrDDwMpljxzkCOegD2uWTe40C.Get(c))
				{
					DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.Get(c).IsVisible = false;
					DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.Get(c).IsVisible = false;
					DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.Get(c).IsVisible = false;
					DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.Get(c).IsVisible = false;
				}
				DB9plPtcd0e8OMyzUcz8MQ0RW.Dl0psTa6qG6b0bN6S3TH4uYzD.Get(c).IsVisible = false;
				DB9plPtcd0e8OMyzUcz8MQ0RW.DPLJvAg2Uee7hn2WzybnkNYu0 = true;
				return;
			}
		}
		else
		{
			if (!VisualOptions.forceDisableDefaultCrosshair && DB9plPtcd0e8OMyzUcz8MQ0RW.DPLJvAg2Uee7hn2WzybnkNYu0)
			{
				if (DB9plPtcd0e8OMyzUcz8MQ0RW.DrDDwMpljxzkCOegD2uWTe40C.Get(c))
				{
					DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.Get(c).IsVisible = true;
					DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.Get(c).IsVisible = true;
					DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.Get(c).IsVisible = true;
					DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.Get(c).IsVisible = true;
				}
				DB9plPtcd0e8OMyzUcz8MQ0RW.Dl0psTa6qG6b0bN6S3TH4uYzD.Get(c).IsVisible = (DB9plPtcd0e8OMyzUcz8MQ0RW.DnFiPYpxQPyO1DdonLL7MVKuL.Get(c) && DB9plPtcd0e8OMyzUcz8MQ0RW.DDO640Zn7OpXEGeWKTI7TOnAA.Get(c));
				DB9plPtcd0e8OMyzUcz8MQ0RW.DPLJvAg2Uee7hn2WzybnkNYu0 = false;
			}
			if (!DB9plPtcd0e8OMyzUcz8MQ0RW.DrDDwMpljxzkCOegD2uWTe40C.Get(c))
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, false);
				return;
			}
			if (Player.player.equipment.useable as UseableGun == null)
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, false);
				return;
			}
			Camera instance = MainCamera.instance;
			if (instance == null)
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, false);
				return;
			}
			float fieldOfView = instance.fieldOfView;
			float num = 0.017453292f * fieldOfView * 0.5f;
			if (num < 0.001f)
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, false);
				return;
			}
			Vector2 vector3;
			if (Player.player.look.perspective == 0)
			{
				Quaternion rotation = Player.player.look.aim.rotation;
				Quaternion quaternion = Quaternion.Euler(Player.player.animator.recoilViewmodelCameraRotation.currentPosition);
				Vector3 vector = rotation * quaternion * Vector3.forward;
				Vector2 vector2 = instance.WorldToViewportPoint(instance.transform.position + vector);
				vector3 = c.ViewportToNormalizedPosition(vector2);
				vector3.x += c.Parent.PositionScale_X;
				vector3.y += c.Parent.PositionScale_Y;
			}
			else
			{
				vector3..ctor(0.5f, 0.5f);
			}
			float num2 = OVUseableGun.DLLvh7bEMVpd46Yw8dQgfOzRK() * (OVPlayer1.DR2MpvGGKvpnioxVVAn10cX4E ? 1f : MiscOptions.spreadMultiplier);
			DB9plPtcd0e8OMyzUcz8MQ0RW.D1f5NmtTiIIW32rHpt5Oabdqr.instance = c;
			if (DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Get(c) && !OVPlayer1.DR2MpvGGKvpnioxVVAn10cX4E)
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.D1f5NmtTiIIW32rHpt5Oabdqr.value = Mathf.Lerp(DB9plPtcd0e8OMyzUcz8MQ0RW.D1f5NmtTiIIW32rHpt5Oabdqr.Get(), num2, Time.deltaTime * 16f);
			}
			else
			{
				DB9plPtcd0e8OMyzUcz8MQ0RW.D1f5NmtTiIIW32rHpt5Oabdqr.value = num2;
				DB9plPtcd0e8OMyzUcz8MQ0RW.DEeNZ7VSiW8gfqexneiw4hnEa.Set(c, true);
			}
			float num3 = Mathf.Tan(num);
			float num4 = num3 * instance.aspect;
			float num5 = Mathf.Tan(DB9plPtcd0e8OMyzUcz8MQ0RW.D1f5NmtTiIIW32rHpt5Oabdqr.Get());
			float num6 = num5 / num4 * 0.5f;
			float num7 = num5 / num3 * 0.5f;
			if (OptionsSettings.useStaticCrosshair)
			{
				num6 = Mathf.Lerp(0.0025f, 0.05f, OptionsSettings.staticCrosshairSize);
				num7 = num6 * instance.aspect;
			}
			DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.instance = c;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.instance = c;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.instance = c;
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.instance = c;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.value.PositionScale_X = vector3.x - num6;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DJWp5bFMxu7GOWJ25Yi2OZZ6z.value.PositionScale_Y = vector3.y;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.value.PositionScale_X = vector3.x + num6;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DtZT0FaUuPOrls2zHaQhOWtH1.value.PositionScale_Y = vector3.y;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.value.PositionScale_X = vector3.x;
			DB9plPtcd0e8OMyzUcz8MQ0RW.DGO2fJuzkHIuZRAMaZ0mV9ZL0.value.PositionScale_Y = vector3.y - num7;
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.value.PositionScale_X = vector3.x;
			DB9plPtcd0e8OMyzUcz8MQ0RW.Dniz7lcxufx8BnwQePqRJi7JL.value.PositionScale_Y = vector3.y + num7;
		}
	}

	// Token: 0x040002DC RID: 732
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<bool> DnFiPYpxQPyO1DdonLL7MVKuL = new DGMCZZrRyFA7ltgZvAwi2DwbA<bool>(typeof(Crosshair), "gameWantsCenterDotVisible", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002DD RID: 733
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<bool> DDO640Zn7OpXEGeWKTI7TOnAA = new DGMCZZrRyFA7ltgZvAwi2DwbA<bool>(typeof(Crosshair), "pluginAllowsCenterDotVisible", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002DE RID: 734
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<bool> DrDDwMpljxzkCOegD2uWTe40C = new DGMCZZrRyFA7ltgZvAwi2DwbA<bool>(typeof(Crosshair), "isGunCrosshairVisible", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002DF RID: 735
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<bool> DEeNZ7VSiW8gfqexneiw4hnEa = new DGMCZZrRyFA7ltgZvAwi2DwbA<bool>(typeof(Crosshair), "isInterpolatedSpreadValid", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E0 RID: 736
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<float> D1f5NmtTiIIW32rHpt5Oabdqr = new DGMCZZrRyFA7ltgZvAwi2DwbA<float>(typeof(Crosshair), "interpolatedSpread", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E1 RID: 737
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage> Dl0psTa6qG6b0bN6S3TH4uYzD = new DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage>(typeof(Crosshair), "centerDotImage", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E2 RID: 738
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage> DJWp5bFMxu7GOWJ25Yi2OZZ6z = new DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage>(typeof(Crosshair), "crosshairLeftImage", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E3 RID: 739
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage> DtZT0FaUuPOrls2zHaQhOWtH1 = new DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage>(typeof(Crosshair), "crosshairRightImage", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E4 RID: 740
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage> DGO2fJuzkHIuZRAMaZ0mV9ZL0 = new DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage>(typeof(Crosshair), "crosshairUpImage", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E5 RID: 741
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage> Dniz7lcxufx8BnwQePqRJi7JL = new DGMCZZrRyFA7ltgZvAwi2DwbA<ISleekImage>(typeof(Crosshair), "crosshairDownImage", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x040002E6 RID: 742
	public static bool DPLJvAg2Uee7hn2WzybnkNYu0 = false;
}
