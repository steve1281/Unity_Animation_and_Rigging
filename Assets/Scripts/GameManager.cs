using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Coin Data")]
    [Tooltip("Spawn Points for the Coin")]
    [SerializeField] private List<Transform> coinTransformList;
    [Tooltip("Current Coin Location")]
    private GameObject currentCoin;
    [SerializeField] private GameObject coinPrefab;


    [Header("Tracking Target")]
    [SerializeField] private Transform armTarget;


    public static GameManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        SpawnRandomCoin();
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void SpawnRandomCoin()
    {
        int randomCoinTransform = Random.Range(0, coinTransformList.Count);
        Transform selectedCoin = coinTransformList[randomCoinTransform];

        currentCoin = Instantiate(coinPrefab, selectedCoin.position, selectedCoin.rotation);
        currentCoin.tag = "Coin";

        armTarget.position = currentCoin.transform.position;
    }
    public Transform GetCoinTransform()
    {
        return currentCoin.transform;
    }
}
