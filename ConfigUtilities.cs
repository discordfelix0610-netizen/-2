using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SystemMetrics
{
    public class ConfigUtilities
    {
        public static string AppdatYol = Environment.ExpandEnvironmentVariables("%appdata%");
        public static string SelectedConfig = "KawauchiWareDefault";
        private static string string_0 = AppdatYol + "/KawauchiWare/Configs/";

        private static string smethod_0(string string_1 = "KawauchiWareDefault")
        {
            return string_0 + string_1 + ".config";
        }

        public static void CreateEnvironment()
        {
            if (!Directory.Exists(string_0))
            {
                Directory.CreateDirectory(string_0);
            }
            if (!File.Exists(smethod_0("KawauchiWareDefault")))
            {
                SaveConfig("KawauchiWareDefault", false);
            }
            else
            {
                LoadConfig("KawauchiWareDefault");
            }
        }

        public static void SaveConfig(string name = "KawauchiWareDefault", bool setconfig = false)
        {
            string path = smethod_0(name);
            string contents = JsonConvert.SerializeObject(G.Settings, Formatting.Indented);
            File.WriteAllText(path, contents);
            if (setconfig)
            {
                SelectedConfig = name;
            }
            NotificationWindow.AddNotification("Save Configs - " + name);
        }

        public static void LoadConfig(string name = "KawauchiWareDefault")
        {
            string text = File.ReadAllText(smethod_0(name));
            Config settings = JsonConvert.DeserializeObject<Config>(text);
            G.Settings = settings;
            SelectedConfig = name;
            C.AddColors();
            Hotkeys.AddKey();
            NotificationWindow.AddNotification("Load Configs - " + name);
        }

        public static List<string> GetConfigs(bool Extensions = false)
        {
            List<string> list = new List<string>();
            DirectoryInfo directoryInfo = new DirectoryInfo(string_0);
            FileInfo[] files = directoryInfo.GetFiles("*.config");
            foreach (FileInfo fileInfo in files)
            {
                if (Extensions)
                {
                    list.Add(fileInfo.Name.Substring(0, fileInfo.Name.Length));
                }
                else
                {
                    list.Add(fileInfo.Name.Substring(0, fileInfo.Name.Length - 7));
                }
            }
            return list;
        }
    }
}