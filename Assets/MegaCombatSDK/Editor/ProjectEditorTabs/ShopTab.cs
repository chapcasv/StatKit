using System.Collections.Generic;
using MCP.DataModel.Utils;
using MCP.DataModels.BaseModels;
using UnityEditor;
using UnityEngine;
namespace MCP.Editor
{
	public class ShopTab : BaseTab
	{
        public ShopTab(ProjectWindow pw) : base(pw)
		{
			this.Reload();
		}

        public override void SaveTab()
        {
            base.SaveTab();
            DataHolder.Instance().SaveData<Shop>();
        }

        public override void ShowTab()
		{
			base.ShowTab();
			AddToolBarEditor<Shop>();
			
			if (DataHolder.Instance().GetDataCount<Shop>(currentKey) > 0)
			{
                EditorGUI.BeginChangeCheck();
                Shop item = DataHolder.Instance().GetData<Shop>(selection, currentKey);
                AddItemEditor(item);

                item.haveTime = EditorGUILayout.Toggle("Specific Time", item.haveTime, GUILayout.Width(pw.mWidth));

                if (item.haveTime)
                {
                    item.dayStart = EditorGUILayout.IntField("Day Start", item.dayStart, GUILayout.Width(pw.mWidth));
                    item.dayEnd = EditorGUILayout.IntField("Day End", item.dayEnd, GUILayout.Width(pw.mWidth));

                    EditorGUILayout.LabelField("Time Format: 2023-mm-ddT00:00:00.000Z");
                    if (GUILayout.Button("Add Time", GUILayout.Width(pw.mWidth)))
                    {
                        item.gameEventTimes = DataUtils.Add(new GameEventTime(), item.gameEventTimes);
                    }


                    for (int i = 0; i < item.gameEventTimes.Length; i++)
                    {
                        item.gameEventTimes[i].dayOfWeek = EditorGUILayout.IntField("Day of Week", item.gameEventTimes[i].dayOfWeek, GUILayout.Width(pw.mWidth));
                        item.gameEventTimes[i].timeStart = EditorGUILayout.TextField("Time Start", item.gameEventTimes[i].timeStart, GUILayout.Width(pw.mWidth));
                        item.gameEventTimes[i].timeEnd = EditorGUILayout.TextField("Time End", item.gameEventTimes[i].timeEnd, GUILayout.Width(pw.mWidth));
                        EditorGUILayout.LabelField("Time Format: 00:00:00.000Z");
                        if (GUILayout.Button("Remove", GUILayout.Width(pw.mWidth * 0.5f)))
                        {
                            item.gameEventTimes = DataUtils.Remove(i, item.gameEventTimes);
                        }
                        EditorGUILayout.Separator();
                        EditorGUILayout.Separator();
                    }
                }

                Separate();
                if (GUILayout.Button("Add Box", GUILayout.Width(pw.mWidth / 3)))
                {
                   if(DataHolder.Instance().GetDataCount<Box>() > 0)
                        item.boxIds = DataUtils.Add(0, item.boxIds);
                }

                for (int i = 0; i < item.boxIds.Length; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Box " + i.ToString(), GUILayout.Width(pw.mWidth / 3));
                    if (item.boxIds.Length > i)
                    {
                        item.boxIds[i] = EditorGUILayout.Popup(item.boxIds[i], DataHolder.Instance().GetDataNameListByItemClass(ItemClass.Box), GUILayout.Width(pw.mWidth));
                    }

                    if (GUILayout.Button("Remove", GUILayout.Width(pw.mWidth / 3)))
                    {
                        item.boxIds = DataUtils.Remove(i, item.boxIds);
                    }

                    EditorGUILayout.EndHorizontal();
                }




                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                if (EditorGUI.EndChangeCheck())
                    isChanged = true;
            }
			this.EndTab();
		}
	}
}
