using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Object Pooling")]
    [SerializeField] private int alienPoolSize = 100;
    [SerializeField] private int defenderPoolSize = 20;
    [SerializeField] private bool useObjectPooling = true;

    private Queue<GameObject> alienPool = new Queue<GameObject>();
    private Queue<GameObject> defenderPool = new Queue<GameObject>();

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();
    }

    private void Start()
    {
        if (useObjectPooling)
        {
            InitializePools();
        }
    }

    private void InitializePools()
    {
        Debug.Log("SpawnManager: Object pools initialized");
    }

    public GameObject SpawnAlien(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject alien;

        if (useObjectPooling && alienPool.Count > 0)
        {
            alien = alienPool.Dequeue();
            alien.transform.position = position;
            alien.transform.rotation = rotation;
            alien.SetActive(true);
        }
        else
        {
            alien = Instantiate(prefab, position, rotation);
        }

        AlienController controller = alien.GetComponent<AlienController>();
        if (controller != null)
        {
            controller.OnAlienDeath += ReturnAlienToPool;
            gameManager.RegisterAlien(controller);
        }

        return alien;
    }

    public GameObject SpawnDefender(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        GameObject defender;

        if (useObjectPooling && defenderPool.Count > 0)
        {
            defender = defenderPool.Dequeue();
            defender.transform.position = position;
            defender.transform.rotation = rotation;
            defender.SetActive(true);
        }
        else
        {
            defender = Instantiate(prefab, position, rotation);
        }

        DefenderController controller = defender.GetComponent<DefenderController>();
        if (controller != null)
        {
            controller.OnDefenderDeath += ReturnDefenderToPool;
            gameManager.RegisterDefender(controller);
        }

        return defender;
    }

    private void ReturnAlienToPool(GameObject alien)
    {
        if (useObjectPooling && alien != null)
        {
            alien.SetActive(false);
            alienPool.Enqueue(alien);
        }
        else if (alien != null)
        {
            Destroy(alien);
        }
    }

    private void ReturnDefenderToPool(GameObject defender)
    {
        if (useObjectPooling && defender != null)
        {
            defender.SetActive(false);
            defenderPool.Enqueue(defender);
        }
        else if (defender != null)
        {
            Destroy(defender);
        }
    }

    public void PrewarmAlienPool(GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject alien = Instantiate(prefab);
            alien.SetActive(false);
            alienPool.Enqueue(alien);
        }
    }

    public void PrewarmDefenderPool(GameObject prefab, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject defender = Instantiate(prefab);
            defender.SetActive(false);
            defenderPool.Enqueue(defender);
        }
    }

    public int GetAlienPoolCount()
    {
        return alienPool.Count;
    }

    public int GetDefenderPoolCount()
    {
        return defenderPool.Count;
    }
}
