using System.Collections;
using UnityEngine;
using ObjectPool;

public class ObjectPoolCreator : MonoBehaviour
{
    [SerializeField] private ObjectPoolCreateData _createData;

    [SerializeField] private Transform[] _createPos = null;
    [SerializeField, Min(0)] private int _baseShotsPerAttack;

    private const float ShotInterval = 0.2f;

    public bool IsWeapon => _baseShotsPerAttack > 0;
    public int EnemyLevel { get; set; } = 1;
    public int SpawnPositionLimit { get; set; } = int.MaxValue;

    public void SetData(ObjectPoolCreateData data)
    {
        _createData = data;
    }

    public void Create()
    {
        CreateRound();
        if (!IsWeapon) return;

        int shotsPerAttack = _baseShotsPerAttack + EnemyLevel - 1;
        if (shotsPerAttack > 1)
            StartCoroutine(FireRemainingShots(shotsPerAttack - 1));
    }

    private IEnumerator FireRemainingShots(int remaining)
    {
        var interval = new WaitForSeconds(ShotInterval);
        for (int i = 0; i < remaining; i++)
        {
            yield return interval;
            CreateRound();
        }
    }

    private void CreateRound()
    {
        if (_createData?.CreatePath == null || _createData.CreatePath.Length == 0) return;

        int positionCount = Mathf.Min(_createPos.Length, SpawnPositionLimit);
        int spawnCount = Mathf.Min(positionCount, _createData.CreateCount);

        for (int i = 0, createdCount = 0; i < positionCount && createdCount < spawnCount; i++)
        {
            if (spawnCount - createdCount != positionCount - i &&
                Random.Range(0, positionCount) >= spawnCount) continue;

            GameObject created = CreateGameObject();
            created.transform.position = SpawnPosition(i, positionCount);
            if (!IsWeapon && created.TryGetComponent(out Enemy enemy) && !(enemy is BossEnemy))
                enemy.SetLevel(EnemyLevel);
            createdCount++;

        }
    }

    private Vector3 SpawnPosition(int index, int positionCount)
    {
        if (positionCount == _createPos.Length) return _createPos[index].position;

        float fraction = positionCount > 1 ? (float)index / (positionCount - 1) : 0.5f;
        return Vector3.Lerp(_createPos[0].position, _createPos[_createPos.Length - 1].position, fraction);
    }

    protected virtual GameObject CreateGameObject()
    {
        if (_createData.CreateSound)
            _createData.CreateSound.Play();

        return ObjectPoolManager.Instance.GetGameObject(
            _createData.CreatePath[Random.Range(0, _createData.CreatePath.Length)]);
    }


}
