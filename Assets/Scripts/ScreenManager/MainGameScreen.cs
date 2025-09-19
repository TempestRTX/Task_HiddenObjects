using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class MainGameScreen : GameScreenManager
{
    [Header("Gameplay Setup")]
    [SerializeField] private List<Sprite> clutterObjects;    // Pool of all sprites
    [SerializeField] private GameObject clutterParent;       // Parent for clutter
    [SerializeField] private GameObject clutterPrefab;       // Prefab with Image + Button/Collider

    [Header("UI References")]
    [SerializeField] private Transform uiListParent;         // Parent for "objects to find" list
    [SerializeField] private GameObject uiListItemPrefab;    // Prefab for UI text/image
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Game Config")]
    [SerializeField] private int numberOfTargets = 5;
    [SerializeField] private float gameDuration = 60f;       // Seconds

    private List<GameObject> spawnedObjects = new List<GameObject>();
    private List<Sprite> targetSprites = new List<Sprite>();
    private float timer;
    private int objectsFound = 0;

    protected override void InitManager()
    {
        base.InitManager();
        SetupClutter();
        PickTargets();
        PopulateUIList();
        StartTimer();
    }

    private void SetupClutter()
    {
        foreach (Transform child in clutterParent.transform)
        {
            Destroy(child.gameObject); // Clean old session
        }

        spawnedObjects.Clear();

        RectTransform parentRect = clutterParent.GetComponent<RectTransform>();

        foreach (var sprite in clutterObjects)
        {
            GameObject obj = Instantiate(clutterPrefab, clutterParent.transform);
            Image img = obj.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;

            RectTransform objRect = obj.GetComponent<RectTransform>();

            // Ensure no overlap
            bool positionFound = false;
            int attempts = 0;
            const int maxAttempts = 50; // safety net

            while (!positionFound && attempts < maxAttempts)
            {
                attempts++;

                float randomX = Random.Range(-parentRect.rect.width / 2f, parentRect.rect.width / 2f);
                float randomY = Random.Range(-parentRect.rect.height / 2f, parentRect.rect.height / 2f);
                objRect.localPosition = new Vector3(randomX, randomY, 0f);

                positionFound = true;

                foreach (var other in spawnedObjects)
                {
                    RectTransform otherRect = other.GetComponent<RectTransform>();

                    if (RectOverlaps(objRect, otherRect))
                    {
                        positionFound = false;
                        break;
                    }
                }
            }

            spawnedObjects.Add(obj);
        }
    }

    /// <summary>
    /// Checks if two RectTransforms overlap in local space.
    /// </summary>
    private bool RectOverlaps(RectTransform a, RectTransform b)
    {
        Vector3 aPos = a.localPosition;
        Vector3 bPos = b.localPosition;

        Vector2 aSize = a.rect.size;
        Vector2 bSize = b.rect.size;

        Rect rectA = new Rect(aPos.x - aSize.x / 2, aPos.y - aSize.y / 2, aSize.x, aSize.y);
        Rect rectB = new Rect(bPos.x - bSize.x / 2, bPos.y - bSize.y / 2, bSize.x, bSize.y);

        return rectA.Overlaps(rectB);
    }



    private void PickTargets()
    {
        targetSprites = clutterObjects.OrderBy(x => Random.value)
                                      .Take(numberOfTargets)
                                      .ToList();

        foreach (var obj in spawnedObjects)
        {
            var sprite = obj.GetComponent<Image>().sprite;
            obj.GetComponent<Image>().raycastTarget = true;
            if (targetSprites.Contains(sprite))
            {
                Button btn = obj.AddComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.AddListener(() => OnTargetClicked(obj, sprite));
                }
            }
        }
        gameManager.UpdateGameDTO(targetSprites);
    }

    private void PopulateUIList()
    {
        foreach (Transform child in uiListParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var sprite in targetSprites)
        {
            GameObject item = Instantiate(uiListItemPrefab, uiListParent);
            item.GetComponent<Image>().sprite = sprite;
        }
    }

    private void StartTimer()
    {
        timer = gameDuration;
        objectsFound = 0;
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = Mathf.Ceil(timer).ToString();

            if (timer <= 0)
            {
                EndGame(); 
            }
        }
    }

    private void OnTargetClicked(GameObject obj, Sprite sprite)
    {
        obj.GetComponent<Button>().interactable = false; // Disable further clicks
        obj.SetActive(false);
        objectsFound++;

       
        foreach (Transform child in uiListParent)
        {
            if (child.GetComponent<Image>().sprite == sprite)
            {
                gameManager.UpdateDTOstatus(sprite);
                child.GetComponent<CollectableObject>().MakeCollected();
            }
        }
        
        

        if (objectsFound >= targetSprites.Count)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
       gameManager.LoadGameScreen(GameManager.GameStates.GameWin);
    }

    public void RestartGame()
    {
        gameManager.LoadGameScreen(GameManager.GameStates.GameScreen);
    }
}
