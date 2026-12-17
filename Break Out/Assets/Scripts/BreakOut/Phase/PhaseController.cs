using UnityEngine;

public class PhaseController : MonoBehaviour, IQuestReward
{
    private const int StartingSpawnColumns = 4;

    [SerializeField] private ObjectPoolCreator _phaseCreator;
    [SerializeField] private PhaseData[] _data;
    
    [SerializeField] private RoutineEventExecutor _enemySpawnTimer;

    [SerializeField] private string _bossResource;
    private GameObject _bossPrefab;

    private BossEnemy _boss;
    private int nowPhase;
    private bool _running;

    public void Stop()
    {
        if (_running) QuestManager.Instance.RemoveQuests(this);
        _running = false;
        if (_boss) Destroy(_boss.gameObject);
        _boss = null;
        if (_enemySpawnTimer != null) _enemySpawnTimer.enabled = false;
    }

    public void GameStart()
    {
        if (!string.IsNullOrEmpty(_bossResource) && !_bossPrefab)
            _bossPrefab = Resources.Load<GameObject>(_bossResource);
        _running = true;
        PhaseChangeTo(0);
        if (_enemySpawnTimer != null)
        {
            _enemySpawnTimer.enabled = true;
            _enemySpawnTimer.ResetTimer();
        }
    }

    public void PhaseChangeTo(int idx) {

        if (idx >= _data.Length) return;

        nowPhase = idx;
        var play = GetComponentInParent<GUIPlay>();
        if (play)
            play.SetPhaseTimeScale(_data[idx].TimeScale);
        else
            Time.timeScale = _data[idx].TimeScale;
        _phaseCreator.SetData(_data[idx].CreateData);
        _phaseCreator.EnemyLevel = idx + 1;
        _phaseCreator.SpawnPositionLimit = StartingSpawnColumns + idx;

        if (nowPhase + 1 >= _data.Length && !_bossPrefab) return;

        QuestManager.Instance.AddQuest(
            QuestData.GetQuestChecker(_data[idx].QuestData), this);
    }

    public void Reward()
    {
        if (!_running || !isActiveAndEnabled) return;
        if (nowPhase + 1 < _data.Length)
        {
            PhaseChangeTo(nowPhase + 1);
            return;
        }

        if (_enemySpawnTimer != null) _enemySpawnTimer.enabled = false;
        // The boss's own wave timer supplies reinforcements during the encounter.
        var boss = Instantiate(_bossPrefab, new Vector3(0f, 6f, 0f), Quaternion.identity, transform);
        foreach (var creator in boss.GetComponentsInChildren<ObjectPoolCreator>(true))
        {
            if (!creator.IsWeapon)
                creator.EnemyLevel = _phaseCreator.EnemyLevel;
        }
        _boss = boss.GetComponent<BossEnemy>();
        _boss.Defeated += OnBossDefeated;
    }

    private void OnBossDefeated()
    {
        _boss = null;
        if (!_running) return;
        if (_enemySpawnTimer != null)
        {
            _enemySpawnTimer.enabled = true;
            _enemySpawnTimer.ResetTimer();
        }
        PhaseChangeTo(_data.Length - 1);
    }
}
