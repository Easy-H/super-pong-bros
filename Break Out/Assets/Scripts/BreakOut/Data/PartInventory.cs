using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public enum Part { ExtraBall, Health, Turret, SafetyNet, BankShotCoil, HeavyBall, BallLauncher }

public readonly struct PartDefinition
{
    public readonly string Name, Effect, Icon;
    public readonly int Power;

    public PartDefinition(string name, string effect, string icon, int power)
    {
        Name = name;
        Effect = effect;
        Icon = icon;
        Power = power;
    }
}

public enum MissionMetric { Enemies, Score, Runs, HighScoreRuns, Bosses }

public readonly struct DailyMission
{
    public readonly MissionMetric Metric;
    public readonly string Name;
    public readonly int Goal;
    internal readonly int RewardUnits;
    public int Reward => RewardUnits * PartInventory.CreditsPerUnit;

    public DailyMission(MissionMetric metric, string name, int goal, int reward)
    {
        Metric = metric;
        Name = name;
        Goal = goal;
        RewardUnits = reward;
    }
}

public static class PartInventory
{
    private static readonly PartDefinition[] Catalog =
    {
        new("Extra Ball", "Start with 2 balls. Adds 2 balls when damaged", "ball", 1),
        new("Heart", "+2 max HP", "health", 2),
        new("Auto Turret", "1 damage every 5s", "turret", 5),
        new("Safety Net", "Saves the last ball; recharges on HP loss", "safety_net", 1),
        new("Bankshot Coil", "Side wall charges next enemy hit (+1 damage)", "bankshot_coil", 1),
        new("Heavy Ball", "1.5x ball size, 20% slower", "heavy_ball", 50),
        new("Ball Launcher", "Launches a ball every 15s", "ball_launcher", 15)
    };

    private static readonly DailyMission[] Missions =
    {
        new(MissionMetric.Enemies, "Defeat 10 enemies", 10, 8),
        new(MissionMetric.Enemies, "Defeat 30 enemies", 30, 18),
        new(MissionMetric.Score, "Earn 1,500 total points", 1500, 10),
        new(MissionMetric.Score, "Earn 5,000 total points", 5000, 22),
        new(MissionMetric.Runs, "Finish 2 games with points", 2, 8),
        new(MissionMetric.Runs, "Finish 5 games with points", 5, 18),
        new(MissionMetric.HighScoreRuns, "Score 1,500 in 1 game", 1, 12),
        new(MissionMetric.HighScoreRuns, "Score 1,500 in 3 games", 3, 28),
        new(MissionMetric.Bosses, "Defeat 1 boss", 1, 20),
        new(MissionMetric.Bosses, "Defeat 2 bosses", 2, 35)
    };

    [Serializable]
    private sealed class Progress
    {
        public int credits = 40;
        public int owned;
        public List<int> equipped;
        public int[] remaining;
        public int[] slots;
        public int offer;
        public int offerVersion;
        public string missionDate;
        public int missionKills;
        public bool missionClaimed;
        public int[] activeMissions;
        public int[] missionProgress;
        public int claimedMissions;
    }

    private const int HighScoreGoal = 1500;
    private const string SaveKey = "parts.progress.v1";
    public const int UsesPerPart = 3;
    // Keep persisted balances in the original unit so existing saves keep their purchasing power.
    internal const int CreditsPerUnit = 100;
    private const int DrawPriceUnits = 4;
    private const int DirectPriceUnits = 11;
    public const int DrawPrice = DrawPriceUnits * CreditsPerUnit;
    public const int DirectPrice = DirectPriceUnits * CreditsPerUnit;
    public const int SlotCount = 2;
    private const int EmptySlot = -1;
    public const int DailyCount = 3;
    private static Progress _progress;
    private static Progress Data => _progress ??= Load();

    public static event Action CreditsChanged;

    public static long Credits => (long)Data.credits * CreditsPerUnit;
    public static int PartCount => Catalog.Length;

    public static string MissionDate
    {
        get { UpdateDay(); return Data.missionDate; }
    }
    public static PartDefinition Definition(Part part) => Catalog[(int)part];
    public static int Remaining(Part part) => Data.remaining[(int)part];
    public static int OwnedCount(Part part)
    {
        int remaining = Remaining(part);
        return remaining > 0 ? 1 + (remaining - 1) / UsesPerPart : 0;
    }

    public static bool IsOwned(Part part) => Remaining(part) > 0;
    public static int EquippedSlot(Part part) => Array.IndexOf(Data.slots, (int)part);
    public static Part? EquippedAt(int slot) => Data.slots[slot] == EmptySlot ? (Part?)null : (Part)Data.slots[slot];

    public static int OfferVersion => Data.offerVersion;
    public static bool IsOffered(Part part) => (Data.offer & (1 << (int)part)) != 0;

    public static bool Buy(Part part, bool draw, int offerVersion)
    {
        int priceUnits = draw ? DrawPriceUnits : DirectPriceUnits;
        if (Data.credits < priceUnits || offerVersion != Data.offerVersion ||
            (draw && !IsOffered(part))) return false;

        Data.remaining[(int)part] += UsesPerPart;
        Data.credits -= priceUnits;
        Data.offer = 0;
        FillOffer(Data);
        Data.offerVersion++;
        Save();
        CreditsChanged?.Invoke();
        return true;
    }

    public static bool EquipInSlot(int slot, Part part)
    {
        if (slot < 0 || slot >= SlotCount) return false;

        int previousSlot = EquippedSlot(part);
        if (previousSlot == slot)
        {
            Data.slots[slot] = EmptySlot;
        }
        else
        {
            if (!IsOwned(part)) return false;
            if (previousSlot >= 0)
                Data.slots[previousSlot] = Data.slots[slot];
            Data.slots[slot] = (int)part;
        }

        Save();
        return true;
    }

    public static Part[] ConsumeEquipped()
    {
        var used = new List<Part>(SlotCount);
        for (int slot = 0; slot < SlotCount; slot++)
        {
            int part = Data.slots[slot];
            if (part == EmptySlot || Data.remaining[part] <= 0) continue;
            used.Add((Part)part);
            Data.remaining[part]--;
        }
        if (used.Count > 0)
        {
            Save();
        }
        return used.ToArray();
    }

    public static string GetLoadoutWarning()
    {
        var depleted = new List<string>(SlotCount);
        bool hasUsablePart = false;
        for (int slot = 0; slot < SlotCount; slot++)
        {
            Part? part = EquippedAt(slot);
            if (!part.HasValue) continue;
            if (IsOwned(part.Value)) hasUsablePart = true;
            else depleted.Add(Definition(part.Value).Name);
        }

        if (depleted.Count > 0) return $"No uses remaining for:\n{string.Join("\n", depleted)}";
        return hasUsablePart ? null : "No parts equipped.";
    }

    private static void FillOffer(Progress progress)
    {
        var available = new List<int>();
        int count = 0;
        for (int part = 0; part < PartCount; part++)
        {
            if ((progress.offer & (1 << part)) != 0) count++;
            else available.Add(part);
        }

        var random = new System.Random();
        while (count < 2 && available.Count > 0)
        {
            int index = random.Next(available.Count);
            progress.offer |= 1 << available[index];
            available.RemoveAt(index);
            count++;
        }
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

    public static int RecordRun(int score, int enemyKills, int bossKills)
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
                MissionMetric.HighScoreRuns => score >= HighScoreGoal ? 1 : 0,
                MissionMetric.Bosses => bossKills,
                _ => 0
            };
            Data.missionProgress[slot] += Mathf.Clamp(amount, 0, mission.Goal - Data.missionProgress[slot]);
        }

        int credits = Mathf.Clamp(score / 500, 0, 10);
        Data.credits += credits;
        Save();
        if (credits > 0) CreditsChanged?.Invoke();
        return credits * CreditsPerUnit;
    }

    public static bool ClaimDaily(int slot)
    {
        DailyMission mission = MissionAt(slot);
        if (DailyClaimed(slot) || MissionProgress(slot) < mission.Goal) return false;
        Data.claimedMissions |= 1 << slot;
        Data.credits += mission.RewardUnits;
        Save();
        CreditsChanged?.Invoke();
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
        Progress progress = string.IsNullOrEmpty(json) ? new Progress() :
            JsonUtility.FromJson<Progress>(json) ?? new Progress();
        if (progress.remaining != null && progress.remaining.Length == PartCount)
        {
            int previousOffers = progress.offer;
            FillOffer(progress);
            if (progress.offer != previousOffers) Write(progress);
            return progress;
        }

        if (progress.remaining != null && progress.slots?.Length == SlotCount)
        {
            Array.Resize(ref progress.remaining, PartCount);
            FillOffer(progress);
            Write(progress);
            return progress;
        }

        progress.remaining = new int[PartCount];
        progress.slots = new[] { EmptySlot, EmptySlot };
        // Legacy IDs 1–3 were Extra Ball, Heart and Auto Turret.
        for (int legacy = 1; legacy <= 3; legacy++)
            if ((progress.owned & (1 << legacy)) != 0)
                progress.remaining[legacy - 1] = UsesPerPart;

        int slot = 0;
        if (progress.equipped != null)
        {
            foreach (int legacy in progress.equipped)
            {
                if (slot == SlotCount) break;
                int part = legacy - 1;
                if (part < 0 || part > 2 || progress.remaining[part] == 0 ||
                    Array.IndexOf(progress.slots, part) >= 0) continue;
                progress.slots[slot++] = part;
            }
        }

        progress.owned = 0;
        progress.equipped = null;
        FillOffer(progress);
        Write(progress);
        return progress;
    }

    private static void Save() => Write(Data);

    private static void Write(Progress progress)
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(progress));
        PlayerPrefs.Save();
    }
}
