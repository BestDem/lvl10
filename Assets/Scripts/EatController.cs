using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EatController : MonoBehaviour
{
    [SerializeField] private GameObject[] eatImage;
    private int currenteat = 2;

    public void ChangeEat(int count)
    {
        eatImage[currenteat].SetActive(count > 0);
        currenteat += count;
        eatImage[currenteat].SetActive(count > 0);
    }
}
