using UnityEditor;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Collections;
using MCP.DataModels.BaseModels;


#if UNITY_EDITOR && ENABLE_PLAYFABADMIN_API
using PlayFab.AdminModels;
#endif


namespace MCP.Editor
{
    public partial class ProjectWindow : EditorWindow
    {
        public int mWidth = 300;
        private int currentSection = 0;
        public bool isLogin = false;

        //Config all Tab here
        private Type[] types = new Type[] {
            typeof(LanguageTab),
            typeof(CardTab),
            typeof(BoxTab),
            typeof(ShopTab),
            typeof(DialogTab),
        };

        // tabs
        Hashtable tabs = new Hashtable();
        List<string> tabname = new List<string>();

        public bool isLoading = false;

        [MenuItem("MCP/Game Editor", priority = 0)]
        static void Init()
        {
            // Get existing open window or if none, make a new one:
            ProjectWindow window = (ProjectWindow)EditorWindow.GetWindow(typeof(ProjectWindow), false, "Game Editor");
            window.Reload();
            window.Show();
        }

        public void Reload()
        {
            DataHolder.Instance().Init();

            foreach (Type type in types)
            {
                if (!tabname.Contains(type.Name.Replace("Tab", "")))
                    tabname.Add(type.Name.Replace("Tab", ""));

                if (!tabs.ContainsKey(type.ToString()))
                {
                    object tab = Activator.CreateInstance(type, new object[] { this });
                    tabs.Add(type.ToString(), tab);
                }
                else
                {
                    ((BaseTab)tabs[type.ToString()]).Reload();
                }
            }
        }

        public void Save()
        {
            ((BaseTab)tabs[types[currentSection].ToString()]).SaveTab();
            AssetDatabase.Refresh();
            Debug.Log("Save Editor Data success");
        }

        void OnGUI()
        {
            if (tabs[typeof(LanguageTab).ToString()] == null)
                Init();

            EditorGUI.BeginDisabledGroup(isLoading);

            GUI.SetNextControlName("Toolbar");
            var prevSection = currentSection;

            string[] names = new string[tabname.Count];
            for (int i = 0; i < tabname.Count; i++)
            {
                names[i] = tabname[i];
                if (((BaseTab)tabs[types[i].ToString()]).isChanged)
                    names[i] += "*";
            }

            currentSection = GUILayout.SelectionGrid(currentSection, names, 7);
            GUILayout.Box(" ", GUILayout.ExpandWidth(true));

            if (tabs.ContainsKey(types[currentSection].ToString()))
            {
                ((BaseTab)tabs[types[currentSection].ToString()]).ShowTab();
            }

            EditorGUILayout.Separator();
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Refresh", GUILayout.Width(mWidth / 4)))
            {
                DataHolder.Instance().Reload();
            }

            if (((BaseTab)tabs[types[currentSection].ToString()]).isChanged)
            {
                if (GUILayout.Button("Save", GUILayout.Width(mWidth / 4)))
                {
                    this.Save();
                }
            }

            Event e = Event.current;

            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.S && (e.control || e.command))
            {
                Debug.Log("Ctrl + S detected");
                this.Save();
                e.Use(); // Consume the event to prevent other handlers from using it
            }

            if (types[currentSection] == typeof(LanguageTab) && GUILayout.Button("Export Language", GUILayout.Width(mWidth / 2)))
            {
                //Export
                ExportLanguage();
            }

            if (types[currentSection] == typeof(LanguageTab) && GUILayout.Button("Import Language", GUILayout.Width(mWidth / 2)))
            {
                ImportLanguage();
            }

            EditorGUILayout.EndHorizontal();
            EditorGUI.EndDisabledGroup();
        }


        public void ExportLanguage()
        {
            DataHolder.Instance().ExportLanguage();
            Debug.Log("Export Successful");
            AssetDatabase.Refresh();
        }

        public void ImportLanguage()
        {
            //Import
            string loadPath = Application.dataPath + "/Game/ImportDatas/";
            /*
            if (ES3.KeyExists("ImportLanguagePath"))
            {
                loadPath = ES3.Load<string>("ImportLanguagePath");
            }

            loadPath = EditorUtility.OpenFilePanel("Load import file", loadPath, "csv,txt");

            if (loadPath != "")
                ES3.Save("ImportLanguagePath", loadPath);
            */

            string text = File.ReadAllText(loadPath);

            DataHolder.Instance().ImportLanguage(text);
            for(int i = 0; i < types.Length; i++)
            {
                ((BaseTab)tabs[types[i].ToString()]).SaveTab();
            }
                
            Debug.Log("Import " + loadPath + "Successful");
            AssetDatabase.Refresh();
        }
    }
}
