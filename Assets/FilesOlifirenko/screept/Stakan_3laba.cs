using UnityEngine;
using System.Collections;

public class StakanController : MonoBehaviour
{
    public GameObject greenFirePrefab;
    public Transform fireSpawnPoint;
    public GameObject sedimentObject;

    public GameObject pipette1;
    public GameObject pipette2;

    private bool pipette1Visited = false;
    private bool pipette2Visited = false;
    private bool torchCanTrigger = false;
    private bool reactionStarted = false;

    private float timeSincePipettes = 0f;
    private bool timerStarted = false;

    private GameObject currentFireInstance;

    private void Update()
    {
        if (pipette1Visited && pipette2Visited && !timerStarted)
        {
            timerStarted = true;
            timeSincePipettes = 0f;
            Debug.Log("⏱️ Обе пипетки были в стакане. Запуск таймера на 10 секунд");
        }

        if (timerStarted && !torchCanTrigger)
        {
            timeSincePipettes += Time.deltaTime;

            if (timeSincePipettes >= 10f)
            {
                torchCanTrigger = true;
                Debug.Log("✅ Прошло 10 секунд — теперь можно запускать реакцию при входе горящей лучинки");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == pipette1)
        {
            pipette1Visited = true;
            Debug.Log("✅ Pipette1 вошла в стакан");
        }
        else if (other.gameObject == pipette2)
        {
            pipette2Visited = true;
            Debug.Log("✅ Pipette2 вошла в стакан");
        }
        else
        {
            TorchController torch = other.GetComponent<TorchController>();
            if (torch != null)
            {
                Debug.Log($"🔥 isBurning на объекте {torch.gameObject.name}: {torch.IsBurning}");

                if (torch.IsBurning)
                {
                    Debug.Log("🔥 Горящая лучинка вошла в стакан");

                    if (torchCanTrigger && !reactionStarted)
                    {
                        reactionStarted = true;
                        StartCoroutine(StartGreenFireRoutine());
                    }
                    else if (!torchCanTrigger)
                    {
                        Debug.Log("⚠️ Горящая лучинка вошла слишком рано (до 10 секунд)");
                    }
                }
                else
                {
                    Debug.Log("⚠️ Лучинка вошла в стакан, но она не горит");
                }
            }
        }
    }

    private IEnumerator StartGreenFireRoutine()
    {
        Debug.Log("⏳ Реакция начнётся через 2 секунды...");
        yield return new WaitForSeconds(2f);

        currentFireInstance = Instantiate(greenFirePrefab, fireSpawnPoint.position, Quaternion.identity, fireSpawnPoint);
        Debug.Log("🌿 Зелёный огонь появился");

        yield return new WaitForSeconds(2f);

        if (sedimentObject != null)
        {
            sedimentObject.transform.localScale *= 0.5f;
            Debug.Log("⬇️ Осадок уменьшен в 2 раза");
        }

        yield return new WaitForSeconds(3f);

        if (currentFireInstance != null)
        {
            Destroy(currentFireInstance);
            Debug.Log("🧯 Зелёный огонь исчез");
            currentFireInstance = null;
        }
    }
}




