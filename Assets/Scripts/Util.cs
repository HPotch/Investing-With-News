using System;
using UnityEngine;

public class Util : MonoBehaviour
{
    [Serializable]
    public class Animation
    {
        public AnimationCurve curve;
        public float time, multiplier;
    }
}