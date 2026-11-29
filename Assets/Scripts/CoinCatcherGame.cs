using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CoinCatcherGame : MonoBehaviour
{
    public int coinsToWin = 8;
    public int allowedMisses = 3;
    public float spawnInterval = 1.2f;
    public float roundLength = 30f;
    public Text scoreText;
    public Text missesText;
    public Text timerText;
    public Text resultText;
    public GameObject resultPanel;
    public Transform catcher;
    public Sprite coinSprite;

    int caught;
    int missed;
    float elapsed;
    float spawnTimer;
    bool finished;
    float leftEdge = -5.8f;
    float rightEdge = 5.8f;

    void Start() { UpdateLabels(); }

    void Update()
    {
        if (finished) { if (Input.GetKeyDown(KeyCode.R)) Restart(); return; }
        elapsed += Time.deltaTime;
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval) { spawnTimer = 0f; SpawnCoin(); }
        if (catcher)
        {
            float direction = 0f;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) direction -= 1f;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) direction += 1f;
            Vector3 p = catcher.position;
            p.x = Mathf.Clamp(p.x + direction * 9f * Time.deltaTime, leftEdge, rightEdge);
            catcher.position = p;
        }
        if (elapsed >= roundLength) EndRound(caught >= coinsToWin);
        UpdateLabels();
    }

    void SpawnCoin()
    {
        GameObject coin = new GameObject("Coin");
        coin.transform.position = new Vector3(Random.Range(-6.6f, 6.6f), 5.15f, 0f);
        coin.transform.localScale = new Vector3(.78f, .78f, 1f);
        coin.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-15f, 15f));
        var sr = coin.AddComponent<SpriteRenderer>();
        sr.sprite = coinSprite;
        sr.color = Color.white;
        sr.sortingOrder = 2;
        var collider = coin.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        var body = coin.AddComponent<Rigidbody2D>();
        body.gravityScale = 1.15f;
        body.linearDamping = .12f;
        body.angularVelocity = Random.Range(-35f, 35f);
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var fallingCoin = coin.AddComponent<FallingCoin>();
        fallingCoin.game = this;
    }

    public void CatchCoin(GameObject coin)
    {
        if (finished) return;
        caught++;
        Destroy(coin);
        if (caught >= coinsToWin) EndRound(true);
        UpdateLabels();
    }

    public void MissCoin(GameObject coin)
    {
        if (finished) return;
        missed++;
        Destroy(coin);
        if (missed >= allowedMisses) EndRound(false);
        UpdateLabels();
    }

    void EndRound(bool won)
    {
        if (finished) return;
        finished = true;
        resultPanel.SetActive(true);
        resultText.text = won ? "YOU WIN!" : "TRY AGAIN!";
    }

    void UpdateLabels()
    {
        if (scoreText) scoreText.text = "Coins: " + caught + " / " + coinsToWin;
        if (missesText) missesText.text = "Missed: " + missed + " / " + allowedMisses;
        if (timerText) timerText.text = "Time: " + Mathf.Max(0, Mathf.CeilToInt(roundLength - elapsed));
    }

    public void Restart() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}

public class FallingCoin : MonoBehaviour
{
    [HideInInspector] public CoinCatcherGame game;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Catcher") game.CatchCoin(gameObject);
        else if (other.gameObject.name == "Miss Zone") game.MissCoin(gameObject);
    }
}
