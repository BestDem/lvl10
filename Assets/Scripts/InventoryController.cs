using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    [SerializeField] private float InteractDistance;
    [SerializeField] private GameObject Head;
    [SerializeField] private Transform Hand;
    [SerializeField] private GameObject activeHand;
    [SerializeField] private GameObject Hint;
    [SerializeField] private Text textHint;
    private bool bHoldProp = false;
    private bool isInteract = false;
    private string currentHint;

    private RaycastHit forwardHit;
    private GameObject targetInteract;
    private GameObject currentProp;

    private void Update()
    {
        CastForwardRay();
        HoldProp();
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }

        if (Input.GetMouseButtonDown(1)) {
            DropProp();
        }

        if (Input.GetMouseButtonDown(0))
        {
            UseProp();
        }
    }
    private void CastForwardRay()
    {
        Vector3 from = Head.transform.position;
        Vector3 to = Head.transform.TransformDirection(Vector3.forward);

        int layerMask = (1 << 6) | (1 << 4);

        Physics.Raycast(from, to, out forwardHit, InteractDistance, layerMask);
        if (forwardHit.transform)
        {
            GameObject target = forwardHit.transform.gameObject;
            if (target.TryGetComponent(out IUsableObject usableObject) || target.tag.Equals("Prop"))
            {
                activeHand.SetActive(true);
                targetInteract = target;
                isInteract = true;
            } else
            {
                isInteract = false;
            }
            if(target.TryGetComponent(out InteractHint interact))
            {
                Hint.SetActive(true);
                textHint.text = interact.Hint();
            }
        } else
        {
            if(!bHoldProp)
                Hint.SetActive(false);
            else
                textHint.text = currentHint;
            activeHand.SetActive(false);
            isInteract = false;
        }
    }

    public RaycastHit CastForwardRayDynamic(float Distance)
    {
        RaycastHit outHit;
        int layerMask = 1 << 3;

        Vector3 from = Head.transform.position;
        Vector3 to = Head.transform.TransformDirection(Vector3.forward);

        Physics.Raycast(from, to, out outHit, Distance, layerMask);

        return outHit;
    }

    public float GetInteractDistance()
    {
        return InteractDistance;
    }

    private void Interact()
    {
        if (isInteract)
        {
            if (targetInteract.tag.Equals("Prop"))
            {
                if (!bHoldProp)
                {
                    TakeProp(targetInteract);
                }
            } else
            {
                targetInteract.TryGetComponent(out IUsableObject component);
                if(component.canUse() == true)
                    component.OnInteract();
            }
        }
    }

    public void TakeProp(GameObject prop)
    {
        InteractHint interactHint = prop.GetComponent<InteractHint>();
        Hint.SetActive(true);
        currentHint = interactHint.HintInHand();
        textHint.text = currentHint;
        currentProp = prop;
        Collider collider = currentProp.GetComponent<Collider>();
        collider.enabled = false;
        Rigidbody rigidbody = currentProp.GetComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        //currentProp.layer = 8;

        bHoldProp = true;
    }

    private void HoldProp()
    {
        if (bHoldProp)
        {
            currentProp.transform.position = Vector3.Lerp(currentProp.transform.position, Hand.transform.position, 20f * Time.deltaTime);
            currentProp.transform.rotation = Hand.rotation;
        }
    }

    private void UseProp()
    {
        if (!bHoldProp)
            return;
        
        if (currentProp.TryGetComponent(out IPropObject propObject))
        {
            bHoldProp = false;
            Hint.SetActive(false);
            propObject.Use();
            Destroy(currentProp);
        }
    }

    public void DropProp()
    {
        if (bHoldProp)
        {
            Hint.SetActive(false);
            bHoldProp = false;
            Collider collider = currentProp.GetComponent<Collider>();
            collider.enabled = true;
            Rigidbody rigidbody = currentProp.GetComponent<Rigidbody>();
            rigidbody.isKinematic = false;

            //if (currentProp.TryGetComponent(out IPropObject propObject))
            //{
            //    propObject.Drop();
            //}

            currentProp = null;
        }
    }

    public string CurrentObjectInHand()
    {
        if (bHoldProp)
        {
            currentProp.TryGetComponent(out NameItem nameIt);
            return nameIt.NameIteM();
        }
        else
            return null;
    }
}
