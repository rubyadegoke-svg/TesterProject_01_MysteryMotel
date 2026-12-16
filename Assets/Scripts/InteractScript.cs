using UnityEngine;
 
 public class InteractScript : MonoBehaviour
 {
     [Header("Interaction Settings")]
     public Transform player;
     public KeyCode interactKey = KeyCode.E;
     public float interactionDistance = 3f;
 
     private bool isCollected = false;
 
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