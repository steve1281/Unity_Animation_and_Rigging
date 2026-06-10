using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.XR.Management;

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

    private Transform lastKnownCoin = null;


    [Header("Player options")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject vr_player;


    public static GameManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        if (CheckVR())
        {
            vr_player.SetActive(true);
            player.SetActive(false);
            vr_player.transform.Find("Camera Offset").Find("Main Camera").GetComponent<AudioListener>().enabled = true;
            Debug.Log("GameManager::Awake VR detected.");
        }
        else
        {
            vr_player.SetActive(false);
            player.SetActive(true);
            player.transform.Find("Camera Offset").Find("Main Camera").GetComponent<AudioListener>().enabled = true;
            Debug.Log("GameManager::Awake VR Not detected.");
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
        lastKnownCoin = currentCoin.transform;
    }
    public Transform GetCoinTransform()
    {
        return lastKnownCoin;
    }
    private bool CheckVR()
    {
        if (XRGeneralSettings.Instance == null
           || XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            return false;
        }
        return true;
    }
}
