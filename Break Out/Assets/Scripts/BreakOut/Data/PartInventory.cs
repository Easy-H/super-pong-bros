using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public enum Part
{
    Damage, ExtraBall, Health, Turret,
    HeavyDamage, TwinBall, HeavyHealth, RapidTurret
}

public enum PartType { Damage, StartingBall, Health, Turret }

public readonly struct PartDefinition
{
    public readonly PartType Type;
    public readonly string Name, Effect, Icon;
    public readonly int Power, Price;

    public PartDefinition(PartType type, string name, string effect, string icon, int power, int price)
    {
        Type = type;
        Name = name;
        Effect = effect;
        Icon = icon;
        Power = power;
        Price = price;
    }
}

public enum MissionMetric { Enemies, Score, Runs, Stages, Bosses }

public readonly struct DailyMission
{
    public readonly MissionMetric Metric;
    public readonly string Name;
    public readonly int Goal, Reward;

    public DailyMission(MissionMetric metric, string name, int goal, int reward)
    {
        Metric = metric;
        Name = name;
        Goal = goal;
        Reward = reward;
    }
}

public static class PartInventory
{
    private static readonly PartDefinition[] Catalog =
    {
        new(PartType.Damage, "Power Core", "2x ball damage", "damage", 1, 20),
        new(PartType.StartingBall, "Extra Ball", "+1 starting ball", "ball", 1, 0),
        new(PartType.Health, "Heart", "+1 max HP", "health", 1, 15),
        new(PartType.Turret, "Auto Turret", "Fires every 5s", "turret", 5, 25),
        new(PartType.Damage, "Heavy Core", "3x ball damage", "damage", 2, 65),
        new(PartType.StartingBall, "Twin Ball", "+2 starting balls", "ball", 2, 45),
        new(PartType.Health, "Double Heart", "+2 max HP", "health", 2, 40),
        new(PartType.Turret, "Rapid Turret", "Fires every 3s", "turret", 3, 60)
    };

    private static readonly DailyMission[] Missions =
    {
        new(MissionMetric.Enemies, "Defeat 10 enemies", 10, 8),
        new(MissionMetric.Enemies, "Defeat 30 enemies", 30, 18),
        new(MissionMetric.Score, "Earn 1,500 total points", 1500, 10),
        new(MissionMetric.Score, "Earn 5,000 total points", 5000, 22),
        new(MissionMetric.Runs, "Finish 2 games with points", 2, 8),
        new(MissionMetric.Runs, "Finish 5 games with points", 5, 18),
        new(MissionMetric.Stages, "Clear 1 stage", 1, 12),
        new(MissionMetric.Stages, "Clear 3 stages", 3, 28),
        new(MissionMetric.Bosses, "Defeat 1 boss", 1, 20),
        new(MissionMetric.Bosses, "Defeat 2 bosses", 2, 35)
    };

    [Serializable]
    private sealed class Progress
    {
        public int credits = 40;
        public int owned;
        public List<Part> equipped = new List<Part>();
        public string missionDate;
        public int missionKills;
        public bool missionClaimed;
        public int[] activeMissions;
        public int[] missionProgress;
        public int claimedMissions;
    }

    private const string SaveKey = "parts.progress.v1";
    public const int DailyCount = 3;
    private static Progress _progress;
    private static Progress Data => _progress ??= Load();

    public static int Credits => Data.credits;
    public static int PartCount => Catalog.Length;

    public static string MissionDate
    {
        get { UpdateDay(); return Data.missionDate; }
    }
    public static PartDefinition Definition(Part part) => Catalog[(int)part];
    public static int EquippedCount => Data.equipped.Count;
    public static bool IsOwned(Part part) => (Data.owned & (1 << (int)part)) != 0;
    public static bool IsEquipped(Part part) => Data.equipped.Contains(part);
    public static Part EquippedAt(int index) => Data.equipped[index];

    public static bool Buy(Part part)
    {
        int price = Definition(part).Price;
        if (IsOwned(part) || Data.credits < price) return false;
        Data.owned |= 1 << (int)part;
        Data.credits -= price;
        Save();
        return true;
    }

    public static bool ToggleEquip(Part part)
    {
        if (!IsOwned(part)) return false;
        if (!Data.equipped.Remove(part))
        {
            if (Data.equipped.Count >= 2) return false;
            Data.equipped.Add(part);
        }
        Save();
        return true;
    }

    public static DailyMission MissionAt(int slot)
    {
        UpdateDay();
        return Missions[Data.activeMissions[slot]];
    }

    public static int MissionProgress(int slot)
    {
        UpdateDay();
        return Data.missionProgress[slot];
    }

    public static bool DailyClaimed(int slot)
    {
        UpdateDay();
        return (Data.claimedMissions & (1 << slot)) != 0;
    }

    public static int RecordRun(int score, int enemyKills, int bossKills, bool stageCleared, bool stageMode = false)
    {
        UpdateDay();
        for (int slot = 0; slot < DailyCount; slot++)
        {
            DailyMission mission = Missions[Data.activeMissions[slot]];
            int amount = mission.Metric switch
            {
                MissionMetric.Enemies => enemyKills,
                MissionMetric.Score => score,
                MissionMetric.Runs => score > 0 ? 1 : 0,
                MissionMetric.Stages => stageCleared ? 1 : 0,
                MissionMetric.Bosses => bossKills,
                _ => 0
            };
            Data.missionProgress[slot] += Mathf.Clamp(amount, 0, mission.Goal - Data.missionProgress[slot]);
        }

        int credits = Mathf.Clamp(score / 500, 0, 10);
        if (stageMode && score > 0) credits = Mathf.Max(1, credits);
        if (stageCleared) credits += 5;
        Data.credits += credits;
        Save();
        return credits;
    }

    public static bool ClaimDaily(int slot)
    {
        DailyMission mission = MissionAt(slot);
        if (DailyClaimed(slot) || MissionProgress(slot) < mission.Goal) return false;
        Data.claimedMissions |= 1 << slot;
        Data.credits += mission.Reward;
        Save();
        return true;
    }

    private static void UpdateDay()
    {
        DateTime now = DateTime.UtcNow;
        string today = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        bool sameDay = Data.missionDate == today;
        if (sameDay && Data.activeMissions?.Length == DailyCount) return;

        Data.activeMissions = new int[DailyCount];
        Data.missionProgress = new int[DailyCount];
        Data.claimedMissions = 0;

        // Select three metrics without replacement, then select a difficulty for each.
        int[] metrics = { 0, 1, 2, 3, 4 };
        var random = new System.Random(now.Year * 1000 + now.DayOfYear);
        for (int slot = 0; slot < DailyCount; slot++)
        {
            int chosen = random.Next(slot, metrics.Length);
            (metrics[slot], metrics[chosen]) = (metrics[chosen], metrics[slot]);
            Data.activeMissions[slot] = metrics[slot] * 2 + random.Next(2);
        }

        // Preserve today's single-mission progress and prevent a second claim on upgrade.
        if (sameDay && (Data.missionKills > 0 || Data.missionClaimed))
        {
            int enemySlot = Array.FindIndex(Data.activeMissions, mission => Missions[mission].Metric == MissionMetric.Enemies);
            if (enemySlot < 0) enemySlot = 0;
            Data.activeMissions[enemySlot] = 0;
            Data.missionProgress[enemySlot] = Mathf.Min(10, Data.missionKills);
            if (Data.missionClaimed) Data.claimedMissions |= 1 << enemySlot;
        }

        Data.missionDate = today;
        Data.missionKills = 0;
        Data.missionClaimed = false;
        Save();
    }

    private static Progress Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        return string.IsNullOrEmpty(json) ? new Progress() : JsonUtility.FromJson<Progress>(json) ?? new Progress();
    }

    private static void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }
}
