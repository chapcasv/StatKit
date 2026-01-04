using System.Collections.Generic;
using UnityEditor;
using System.IO;
using MCP.DataModels.BaseModels;
using MCP.DataModel.Utils;
using UnityEngine;
using System.Linq;
using System.Reflection;
using System;
using TMPro;
using UnityEngine.UI;

namespace MCP.Editor
{
    public class MCPToolEditor
    {

        [MenuItem("MCP/Remove Missing Script Entries")]
        private static void FindAndRemoveMissingInSelected()
        {
            var deepSelection = EditorUtility.CollectDeepHierarchy(Selection.gameObjects);
            int compCount = 0;
            int goCount = 0;
            foreach (var o in deepSelection)
            {
                if (o is GameObject go)
                {
                    int count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                    if (count > 0)
                    {
                        // Edit: use undo record object, since undo destroy wont work with missing
                        Undo.RegisterCompleteObjectUndo(go, "Remove missing scripts");
                        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                        compCount += count;
                        goCount++;
                    }
                }
            }
            Debug.Log($"Found and removed {compCount} missing scripts from {goCount} GameObjects");
        }

        #region Set TextMeshPro Text Size to 0
        /*
        [MenuItem("MCP/Set TextMeshPro Text Size to 0")]
        public static void SetTextMeshProTextSizeToZero()
        {
            string folderPath = "Assets/Game/Character/Pets";
            string[] prefabPaths = Directory.GetFiles(folderPath, "*.prefab", SearchOption.AllDirectories);

            foreach (string prefabPath in prefabPaths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Debug.LogWarning($"Prefab not found at path: {prefabPath}");
                    continue;
                }

                bool prefabModified = false;
                TextMeshPro[] textComponents = prefab.GetComponentsInChildren<TextMeshPro>(true);

                foreach (var textComponent in textComponents)
                {
                    if (textComponent.fontSize != 0)
                    {
                        textComponent.fontSize = 0;
                        prefabModified = true;
                    }
                }

                if (prefabModified)
                {
                    PrefabUtility.SavePrefabAsset(prefab);
                    Debug.Log($"Modified and saved prefab: {prefab.name}");
                }
            }

            Debug.Log("All prefabs processed.");


            folderPath = "Assets/Game/Character/BodyPrefabs";
            prefabPaths = Directory.GetFiles(folderPath, "*.prefab", SearchOption.AllDirectories);

            foreach (string prefabPath in prefabPaths)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Debug.LogWarning($"Prefab not found at path: {prefabPath}");
                    continue;
                }

                bool prefabModified = false;
                TextMeshPro[] textComponents = prefab.GetComponentsInChildren<TextMeshPro>(true);

                foreach (var textComponent in textComponents)
                {
                    if (textComponent.fontSize != 0)
                    {
                        textComponent.fontSize = 0;
                        prefabModified = true;
                    }
                }

                if (prefabModified)
                {
                    PrefabUtility.SavePrefabAsset(prefab);
                    Debug.Log($"Modified and saved prefab: {prefab.name}");
                }
            }

            Debug.Log("All prefabs processed.");
        }
        */
        #endregion

        #region AddEventTime
        /*
        [MenuItem("MCP/Add Event Time")]
        public static void AddEventTime()
        {
            DataHolder.Instance().Init();

            //Set id
            int eventTarget = 10;
            

            var gameEvent = DataHolder.Instance().GetData<GameEvent>(eventTarget);
            gameEvent.haveTime = true;

            gameEvent.gameEventTimes = new GameEventTime[23];


            for (int i = 0; i < 23; i++)
            {
                if (i < 10)
                {
                    gameEvent.gameEventTimes[i] = new GameEventTime()
                    {
                        dayOfWeek = -1,
                        timeStart = $"0{i}:00:00.000Z",
                        timeEnd = $"0{i}:{30}:00.000Z"
                    };
                }
                else
                {
                    gameEvent.gameEventTimes[i] = new GameEventTime()
                    {
                        dayOfWeek = -1,
                        timeStart = $"{i}:00:00.000Z",
                        timeEnd = $"{i}:{30}:00.000Z"
                    };
                }

            }

            DataHolder.Instance().SaveData<GameEvent>();
            AssetDatabase.Refresh();

            Debug.Log("Game Event " + gameEvent.gameEventId + "Add Time completed");
        }

        */
        #endregion

        #region Create Totem

        /*
        [MenuItem("MCP/Create Totem")]
        public static void Totem()
        {
            DataHolder.Instance().Init();

            for (int i = 0; i < 36; i++)
            {
                Card card = DataHolder.Instance().AddData<Card>();
                card.SetName(0, "Totem_" + i.ToString());
                card.isTradable = true;
                card.canUpgrade = true;
                card.canEquip = true;
                card.canSell = true;
                card.canDrop = true;
                card.useForCraft = false;
                CurrencyData currencyData = new CurrencyData();
                currencyData.currencyId = 2;
                currencyData.value = 50;
                card.cost = DataUtils.Add(currencyData, card.cost);
                CurrencyData upgradeCost = new CurrencyData();
                upgradeCost.currencyId = 2;
                upgradeCost.value = 20;
                card.upgradeCost = DataUtils.Add(upgradeCost, card.upgradeCost);
            }

            DataHolder.Instance().SaveData<Card>();

            AssetDatabase.Refresh();
        }
        */

        #endregion

        #region Fix Quest
        /*
        [MenuItem("MCP/Fix Quest")]
        public static void FixQuest()
        {
            DataHolder.Instance().Init();
            Quest refQuest = DataHolder.Instance().GetData<Quest>(22);

            for (int i = 23; i < 44; i++)
            {
                Quest quest = DataHolder.Instance().GetData<Quest>(i);
                quest.stats = new Stat[0];
                // GENESIS: Updated equipment type check
                if (quest.equipmentType == EquipmentType.Building || quest.equipmentType == EquipmentType.Technology
                    || quest.equipmentType == EquipmentType.Invention || quest.equipmentType == EquipmentType.Fleet)
                {
                    foreach (Stat stat in refQuest.stats)
                    {
                        Stat stat1 = new Stat(stat);
                        quest.stats = DataUtils.Add(stat1, quest.stats);
                    }
                }
                else
                {
                    // GENESIS: Updated for new equipment types
                    if (quest.equipmentType == EquipmentType.Mineral || quest.equipmentType == EquipmentType.Item)
                    {
                        foreach (Stat stat in refQuest.stats)
                        {
                            Stat stat1 = new Stat(stat);
                            stat1.minValue *= 1.4f;
                            stat1.maxValue *= 1.4f;
                            quest.stats = DataUtils.Add(stat1, quest.stats);
                        }
                    }
                    else
                    {
                        foreach (Stat stat in refQuest.stats)
                        {
                            Stat stat1 = new Stat(stat);
                            quest.stats = DataUtils.Add(stat1, quest.stats);
                        }
                    }
                }
            }

            DataHolder.Instance().SaveData<Quest>();
            AssetDatabase.Refresh();
        }

        */
        #endregion

   
        public static void CopyFolder(string des, string src, string folderName)
        {
            FileUtil.DeleteFileOrDirectory(des + "/" + folderName);
            FileUtil.CopyFileOrDirectory(src + "/" + folderName, des + "/" + folderName);
        }

        public static string[] SplitCsvLine(string line)
        {
            return (from System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(line,
                @"(((?<x>(?=[,\r\n]+))|""(?<x>([^""]|"""")+)""|(?<x>[^,\r\n]+)),?)",
                System.Text.RegularExpressions.RegexOptions.ExplicitCapture)
                    select m.Groups[1].Value).ToArray();
        }

        public static void DeleteFileTypeInDirectory(string src, string fileName)
        {
            // Process the list of files found in the directory.
            string[] fileEntries = Directory.GetFiles(src);
            foreach (string filePath in fileEntries)
            {
                FileInfo fileInfo = new FileInfo(filePath);

                string[] t = fileInfo.Name.Split('.');

                if (t[t.Length - 1].Contains(fileName.Replace(".", "")))
                {
                    DeleteFile(filePath);
                }
            }

            // Recurse into subdirectories of this directory.
            string[] subdirectoryEntries = Directory.GetDirectories(src);
            foreach (string subdirectory in subdirectoryEntries)
            {
                DeleteFileTypeInDirectory(subdirectory, fileName);
            }
        }

        // Insert logic for processing found files here.
        public static void DeleteFile(string path)
        {
            //Delete File
            File.Delete(path);
        }
    }
}