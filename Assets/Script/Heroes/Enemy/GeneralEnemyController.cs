using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Heroes;

namespace Enemy
{
    public class GeneralEnemyController : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _allEnemy;
        [SerializeField] private List<SpawnPosition> _spawnPositions;

        [SerializeField] private float _spawnTime;
        private List<BaseStats> _lifeEnemy = new List<BaseStats>();

        private void Start()
        {
            StartCoroutine(SpawnEnemy());
        }

        private IEnumerator SpawnEnemy()
        {
            while (true)
            {
                if (_lifeEnemy.Count >= _spawnPositions.Count)
                    yield return null;

                foreach (SpawnPosition spawnPosition in _spawnPositions)
                {
                    if (spawnPosition.empty)
                    {
                        GameObject enemyObj = Instantiate(_allEnemy[UnityEngine.Random.Range(0, _allEnemy.Count)], spawnPosition.spawnPosition, Quaternion.identity);
                        spawnPosition.empty = false;
                        spawnPosition.baseStats = enemyObj.GetComponent<BaseStats>();
                        enemyObj.GetComponent<BaseStats>().Dead += EnemyDead;
                        _lifeEnemy.Add(enemyObj.GetComponent<BaseStats>());
                        break;
                    }
                }
                yield return new WaitForSeconds(_spawnTime);
            }
        }

        private void EnemyDead(BaseStats baseStats)
        {
            for (int i = 0; i < _lifeEnemy.Count; i++)
            {
                if (_lifeEnemy[i] == baseStats)
                {
                    baseStats.gameObject.SetActive(false);
                    Destroy(baseStats, 3f);
                    _lifeEnemy.RemoveAt(i);
                }
            }
            for (int i = 0; i < _spawnPositions.Count; i++)
            {
                if (_spawnPositions[i].baseStats == baseStats)
                {
                    _spawnPositions[i].baseStats = null;
                    _spawnPositions[i].empty = true;
                    return;
                }
            }
        }
    }



    [Serializable]
    public class SpawnPosition
    {
        public Vector2 spawnPosition;
        public bool empty;
        public BaseStats baseStats;
    }
}
