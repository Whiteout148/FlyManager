using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Genderable : MonoBehaviour
{
    [SerializeField] private GenderState _state;

    public GenderState State => _state;

    public void Init(GenderState state)
    {
        _state = state;
    }
}
