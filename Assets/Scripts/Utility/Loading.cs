using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Loading : MonoBehaviour
{
    CanvasGroup cg;
    private void Awake() 
    {
        cg = GetComponent<CanvasGroup>();
    }

    private void Update() 
    {
        if(CorriodorFirstDungeonGenrator.instance.generating)
            Show();
        else
            Hide();
    }

    void Show()
    {
        cg.alpha = 1;
        cg.blocksRaycasts = true;
    }

     void Hide()
    {
        cg.alpha = 0;
        cg.blocksRaycasts = false;
    }
}
