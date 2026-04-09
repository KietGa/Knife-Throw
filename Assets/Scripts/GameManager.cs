using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager GMInstance { get; private set; }

    [Header("Prefabs")]
    public Block blockPrefab;
    public Circle circlePrefab;

    [Header("SpawnPoint")]
    [SerializeField] private Vector2 blockSpawnPos;
    [SerializeField] private Vector2 circleSpawnPos;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI highText;
    [SerializeField] private TextMeshProUGUI numberText;

    [Header("Data")]
    public Block currentBlock;
    public bool isDelay;
    public bool isFirst;
    public int stage;
    public int high;
    public bool isEnd;
    public float circleSpeed;
    public float circleSize;
    public int circleHealth;
    public float circleSwitchRate;
    public float circleSwitchSideTime;
    private float time;
    private int number;

    private void Awake()
    {
        GMInstance = this;
    }

    private void Start()
    {
        high = PlayerPrefs.GetInt("high");
        highText.text = "High: " + high;
        isFirst = true;
        UpdateStage();
        SpawnCircle();
        SpawnBlock();
    }

    private void Update()
    {
        if (isEnd)
        {
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.LeftShift))
            {
                SceneManager.LoadScene("Game");
            }
        }
        else
        {
            if (time > 1f && isDelay)
            {
                time = 0;
                isDelay = false;
                currentBlock = Instantiate(blockPrefab, blockSpawnPos, Quaternion.identity);
            }
            else if (isDelay)
            {
                time += Time.deltaTime;
            }

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) && !isDelay)
            {
                if (isFirst)
                {
                    isFirst = false;
                    titleText.gameObject.SetActive(false);
                }

                currentBlock.Trigger();
                isDelay = true;
            }
        }
    }

    public void ReduceNumber()
    {
        number--;
        numberText.text = "x" + number;
    }

    public void SpawnCircle()
    {
        Circle circle = Instantiate(circlePrefab, circleSpawnPos, Quaternion.identity);
        circle.Init(circleSpeed, circleHealth, circleSize, circleSwitchSideTime, circleSwitchRate);

        circleSize += 0.025f;
        circleHealth += 1;
        circleSpeed *= 1.1f;
        circleSwitchSideTime *= 0.95f;
        circleSwitchRate += 0.05f;
        number = circleHealth - 1;
        numberText.text = "x" + number;
    }

    public void SpawnBlock()
    {
        currentBlock = Instantiate(blockPrefab, blockSpawnPos, Quaternion.identity);
    }

    public void NextLevel()
    {
        StartCoroutine(NextLevelDelay());
    }

    private IEnumerator NextLevelDelay()
    {
        isEnd = true;
        yield return new WaitForSeconds(2f);
        UpdateStage();
        isEnd = false;
        time = 1;
        SpawnCircle();
    }

    private void UpdateStage()
    {
        stage++;
        stageText.text = "Stage " + stage;

        if (stage > high)
        {
            high = stage;
            PlayerPrefs.SetInt("high", stage);
        }
    }

    public void LoseGame()
    {
        isEnd = true;
        titleText.text = "YOU LOSE! RM or Shift to Restart!";
        titleText.gameObject.SetActive(true);
    }
}
