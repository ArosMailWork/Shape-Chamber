using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct EnemyWave
{
    public int ID;
    public float SpawnRate;
    public int Default;
    public int Bounce;
    public int Split;
    public int SplitBounce;
    public int Explode;
}

public class EnemySpawner : MonoBehaviour
{
    [ListDrawerSettings]
    public List<Enemy> EnemiesPool;
    public List<WaveSetup> WavesList;

    public bool allowSpawn = true;
    public int WaveNo;
    public int IncreaseWave = 2;
    public int currentWaveIndex;
    public int TotalWaveEnemies;
    public int EnemyRemainCount;
    public float viewRange = 10f;
    public float TimeBetweenWave = 10f;

    [CanBeNull] public SurviveTimer surviveTimer;
    [CanBeNull] public Animator difficultyNotif;
    [CanBeNull] public Animator BuffNotif;
    [CanBeNull] public TextMeshProUGUI BuffText;
    public EnemyWave currentWave;
    public List<Transform> currentWaveEnemies;
    //for calculate
    private Vector2 spawnPoint;
    private Vector2 playerPosition;
    private float randomAngle;
    private int randomEnemyIndex;
    public static EnemySpawner Instance;
    
    private int GetRandomEnemyIndex()
    {
        List<int> availableEnemyTypes = new List<int>();
        if (currentWave.Default > 0)
            availableEnemyTypes.Add(0);
        if (currentWave.Bounce > 0)
            availableEnemyTypes.Add(1);
        if (currentWave.Split > 0)
            availableEnemyTypes.Add(2);
        if (currentWave.SplitBounce > 0)
            availableEnemyTypes.Add(3);
        if (currentWave.Explode > 0)
            availableEnemyTypes.Add(4);
        
        //Debug.Log(currentWave.Default + ", " + currentWave.Bounce + 
        //          ", " + currentWave.Split + ", " + currentWave.SplitBounce + 
        //          ", " + currentWave.Explode);

        //Debug.Log("Avail: " + availableEnemyTypes.Count);
        if (availableEnemyTypes.Count == 0)
            return -1;
        
        return availableEnemyTypes[Random.Range(0, availableEnemyTypes.Count)];
    }

    private void Awake()
    {
        //if (Instance != null && Instance != this) Destroy(this); 
        //else 
            Instance = this; 
    }

    private void Start()
    {
        currentWaveIndex = 0;
        SetWaveByIndex(currentWaveIndex);
    }

    [Button]
    public void SetWaveByIndex(int waveIndex)
    {
        lockSpawnWave = false;
        WaveSetup wave = WavesList[waveIndex];
        SetWave(wave);
        
        if (WaveNo % IncreaseWave == 0) DifficultyIncrease();
        
        if(this != null || this.enabled) SpawnWave();
    }
    
    public void DifficultyIncrease()
    {
        if (currentWaveIndex < (WavesList.Count - 1))
        {
            currentWaveIndex += 1;
            difficultyNotif.SetTrigger("Pop");
        }
    }
    
    void SetWave(WaveSetup waveSetup = null)
    {
        if (waveSetup == null) waveSetup = WavesList[0];
        WaveNo += 1;
        Debug.Log("new Wave");
        
        currentWave.ID = waveSetup.ID;
        currentWave.SpawnRate = waveSetup.SpawnRate;
        
        currentWave.Default = Random.Range(waveSetup.Default.AmountMin, waveSetup.Default.AmountMax) ;
        currentWave.SplitBounce = Random.Range(waveSetup.SplitBounce.AmountMin, waveSetup.SplitBounce.AmountMax) ;
        currentWave.Bounce = Random.Range(waveSetup.Bounce.AmountMin, waveSetup.Bounce.AmountMax) ;
        currentWave.Split = Random.Range(waveSetup.Split.AmountMin, waveSetup.Split.AmountMax) ;
        currentWave.Explode = Random.Range(waveSetup.Explode.AmountMin, waveSetup.Explode.AmountMax) ;

        TotalWaveEnemies = currentWave.Default + currentWave.Split + 
                           currentWave.Bounce + currentWave.SplitBounce +
                           currentWave.Explode;
    }

    public void adjustEnemyCounter(Enemy enemy, float adjust)
    {
        bool MinusMode = false;
        if (adjust < 0) MinusMode = true;

        int value = Mathf.RoundToInt(Mathf.Abs(adjust));
        currentWaveEnemies.Add(enemy.transform);
        
        switch (enemy.type)
        {
            case EnemyType.Default:
                if (MinusMode && currentWave.Default - value < 0) break;
                if (MinusMode) currentWave.Default -= value;
                else currentWave.Default += value;
                break;
            case EnemyType.Split:
                if (MinusMode && currentWave.Split - value < 0) break;
                if (MinusMode) currentWave.Split -= value;
                else currentWave.Split += value;
                break;
            case EnemyType.Bounce:
                if (MinusMode && currentWave.Bounce - value < 0) break;
                if (MinusMode) currentWave.Bounce -= value;
                else currentWave.Bounce += value;
                break;
            case EnemyType.SplitBounce:
                if (MinusMode && currentWave.SplitBounce - value < 0) break;
                if (MinusMode) currentWave.SplitBounce -= value;
                else currentWave.SplitBounce += value;
                break;
            case EnemyType.Explode:
                if (MinusMode && currentWave.Explode - value < 0) break;
                if (MinusMode) currentWave.Explode -= value;
                else currentWave.Explode += value;
                break;
            default:
                break;
        }
    }
    public void CheckCurrentWave()
    {
        currentWaveEnemies.RemoveAll(enemy => enemy == null);
    }

    private bool lockSpawnWave;
    [Button]
    public async UniTaskVoid SpawnWave()
    {
        EnemyRemainCount = currentWave.Default + currentWave.Split + currentWave.SplitBounce + currentWave.Bounce + currentWave.Explode;
        randomEnemyIndex = GetRandomEnemyIndex();
            
        //Debug.Log(randomEnemyIndex + " / " + EnemyRemainCount);
        CheckCurrentWave();
        if (EnemyRemainCount <= 0)
        {
            lockSpawnWave = true;
            Debug.Log("No enemies to spawn. Wave End"); 
            await UniTask.Delay(TimeSpan.FromSeconds(TimeBetweenWave));
            if(lockSpawnWave) SetWaveByIndex(currentWaveIndex);
            return;
        }
        else
        {
            //Debug.Log("Spawn Type: " + randomEnemyIndex);
            SpawnEnemy(randomEnemyIndex, Vector3.zero);
            
            await UniTask.Delay(TimeSpan.FromSeconds(currentWave.SpawnRate));
            SpawnWave();
        }

    }
    private void SpawnEnemyType(int enemyIndex, Vector2 spawnPoint, Vector3 rotation)
    {
        if(!allowSpawn) return;
        
        Enemy enemy = EnemiesPool[enemyIndex];
        enemy.SpawnerSource = this;
        GameObject instantiatedEnemy = Instantiate(enemy.gameObject, spawnPoint, Quaternion.Euler(rotation), this.transform);
        Enemy inGameEnemy = instantiatedEnemy.GetComponent<Enemy>();
        adjustEnemyCounter(inGameEnemy, -1);
    }
    async UniTask SpawnEnemy(int enemyIndex, Vector3 rotation)
    {
        if(PlayerController.Instance != null)
            playerPosition = PlayerController.Instance.transform.position;
        else
            playerPosition = Vector2.zero;
        
        randomAngle = Random.Range(0, 360);
        spawnPoint = playerPosition + (Vector2)(Quaternion.Euler(0, 0, randomAngle) * Vector2.right) * viewRange;
        SpawnEnemyType(enemyIndex, spawnPoint, rotation);
        await UniTask.Delay(TimeSpan.FromSeconds(currentWave.SpawnRate));
    }

    public void FreezeAll()
    {
        CheckCurrentWave();
        Debug.Log("Freeze Enemy");
        foreach (var enemyTrans in currentWaveEnemies)
        {
            Enemy enemy = enemyTrans.GetComponent<Enemy>();
            enemy.FreezeEnemy();
        }
    }

    public void BuffShow(PlayerStates buff)
    {
        string BuffName = buff.ToString();
        if (buff == PlayerStates.HealRevert) BuffName = "Absorbtion"; 

        PlayerController.Instance.PlayNotifSFX();
        BuffText.text = BuffName;
        BuffNotif.SetTrigger("Pop");
    }

}
