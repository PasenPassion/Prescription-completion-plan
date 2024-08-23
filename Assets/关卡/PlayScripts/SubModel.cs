using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;



public class SubModel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{

    public SubModelType subModel;
    public int abscissa = 0;
    public int ordinate = 0;
    private GameStart m_GameStart;
    //private static Transform canvasTra;
    private Camera Camera = null;

    private Vector3 startPosition;
    private Transform startParent;
    public bool isChange = false;


    public void OnInit(GameStart game, int abscissa, int ordinate)
    {
        m_GameStart = game;
        this.abscissa = abscissa;
        this.ordinate = ordinate;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            return;
        }
        //GetComponent<CanvasGroup>().blocksRaycasts = false;
        if(Camera == null)
        {
            //canvasTra = GameObject.Find("Canvas").transform;
            Camera = GameObject.Find("Main Camera").GetComponent<Camera>();
        }

        // 记录拖拽开始时的位置和父对象
        startPosition = transform.position;
        startParent = transform.parent;

        // 将Tile设置为层级最高，确保其位于其他Tile上方
        transform.SetAsLastSibling();
        GetComponent<BoxCollider2D>().enabled = false;

    }

    public void OnDrag(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            return;
        }
        //transform.position = eventData.position;
        transform.position = new Vector3(Camera.ScreenToWorldPoint(Input.mousePosition).x, Camera.ScreenToWorldPoint(Input.mousePosition).y, 0);
        //Debug.Log(Camera.ScreenToWorldPoint(Input.mousePosition));
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            return;
        }
        GetComponent<BoxCollider2D>().enabled = true;

        SubModel subModel = null;
        // 检查是否有与之交换位置的目标Tile
        GameObject targetObject = eventData.pointerCurrentRaycast.gameObject;
        //Debug.Log(eventData.pointerCurrentRaycast.gameObject);
        if (targetObject != null&&targetObject.name!="Image")
        {
            Vector3 offset = targetObject.transform.position - startPosition;
            Transform targetTransform = null;
            Vector3 targetPosition = Vector3.zero;
            subModel = targetObject.GetComponent<SubModel>();
            if (subModel.isChange) { return; }
            if (Mathf.Abs(offset.x) < 0.4f && Mathf.Abs(offset.y) < 0.4f && CheckCanChange(subModel.abscissa, subModel.ordinate)!=0)
            {
                int MovePos = CheckCanChange(subModel.abscissa, subModel.ordinate);
                Vector3 endTrans = startPosition;
                GetComponent<BoxCollider2D>().enabled = false;
                subModel.gameObject.GetComponent<BoxCollider2D>().enabled = false;
                DG.Tweening.Sequence sequence1 = DOTween.Sequence();
                DG.Tweening.Sequence sequence2 = DOTween.Sequence();
                //sequence.InsertCallback(0.05f, () =>
                //{
                //    endTrans = subModel.transform.localPosition;
                //});
                //sequence.SetDelay(0.1f);
                
                if(MovePos == 1)
                {
                    //subModel.gameObject.transform.position = endTrans + new Vector3(0.32f, 0, 0);
                    sequence1.Append(subModel.gameObject.transform.DOMove(endTrans, 0.3f).SetEase(Ease.OutBack));
                    sequence2.Append(this.gameObject.transform.DOMove(endTrans + new Vector3(0.32f, 0, 0), 0.3f).SetEase(Ease.OutBack));
                }
                if (MovePos == 2)
                {
                    //subModel.gameObject.transform.position = endTrans + new Vector3(0, 0.32f, 0);
                    sequence1.Append(subModel.gameObject.transform.DOMove(endTrans, 0.3f).SetEase(Ease.OutBack));
                    sequence2.Append(this.gameObject.transform.DOMove(endTrans + new Vector3(0, 0.32f, 0), 0.3f).SetEase(Ease.OutBack));

                }
                if (MovePos == 3)
                {
                    //subModel.gameObject.transform.position = endTrans + new Vector3(-0.32f, 0, 0);
                    sequence1.Append(subModel.gameObject.transform.DOMove(endTrans, 0.3f).SetEase(Ease.OutBack));
                    sequence2.Append(this.gameObject.transform.DOMove(endTrans + new Vector3(-0.32f, 0, 0), 0.3f).SetEase(Ease.OutBack));

                }
                if (MovePos == 4)
                {
                    //subModel.gameObject.transform.position = endTrans + new Vector3(0, -0.32f, 0);
                    sequence1.Append(subModel.gameObject.transform.DOMove(endTrans, 0.3f).SetEase(Ease.OutBack));
                    sequence2.Append(this.gameObject.transform.DOMove(endTrans + new Vector3(0, -0.32f, 0), 0.3f).SetEase(Ease.OutBack));

                }
                sequence1.InsertCallback(0.3f, () =>
                {
                    m_GameStart.ChangePos(this, subModel);
                    GetComponent<BoxCollider2D>().enabled = true;
                    subModel.gameObject.GetComponent<BoxCollider2D>().enabled = true;
                    m_GameStart.ChangeCheck(this, subModel);

                });
                targetTransform = targetObject.transform;
                targetPosition = targetTransform.position;
                AudioManager.Trans();
            }
            else
            {
                GetComponent<BoxCollider2D>().enabled = false;
                DG.Tweening.Sequence sequence = DOTween.Sequence();
                sequence.Append(this.gameObject.transform.DOMove(startPosition, 0.3f).SetEase(Ease.OutBack));
                transform.SetParent(startParent);
                sequence.InsertCallback(0.3f, () =>
                {
                    GetComponent<BoxCollider2D>().enabled = true;

                });
                //transform.position = startPosition;

                return;
            }

            //Transform targetTransform = targetObject.transform;
            //Vector3 targetPosition = targetTransform.position;

            //targetTransform.position = startPosition;
            //transform.position = targetPosition;

            // 在实际游戏中，可能还需要处理交换后的匹配逻辑和消除操作
            // 这里仅交换位置，具体逻辑根据游戏需求进行修改
        }
        else
        {
            // 拖拽未成功，将Tile放回原始位置和父对象
            GetComponent<BoxCollider2D>().enabled = false;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(this.gameObject.transform.DOMove(startPosition, 0.3f).SetEase(Ease.OutBack));
            transform.SetParent(startParent);
            sequence.InsertCallback(0.3f, () =>
            {
                GetComponent<BoxCollider2D>().enabled = true;

            });
        }

        
        //GetComponent<CanvasGroup>().blocksRaycasts = true;

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            if (m_GameStart.IfModelChange(abscissa, ordinate)==0)
            {
                m_GameStart.ReplaceModel(abscissa, ordinate);
            }
            if (m_GameStart.IfModelChange(abscissa+1, ordinate)==0)
            {
                m_GameStart.ReplaceModel(abscissa+1, ordinate);
            }
            if (m_GameStart.IfModelChange(abscissa, ordinate+1)==0)
            {
                m_GameStart.ReplaceModel(abscissa, ordinate+1);
            }
            if (m_GameStart.IfModelChange(abscissa+1, ordinate+1)==0)
            {
                m_GameStart.ReplaceModel(abscissa+1, ordinate+1);
            }
            m_GameStart.DontSelect(abscissa, ordinate);
            m_GameStart.DontSelect(abscissa + 1, ordinate);
            m_GameStart.DontSelect(abscissa, ordinate + 1);
            m_GameStart.DontSelect(abscissa + 1, ordinate + 1);
            CaoZuo.IsChanChu = false;
            return;
        }
        if (m_GameStart.curSelectSubModel != null)
        {
            bool change = CheckCanChange(m_GameStart.curSelectSubModel.abscissa, m_GameStart.curSelectSubModel.ordinate) == 0 ? false : true;

            if (change && (m_GameStart.curSelectSubModel.abscissa != abscissa || m_GameStart.curSelectSubModel.ordinate != ordinate))
            {
                //if (m_GameStart.curSelectSubModel.subModel == subModel
                //    ||(m_GameStart.curSelectSubModel.subModel == SubModelType.MaHuang2&&subModel == SubModelType.MaHuang)
                //    ||(m_GameStart.curSelectSubModel.subModel == SubModelType.MaHuang&&subModel == SubModelType.MaHuang2))
                {
                    //m_GameStart.RandomCreate(this);
                    m_GameStart.DontSelect(m_GameStart.curSelectSubModel.abscissa, m_GameStart.curSelectSubModel.ordinate);
                    m_GameStart.Overlap(this);
                    m_GameStart.CheckYaoBao();
                    return;
                }
            }
        }

        if (m_GameStart.curSelectSubModel == null|| (m_GameStart.curSelectSubModel.abscissa != abscissa || m_GameStart.curSelectSubModel.ordinate != ordinate))
        {
            m_GameStart.Select(abscissa, ordinate);
        }
        else
        {
            //checkMark.SetActive(false);
            m_GameStart.DontSelect(m_GameStart.curSelectSubModel.abscissa, m_GameStart.curSelectSubModel.ordinate);
            m_GameStart.curSelectSubModel = null;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }



    public int CheckCanChange(int x, int y)
    {
        if (abscissa + 1 == x && ordinate == y)
        {
            return 1;
        }
        else if (abscissa == x && ordinate + 1 == y)
        {
            return 2;
        }
        else if (abscissa - 1 == x && ordinate == y)
        {
            return 3;
        }
        else if (abscissa == x && ordinate - 1 == y)
        {
            return 4;
        }
        return 0;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            m_GameStart.SelectActive(abscissa, ordinate);
            m_GameStart.SelectActive(abscissa+1, ordinate);
            m_GameStart.SelectActive(abscissa, ordinate+1);
            m_GameStart.SelectActive(abscissa+1, ordinate+1);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            m_GameStart.DontSelect(abscissa, ordinate);
            m_GameStart.DontSelect(abscissa+1, ordinate);
            m_GameStart.DontSelect(abscissa, ordinate+1);
            m_GameStart.DontSelect(abscissa+1, ordinate+1);
        }
    }
}
