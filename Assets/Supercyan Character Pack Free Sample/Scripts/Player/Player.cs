using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Supercyan.FreeSample;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem.HID;


// This class will handle all player actions like drop, throw, place/pickup. 
// This class is serializable to preserve the object when a script is reloaded during runtime.
[System.Serializable]
public class Player 
{
    GameObject player;              // player's gameobject for this reference
    Transform playerHand;           // player's hand for this reference
    Animator animator;              // player's animator for this reference 
    public float throwForce;               // player's throw force
    float pickupRange;              // player's pickup range
    float placeDownRange;           // player's place down range
    bool isWorking;                 // boolean to signify if player is working or wrapping
    GameObject workingToy = null;   // toy object the player is currently working on
    private bool isFrozen = false;
    public bool IsFrozen => isFrozen;

    public Player(GameObject player, Transform playerHand) 
    {
        this.player = player;   
        this.playerHand = playerHand;
        this.throwForce = 1f;
        this.pickupRange = 0.5f;
        this.placeDownRange = 0.5f;
        this.animator = player.GetComponent<Animator>();
        this.isWorking = false;
    }

    // customize throwforce for a character
    public void SetThrowFroce(float throwforce)
    {
        this.throwForce = throwforce;
    }

    // customize pickup range for a character
    public void SetPickupRange(float pickupRange)
    {
        this.pickupRange = pickupRange;
    }

    // customize place down range for a character
    public void setPlaceDownRange(float placeDownRange)
    {
        this.placeDownRange = placeDownRange; 
    }

    public bool IsWorking()
    {
        return isWorking;
    }

    public void SetIsWorking(bool isWorking)
    {
        this.isWorking = isWorking;
    }

    public void ThrowObject(PlayerBoxUI playerBoxUI)
    {
        if (playerHand.childCount > 0)
        {
            Transform transform = player.transform;
            Transform toyInHand = playerHand.GetChild(0);
            Vector3 direction = transform.forward * throwForce;
            Vector3 upDirection = Vector3.up * throwForce * 1.2f;
            Vector3 force = direction + upDirection;
            toyInHand.SetParent(null);

            Rigidbody rb = toyInHand.GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.None;
            rb.useGravity = true;
            Vector3 torqueDirection = transform.forward + transform.right;
            rb.AddTorque(torqueDirection.normalized * 50f, ForceMode.Impulse);
            rb.AddForce(force, ForceMode.Impulse);

            if (playerBoxUI.PlayerIsHoldingToy()) playerBoxUI.SetText("");
        }
    }


    public GameObject GetWorkingToy()
    {
        return workingToy;
    }

    public void TryPickupToy(PlayerBoxUI boxUI)
    {
        Collider[] hitColliders = Physics.OverlapSphere(player.transform.position, pickupRange);
        GameObject closestObject = null;
        float closestDistance = Mathf.Infinity;

        // First, check for toys on tables
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Table") || hitCollider.CompareTag("Spawner") || hitCollider.CompareTag("WrapTable") || hitCollider.CompareTag("PaintTable"))
            {
                // Check for toys that are children of the table
                foreach (Transform child in hitCollider.transform)
                {
                    if (child.CompareTag("Toy") || child.CompareTag("Finished") || child.CompareTag("Wrap") || child.CompareTag("Paint"))
                    {
                        float distance = Vector3.Distance(player.transform.position, child.position);
                        if (distance < closestDistance)
                        {
                            closestDistance = distance;
                            closestObject = child.gameObject;
                        }
                    }
                }
            }
        }
        // If no toys found on tables, check for toys on the floor
        if (closestObject == null)
        {
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Toy") || hitCollider.CompareTag("Wrap") || hitCollider.CompareTag("Finished") || hitCollider.CompareTag("Paint"))
                {
                    float distance = Vector3.Distance(player.transform.position, hitCollider.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestObject = hitCollider.gameObject;
                    }
                }
            }
        }

        if (closestObject != null)
        {
            Toy toy = closestObject.GetComponent<Toy>();
            
            boxUI.SetText("Holding " + Toy.GetToyName(closestObject, toy.toyType));
            PickupToy(closestObject);
        }
    }
   void PickupToy(GameObject objectToPickup)
    {

        animator.SetTrigger("Pickup");
        objectToPickup.transform.SetParent(playerHand);
        objectToPickup.transform.position = playerHand.position;
    }

    public void PlaceOnTable(PlayerBoxUI boxUI)
    {
        RaycastHit hit;
        
        // Check if the player is looking at a valid table

        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            // Layer 7 means can only be placed on tables
            Transform lookObject = hit.collider.transform;
            if (lookObject.gameObject.layer != 7 || lookObject.childCount != 1) return;
            Transform toyTransform = playerHand.GetChild(0);
            if (lookObject.CompareTag("Submit") && !toyTransform.CompareTag("Finished")) return; //Maybe show a message saying toy is not finished or wrapped

            // Set the position of the spawned toy to the center of the table
            Vector3 tablePosition = hit.collider.bounds.center;

            toyTransform.position = tablePosition + new Vector3(0, 0.35f, 0); // Slightly above the table
            toyTransform.rotation = Quaternion.identity;
            toyTransform.SetParent(hit.collider.transform); // Parent to the table
            if (lookObject.CompareTag("Submit")) lookObject.GetComponent<SubmittingTable>().SubmitToy();

            if (boxUI.PlayerIsHoldingToy()) boxUI.SetText("");
        }
    }

    public void DropToy(PlayerBoxUI boxUI)
    {
        GameObject toy = playerHand.GetChild(0).gameObject;
        if (toy != null)
        {
            toy.transform.SetParent(null);

            if (boxUI.PlayerIsHoldingToy()) boxUI.SetText("");
        }
    }

    public void TryToWrapItem()
    {
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            if (hit.collider.CompareTag("WrapTable"))
            {
                // Iterate over the children of the table to find the toy
                GameObject table = hit.collider.gameObject;
                foreach (Transform child in hit.collider.transform)
                {
                    if (child.CompareTag("Wrap"))
                    {
                        table.GetComponent<WrappingTableController>().isWrapping = true; // Changing if table is being working on to true
                        isWorking = true; // Signifies player is working on something
                        workingToy = child.gameObject; // the toy that the player is currently working on or wrapping
                    }
                }
            }
        }
    }

    public void WrapToy()
    {
        GameObject table = workingToy.transform.parent.gameObject;
        WrappingTableController tableController = table.GetComponent<WrappingTableController>();

        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            bool isDone = tableController.WrapToy(workingToy);
            if (isDone)
            {
                Debug.Log("Done wrapping toy");
                StopWrapping();
            }
        }
        else
        {
            Debug.Log("not in range");
            StopWrapping();
        }
    }

    public void StopWrapping()
    {
        if (workingToy != null)
        {
            GameObject table = workingToy.transform.parent.gameObject;
            WrappingTableController tableController = table.GetComponent<WrappingTableController>();
            workingToy = null;
            tableController.stopWrapping();
        }
        isWorking = false;
    }
//
    public void TryPaintItem()
    {
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            if (hit.collider.CompareTag("PaintTable"))
            {
                GameObject table = hit.collider.gameObject;
                // Iterate over the children of the table to find the toy
                foreach (Transform child in table.transform)
                {
                    if (child.CompareTag("Paint"))
                    {
                        table.GetComponent<PaintingTableController>().isWorking = true; // Changing if table is being working on to true
                        isWorking = true; // Signifies player is working on something
                        workingToy = child.gameObject; // the toy that the player is currently working on or wrapping
                    }
                }
            }
        }
      
    }

    public void PaintToy()
    {
        GameObject table = workingToy.transform.parent.gameObject;
        PaintingTableController tableController = table.GetComponent<PaintingTableController>();
     
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            bool isDone = tableController.WorkOnToy(workingToy);
           if (isDone)
            {
                Debug.Log("Done painting on toy");
                StopPainting();
            }
        }
        else
        {
            Debug.Log("not in range");
            StopPainting();
        }
    }
    
    public void StopPainting()
    {
        if (workingToy != null)
        {
            GameObject table = workingToy.transform.parent.gameObject;
            PaintingTableController tableController = table.GetComponent<PaintingTableController>();
            workingToy = null;
            tableController.StopWork();
        }
        isWorking = false;
    }
//
    public void TryWorkOnItem()
    {
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            if (hit.collider.CompareTag("Table"))
            {
                GameObject table = hit.collider.gameObject;
                WorkingTableController script = table.GetComponent<WorkingTableController>();
                if (script == null) return;
                // Iterate over the children of the table to find the toy
                foreach (Transform child in table.transform)
                {
                    if (child.CompareTag("Toy"))
                    {
                        script.isWorking = true; // Changing if table is being working on to true
                        isWorking = true; // Signifies player is working on something
                        workingToy = child.gameObject; // the toy that the player is currently working on or wrapping
                    }
                }
            }
        }
      
    }

    public void WorkOnToy()
    {
        GameObject table = workingToy.transform.parent.gameObject;
        WorkingTableController tableController = table.GetComponent<WorkingTableController>();
     
        RaycastHit hit;
        if (Physics.Raycast(player.transform.position, player.transform.forward, out hit, placeDownRange))
        {
            bool isDone = tableController.WorkOnToy(workingToy);
           if (isDone)
            {
                Debug.Log("Done working on toy");
                StopWorking();
            }
        }
        else
        {
            Debug.Log("not in range");
            StopWorking();
        }
    }
    public void StopWorking()
    {
        if (workingToy != null)
        {
            GameObject table = workingToy.transform.parent.gameObject;
            WorkingTableController tableController = table.GetComponent<WorkingTableController>();
            workingToy = null;
            tableController.StopWork();
        }
        isWorking = false;
    }
    public IEnumerator Freeze(float duration)
    {
        isFrozen = true;
        Debug.Log("Player frozen for " + duration + " seconds");

        yield return new WaitForSeconds(duration);

        isFrozen = false;
        Debug.Log("Player unfrozen");
    }

    public IEnumerator SlowEffect(float percent, float duration)
    {
        SimpleSampleCharacterControl script = player.GetComponent<SimpleSampleCharacterControl>();
        float originalSpeed = script.m_moveSpeed;
        script.m_moveSpeed = percent * originalSpeed;
        Debug.Log("snow effect applied");
        yield return new WaitForSeconds(duration);
        script.m_moveSpeed = originalSpeed;
        Debug.Log("snow effect ended");
    }

}