using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    Animator animator;
    private GameObject[] Obstacles;
    private GameObject[] ObjToPush;

    public float moveSpeed = 5f;
    private Vector2 lastDirection = Vector2.zero;
    private bool isMoving = false;
    private Vector3 targetPosition;
    private Vector3 originalScale;
    private GameController gameController;

    [Header("Pig Oink")]
    [SerializeField] private AudioClip[] oinkClips;
    [SerializeField] private Vector2 oinkInterval = new Vector2(6f, 14f);
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.05f);
    [SerializeField] private bool oinkOnlyWhenIdle = true;
    private Coroutine oinkRoutine;
    [SerializeField] private PigParticles pigParticles;

    // Флаги для экранных кнопок
    private bool moveUp, moveDown, moveLeft, moveRight;

    void Start()
    {
        oinkRoutine = StartCoroutine(OinkLoop());
        animator = GetComponent<Animator>();
        Obstacles = GameObject.FindGameObjectsWithTag("Obstacles");
        ObjToPush = GameObject.FindGameObjectsWithTag("ObjToPush");
        targetPosition = transform.position;
        originalScale = transform.localScale;
        gameController = FindObjectOfType<GameController>();
    }

    private IEnumerator OinkLoop()
    {
        yield return null;

        while (true)
        {
            float delay = Random.Range(oinkInterval.x, oinkInterval.y);
            yield return new WaitForSeconds(delay);

            if (gameController != null && gameController.isGameOver) 
                continue;

            if (oinkOnlyWhenIdle && isMoving) 
                continue;

            if (oinkClips != null && oinkClips.Length > 0)
            {
                var clip = oinkClips[Random.Range(0, oinkClips.Length)];
                float pit = Random.Range(pitchRange.x, pitchRange.y);
                AudioManager.Instance?.PlaySfxOneShot(clip, pit);
            }
        }
    }

    private void OnDisable()
    {
        if (oinkRoutine != null) StopCoroutine(oinkRoutine);
    }

    void Update()
    {
        if (gameController != null && gameController.isGameOver)
        {
            animator.Play("player_idle");
            AudioManager.Instance?.StopFootsteps();
            pigParticles?.StopParticles();
            return;
        }

        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
                animator.Play("player_idle");
                AudioManager.Instance?.StopFootsteps();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.W) || moveUp)   { moveUp = false;   TryMove(Vector2.up); }
        else if (Input.GetKeyDown(KeyCode.S) || moveDown) { moveDown = false; TryMove(Vector2.down); }
        else if (Input.GetKeyDown(KeyCode.A) || moveLeft) { moveLeft = false; TryMove(Vector2.left); }
        else if (Input.GetKeyDown(KeyCode.D) || moveRight){ moveRight = false;TryMove(Vector2.right); }
    }

    private void TryMove(Vector2 direction)
    {
        if (Blocked(transform.position, direction))
        {
            animator.Play("player_idle");
            AudioManager.Instance?.StopFootsteps();
            pigParticles?.StopParticles();
            return;
        }

        // Выполняем ход
        Vector2 newpos = (Vector2)transform.position + direction;
        Collider2D hit = Physics2D.OverlapPoint(newpos);

        if (hit != null && hit.CompareTag("ObjToPush"))
        {
            Push pushed = hit.GetComponent<Push>();
            if (pushed == null) return;

            bool pushSuccess = pushed.Move(direction);
            if (!pushSuccess) return;
        }

        lastDirection = direction;
        UpdateDirection(direction.x);
        targetPosition = transform.position + (Vector3)direction;
        isMoving = true;
        animator.Play("player_run");
        AudioManager.Instance?.StartFootsteps();
        pigParticles?.StartParticles();
    }

    private void UpdateDirection(float x)
    {
        if (x > 0)      transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
        else if (x < 0) transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
    }

    public bool Blocked(Vector3 position, Vector2 direction)
    {
        Vector2 newpos = (Vector2)position + direction;
        Collider2D hit = Physics2D.OverlapPoint(newpos);

        if (hit != null && hit.CompareTag("Obstacles"))
            return true;

        foreach (var objToPush in ObjToPush)
        {
            if (objToPush != null && (Vector2)objToPush.transform.position == newpos)
            {
                Push objpush = objToPush.GetComponent<Push>();
                return !(objpush && objpush.Move(direction));
            }
        }
        return false;
    }

    // Методы для экранных кнопок
    public void OnMoveUpPress()    { moveUp = true; }
    public void OnMoveDownPress()  { moveDown = true; }
    public void OnMoveLeftPress()  { moveLeft = true; }
    public void OnMoveRightPress() { moveRight = true; }
}