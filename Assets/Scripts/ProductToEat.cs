using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProductToEat : MonoBehaviour, IPropObject
{
    private EatController eatController;
    private void Start()
    {
        eatController = FindAnyObjectByType<EatController>();
    }
    public void Use()
    {
        eatController.ChangeEat(1);
    }
}
