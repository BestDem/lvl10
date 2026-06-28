using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class InteractHint : MonoBehaviour
{
    [SerializeField] private string hint;
    [SerializeField][CanBeNull] private string hintInHand;

    public string Hint()
    {
        return hint;
    }

    public string HintInHand()
    {
        return hintInHand;
    }
}
