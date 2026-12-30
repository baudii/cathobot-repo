using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using System.Collections.Generic;

public class AIManager : MonoBehaviour, ILevelStartHandler
{
    public const string TAG = "AIManager";
    public Health target;
    public Action onEnemiesDie;

    public bool canFollowPlayer = false;

    [SerializeField, Tooltip("Direct children of this transform are enemies. Defaults to this object.")]
    Transform enemiesRoot;
    [SerializeField] bool debugDisableEnemies;

    Transform EnemiesRoot => enemiesRoot != null ? enemiesRoot : transform;
    public int EnemyCount => EnemiesRoot.childCount;

    void Awake()
    {
        foreach (Transform child in EnemiesRoot)
        {
            if (child.TryGetComponent(out EnemyAI enemy))
                enemy.aiManager = this;
        }
    }

    void Start()
    {
        if (debugDisableEnemies)
        {
            foreach (Transform child in EnemiesRoot)
                child.gameObject.SetActive(false);
        }
    }

    public static AIManager FindInScene(Scene scene, Transform enemiesRoot = null)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var manager in root.GetComponentsInChildren<AIManager>())
            {
                if (enemiesRoot == null || manager.EnemiesRoot == enemiesRoot)
                    return manager;
            }
        }

        return null;
    }

    public void OnLevelStarted()
    {
        canFollowPlayer = true;
    }

    public Transform FindPlayer()
    {
        var player = GameObject.FindWithTag(Player.PLAYERTAG);

        if (player != null)
            if (player.TryGetComponent(out target))
                return target.transform;
        
        return null;
    }

    public List<Health> GetClosestEnemies(int count)
    {
        return EnemiesRoot.Cast<Transform>()
            .Select(t => t.GetComponent<EnemyAI>())
            .OrderBy(ai => ai.GetRunningDistance())
            .Take(count)
            .Select(t => t.GetComponent<Health>())
            .ToList();
    }

    public void KillClosestEnemy(Vector2 pos)
    {
        Transform closest = null;



        if (closest != null)
            closest.GetComponent<Health>().Kill();
    }

    public void MakeInvulnirable(int count, float time)
    {
        int ind = 0;
        foreach(Transform t in EnemiesRoot)
        {
            if (ind > count)
                break;

            t.GetComponent<Health>().MakeInvulnirable(time);
            ind++;
        }
    }
}
