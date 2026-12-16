using UnityEngine;

public class PhaseController : MonoBehaviour, IQuestReward
{
    [SerializeField] private ObjectPoolCreator _phaseCreator;
    [SerializeField] private PhaseData[] _data;
    
    [SerializeField] private RoutineEventExecutor _enemySpawnTimer;
    [SerializeField, Min(0f)] private float _collisionAdvance = 0.2f;

    [SerializeField] private string _bossResource;
    private GameObject _bossPrefab;

    private BossEnemy _boss;
    private int nowPhase;
    private bool _running;

    public void AdvanceEnemySpawn()
    {
        if (_running && _enemySpawnTimer != null && _enemySpawnTimer.enabled)
            _enemySpawnTimer.Advance(_collisionAdvance);
    }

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
        if (_enemySpawnTimer != null)
        {
            _enemySpawnTimer.enabled = true;
            _enemySpawnTimer.ResetTimer();
        }
        PhaseChangeTo(0);
    }

    public void PhaseChangeTo(int idx) {

        if (idx >= _data.Length) return;

        nowPhase = idx;
        Time.timeScale = _data[idx].TimeScale;
        _phaseCreator.SetData(_data[idx].CreateData);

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
        _boss = boss.GetComponent<BossEnemy>();
        _boss.Defeated += OnBossDefeated;
        var label = new GameObject("Queen Bee");
        label.transform.SetParent(boss.transform, false);
        label.transform.localPosition = new Vector3(0f, -0.35f, 0f);
        var text = label.AddComponent<TMPro.TextMeshPro>();
        text.text = "QUEEN BEE";
        text.fontSize = 6f;
        text.color = new Color(1f, 0.77f, 0.28f);
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.sortingOrder = 20;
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
