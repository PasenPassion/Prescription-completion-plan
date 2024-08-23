using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TingZhen : MonoBehaviour
{
    private Animator animator;
    private AnimatorStateInfo info;
    //public static bool JieShu=false;
    public GameStart gameStart;
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= 1) // 判断动画播放结束normalizedTime的值为0~1，0为开始，1为结束。
        {
            //JieShu = true;
            gameStart.LoadSceneJieSuan();
            IsTingzhen.play = false;
        }
    }
}
