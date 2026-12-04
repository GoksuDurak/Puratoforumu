using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Regeneration")]
    [SerializeField] private int healthRegenAmount = 6;
    [SerializeField] private int staminaRegenAmount = 6;
    [SerializeField] private float healthRegenInterval = 2f;
    [SerializeField] private float staminaRegenInterval = 2f;
    public static Player instance;
    public Transform groundCheck;
    public float groundCheckRadious = 0.2f;
    public LayerMask groundLayer;
    private Rigidbody2D rigidbody;
    private Collider2D playerCollider;
    private Vector2 moveInput;
    private SpriteRenderer spriteRenderer;
    private int playerHealth = 100;
    private int playerMaxHealth = 100;
    private int playerAttack = 20;
    private bool isAttacking = false;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private Vector2 attackSize = new Vector2(1.5f, 2f);
    [SerializeField] private float playerAttackCooldown = 0.5f;
    private float nextAttackTime = 0f;
    [SerializeField] private float invulnerabilityDuration = 2f;
    private float nextDamageTime = 0f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float flashInterval = 0.1f;
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private float knockbackUpwardForce = 1.5f;
    [SerializeField] private float knockbackDuration = 0.1f;
    private Vector3 respawnPosition;
    [SerializeField] private float respawnTime = 0.5f;
    private bool isKnockback = false;
    private Animator heartAnimator;
    private TMP_Text healthText;
    private Image heartImage;
    private Sprite normalHeartSprite;
    private Coroutine healingCoroutine;
    private int playerStamina = 100;
    private int playerMaxStamina = 100;
    private Animator staminaAnimator;
    private TMP_Text staminaText;
    private Image staminaImage;
    private Sprite normalStaminaSprite;
    private Coroutine staminaIncreasingCoroutine;
    private bool isPlayerMoveLocked = false;
    private bool marketAreaEntered = false;
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float jumpSpeed = 10f;
    // Get trai renderer here
    [SerializeField] private TrailRenderer trailRenderer;
    [SerializeField] private GameObject inventoryContainer;
    [SerializeField] private GameObject marketContainer;
    private bool canDash = true;
    private bool isDashing;
    private float dashPower = 24f;
    private float dashTime = 0.2f;
    private float dashCoolTime = 1f;
    public int playerCoin;
    public CoinManager coinManager;
    private Animator animator;
    private Chest nearbyChest;
    public ChestManager chestManager;
    private bool isDead = false;
    private float defaultGravityScale;
    private bool isDoorLocked;
    private Door nearbyDoor;
    private bool doorAreaEntered = false;

    void Awake()
    {
        instance = this;
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Find heart and heart text
        Transform heartContainer = GameObject.Find("HeartContainer").transform;
        Transform staminaContainer = GameObject.Find("StaminaContainer").transform;
        heartAnimator = heartContainer.Find("Heart").GetComponent<Animator>();
        staminaAnimator = staminaContainer.Find("Stamina").GetComponent<Animator>();
        healthText = heartContainer.Find("HealthText").GetComponent<TMP_Text>();
        staminaText = staminaContainer.Find("StaminaText").GetComponent<TMP_Text>();

        // Get heart image
        heartImage = heartAnimator.GetComponent<Image>();
        staminaImage = staminaAnimator.GetComponent<Image>();
        normalHeartSprite = heartImage.sprite;
        normalStaminaSprite = staminaImage.sprite;
        heartAnimator.SetBool("IsHealing", false);
        staminaAnimator.SetBool("IsStaminaIncreasing", false);
    }

    void Start() 
    {
        //Get rigidbody compenet on object
        defaultGravityScale = rigidbody.gravityScale;
        respawnPosition = transform.position;
        updateHealthText();
        playerCoin = coinManager.coinCount;
    }

    void Update()
    {
        if (isDead) return;

        updateHitFlash();
        
        if (isDashing) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            attack();
        }

        if (playerHealth > 0 && playerHealth < playerMaxHealth)
        {
            playerHealthIncrease();
        }

        if (playerStamina < playerMaxStamina)
        {
            playerStaminaIncrease();
        }

        if (marketAreaEntered && Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            // Open Market
            marketContainer.SetActive(true);
            isPlayerMoveLocked = true;
        }

        if (doorAreaEntered && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (nearbyDoor != null && !nearbyDoor.isOpen)
            {
                if (nearbyDoor.isLocked)
                {
                    ItemScriptableObject equippedItem = Inventory.instance.getEquippedItem();
                    if (equippedItem == null || equippedItem.itemID != nearbyDoor.doorID)
                    {
                        NotificationManager.instance.showLockedNotification(nearbyDoor.requiredKey, "This door is locked. You need a key... Finding it won't be easy!");
                    }
                }
                else
                {
                    openDoor(nearbyDoor);
                }
            }
        }

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (nearbyDoor != null && nearbyDoor.isOpen)
            {
                // Next level
                SceneManager.LoadScene(nearbyDoor.nextSceneName);
            }
        }
    }

    public void setPlayerMoveLocked(bool isPlayerMoveLocked)
    {
        this.isPlayerMoveLocked = isPlayerMoveLocked;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (isDashing || isKnockback || isDead) return;

        Vector2 platformVelocity = PlatformUtility.getPlatformVelocity(playerCollider);

        if (isAttacking || isPlayerMoveLocked)
        {
            rigidbody.linearVelocity = new Vector2(platformVelocity.x, rigidbody.linearVelocity.y);
            return;
        }

        rigidbody.linearVelocity = new Vector2(moveInput.x * moveSpeed + platformVelocity.x, rigidbody.linearVelocity.y);

        SetDirection();
        SetAnimation();
    }

    private IEnumerator knockback(Vector2 enemyPosition)
    {
        isKnockback = true;
        float direction = transform.position.x >= enemyPosition.x ? 1f : -1f;
        rigidbody.linearVelocity = new Vector2(direction * knockbackForce, knockbackUpwardForce);
        yield return new WaitForSeconds(knockbackDuration);
        isKnockback = false;
    }

    private void updateHitFlash()
    {
        if (!canTakeDamage())
        {
            spriteRenderer.enabled = Mathf.FloorToInt(Time.time / flashInterval) % 2 == 0;
        }
        else
        {
            spriteRenderer.enabled = true;
        }
    }

   private bool GetIsGrounded()
    {
        Vector2 origin = new Vector2(playerCollider.bounds.center.x, playerCollider.bounds.min.y + 0.05f);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.15f, LayerMask.GetMask("Ground", "Enemy"));

        return hit.collider != null && hit.fraction > 0f && hit.normal.y > 0.5f;
    }

    public float getMaxJumpHeight()
    {
        // Atışlardan geliyo max yükseklik
        float gravity = Mathf.Abs(Physics2D.gravity.y) * rigidbody.gravityScale;
        float jumpHeight = Mathf.Pow(jumpSpeed, 2) / (2 * gravity);
        return jumpHeight;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (isAttacking || isPlayerMoveLocked || isKnockback || isDead) return;
        // If space pressed
        if (context.performed && GetIsGrounded())
        {
            // Normal Jump
            // Upward force with jumpVelocity ForceMode2D.Impulse = tek seferlik ani itiş
            rigidbody.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        }
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        // moveInput x,y hakkındaki bilgileri tutar mesela D tuşuna bastığında: (1, 0) tutar
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (isAttacking || isPlayerMoveLocked || isKnockback || isDead) return;
        if (context.performed && playerStamina > 30 && canDash)
        {
            // Player dash here
            playerStamina -= 30;
            StartCoroutine(dash());
            playerStaminaIncrease();
        }
    }

    public void OnInventory(InputAction.CallbackContext context)
    {
        if (isDead) return;
        if (context.performed)
        {
            inventoryContainer.SetActive(!inventoryContainer.activeSelf);
            isPlayerMoveLocked = inventoryContainer.activeSelf;
            Time.timeScale = isPlayerMoveLocked ? 0f : 1f; // Bu kısım fiziği durdurur ?
        }
    }

    private void SetDirection()
    {
        // If player move right flip animaiton
        if (moveInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void SetAnimation()
    {
        if (isAttacking) return;

        if (GetIsGrounded())
        {
            if (moveInput.x == 0)
            {
                // If player on the ground and does not move play ıdle animation
                animator.Play("Player_Idle");
            } 
            else
            {
                // else run animation
                animator.Play("Player_Run");   
            }
        } 
        else
        {
            if (rigidbody.linearVelocityY > 2f)
            {
                // Player Jump
                animator.Play("Player_Jump_Start");
            }
            else if (rigidbody.linearVelocityY >= 0f)
            {
                // Player on the air
                animator.Play("Player_Jump");
            } 
            else
            {   
                // Player fall
                animator.Play("Player_Jump_End");
            }
        }
    }

    private void updateHealthText()
    {
        healthText.text = playerHealth.ToString();
    }

    private void updateStaminaText()
    {
        staminaText.text = playerStamina.ToString();
    }

    public void addHealth(int health)
    {
        playerHealth = Mathf.Min(playerHealth + health, playerMaxHealth);
        updateHealthText();
    }

    public void addStamina(int stamina)
    {
        playerStamina = Mathf.Min(playerStamina + stamina, playerMaxStamina);
        updateStaminaText();
    }

    private void playerHealthIncrease()
    {
        if (playerHealth < playerMaxHealth && healingCoroutine == null)
        {
            healingCoroutine = StartCoroutine(increaseHealthOverTime(healthRegenAmount));
        }
    }

    private void playerStaminaIncrease()
    {
        if (playerStamina < playerMaxStamina && staminaIncreasingCoroutine == null)
        {
            staminaIncreasingCoroutine = StartCoroutine(increaseStaminaOverTime(staminaRegenAmount));
        }
    }

    private IEnumerator increaseHealthOverTime(int amount)
    {
        heartAnimator.SetBool("IsHealing", true);

        while (playerHealth < playerMaxHealth)
        {
            yield return new WaitForSeconds(healthRegenInterval);
            playerHealth = Mathf.Min(playerHealth + amount, playerMaxHealth);
            updateHealthText();
        }

        heartAnimator.SetBool("IsHealing", false);
        healingCoroutine = null;
    }

    private IEnumerator increaseStaminaOverTime(int amount)
    {
        staminaAnimator.SetBool("IsStaminaIncreasing", true);

        while (playerStamina < playerMaxStamina)
        {
            yield return new WaitForSeconds(staminaRegenInterval);
            playerStamina = Mathf.Min(playerStamina + amount, playerMaxStamina);
            updateStaminaText();
        }

        staminaAnimator.SetBool("IsStaminaIncreasing", false);
        staminaIncreasingCoroutine = null;
    }

    private IEnumerator dash()
    {
        canDash = false;
        isDashing = true;
        // Gravity store
        float originalGravity = rigidbody.gravityScale;
        rigidbody.gravityScale = 0f;
        // Charchter flip animaiton
        rigidbody.linearVelocity = new Vector2((spriteRenderer.flipX ? -1f : 1f) * dashPower, 0f);
        // arka plandaki çizgiyi yayıyor
        trailRenderer.emitting = true;
        yield return new WaitForSeconds(dashTime);
        // return original value
        trailRenderer.emitting = false;
        rigidbody.gravityScale = originalGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashCoolTime);
        canDash = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeadZone"))
        {
            // If player fall deadzone then die
            die();
        }

        if (other.gameObject.CompareTag("Coin"))
        {
            // If object tag is coin
            Destroy(other.gameObject);
            coinManager.coinCount = collectCoin();
        }

        if (other.CompareTag("Chest"))
        {
            // If object tag is chest get chest object
            nearbyChest = other.GetComponent<Chest>();;
        }

        if (other.CompareTag("Market"))
        {
            // Market area entered
            marketAreaEntered = true;
        }

        if (other.CompareTag("Door"))
        {
            // If object tag is door get chest object
            nearbyDoor = other.GetComponent<Door>();
            doorAreaEntered = true;
        }

    }

    public PlayerSaveData getSaveData()
    {
        return new PlayerSaveData
        {
            position = transform.position,
            health = playerHealth,
            stamina = playerStamina,
            money = playerCoin,
            attack = playerAttack
        };
    }

    public void loadSaveData(PlayerSaveData data)
    {
        transform.position = data.position;
        rigidbody.linearVelocity = Vector2.zero;

        playerHealth = data.health;
        playerStamina = data.stamina;
        playerAttack = data.attack;

        playerCoin = data.money;
        coinManager.coinCount = data.money;

        updateHealthText();
        updateStaminaText();
    }

    private int collectCoin()
    {
        playerCoin += coinManager.coinValue;
        return playerCoin;
    }

    public void spendMoney(int amountToSpend)
    {
        playerCoin -= amountToSpend;
        coinManager.coinCount = playerCoin;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (nearbyChest != null && other.GetComponent<Chest>() == nearbyChest)
        {
            nearbyChest = null;
        }

        if (other.CompareTag("Market"))
        {
            // Market area exited
            marketAreaEntered = false;
        }

        if (other.CompareTag("Door"))
        {
            // If object tag is door get chest object
            nearbyDoor = null;
            doorAreaEntered = false;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (isDead) return;
        // If player pressed f open chest
        if (context.performed && nearbyChest != null)
        {
            chestManager.OpenChest(nearbyChest);
        }
    }

    public void getDamage(int damage, Vector2? enemyPosition = null)
    {
        if (isDead) return;
        if (!canTakeDamage()) return;

        if (playerHealth - damage <= 0)
        {
            // Player die here
            die();
            return;
        }
        
        playerHealth -= damage;
        updateHealthText();
        startInvulnerability();

        if (enemyPosition.HasValue)
        {
            StartCoroutine(knockback(enemyPosition.Value));
        }
    }

    public int getAttack()
    {
        return playerAttack;
    }

    public void setAttack(int playerAttack)
    {
        this.playerAttack = playerAttack;
    }

    private void attack()
    {
        if (isKnockback || isPlayerMoveLocked || !canAttack() || isAttacking || isDead) return;
        isAttacking = true;
        animator.Play("Player_Attack", 0, 0f);
        startAttackCooldown();
    }
    
    public void dealAttackDamage()
    {
        if (!isAttacking || isDead) return;

        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector2 origin = playerCollider.bounds.center;
        RaycastHit2D hit = Physics2D.BoxCast(origin, attackSize, 0f, direction, attackRange, enemyLayer);

        if (hit.collider != null)
        {
            Enemy enemy = hit.collider.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.takeDamage(playerAttack);
            }
        }
    }

    public void finishAttack()
    {
        isAttacking = false;
    }

    private bool canAttack()
    {
        return Time.time >= nextAttackTime;
    }

    private void startAttackCooldown()
    {
        nextAttackTime = Time.time + playerAttackCooldown;
    }

    private bool canTakeDamage()
    {
        return Time.time >= nextDamageTime;
    }

    private void startInvulnerability()
    {
        nextDamageTime = Time.time + invulnerabilityDuration;
    }

    private void die()
    {
        if (isDead) return;

        isDead = true;
        playerHealth = 0;

        StopAllCoroutines();
        healingCoroutine = null;
        staminaIncreasingCoroutine = null;
        heartAnimator.SetBool("IsHealing", false);
        staminaAnimator.SetBool("IsStaminaIncreasing", false);
        trailRenderer.emitting = false;
        isKnockback = false;
        isDashing = false;
        isAttacking = false;
        spriteRenderer.enabled = true;
        rigidbody.linearVelocity = Vector2.zero;
        rigidbody.simulated = false;
        
        updateHealthText();
        StartCoroutine(respawn());
    }

    private IEnumerator respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        transform.position = respawnPosition;
        playerHealth = playerMaxHealth;
        playerStamina = playerMaxStamina;

        rigidbody.simulated = true;
        rigidbody.linearVelocity = Vector2.zero;
        rigidbody.gravityScale = defaultGravityScale;
        nearbyChest = null;
        nearbyDoor = null;
        doorAreaEntered = false;
        marketAreaEntered = false;
        isDead = false;
        isPlayerMoveLocked = false;
        isKnockback = false;
        isDashing = false;
        isAttacking = false;

        canDash = true;
        nextAttackTime = 0f;

        startInvulnerability();

        updateHealthText();
        updateStaminaText();
    }

    public void openDoor(Door door)
    {
        door.GetComponent<Animator>().SetTrigger("Open");
        door.isLocked = false;
        door.isOpen = true;
        NotificationManager.instance.showNotification("<color=#55FF55>Unlocked successfully!</color>");
    }

    public Door getNearbyDoor()
    {
        return nearbyDoor;
    }

    public Chest getNearbyChest()
    {
        return nearbyChest;
    }
}
 