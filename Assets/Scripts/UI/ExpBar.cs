using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class ExpBar : MonoBehaviour
{
    public static ExpBar instance { get; private set;}
    Slider slider;
    
    private void Awake() 
    {
        instance = this;
        slider = GetComponent<Slider>();
    }

    public void SetExp(float exp)
    {
        slider.value = exp;
    }

    public void ResetExp()
    {
        slider.maxValue = 100;
        slider.value = 0;
    }
}
