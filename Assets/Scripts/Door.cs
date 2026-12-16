using UnityEngine;
 
 public class Door : MonoBehaviour
 {
     [Header("Interaction Settings")]
     public Transform player;
     public KeyCode interactKey = KeyCode.E;
     public float interactionDistance = 3f;
 
     [Header("Door Settings")]
     public float openAngle = 90f;
     public Vector3 rotationAxis = Vector3.up;
     public float openSpeed = 90f;
     public float closeSpeed = 120f;
     public bool startsOpen = false;
 
     private bool isOpen;
     private Quaternion closedRotation;
     private Quaternion openRotation;
 
     private void Start()
     {
         closedRotation = transform.localRotation;
 
         openRotation = closedRotation *
             Quaternion.AngleAxis(openAngle, rotationAxis.normalized);
 
         isOpen = startsOpen;
 
         if (startsOpen)
             transform.localRotation = openRotation;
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
                 ToggleDoor();
             }
         }
 
         // Smoothly rotate the door
         Quaternion targetRotation = isOpen
             ? openRotation
             : closedRotation;
 
         float speed = isOpen ? openSpeed : closeSpeed;
 
         transform.localRotation = Quaternion.RotateTowards(
             transform.localRotation,
             targetRotation,
             speed * Time.deltaTime);
     }
 
     public void ToggleDoor()
     {
         isOpen = !isOpen;
     }
 
     public void OpenDoor()
     {
         isOpen = true;
     }
 
     public void CloseDoor()
     {
         isOpen = false;
     }
 }