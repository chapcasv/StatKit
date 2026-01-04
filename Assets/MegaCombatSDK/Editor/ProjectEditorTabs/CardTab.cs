

using System.Collections.Generic;
using System.IO;
using System.Linq;
using MCP.DataModel.Utils;
using MCP.DataModels.BaseModels;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
namespace MCP.Editor
{
    public class CardTab : BaseTab
	{
        public CardTab(ProjectWindow pw) : base(pw)
		{
			this.Reload();
		}

        public override void SaveTab()
        {
            base.SaveTab();
            DataHolder.Instance().SaveData<Card>();
        }

        public override void ShowTab()
        {

            base.ShowTab();
            AddToolBarEditor<Card>();

            if (DataHolder.Instance().GetDataCount<Card>(currentKey) > 0)
            {
                Card item = DataHolder.Instance().GetData<Card>(selection, currentKey);
                AddItemEditor(item);

                EditorGUI.BeginChangeCheck();

                item.rareType = (RareType)EditorTab.EnumToolbar("Rare Type", (int)item.rareType, typeof(RareType), pw.mWidth);
                item.equipmentType = (EquipmentType)EditorGUILayout.EnumPopup("Equipment Type", item.equipmentType, GUILayout.Width(pw.mWidth));


                item.isSeasonReset = EditorGUILayout.Toggle("Season Reset", item.isSeasonReset, GUILayout.Width(pw.mWidth / 3 * 2));

                item.canSell = EditorGUILayout.Toggle("Can Sell", item.canSell, GUILayout.Width(pw.mWidth / 3 * 2));

                item.canUpgrade = EditorGUILayout.Toggle("Can Upgrade", item.canUpgrade, GUILayout.Width(pw.mWidth / 3 * 2));

                if (item.canUpgrade)
                {
                    EditorGUILayout.BeginHorizontal();
                    if (GUILayout.Button("Add Currency", GUILayout.Width(pw.mWidth / 3)))
                    {
                        item.upgradeCost = DataUtils.Add<CurrencyData>(new CurrencyData(), item.upgradeCost);
                    }
                    EditorGUILayout.EndHorizontal();

                    for (int i = 0; i < item.upgradeCost.Length; i++)
                    {
                        EditorGUILayout.BeginHorizontal();
                        item.upgradeCost[i].value = EditorGUILayout.IntField("Upgrade Cost", item.upgradeCost[i].value, GUILayout.Width(pw.mWidth));
                        item.upgradeCost[i].currencyType = (CurrencyType)EditorGUILayout.EnumPopup(item.upgradeCost[i].currencyType, GUILayout.Width(pw.mWidth / 2));
                        if (GUILayout.Button("Remove", GUILayout.Width(pw.mWidth / 3)))
                        {
                            item.upgradeCost = DataUtils.Remove<CurrencyData>(i, item.upgradeCost);
                        }
                        EditorGUILayout.EndHorizontal();
                    }

                    item.upgradeLevelRate = EditorGUILayout.FloatField("Upgrade Rate", item.upgradeLevelRate, GUILayout.Width(pw.mWidth / 3 * 2));

                }


                if (EditorGUI.EndChangeCheck())
                    isChanged = true;

                //Stat
                EditorGUILayout.BeginVertical("box");
                fold4 = EditorGUILayout.Foldout(fold4, "Stats");
                if (fold4)
                {
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.BeginHorizontal();
                    if (GUILayout.Button("Add Stat", GUILayout.Width(pw.mWidth / 3)))
                    {
                        Stat stat = new Stat();
                        item.stats = DataUtils.Add<Stat>(stat, item.stats);
                    }
                    EditorGUILayout.EndHorizontal();


                    for (int i = 0; i < item.stats.Length; i++)
                    {
                        EditorGUILayout.BeginHorizontal();
                        item.stats[i].statType = (MCP.DataModels.BaseModels.StatType)EditorGUILayout.EnumPopup(item.stats[i].statType, GUILayout.Width(pw.mWidth / 3));
                        item.stats[i].value = EditorGUILayout.FloatField(item.stats[i].value, GUILayout.Width(pw.mWidth / 3 * 2));
                        if (GUILayout.Button("Remove", GUILayout.Width(pw.mWidth / 3)))
                        {
                            item.stats = DataUtils.Remove<Stat>(i, item.stats);
                        }
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                        if (item.stats.Length > i)
                        {
                            item.stats[i].minValue = EditorGUILayout.FloatField("Min", item.stats[i].minValue, GUILayout.Width(pw.mWidth / 3 * 2));
                            item.stats[i].maxValue = EditorGUILayout.FloatField("Max", item.stats[i].maxValue, GUILayout.Width(pw.mWidth / 3 * 2));
                        }
                        EditorGUILayout.EndHorizontal();
                    }
                    if (EditorGUI.EndChangeCheck())
                        isChanged = true;
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
            }
            this.EndTab();
        }

        private int StringToInt(string s)
        {
            int result = 0;
            foreach (char item in s)
            {
                result += (int)item;
            }
            return result;
        }

        public void SaveFile(string fileName, string text, string path = "/Game/Resources/Data/")
        {
#if UNITY_2021_1_OR_NEWER
            string savePath = Application.dataPath + path + fileName + ".txt";
            if (!File.Exists(savePath))
            {
                FileStream file = File.Open(savePath, FileMode.Create);
                file.Close();
            }

            File.Delete(savePath);
            File.WriteAllText(savePath, text);
#endif
        }
    }
}