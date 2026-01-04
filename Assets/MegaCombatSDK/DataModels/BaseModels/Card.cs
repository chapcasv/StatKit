using System;
using MCP.DataModel.Utils;
using System.Collections.Generic;

namespace MCP.DataModels.BaseModels
{
    [System.Serializable]
    public class Card : BaseItem
    {
        public EquipmentType equipmentType = EquipmentType.Building; // GENESIS: Default changed from Body to Building
        public RareType rareType = RareType.Common;
        public Stat[] stats = new Stat[0];
        public bool isSeasonReset = false;
        public bool canUpgrade = false;
        public bool canSell = true;
        public int[] craftIngredientIds = new int[0];
        public CurrencyData[] upgradeCost = new CurrencyData[0];
        public float upgradeLevelRate = 1.5f;
        public int[] boxIds = new int[0];

        public CurrencyData[] GetUpgradeCost(int level)
        {
            CurrencyData[] c = new CurrencyData[0];
            foreach (CurrencyData currencyData in upgradeCost)
            {
                CurrencyData newCurrencyData = new CurrencyData();
                newCurrencyData.currencyType = currencyData.currencyType;
                newCurrencyData.value = (int)(currencyData.value * Math.Pow(upgradeLevelRate, level));
                c = DataUtils.Add(newCurrencyData, c);
            }
            return c;
        }

        public float GetStat(StatDataType statDataType)
        {
            foreach (Stat stat in stats)
            {
                if (stat.statDataType == statDataType)
                {
                    return stat.GetValue();
                }
            }
            return 0;
        }

        public float GetStat(StatType statType)
        {
            foreach (Stat stat in stats)
            {
                if (stat.statType == statType)
                {
                    return stat.GetValue();
                }
            }
            return 0;
        }

        // GENESIS: Helper methods for EquipmentType checking
        public bool IsBuilding()
        {
            return equipmentType == EquipmentType.Building;
        }

        public bool IsInvention()
        {
            return equipmentType == EquipmentType.Invention;
        }

        public bool IsTechnology()
        {
            return equipmentType == EquipmentType.Technology;
        }

        public bool IsFleet()
        {
            return equipmentType == EquipmentType.Fleet;
        }

        public bool IsPlanet()
        {
            return equipmentType == EquipmentType.Planet;
        }

        public bool IsMineral()
        {
            return equipmentType == EquipmentType.Mineral;
        }

        public bool IsItem()
        {
            return equipmentType == EquipmentType.Item || equipmentType == EquipmentType.EventItem;
        }

        // Legacy methods - kept for compatibility but will return false for Genesis
        public bool IsSkin()
        {
            // No longer used in Genesis
            return false;
        }

        public bool IsEquipment()
        {
            // No longer used in Genesis (character equipment)
            return false;
        }
    }

    [System.Serializable]
    public class Stat
    {
        public StatType statType = StatType.MaxPopulation; // GENESIS: Changed from MaxUnit
        public float value = 0;
        public float minValue = 0;
        public float maxValue = 0;
        public StatDataType statDataType = StatDataType.Normal;

        public Stat()
        {

        }

        public Stat(Stat stat)
        {
            this.value = stat.value;
            this.maxValue = stat.maxValue;
            this.minValue = stat.minValue;
            this.statType = stat.statType;
            this.statDataType = stat.statDataType;
        }

        public string StatName()
        {
            return statType.ToString();
        }

        public float GetValue(int level = 0)
        {
            if (level > 9)
                level = 9;
            return value * MathF.Pow(1.1f, level);
        }
    }


    [System.Serializable]
    public class StatValue
    {
        public StatType statType = StatType.MaxPopulation; // GENESIS: Changed from MaxUnit
        public float value = 0;
        public StatDataType statDataType = StatDataType.Normal;

        public StatValue()
        {

        }

        public StatValue(StatType statType, float value)
        {
            this.value = value;
            this.statType = statType;
        }

        public StatValue(Stat stat)
        {
            this.value = stat.value;
            this.statType = stat.statType;
            this.statDataType = stat.statDataType; // GENESIS: Copy statDataType
        }


        public StatValue(StatValue stat)
        {
            this.value = stat.value;
            this.statType = stat.statType;
            this.statDataType = stat.statDataType; // GENESIS: Copy statDataType
        }

        public StatValue(StatValue stat,int level)
        {
            this.value = stat.GetValue(level);
            this.statType = stat.statType;
            this.statDataType = stat.statDataType; // GENESIS: Copy statDataType
        }

        public string StatName()
        {
            return statType.ToString();
        }

        public float GetValue(int level = 0)
        {
            if (level > 9)
                level = 0;

            return value * MathF.Pow(1.1f, level);
        }

        public bool IsBuildingStat()
        {
            // GENESIS: Most stats can be building stats
            // Only exclude specific player-only stats
            if (statType == StatType.BuildingSlotCapacity ||
                statType == StatType.ManagementCapacity)
                return false;
            return true;
        }

        public bool IsGeneralStat()
        {
            return true;
        }
    }

    [System.Serializable]
    public class StatData
    {
        public List<StatValue> stats = new List<StatValue>();
        public StatValue[] finalStats = new StatValue[0];
        StatValue[] maxStats = new StatValue[0];

        public StatData()
        {
            Initialize();
        }
        
        void Initialize(int level = 0)
        {
            finalStats = new StatValue[0];
            maxStats = new StatValue[0];
            // GENESIS: 22 stats (0-21)
            for (int i=0;i<22;i++)
            {
                StatValue stat = new StatValue();
                stat.statType = (StatType)i;
                finalStats = DataUtils.Add(stat, finalStats);

                StatValue maxStat = new StatValue();
                maxStat.statType = (StatType)i;
                maxStats = DataUtils.Add(maxStat, maxStats);

                //UnityEngine.Debug.Log(" init length " + finalStats.Length);
            }
        }

        public StatValue GetStat(StatType statType)
        {
            return finalStats[(int)statType];
        }

        public float GetStatValue(StatType statType)
        {
            int n = (int)statType;

            if (n >= finalStats.Length)
            {
                return 0;
            }
                

            if (finalStats[n].value > maxStats[n].value || maxStats[n].value == 0)
                return finalStats[(int)statType].value;
            else
                return maxStats[n].value;
        }

        public void AddStats(StatValue[] addStats)
        {
            stats.AddRange(addStats);
            UpdateStats();
        }

        public void AddStats(StatData data)
        {
            stats.AddRange(data.finalStats);
            UpdateStats();
        }

        public void AddStats(Stat[] addStats)
        {
            foreach(Stat stat in addStats)
            {
                StatValue statValue = new StatValue(stat);
                stats.Add(statValue);
            }
            UpdateStats();
        }

        public void RemoveStats(StatValue[] removeStats)
        {
            // Remove matching stats from list
            foreach (StatValue statToRemove in removeStats)
            {
                for (int i = stats.Count - 1; i >= 0; i--)
                {
                    StatValue existingStat = stats[i];
                    if (existingStat.statType == statToRemove.statType && 
                        existingStat.statDataType == statToRemove.statDataType &&
                        Math.Abs(existingStat.GetValue() - statToRemove.GetValue()) < 0.01f) // Float comparison with tolerance
                    {
                        stats.RemoveAt(i);
                        break; // Remove only one matching stat
                    }
                }
            }
            UpdateStats();
        }

        public void ResetStats()
        {
            stats = new List<StatValue>();

            for (int i = 0; i < finalStats.Length; i++)
            {
                finalStats[i].value = 0;
            }
        }

        public void SetMaxStat(StatType statType,float v)
        {
            maxStats[(int)statType].value = v;
        }

        public void UpdateStats()
        {
            //Update Normal
            for (int i = 0; i < finalStats.Length; i++)
            {
                finalStats[i].value = 0;
                for (int j = 0; j < stats.Count; j++)
                {
                    if (finalStats[i].statType == stats[j].statType && stats[j].statDataType == StatDataType.Normal)
                    {
                        finalStats[i].value += stats[j].GetValue();
                    }                       
                }

                for (int j = 0; j < stats.Count; j++)
                {
                    if (finalStats[i].statType == stats[j].statType && stats[j].statDataType == StatDataType.Multipler)
                    {
                        finalStats[i].value *= 1 + stats[j].GetValue() / 100;
                    }
                }
            }
        }


        public bool IsBuildingStat(StatType statType)
        {
            // GENESIS: Most stats can be building stats
            // Only exclude specific player-only stats
            if (statType == StatType.BuildingSlotCapacity ||
                statType == StatType.ManagementCapacity)
                return false;
            return true;
        }

        public bool IsGeneralStat(StatType statType)
        {
            return true;
        }
    }
}