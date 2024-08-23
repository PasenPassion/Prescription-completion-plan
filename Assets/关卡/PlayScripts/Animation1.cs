using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Animation1 : MonoBehaviour
{
    public Vector3 end;
    // Start is called before the first frame update
    void Awake()
    {
        end = transform.localScale;
        transform.localScale = Vector3.zero;
        transform.DOScale(end, 0.5f).SetEase(Ease.OutBack);
    }

}
