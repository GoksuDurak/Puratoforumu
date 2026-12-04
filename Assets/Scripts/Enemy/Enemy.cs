using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public abstract class Enemy : MonoBehaviour
{
    private string enemyName;
    private int enemyHealth;
    private int enemyAttack;
    private float moveSpeed;
    private int direction;
    private float enemyCoolDownTime;
    private float nextAttackTime;
    [SerializeField] private float hitFlashDuration = 0.15f;
    [SerializeField] private RectTransform healthFill;
    private int enemyMaxHealth;
    private Coroutine hitFlashCoroutine;
    protected bool isDead = false;
    [SerializeField] private List<LootData> lootList = new List<LootData>();

    public string getEnemyName()
    {
        return enemyName;
    }

    public int getEnemyHealth()
    {
        return enemyHealth;
    }

    public int getEnemyAttack()
    {
        return enemyAttack;
    }

    public float getMoveSpeed()
    {
        return moveSpeed;
    }

    public int getDirection()
    {
        return direction;
    }
       
    public float getEnemyCoolDownTime()
    {
        return enemyCoolDownTime;
    }

    public void setEnemyName(string enemyName)
    {
        this.enemyName = enemyName;
    }

    public void setEnemyHealth(int enemyHealth)
    {
        this.enemyHealth = enemyHealth;
        enemyMaxHealth = enemyHealth;
        updateHealthBar();
    }

    private void updateHealthBar()
    {
        if (healthFill == null || enemyMaxHealth <= 0) return;

        float healthRatio = (float)enemyHealth / enemyMaxHealth;
        healthFill.localScale = new Vector3(Mathf.Clamp01(healthRatio), 1f, 1f);
    }

    public void setEnemyAttack(int enemyAttack)
    {
        this.enemyAttack = enemyAttack;
    }

    public void setMoveSpeed(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    public void setDirection(int direction)
    {
        this.direction = direction;
    }

    public void setEnemyCoolDownTime(float enemyCoolDownTime)
    {
        this.enemyCoolDownTime = enemyCoolDownTime;
    }

    public virtual void move()
    {
        applyMovement(getMoveSpeed() * getDirection());
    }

    protected void stopMovement()
    {
        applyMovement(0f);
    }

    protected void applyMovement(float horizontalSpeed)
    {
        Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
        Vector2 platformVelocity = PlatformUtility.getPlatformVelocity(GetComponent<Collider2D>());
        rigidbody2D.linearVelocity = new Vector2(horizontalSpeed + platformVelocity.x, rigidbody2D.linearVelocity.y);
    }

    public abstract void attack();

    public abstract void changeDirection();

    public virtual void takeDamage(int damage)
    {
        if (isDead) return;
        enemyHealth -= damage;
        updateHealthBar();

        if (enemyHealth <= 0)
        {
            enemyHealth = 0;
            die();
            return;
        }

        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }

        hitFlashCoroutine = StartCoroutine(hitFlash());
    }

    public virtual void die()
    {
        isDead = true;
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }
        GetComponent<SpriteRenderer>().color = Color.white;
    }

    protected bool canAttack()
    {
        // Time.time == unity time pass from start
        return Time.time >= nextAttackTime;
    }

    protected void startAttackCooldown()
    {
        // var olan zamana cooldown süresi ekliyoz bu bize next attack time veriyor
        nextAttackTime = Time.time + enemyCoolDownTime;
    }

    private IEnumerator hitFlash()
    {
        SpriteRenderer enemySpriteRenderer = GetComponent<SpriteRenderer>();
        enemySpriteRenderer.color = Color.red;
        yield return new WaitForSeconds(hitFlashDuration);
        enemySpriteRenderer.color = Color.white;
        hitFlashCoroutine = null;
    }

    private void dropLoot()
    {
        foreach (LootData loot in lootList)
        {
            if (loot.lootPrefab == null) continue;
            if (loot.dropChance <= 0f) continue;
            if (loot.dropChance < 100f && Random.value * 100f >= loot.dropChance) continue;

            int amount = Random.Range(loot.minAmount, loot.maxAmount + 1);

            for (int i = 0; i < amount; i++)
            {
                float spawnX = Random.Range(-0.5f, 0.5f);
                Vector3 spawnPosition = transform.position + new Vector3(spawnX, 0.5f, 0f);
                GameObject lootObject = Instantiate(loot.lootPrefab, spawnPosition, Quaternion.identity, SaveWorldSystem.instance.droppedItemsParent);
                Rigidbody2D rigidBody = lootObject.GetComponent<Rigidbody2D>();

                if (rigidBody != null)
                {
                    rigidBody.bodyType = RigidbodyType2D.Dynamic;
                    rigidBody.gravityScale = 1f;

                    float x = Random.Range(-5f, 5f);
                    float y = Random.Range(3f, 5f);

                    rigidBody.AddForce(new Vector2(x, y), ForceMode2D.Impulse);
                }
            }
        }
    }

    public void finishDeath()
    {
        dropLoot();
        Destroy(gameObject);
    }

    protected Vector2 getPlatformVelocity()
    {
        return PlatformUtility.getPlatformVelocity(GetComponent<Collider2D>());
    }

    public EnemySaveData getSaveData()
    {
        return new EnemySaveData
        {
            position = transform.position,
            health = enemyHealth,
            direction = direction,
            isDead = isDead,
            flipX = GetComponent<SpriteRenderer>().flipX,
            detachedFromParent = transform.parent == null,
            bodyType = GetComponent<Rigidbody2D>().bodyType
        };
    }

    public void loadSaveData(EnemySaveData data)
    {
        if (data.isDead)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        if (data.detachedFromParent)
        {
            transform.SetParent(null, true);
        }

        transform.position = data.position;

        enemyHealth = data.health;
        direction = data.direction;

        GetComponent<SpriteRenderer>().flipX = data.flipX;
        GetComponent<Rigidbody2D>().bodyType = data.bodyType;

        updateHealthBar();
    }

}
