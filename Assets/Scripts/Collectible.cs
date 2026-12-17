using UnityEngine;

public class Collectible : MonoBehaviour
{
         [Header("Interaction Settings")]
     public Transform player;
     public KeyCode interactKey = KeyCode.E;
     public float interactionDistance = 3f;

     public GameManager gm;
     public int EvidenceNum;
 
     public bool isCollected = false;
 
     private void Start()
     {

     }
 
     private void Update()
     {
         // Check for player interaction
         if (player != null)
         {
             float distance = Vector3.Distance(
                 player.position, transform.position);
 
             if (distance <= interactionDistance &&
                 Input.GetKeyDown(interactKey))
             {
                 gm.EvidenceCheck(EvidenceNum);
                 ItemCollect();
             }
         }
     }
 
     public void ItemCollect()
     {
        Debug.Log($"Collect: {this.name}");
        isCollected = true;

        Destroy(this.gameObject);
     }
}