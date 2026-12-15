using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    public Transform enemy;
    public GameObject dropItem;

    private bool hasDropped = false;

    public void DropItem()
    {
        if (hasDropped) return;

        hasDropped = true;

        dropItem.transform.position = enemy.position;
        dropItem.SetActive(true);
    }
}