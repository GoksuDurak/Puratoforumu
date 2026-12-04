using UnityEngine;
using System.Collections;

public class ChestManager : MonoBehaviour
{
    public static ChestManager instance;
    [SerializeField] private Animator chestAnimator;
    [SerializeField] private GameObject coinPrefab;
    public GameObject healthPotionPrefab;
    public GameObject staminaPotionPrefab;

    void Awake()
    {
        instance = this;
    }

    public void OpenChest(Chest chest)
    {
        if (chest == null || chest.isOpen) return;

        if (chest.isLocked)
        {
            if (chest.requiredKey != null)
            {
                SpriteRenderer keyRenderer = chest.requiredKey.itemPrefab.GetComponentInChildren<SpriteRenderer>();
                string color = ColorUtility.ToHtmlStringRGB(keyRenderer.color);
                string keyName = chest.requiredKey.itemName;
                NotificationManager.instance.showLockedNotification(chest.requiredKey, "You need the <color=#" + color + ">" + keyName + "</color> to open this chest!");
            }
            return;
        }

        Animator animator = chest.GetComponent<Animator>();

        if (animator != null)
        {
            chest.isOpen = true;
            animator.SetTrigger("Open");
            NotificationManager.instance.showNotification("<color=#55FF55>Unlocked successfully!</color>");
            StartCoroutine(FinishChestOpening(chest));
        }
    }

    private IEnumerator FinishChestOpening(Chest chest)
    {
        yield return new WaitForSeconds(0.5f);

        Vector3 dropPosition = chest.transform.position;

        if (chest.containedKey != null && chest.containedKey.itemPrefab != null)
        {
            SpawnLoot(dropPosition, chest.containedKey.itemPrefab, 1, 2);
        }

        Destroy(chest.gameObject);

        SpawnLoot(dropPosition, coinPrefab, 2, 5);
        SpawnLoot(dropPosition, healthPotionPrefab, 0, 3);
        SpawnLoot(dropPosition, staminaPotionPrefab, 0, 3);
    }

   
    private void SpawnLoot(Vector3 position, GameObject gameObjectPrefab, int spawnCountMin, int spawnCountMax)
    {
        // Sandıktan çıkacak coin sayısını rastgele belirle (2-5 arası)
        int objectCount = Random.Range(spawnCountMin, spawnCountMax);
        // Belirlenen coin sayısı kadar döngü çalıştır
        for (int i = 0; i < objectCount; i++)
        {
            // Her coin için rastgele yatay başlangıç konumu belirle
            float spawnX = gameObjectPrefab.CompareTag("Key") ? 0f : Random.Range(-0.5f, 0.5f);
            // GameObjecti sandığın biraz yukarısında ve rastgele X konumunda oluştur
            Vector3 spawnPosition = position + new Vector3(spawnX, 0.5f, 0f);
            // GameObject Prefab'ından yeni bir obje oluştur
            // Quaternion.identity = Rotasyon uygulama
            GameObject gameObject = Instantiate(gameObjectPrefab, spawnPosition, Quaternion.identity, SaveWorldSystem.instance.droppedItemsParent);
            // Oluşturulan gameObject'in Rigidbody2D bileşenini al
            Rigidbody2D rigidBody = gameObject.GetComponent<Rigidbody2D>();
            // GameObject'de Rigidbody2D varsa fizik kuvveti uygula
            if (rigidBody != null)
            {
                 // Sandıktan çıkan gameobject fiziksel olarak hareket edebilsin
                rigidBody.bodyType = RigidbodyType2D.Dynamic;
                // Sadece sandıktan çıkan coin'e yer çekimi uygula
                rigidBody.gravityScale = 1f;
                // Yatay fırlatma kuvvetini rastgele belirle
                // Negatif = Sol, pozitif = Sağ
                float x = gameObjectPrefab.CompareTag("Key") ? 0f : Random.Range(-5f, 5f);
                // Dikey fırlatma kuvvetini rastgele belirle
                // Pozitif = Yukarı
                float y = Random.Range(3f, 5f);
                // Coin'i rastgele belirlenen yöne fırlat
                // Impulse = Tek seferlik ani kuvvet uygula yukarı fırlat
                rigidBody.AddForce(new Vector2(x, y),ForceMode2D.Impulse);
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
