using System;
using UnityEngine;

public interface IPoolable
{
    public void Initialize();
    public void Disable();
}