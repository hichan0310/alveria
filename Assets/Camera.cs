using System;
using UnityEngine;

public class MainCamera:MonoBehaviour
{
    public static MainCamera instance;

    private void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
}
