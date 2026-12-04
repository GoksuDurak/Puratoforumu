using UnityEngine;

public class Door : MonoBehaviour
{
    public string nextSceneName;
    public string doorID;
    public bool isOpen = false;
    public bool isLocked = true;
    public ItemScriptableObject requiredKey;

    public DoorSaveData getSaveData()
    {
        return new DoorSaveData
        {
            doorID = doorID,
            isOpen = isOpen,
            isLocked = isLocked
        };
    }

    public void loadSaveData(DoorSaveData data)
    {
        isOpen = data.isOpen;
        isLocked = data.isLocked;

        Animator animator = GetComponent<Animator>();

        if (isOpen)
        {
            animator.Play("Door_Open", 0, 1f);
        }
        else
        {
            animator.Play("Door_Closed", 0, 0f);
        }
    }
}