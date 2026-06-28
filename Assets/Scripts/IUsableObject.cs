using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IUsableObject
{
    bool canUse();
    void OnInteract();
}
