using System.Collections.Generic;
using EasyH.Unity;

public interface IQuestReward {
    public void Reward();
}

public class QuestManager : MonoSingleton<QuestManager>
{

    class QuestInfor {

        internal IQuestChecker _checker;
        internal IQuestReward _reward;

        internal QuestInfor(IQuestChecker checker, IQuestReward reward) { 
            _checker = checker;
            _reward = reward;
        }

    }

    private IList<QuestInfor> _doingQuest;

    public void AddQuest(IQuestChecker questChecker, IQuestReward reward) {

        QuestInfor newQuest = new QuestInfor(questChecker, reward);
        questChecker.Initial();
        _doingQuest.Add(newQuest);

    }

    public void RemoveQuests(IQuestReward reward)
    {
        for (int i = _doingQuest.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(_doingQuest[i]._reward, reward)) _doingQuest.RemoveAt(i);
        }
    }

    private void _QuestAchieve(QuestInfor infor)
    {
        if (_doingQuest.Remove(infor)) infor._reward.Reward();

    }

    protected override void OnCreate()
    {
        _doingQuest = new List<QuestInfor>();

    }

    void Update()
    {
        if (UnityEngine.Time.timeScale == 0f || _doingQuest.Count == 0) return;

        List<QuestInfor> achieveQuest = new List<QuestInfor>();

        foreach (QuestInfor quest in _doingQuest) {
            if (!quest._checker.CheckAchieve()) continue;

            achieveQuest.Add(quest);
        }

        foreach (QuestInfor quest in achieveQuest) {
            _QuestAchieve(quest);
        }
    }
}
