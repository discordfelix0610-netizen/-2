using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;
using System.Linq;

#pragma warning disable 618 // Отключаем предупреждения об устаревшем Player.player

namespace SystemMetrics
{
    public static class Aimbot
    {
        public static float Pitch
        {
            get => Player.player.look.pitch;
            set
            {
                if (PitchInfo != null)
                    PitchInfo.SetValue(Player.player.look, value);
            }
        }

        public static float Yaw
        {
            get => Player.player.look.yaw;
            set
            {
                if (YawInfo != null)
                    YawInfo.SetValue(Player.player.look, value);
            }
        }

        public static void Init()
        {
            PitchInfo = typeof(PlayerLook).GetField("_pitch", BindingFlags.Instance | BindingFlags.NonPublic);
            YawInfo = typeof(PlayerLook).GetField("_yaw", BindingFlags.Instance | BindingFlags.NonPublic);
        }

        // Исправленная корутина поиска цели
        public static IEnumerator SetLockedObject()
        {
            while (true)
            {
                // Здесь должна быть логика поиска ближайшего игрока/зомби
                // Если объект найден, присваиваем его в LockedObject
                yield return new WaitForSeconds(0.1f);
            }
        }

        // Исправленная корутина самого аима
        public static IEnumerator AimToObject()
        {
            while (true)
            {
                if (IsAiming && LockedObject != null)
                {
                    // В зависимости от настроек используем обычный или плавный аим
                    if (G.Settings.AimbotOptions.Smooth)
                        SmoothAim(LockedObject);
                    else
                        Aim(LockedObject);
                }
                yield return null; // Ждем следующего кадра
            }
        }

        public static void Aim(GameObject obj)
        {
            if (obj == null) return;

            Camera main = Camera.main;
            Vector3 aimPosition = GetAimPosition(obj.transform, G.Settings.AimbotOptions.TargetLimb.ToString());

            if (aimPosition != PiVector)
            {
                Player.player.transform.LookAt(aimPosition);
                Player.player.transform.eulerAngles = new Vector3(0f, Player.player.transform.rotation.eulerAngles.y, 0f);

                main.transform.LookAt(aimPosition);
                float num = main.transform.localRotation.eulerAngles.x;

                // Коррекция угла Pitch для Unturned
                if (num > 90f || num > 270f)
                {
                    if (num >= 270f && num <= 360f)
                        num -= 270f;
                }
                else
                {
                    num += 90f;
                }

                Pitch = num;
                Yaw = Player.player.transform.rotation.eulerAngles.y;
            }
        }

        public static void SmoothAim(GameObject obj)
        {
            if (obj == null) return;

            Camera main = Camera.main;
            Vector3 aimPosition = GetAimPosition(obj.transform, G.Settings.AimbotOptions.TargetLimb.ToString());

            if (aimPosition != PiVector)
            {
                float smoothSpeed = Time.deltaTime * G.Settings.AimbotOptions.AimSpeed;

                // Плавный поворот тела
                Quaternion targetRotation = Quaternion.LookRotation(aimPosition - Player.player.transform.position);
                Player.player.transform.rotation = Quaternion.Slerp(Player.player.transform.rotation, targetRotation, smoothSpeed);
                Player.player.transform.eulerAngles = new Vector3(0f, Player.player.transform.rotation.eulerAngles.y, 0f);

                // Плавный поворот камеры
                main.transform.localRotation = Quaternion.Slerp(main.transform.localRotation, Quaternion.LookRotation(aimPosition - main.transform.position), smoothSpeed);

                float num = main.transform.localRotation.eulerAngles.x;
                if (num <= 90f && num <= 270f)
                {
                    num += 90f;
                }
                else if (num >= 270f && num <= 360f)
                {
                    num -= 270f;
                }

                Pitch = num;
                Yaw = Player.player.transform.rotation.eulerAngles.y;
            }
        }

        public static Vector3 GetAimPosition(Transform parent, string name)
        {
            Transform[] children = parent.GetComponentsInChildren<Transform>();
            if (children != null)
            {
                foreach (Transform t in children)
                {
                    if (t.name.Trim() == name)
                    {
                        // Добавляем небольшой офсет (0.4), чтобы целиться в центр головы/кости
                        return t.position + new Vector3(0f, 0.4f, 0f);
                    }
                }
            }
            return PiVector;
        }

        public static Vector3 PiVector = new Vector3(0f, 3.1415927f, 0f);
        public static GameObject LockedObject;
        public static bool IsAiming = false;
        public static FieldInfo PitchInfo;
        public static FieldInfo YawInfo;
    }
}

#pragma warning restore 618