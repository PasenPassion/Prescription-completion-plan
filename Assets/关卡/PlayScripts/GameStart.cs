using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class StarIs
{
    public static int star1;
    public static int star2;
    public static int star3;
    public static int star4;
}
public class StarIIs
{
    public static int star1;
    public static int star2;
    public static int star3;
    public static int star4;
}
public enum SubModelType
{
    BaiShao,
    BaiShao2,
    BaiShao3,
    BaiZhu,
    BaiZhu2,
    BaiZhu3,
    DaZao,
    DaZao2,
    DaZao3,
    FangFeng,
    FangFeng2,
    FangFeng3,
    FuLing,
    FuLing2,
    FuLing3,
    FuZi,
    FuZi2,
    FuZi3,
    GuiZhi,
    GuiZhi2,
    GuiZhi3,
    JiuGanCao,
    JiuGanCao2,
    JiuGanCao3,
    MaHuang,
    MaHuang2,
    MaHuang3,
    ShengJiang,
    ShengJiang2,
    ShengJiang3,
    XingRen,
    XingRen2,
    XingRen3,
    ZhenShengJiang,
    ZhenShengJiang2,
    ZhenShengJiang3,
    ZhiMu,
    ZhiMu2,
    ZhiMu3,
    T_Gan,
    T_Ma,
    T_Shao,
    T_Si,
    T_Bai,
    T_Gui,
    T_Ling,
    T_Zhu,
}

public enum TangType
{
    T_Gan,
    T_Ma,
    T_Shao,
    T_Si,
    T_Bai,
    T_Gui,
    T_Ling,
    T_Zhu,
}

public class JiFen
{
    public static int Cure = 0;
    public static float Time = 0;
    public static int YaoBaoShu = 0;
}

public class CaoZuo
{
    public static bool IsChanChu = false;
}
public class GameStart : MonoBehaviour
{
    [SerializeField] private Transform m_GameRoot;
    [SerializeField] private Transform effectManager;
    [SerializeField] private Transform background;

    public Camera mainCamera;
    public ChanZi chanZi;
    public XiangLu xiangLu;

    public int level;
    public string Three;
    public string Two;
    public string One;
    public string None;
    public string chongwan;
    public string fanhui;
    public int Cure3;
    public int Cure2;
    public int Cure1;
    public float timeleft;
    public GameObject TimeText;
    public GameObject CureText;
    //public int isTrail = 0;
    public bool isPeiSong = false;

    public Transform meetneed;

    private int abscissa = 6;
    private int ordinate = 5;

    private float interval = 0.32f;//¼ä¸ô

    private GameObject trail;
    private GameObject star;

    //µ¥¸öÔªËØ
    private GameObject m_BaiShaoAsset;
    private GameObject m_BaiShao2Asset;
    private GameObject m_BaiShao3Asset;
    private GameObject m_BaiZhuAsset;
    private GameObject m_BaiZhu2Asset;
    private GameObject m_BaiZhu3Asset;
    private GameObject m_DaZaoAsset;
    private GameObject m_DaZao2Asset;
    private GameObject m_DaZao3Asset;
    private GameObject m_FangFengAsset;
    private GameObject m_FangFeng2Asset;
    private GameObject m_FangFeng3Asset;
    private GameObject m_FuLingAsset;
    private GameObject m_FuLing2Asset;
    private GameObject m_FuLing3Asset;
    private GameObject m_FuZiAsset;
    private GameObject m_FuZi2Asset;
    private GameObject m_FuZi3Asset;
    private GameObject m_GuiZhiAsset;
    private GameObject m_GuiZhi2Asset;
    private GameObject m_GuiZhi3Asset;
    private GameObject m_JiuGanCaoAsset;
    private GameObject m_JiuGanCao2Asset;
    private GameObject m_JiuGanCao3Asset;
    private GameObject m_MaHuangAsset;
    private GameObject m_MaHuang2Asset;
    private GameObject m_MaHuang3Asset;
    private GameObject m_ShengJiangAsset;
    private GameObject m_ShengJiang2Asset;
    private GameObject m_ShengJiang3Asset;
    private GameObject m_XingRenAsset;
    private GameObject m_XingRen2Asset;
    private GameObject m_XingRen3Asset;
    private GameObject m_ZhenShengJiangAsset;
    private GameObject m_ZhenShengJiang2Asset;
    private GameObject m_ZhenShengJiang3Asset;
    private GameObject m_ZhiMuAsset;
    private GameObject m_ZhiMu2Asset;
    private GameObject m_ZhiMu3Asset;

    //Ò©°ü
    private GameObject m_T_GanAsset;
    private GameObject m_T_MaAsset;
    private GameObject m_T_ShaoAsset;
    private GameObject m_T_SiAsset;
    private GameObject m_T_BaiJAsset;
    private GameObject m_T_BaiIAsset;
    private GameObject m_T_GuiAsset;
    private GameObject m_T_LingAsset;
    private GameObject m_T_ZhuJAsset;
    private GameObject m_T_ZhuIAsset;

    private GameObject pf_T_GanAsset;
    private GameObject pf_T_MaAsset;
    private GameObject pf_T_ShaoAsset;
    private GameObject pf_T_SiAsset;
    private GameObject pf_T_BaiAsset;
    private GameObject pf_T_GuiAsset;
    private GameObject pf_T_LingAsset;
    private GameObject pf_T_ZhuAsset;

    //private GameObject SelectBoard;
    private GameObject NormalBoard;

    private GameObject role1;
    private GameObject role2;
    private GameObject role3;

    private GameObject needAsset;


    private List<SubModelType> m_CheckT_Gan;
    private List<SubModelType> m_CheckT_Ma;
    private List<SubModelType> m_CheckT_Shao;
    private List<SubModelType> m_CheckT_Si;
    private List<SubModelType> m_CheckT_Bai;
    private List<SubModelType> m_CheckT_Gui;
    private List<SubModelType> m_CheckT_Ling;
    private List<SubModelType> m_CheckT_Zhu;

    private List<TangType> needs_1A;
    private List<TangType> needs_2A;
    private List<TangType> needs_2B;
    private List<TangType> needs_3A;
    private List<TangType> needs_3B;
    private List<TangType> needs_4A;
    private List<TangType> needs_4B;
    private List<TangType> needs_4C;
    private List<TangType> needs_21A;
    private List<TangType> needs_21B;
    private List<TangType> needs_21C;
    private List<TangType> needs_22A;
    private List<TangType> needs_22B;
    private List<TangType> needs_22C;
    private List<TangType> needs_23A;
    private List<TangType> needs_24A;
    private List<TangType> needs_24B;
    private List<TangType> needs_24C;

    public List<TangType> NowContain;

    private List<List<TangType>> Needs1;
    private List<List<TangType>> Needs2;
    private List<List<TangType>> Needs3;
    private List<List<TangType>> Needs4;
    private List<List<TangType>> Needs21;
    private List<List<TangType>> Needs22;
    private List<List<TangType>> Needs23;
    private List<List<TangType>> Needs24;
    public List<List<TangType>> LevelNeeds;
    public List<List<TangType>> Leve2Needs;


    public List<GameObject> m_RandomAsset;
    private List<GameObject> m_Patients;
    private List<List<SubModel>> m_AllSubModels;
    private List<List<SelectModel>> m_AllSelectModels;
    public List<GameObject> ContainObjects;


    public SubModel curSelectSubModel = null;

    public GameObject NowPatient = null;
    public GameObject NowNeed1 = null;
    public GameObject NowNeed2 = null;
    public GameObject NowNeed0 = null;
    public GameObject NeedBoard = null;
    public GameObject Right1 = null;
    public GameObject Right2 = null;
    public GameObject Right0 = null;
    public List<TangType> NowNeed;

    private bool NeedChange = false;

    public int right1x = 0;
    public int right1y = 0;
    public int right2x = 0;
    public int right2y = 0;
    public int right0x = 0;
    public int right0y = 0;

    //public int right0xy = 0;
    //public int right1xy = 0;
    //public int right2xy = 0;


    private void Awake()
    {
        JiFen.Cure = 0;
        JiFen.Time = 0;
        JiFen.YaoBaoShu = 0;
        JieSuan.ChongWan = chongwan;
        JieSuan.FanHui = fanhui;

        mainCamera = Camera.main;

        m_RandomAsset = new List<GameObject>();
        m_AllSubModels = new List<List<SubModel>>();
        m_AllSelectModels = new List<List<SelectModel>>();
        m_Patients = new List<GameObject>();
        ContainObjects = new List<GameObject>();


        m_CheckT_Gan = new List<SubModelType>();
        m_CheckT_Ma = new List<SubModelType>();
        m_CheckT_Shao = new List<SubModelType>();
        m_CheckT_Si = new List<SubModelType>();
        m_CheckT_Bai = new List<SubModelType>();
        m_CheckT_Gui = new List<SubModelType>();
        m_CheckT_Ling = new List<SubModelType>();
        m_CheckT_Zhu = new List<SubModelType>();

        Needs1 = new List<List<TangType>>();
        Needs2 = new List<List<TangType>>();
        Needs3 = new List<List<TangType>>();
        Needs4 = new List<List<TangType>>();
        Needs21 = new List<List<TangType>>();
        Needs22 = new List<List<TangType>>();
        Needs23 = new List<List<TangType>>();
        Needs24 = new List<List<TangType>>();
        LevelNeeds = new List<List<TangType>>();
        Leve2Needs = new List<List<TangType>>();


        needs_1A = new List<TangType>();
        needs_2A = new List<TangType>();
        needs_2B = new List<TangType>();
        needs_3A = new List<TangType>();
        needs_3B = new List<TangType>();
        needs_4A = new List<TangType>();
        needs_4B = new List<TangType>();
        needs_4C = new List<TangType>();
        needs_21A = new List<TangType>();
        needs_21B = new List<TangType>();
        needs_21C = new List<TangType>();
        needs_22A = new List<TangType>();
        needs_22B = new List<TangType>();
        needs_22C = new List<TangType>();
        needs_23A = new List<TangType>();
        needs_24A = new List<TangType>();
        needs_24B = new List<TangType>();
        needs_24C = new List<TangType>();
        NowNeed = new List<TangType>();
        NowContain = new List<TangType>();

        needs_1A.Add(TangType.T_Shao);
        needs_1A.Add(TangType.T_Shao);

        needs_2A.Add(TangType.T_Shao);
        needs_2A.Add(TangType.T_Gan);

        needs_2B.Add(TangType.T_Gan);
        needs_2B.Add(TangType.T_Gan);

        needs_3A.Add(TangType.T_Shao);
        needs_3A.Add(TangType.T_Gan);

        needs_3B.Add(TangType.T_Si);
        needs_3B.Add(TangType.T_Si);

        needs_4A.Add(TangType.T_Gan);
        needs_4A.Add(TangType.T_Si);

        needs_4B.Add(TangType.T_Si);
        needs_4B.Add(TangType.T_Ma);

        needs_4C.Add(TangType.T_Ma);
        needs_4C.Add(TangType.T_Ma);

        needs_21A.Add(TangType.T_Zhu);

        needs_21B.Add(TangType.T_Ma);
        needs_21B.Add(TangType.T_Ma);

        needs_21C.Add(TangType.T_Zhu);
        needs_21C.Add(TangType.T_Ma);

        needs_22A.Add(TangType.T_Bai);

        needs_22B.Add(TangType.T_Zhu);
        needs_22B.Add(TangType.T_Bai);

        needs_22C.Add(TangType.T_Ma);
        needs_22C.Add(TangType.T_Zhu);

        needs_23A.Add(TangType.T_Gui);

        needs_24A.Add(TangType.T_Gui);

        needs_24B.Add(TangType.T_Ling);
        needs_24B.Add(TangType.T_Ling);

        needs_24C.Add(TangType.T_Ling);
        needs_24C.Add(TangType.T_Gui);



        m_CheckT_Gan.Add(SubModelType.ShengJiang2);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao2);

        m_CheckT_Ma.Add(SubModelType.MaHuang3);
        m_CheckT_Ma.Add(SubModelType.GuiZhi2);
        m_CheckT_Ma.Add(SubModelType.XingRen2);
        m_CheckT_Ma.Add(SubModelType.JiuGanCao);

        m_CheckT_Shao.Add(SubModelType.BaiShao2);
        m_CheckT_Shao.Add(SubModelType.JiuGanCao);
        m_CheckT_Shao.Add(SubModelType.JiuGanCao2);
        m_CheckT_Shao.Add(SubModelType.BaiShao);

        m_CheckT_Si.Add(SubModelType.JiuGanCao);
        m_CheckT_Si.Add(SubModelType.ShengJiang2);
        m_CheckT_Si.Add(SubModelType.FuZi2);
        m_CheckT_Si.Add(SubModelType.FuZi);

        m_CheckT_Bai.Add(SubModelType.FuZi2);
        m_CheckT_Bai.Add(SubModelType.DaZao2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu);
        m_CheckT_Bai.Add(SubModelType.ZhenShengJiang2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu2);
        m_CheckT_Bai.Add(SubModelType.JiuGanCao2);

        m_CheckT_Gui.Add(SubModelType.MaHuang);
        m_CheckT_Gui.Add(SubModelType.GuiZhi2);
        m_CheckT_Gui.Add(SubModelType.BaiZhu2);
        m_CheckT_Gui.Add(SubModelType.ZhenShengJiang2);
        m_CheckT_Gui.Add(SubModelType.FuZi);
        m_CheckT_Gui.Add(SubModelType.JiuGanCao2);
        m_CheckT_Gui.Add(SubModelType.ZhiMu2);
        m_CheckT_Gui.Add(SubModelType.BaiShao2);
        m_CheckT_Gui.Add(SubModelType.FangFeng2);

        m_CheckT_Ling.Add(SubModelType.GuiZhi2);
        m_CheckT_Ling.Add(SubModelType.BaiZhu2);
        m_CheckT_Ling.Add(SubModelType.FuLing2);
        m_CheckT_Ling.Add(SubModelType.JiuGanCao);

        m_CheckT_Zhu.Add(SubModelType.MaHuang2);
        m_CheckT_Zhu.Add(SubModelType.GuiZhi2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu);
        m_CheckT_Zhu.Add(SubModelType.XingRen2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu2);
        m_CheckT_Zhu.Add(SubModelType.JiuGanCao);



        trail = Resources.Load<GameObject>("ElementPrefabs/Trail");
        star = Resources.Load<GameObject>("ElementPrefabs/Star");

        m_BaiShaoAsset = Resources.Load<GameObject>("ElementPrefabs/°×ÉÖ£¨µ¥£©");
        m_BaiShao2Asset = Resources.Load<GameObject>("ElementPrefabs/°×ÉÖ£¨Ë«£©");
        m_BaiShao3Asset = Resources.Load<GameObject>("ElementPrefabs/°×ÉÖ£¨Èý£©");
        m_BaiZhuAsset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ£¨µ¥£©");
        m_BaiZhu2Asset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ£¨Ë«£©");
        m_BaiZhu3Asset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ£¨Èý£©");
        m_DaZaoAsset = Resources.Load<GameObject>("ElementPrefabs/´óÔæ£¨µ¥£©");
        m_DaZao2Asset = Resources.Load<GameObject>("ElementPrefabs/´óÔæ£¨Ë«£©");
        m_DaZao3Asset = Resources.Load<GameObject>("ElementPrefabs/´óÔæ£¨Èý£©");
        m_FangFengAsset = Resources.Load<GameObject>("ElementPrefabs/·À·ç£¨µ¥£©");
        m_FangFeng2Asset = Resources.Load<GameObject>("ElementPrefabs/·À·ç£¨Ë«£©");
        m_FangFeng3Asset = Resources.Load<GameObject>("ElementPrefabs/·À·ç£¨Èý£©");
        m_FuLingAsset = Resources.Load<GameObject>("ElementPrefabs/ÜòÜß£¨µ¥£©");
        m_FuLing2Asset = Resources.Load<GameObject>("ElementPrefabs/ÜòÜß£¨Ë«£©");
        m_FuLing3Asset = Resources.Load<GameObject>("ElementPrefabs/ÜòÜß£¨Èý£©");
        m_FuZiAsset = Resources.Load<GameObject>("ElementPrefabs/¸½×Ó£¨µ¥£©");
        m_FuZi2Asset = Resources.Load<GameObject>("ElementPrefabs/¸½×Ó£¨Ë«£©");
        m_FuZi3Asset = Resources.Load<GameObject>("ElementPrefabs/¸½×Ó£¨Èý£©");
        m_GuiZhiAsset = Resources.Load<GameObject>("ElementPrefabs/¹ðÖ¦£¨µ¥£©");
        m_GuiZhi2Asset = Resources.Load<GameObject>("ElementPrefabs/¹ðÖ¦£¨Ë«£©");
        m_GuiZhi3Asset = Resources.Load<GameObject>("ElementPrefabs/¹ðÖ¦£¨Èý£©");
        m_JiuGanCaoAsset = Resources.Load<GameObject>("ElementPrefabs/¾Ä¸Ê²Ý£¨µ¥£©");
        m_JiuGanCao2Asset = Resources.Load<GameObject>("ElementPrefabs/¾Ä¸Ê²Ý£¨Ë«£©");
        m_JiuGanCao3Asset = Resources.Load<GameObject>("ElementPrefabs/¾Ä¸Ê²Ý£¨Èý£©");
        m_MaHuangAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ£¨µ¥£©");
        m_MaHuang2Asset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ£¨Ë«£©");
        m_MaHuang3Asset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ£¨Èý£©");
        m_ShengJiangAsset = Resources.Load<GameObject>("ElementPrefabs/Éú½ª£¨µ¥£©");
        m_ShengJiang2Asset = Resources.Load<GameObject>("ElementPrefabs/Éú½ª£¨Ë«£©");
        m_ShengJiang3Asset = Resources.Load<GameObject>("ElementPrefabs/Éú½ª£¨Èý£©");
        m_XingRenAsset = Resources.Load<GameObject>("ElementPrefabs/ÐÓÈÊ£¨µ¥£©");
        m_XingRen2Asset = Resources.Load<GameObject>("ElementPrefabs/ÐÓÈÊ£¨Ë«£©");
        m_XingRen3Asset = Resources.Load<GameObject>("ElementPrefabs/ÐÓÈÊ£¨Èý£©");
        m_ZhenShengJiangAsset = Resources.Load<GameObject>("ElementPrefabs/ÕæÉú½ª£¨µ¥£©");
        m_ZhenShengJiang2Asset = Resources.Load<GameObject>("ElementPrefabs/ÕæÉú½ª£¨Ë«£©");
        m_ZhenShengJiang3Asset = Resources.Load<GameObject>("ElementPrefabs/ÕæÉú½ª£¨Èý£©");
        m_ZhiMuAsset = Resources.Load<GameObject>("ElementPrefabs/ÖªÄ¸£¨µ¥£©");
        m_ZhiMu2Asset = Resources.Load<GameObject>("ElementPrefabs/ÖªÄ¸£¨Ë«£©");
        m_ZhiMu3Asset = Resources.Load<GameObject>("ElementPrefabs/ÖªÄ¸£¨Èý£©");

        //Assets / Resourses / ElementPrefabs / ÐÓÈÊ£¨µ¥£©.prefab

        m_T_GanAsset = Resources.Load<GameObject>("ElementPrefabs/¸Ê²Ý¸É½ªÌÀ");
        m_T_MaAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»ÆÌÀ");
        m_T_ShaoAsset = Resources.Load<GameObject>("ElementPrefabs/ÉÖÒ©¸Ê²ÝÌÀ");
        m_T_SiAsset = Resources.Load<GameObject>("ElementPrefabs/ËÄÄæÌÀ");
        m_T_BaiJAsset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ¸½×ÓÌÀJ");
        m_T_BaiIAsset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ¸½×ÓÌÀI");
        m_T_GuiAsset = Resources.Load<GameObject>("ElementPrefabs/¹ðÖ¦ÉÖÒ©ÖªÄ¸ÌÀ");
        m_T_LingAsset = Resources.Load<GameObject>("ElementPrefabs/Üß¹ðÊõ¸ÊÌÀ");
        m_T_ZhuJAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ¼ÓÊõÌÀJ");
        m_T_ZhuIAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ¼ÓÊõÌÀI");

        //SelectBoard = Resources.Load<GameObject>("ElementPrefabs/Ñ¡ÖÐ¿ò");
        NormalBoard = Resources.Load<GameObject>("ElementPrefabs/ÆÕÍ¨¿ò");

        pf_T_GanAsset = Resources.Load<GameObject>("ElementPrefabs/¸Ê²Ý¸É½ªÌÀÅä·½");
        pf_T_MaAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»ÆÌÀÅä·½");
        pf_T_ShaoAsset = Resources.Load<GameObject>("ElementPrefabs/ÉÖÒ©¸Ê²ÝÌÀÅä·½");
        pf_T_SiAsset = Resources.Load<GameObject>("ElementPrefabs/ËÄÄæÌÀÅä·½");
        pf_T_BaiAsset = Resources.Load<GameObject>("ElementPrefabs/°×Êõ¸½×ÓÌÀÅä·½");
        pf_T_GuiAsset = Resources.Load<GameObject>("ElementPrefabs/¹ðÖ¦ÉÖÒ©ÖªÄ¸ÌÀÅä·½");
        pf_T_LingAsset = Resources.Load<GameObject>("ElementPrefabs/Üß¹ðÊõ¸ÊÌÀÅä·½");
        pf_T_ZhuAsset = Resources.Load<GameObject>("ElementPrefabs/Âé»Æ¼ÓÊõÌÀÅä·½");

        role1 = Resources.Load<GameObject>("ElementPrefabs/Role1");
        role2 = Resources.Load<GameObject>("ElementPrefabs/Role2");
        role3 = Resources.Load<GameObject>("ElementPrefabs/Role3");

        needAsset = Resources.Load<GameObject>("ElementPrefabs/need");


        //m_RandomAsset.Add(m_BaiShaoAsset);
        //m_RandomAsset.Add(m_FuZiAsset);
        //m_RandomAsset.Add(m_GuiZhiAsset);
        //m_RandomAsset.Add(m_JiuGanCaoAsset);
        //m_RandomAsset.Add(m_MaHuangAsset);
        //m_RandomAsset.Add(m_ShengJiangAsset);
        //m_RandomAsset.Add(m_XingRenAsset);

        if (level == 11)
        {
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
        }
        if (level == 12)
        {
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_ShengJiangAsset);
            m_RandomAsset.Add(m_ShengJiangAsset);
        }
        if (level == 13)
        {
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_ShengJiangAsset);
            m_RandomAsset.Add(m_ShengJiangAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
        }
        if (level == 14)
        {
            m_RandomAsset.Add(m_ShengJiangAsset);
            m_RandomAsset.Add(m_ShengJiangAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
        }
        if (level == 21)
        {
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
        }
        if (level == 22)
        {
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_XingRenAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_DaZaoAsset);
            m_RandomAsset.Add(m_DaZaoAsset);
            m_RandomAsset.Add(m_DaZaoAsset);
            m_RandomAsset.Add(m_DaZaoAsset);

        }
        if (level == 23)
        {
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
        }
        if (level == 24)
        {
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_GuiZhiAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_BaiShaoAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_ZhiMuAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_FangFengAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_MaHuangAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_FuZiAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_BaiZhuAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_ZhenShengJiangAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_JiuGanCaoAsset);
            m_RandomAsset.Add(m_FuLingAsset);
            m_RandomAsset.Add(m_FuLingAsset);
            m_RandomAsset.Add(m_FuLingAsset);
            m_RandomAsset.Add(m_FuLingAsset);
            m_RandomAsset.Add(m_FuLingAsset);
            m_RandomAsset.Add(m_FuLingAsset);
        }

        m_Patients.Add(role1);
        m_Patients.Add(role2);
        m_Patients.Add(role3);


        Needs1.Add(needs_1A);
        Needs2.Add(needs_2A);
        Needs2.Add(needs_2B);
        Needs3.Add(needs_3A);
        Needs3.Add(needs_3B);
        Needs4.Add(needs_4A);
        Needs4.Add(needs_4B);
        Needs4.Add(needs_4C);
        Needs21.Add(needs_21A);
        Needs21.Add(needs_21B);
        Needs21.Add(needs_21C);
        Needs22.Add(needs_22A);
        Needs22.Add(needs_22B);
        Needs22.Add(needs_22C);
        Needs23.Add(needs_23A);
        Needs24.Add(needs_24A);
        Needs24.Add(needs_24B);
        Needs24.Add(needs_24C);

        if (level == 11)
        {
            LevelNeeds = Needs1;
        }
        if (level == 12)
        {
            LevelNeeds = Needs2;
        }
        if (level == 13)
        {
            LevelNeeds = Needs3;
        }
        if (level == 14)
        {
            LevelNeeds = Needs4;
        }
        if (level == 21)
        {
            Leve2Needs = Needs21;
        }
        if (level == 22)
        {
            Leve2Needs = Needs22;
        }
        if (level == 23)
        {
            Leve2Needs = Needs23;
        }
        if (level == 24)
        {
            Leve2Needs = Needs24;
        }

        if (hStarIs.star12 == 3 && level == 13)
        {
            xiangLu.number = 1;
        }
        if (hStarIs.star13 == 3 && level == 14)
        {
            xiangLu.number = 1;
        }
        if (hStarIs.star14 == 3 && level == 21)
        {
            xiangLu.number = 1;
        }
        if (hStarIs.star21 == 3 && level == 22)
        {
            xiangLu.number = 1;
        }
        if (hStarIs.star22 == 3 && level == 23)
        {
            xiangLu.number = 1;
        }
        if (hStarIs.star23 == 3 && level == 24)
        {
            xiangLu.number = 1;
        }

    }


    private List<TangType> GetRandomNeed()
    {
        if (level == 11 || level == 12 || level == 13 || level == 14)
        {
            int index = UnityEngine.Random.Range(0, LevelNeeds.Count);
            List<TangType> need1 = LevelNeeds[index];
            return need1;
        }
        else if (level == 21 || level == 22 || level == 23 || level == 24)
        {
            int index = UnityEngine.Random.Range(0, Leve2Needs.Count);
            List<TangType> need1 = Leve2Needs[index];
            return need1;
        }
        else
        {
            return null;
        }
    }

    private GameObject GetRandomPatient()
    {
        int index = UnityEngine.Random.Range(0, m_Patients.Count);
        GameObject patient = Instantiate(m_Patients[index], background);
        patient.transform.localPosition = Vector3.zero;
        if (index == 1)
        {
            patient.transform.localPosition += new Vector3(0, -0.06f, 0);
        }
        patient.name = m_Patients[index].name;
        return patient;
    }

    private GameObject GetRandomSubModel(int x, int y)
    {
        int index = UnityEngine.Random.Range(0, m_RandomAsset.Count);
        GameObject obj = Instantiate(m_RandomAsset[index], m_GameRoot);
        obj.AddComponent<Animation1>();
        obj.name = m_RandomAsset[index].name;
        return obj;
    }

    private void CanMove()
    {
        mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
        isPeiSong = false;

    }
    private void CreatePatientAnimation(GameObject patient, GameObject need, GameObject need1, GameObject need2)
    {
        Vector3 p_start = patient.transform.position;
        Vector3 end = need.transform.localScale;
        need.transform.localScale = Vector3.zero;
        Vector3 end1 = need1.transform.localScale;
        need1.transform.localScale = Vector3.zero;
        Vector3 end2 = need2.transform.localScale;
        need2.transform.localScale = Vector3.zero;
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.Append(patient.transform.DOMove(p_start + new Vector3(0.65f, 0, 0), 0.6f).SetEase(Ease.OutBack));
        sequence.Append(need.transform.DOScale(end, 0.3f).SetEase(Ease.OutBack));
        sequence.Append(need1.transform.DOScale(end1, 0.3f).SetEase(Ease.OutBack));
        sequence.Append(need2.transform.DOScale(end2, 0.3f).SetEase(Ease.OutBack));
        sequence.OnKill(CanMove);
    }
    private void CreatePatientAnimation0(GameObject patient, GameObject need, GameObject need0)
    {
        Vector3 p_start = patient.transform.position;
        Vector3 end = need.transform.localScale;
        need.transform.localScale = Vector3.zero;
        Vector3 end1 = need0.transform.localScale;
        need0.transform.localScale = Vector3.zero;
        //Vector3 end2 = need2.transform.localScale;
        //need2.transform.localScale = Vector3.zero;
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.Append(patient.transform.DOMove(p_start + new Vector3(0.65f, 0, 0), 0.6f).SetEase(Ease.OutBack));
        sequence.Append(need.transform.DOScale(end, 0.3f).SetEase(Ease.OutBack));
        sequence.Append(need0.transform.DOScale(end1, 0.3f).SetEase(Ease.OutBack));
        //sequence.Append(need2.transform.DOScale(end2, 0.3f).SetEase(Ease.OutBack));
        sequence.OnKill(CanMove);
    }


    private void PatientBack(GameObject patient, GameObject need, GameObject need1, GameObject need2)
    {
        AudioManager.Meet();
        Destroy(need1.gameObject);
        NowNeed1 = null;
        Destroy(need2.gameObject);
        NowNeed2 = null;
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.SetDelay(0.8f);
        sequence.Append(need.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.OutBack));
        sequence.Append(patient.transform.DOMove(new Vector3(2, 0, 0), 0.6f).SetEase(Ease.OutBack));
        sequence.OnKill(KillPatient);
    }
    private void PatientBack0(GameObject patient, GameObject need, GameObject need0)
    {
        AudioManager.Meet();
        Destroy(need0.gameObject);
        NowNeed0 = null;
        //Destroy(need2.gameObject);
        //NowNeed2 = null;
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.SetDelay(0.8f);
        sequence.Append(need.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.OutBack));
        sequence.Append(patient.transform.DOMove(new Vector3(2, 0, 0), 0.6f).SetEase(Ease.OutBack));
        sequence.OnKill(KillPatient);
    }

    private void KillPatient()
    {
        Destroy(NeedBoard.gameObject);
        NeedBoard = null;
        Destroy(NowPatient.gameObject);
        NowPatient = null;
    }


    private void MeetNeedAnimation()
    {
        if (NowNeed != null)
        {
            if (Right0 != null)
            {
                TangModel model0 = Right0.GetComponent<TangModel>();
                if (model0 != null)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
                    isPeiSong = true;
                    right0x = model0.x;
                    right0y = model0.y;
                    DG.Tweening.Sequence sequence = DOTween.Sequence();
                    sequence.Append(Right0.GetComponent<TangModel>().yaobao.transform.DOMove(meetneed.position, 0.5f).SetEase(Ease.OutBack));
                    sequence.Append(Right0.GetComponent<TangModel>().yaobao.transform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.OutBack));
                    if (NowContain.Contains(model0.tang))
                    {
                        NowContain.Remove(model0.tang);
                    }
                    if (ContainObjects.Contains(Right0.gameObject))
                    {
                        ContainObjects.Remove(Right0.gameObject);
                    }
                    sequence.OnKill(KillRight);


                }
            }

            if (Right1 != null && Right2 != null)
            {
                TangModel model1 = Right1.GetComponent<TangModel>();
                TangModel model2 = Right2.GetComponent<TangModel>();
                if (model1 != null && model2 != null)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
                    isPeiSong = true;
                    right1x = model1.x;
                    right1y = model1.y;
                    right2x = model2.x;
                    right2y = model2.y;
                    DG.Tweening.Sequence sequence = DOTween.Sequence();
                    sequence.Append(Right1.GetComponent<TangModel>().yaobao.transform.DOMove(meetneed.position, 0.5f).SetEase(Ease.OutBack));
                    sequence.Append(Right1.GetComponent<TangModel>().yaobao.transform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.OutBack));
                    sequence.Append(Right2.GetComponent<TangModel>().yaobao.transform.DOMove(meetneed.position, 0.5f).SetEase(Ease.OutBack));
                    sequence.Append(Right2.GetComponent<TangModel>().yaobao.transform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.OutBack));

                    if (NowContain.Contains(model1.tang))
                    {
                        NowContain.Remove(model1.tang);
                    }
                    if (NowContain.Contains(model2.tang))
                    {
                        NowContain.Remove(model2.tang);
                    }
                    if (ContainObjects.Contains(Right1.gameObject))
                    {
                        ContainObjects.Remove(Right1.gameObject);
                    }
                    if (ContainObjects.Contains(Right2.gameObject))
                    {
                        ContainObjects.Remove(Right2.gameObject);
                    }
                    sequence.OnKill(KillRight);
                }
            }

        }
    }

    private void KillRight()
    {
        if (Right0 != null)
        {
            if (Right0 != null && (Right0.GetComponent<TangModel>().xy == 22)/*Right0!=m_T_BaiIAsset&&Right0!=m_T_BaiJAsset&&Right0!=m_T_ZhuIAsset&&Right0!=m_T_ZhuJAsset&&Right0!=m_T_GuiAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        ReplaceModel(right0x + k, right0y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right0.gameObject);
                Right0 = null;

            }
            else if ((Right0.GetComponent<TangModel>().xy == 23)/*Right0 == m_T_BaiJAsset || Right0 == m_T_ZhuJAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        ReplaceModel(right0x + k, right0y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right0.gameObject);
                Right0 = null;
            }
            else if ((Right0.GetComponent<TangModel>().xy == 32)/*Right0 == m_T_BaiIAsset || Right0 == m_T_ZhuIAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        ReplaceModel(right0x + k, right0y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right0.gameObject);
                Right0 = null;
            }
            else if ((Right0.GetComponent<TangModel>().xy == 33)/*Right0 == m_T_GuiAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        ReplaceModel(right0x + k, right0y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right0.gameObject);
                Right0 = null;
            }
        }
        if (Right1 != null && Right2 != null)
        {
            //Debug.Log("666");
            if (Right1 != null && Right2 != null
            && (Right1.GetComponent<TangModel>().xy == 22)/*(Right1 != m_T_BaiIAsset && Right1 != m_T_BaiJAsset && Right1 != m_T_ZhuIAsset && Right1 != m_T_ZhuJAsset && Right1 != m_T_GuiAsset)*/
            && (Right2.GetComponent<TangModel>().xy == 22)/*(Right2 != m_T_BaiIAsset && Right2 != m_T_BaiJAsset && Right2 != m_T_ZhuIAsset && Right2 != m_T_ZhuJAsset && Right2 != m_T_GuiAsset)*/)
            {
                //Debug.Log(666);
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[right1x + k][right1y + l].isChange = false;
                        m_AllSubModels[right1x + k][right1y + l].gameObject.SetActive(true);
                        ReplaceModel(right1x + k, right1y + l);
                        m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right1.gameObject);
                Right1 = null;
                NeedChange = false;
                Destroy(Right2.gameObject);
                Right2 = null;
            }
            if ((Right1.GetComponent<TangModel>().xy == 23)/*Right1 == m_T_BaiJAsset || Right1 == m_T_ZhuJAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        m_AllSubModels[right1x + k][right1y + l].isChange = false;
                        m_AllSubModels[right1x + k][right1y + l].gameObject.SetActive(true);
                        ReplaceModel(right1x + k, right1y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right1.gameObject);
                Right1 = null;
            }
            else if ((Right1.GetComponent<TangModel>().xy == 32)/*Right1 == m_T_BaiIAsset || Right1 == m_T_ZhuIAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[right1x + k][right1y + l].isChange = false;
                        m_AllSubModels[right1x + k][right1y + l].gameObject.SetActive(true);
                        ReplaceModel(right1x + k, right1y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right1.gameObject);
                Right1 = null;
            }
            else if ((Right1.GetComponent<TangModel>().xy == 33)/*Right1 == m_T_GuiAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        m_AllSubModels[right1x + k][right1y + l].isChange = false;
                        m_AllSubModels[right1x + k][right1y + l].gameObject.SetActive(true);
                        ReplaceModel(right1x + k, right1y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right1.gameObject);
                Right1 = null;
            }
            else if ((Right1.GetComponent<TangModel>().xy == 22)/*Right1 == m_T_GuiAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[right1x + k][right1y + l].isChange = false;
                        m_AllSubModels[right1x + k][right1y + l].gameObject.SetActive(true);
                        ReplaceModel(right1x + k, right1y + l);
                        //m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        //m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        //ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right1.gameObject);
                Right1 = null;
            }
            if ((Right2.GetComponent<TangModel>().xy == 23)/*Right2 == m_T_BaiJAsset || Right2 == m_T_ZhuJAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        //m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        //m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        //ReplaceModel(right0x + k, right0y + l);
                        m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right2.gameObject);
                Right2 = null;
            }
            else if ((Right2.GetComponent<TangModel>().xy == 32)/*Right2 == m_T_BaiIAsset || Right2 == m_T_ZhuIAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        //m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        //ReplaceModel(right0x + k, right0y + l);
                        m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right2.gameObject);
                Right2 = null;
            }
            else if ((Right2.GetComponent<TangModel>().xy == 33)/*Right2 == m_T_GuiAsset*/)
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        //m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        //m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        //ReplaceModel(right0x + k, right0y + l);
                        m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right2.gameObject);
                Right2 = null;
            }
            else if ((Right2.GetComponent<TangModel>().xy == 22)/*Right2 == m_T_GuiAsset*/)
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[right0x + k][right0y + l].isChange = false;
                        //m_AllSubModels[right0x + k][right0y + l].gameObject.SetActive(true);
                        //ReplaceModel(right0x + k, right0y + l);
                        m_AllSubModels[right2x + k][right2y + l].isChange = false;
                        m_AllSubModels[right2x + k][right2y + l].gameObject.SetActive(true);
                        ReplaceModel(right2x + k, right2y + l);
                    }
                }
                Destroy(Right2.gameObject);
                Right2 = null;
            }
        }



    }
    private void CreateNeed()
    {
        NowNeed = GetRandomNeed();
        NowPatient = GetRandomPatient();
        if (NowNeed != null && NowNeed.Count == 2)
        {
            NowNeed1 = ConnectNeed(NowNeed[0]);
            NowNeed1.transform.localPosition = new Vector3(1.09f, 0.17f, 0);
            NowNeed2 = ConnectNeed(NowNeed[1]);
            NowNeed2.transform.localPosition = new Vector3(1.44f, 0.17f, 0);

        }
        else if (NowNeed != null && NowNeed.Count == 1)
        {
            NowNeed0 = ConnectNeed(NowNeed[0]);
            NowNeed0.transform.localPosition = new Vector3(1.26f, 0.18f, 0);
        }
        NeedBoard = Instantiate(needAsset, background);
        NeedBoard.name = needAsset.name;
        if (NowNeed1 != null && NowNeed2 != null && NowPatient != null && NeedBoard != null)
        {
            CreatePatientAnimation(NowPatient, NeedBoard, NowNeed1, NowNeed2);
            GetRight();
            CheckNeed();
        }
        if (NowNeed0 != null && NowPatient != null && NeedBoard != null)
        {
            CreatePatientAnimation0(NowPatient, NeedBoard, NowNeed0);
            GetRight();
            CheckNeed();
        }


    }

    // Start is called before the first frame update
    void Start()
    {
        CreateGame();
        CreateNeed();
        CheckYaoBao();
    }

    public void CheckNeed()
    {
        if (NowNeed != null)
        {
            List<TangType> startNeed = new List<TangType>();
            foreach (var item in NowNeed)
            {
                startNeed.Add(item);
            }
            foreach (var item in NowContain)
            {
                if (startNeed.Contains(item))
                {
                    startNeed.Remove(item);
                }
            }
            if (startNeed.Count <= 0)
            {

                MeetNeedAnimation();
                if (NowNeed0 != null)
                {
                    PatientBack0(NowPatient, NeedBoard, NowNeed0);

                }
                if (NowNeed1 != null && NowNeed2 != null)
                {
                    PatientBack(NowPatient, NeedBoard, NowNeed1, NowNeed2);

                }
                //JiFen.Cure++;
                GameObject star0 = Instantiate(star, meetneed);
                star0.transform.localPosition = Vector3.zero;
                star0.transform.localScale = Vector3.zero;
                DG.Tweening.Sequence sequence = DOTween.Sequence();
                sequence.SetDelay(0.7f);
                sequence.Append(star0.transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.OutBack));
                sequence.Append(star0.transform.DOMove(new Vector3(-0.116f, 0.56f, 0) + meetneed.transform.position, 0.4f).SetEase(Ease.OutBack));
                sequence.Append(star0.transform.DOScale(Vector3.zero, 0.1f).SetEase(Ease.OutBack));
                sequence.InsertCallback(1.3f, () =>
                {
                    JiFen.Cure++;
                    Destroy(star0);
                });
                sequence.SetDelay(0.8f);
                sequence.OnKill(CreateNeed);
            }
            else
            {
                startNeed.Clear();
                foreach (var item in NowNeed)
                {
                    startNeed.Add(item);
                }
            }
        }
    }


    public void CheckYaoBao()
    {
        for (int i = 0; i < abscissa - 1; i++)
        {
            for (int j = 0; j < ordinate - 1; j++)
            {
                CheckT_Gan(i, j);
                CheckT_Ma(i, j);
                CheckT_Shao(i, j);
                CheckT_Si(i, j);
                CheckT_BaiJ(i, j);
                CheckT_BaiI(i, j);
                CheckT_Gui(i, j);
                CheckT_Ling(i, j);
                CheckT_ZhuJ(i, j);
                CheckT_ZhuI(i, j);

            }
        }
    }

    public void ChangeCheck(SubModel cur, SubModel tar)
    {
        if (cur == null || tar == null)
        {
            return;
        }
        for (int k = -2; k < 1; k++)
        {
            for (int l = -2; l < 1; l++)
            {
                CheckT_Gan(cur.abscissa + k, cur.ordinate + l);
                CheckT_Ma(cur.abscissa + k, cur.ordinate + l);
                CheckT_Shao(cur.abscissa + k, cur.ordinate + l);
                CheckT_Si(cur.abscissa + k, cur.ordinate + l);
                CheckT_BaiJ(cur.abscissa + k, cur.ordinate + l);
                CheckT_BaiI(cur.abscissa + k, cur.ordinate + l);
                CheckT_Gui(cur.abscissa + k, cur.ordinate + l);
                CheckT_Ling(cur.abscissa + k, cur.ordinate + l);
                CheckT_ZhuJ(cur.abscissa + k, cur.ordinate + l);
                CheckT_ZhuI(cur.abscissa + k, cur.ordinate + l);
            }
        }

        for (int k = -2; k < 1; k++)
        {
            for (int l = -2; l < 1; l++)
            {
                CheckT_Gan(tar.abscissa + k, tar.ordinate + l);
                CheckT_Ma(tar.abscissa + k, tar.ordinate + l);
                CheckT_Shao(tar.abscissa + k, tar.ordinate + l);
                CheckT_Si(tar.abscissa + k, tar.ordinate + l);
                CheckT_BaiJ(tar.abscissa + k, tar.ordinate + l);
                CheckT_BaiI(tar.abscissa + k, tar.ordinate + l);
                CheckT_Gui(tar.abscissa + k, tar.ordinate + l);
                CheckT_Ling(tar.abscissa + k, tar.ordinate + l);
                CheckT_ZhuJ(tar.abscissa + k, tar.ordinate + l);
                CheckT_ZhuI(tar.abscissa + k, tar.ordinate + l);
            }
        }
    }

    private void GetRight()
    {
        NeedChange = false;
        int count = NowContain.Count;
        if (NowNeed.Count == 2)
        {
            for (int i = 0; i < count; i++)
            {
                if (NowContain[i] == NowNeed[0] && !NeedChange)
                {
                    Right1 = ContainObjects[i];
                    NowNeed1.GetComponent<Animator>().SetBool("CanChange", true);
                    NeedChange = true;

                    for (int j = 0; j < count; j++)
                    {
                        if (NowContain[j] == NowNeed[1] && i != j)
                        {
                            Right2 = ContainObjects[j];
                            NowNeed2.GetComponent<Animator>().SetBool("CanChange", true);
                            return;
                        }
                    }



                }
                if (NowContain[i] == NowNeed[1] && !NeedChange)
                {
                    Right1 = ContainObjects[i];
                    NowNeed2.GetComponent<Animator>().SetBool("CanChange", true);
                    NeedChange = true;

                    for (int j = 0; j < count; j++)
                    {
                        if (NowContain[j] == NowNeed[0] && i != j)
                        {
                            Right2 = ContainObjects[j];
                            NowNeed1.GetComponent<Animator>().SetBool("CanChange", true);
                            return;
                        }
                    }

                }

            }
        }
        else if (NowNeed.Count == 1)
        {
            for (int i = 0; i < count; i++)
            {
                if (NowContain[i] == NowNeed[0])
                {
                    Right0 = ContainObjects[i];
                    NowNeed0.GetComponent<Animator>().SetBool("CanChange", true);

                }
            }
        }

    }

    //private void TrailEffect1(int i, int j)
    //{
    //    isTrail++;
    //    GameObject ef = Instantiate(trail, effectManager);
    //    float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
    //    float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
    //    float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3*interval / 2;
    //    float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3*interval / 2;
    //    ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
    //    DG.Tweening.Sequence sequence = DOTween.Sequence();
    //    sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f).SetEase(Ease.OutBack));
    //    sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f).SetEase(Ease.OutBack));
    //    sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f).SetEase(Ease.OutBack));
    //    sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f).SetEase(Ease.OutBack));
    //    sequence.OnKill(HasTrailed);
    //}

    //private void HasTrailed()
    //{
    //    isTrail--;
    //}

    //private void KillElement(int i,int j)
    //{
    //    for (int k = 0; k < 2; k++)
    //    {
    //        for (int l = 0; l < 2; l++)
    //        {
    //            m_AllSubModels[i + k][j + l].isChange = true;
    //            m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
    //        }
    //    }
    //}
    private void CheckT_Gan(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Gan.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Gan.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Gan.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Gan.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Gan.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Gan.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Gan.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Gan.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }

        if (m_CheckT_Gan.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_GanAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Gan);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0&&level!=11&&level!=12&&level!=13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });

            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_GanAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;


            //if (Right1 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Gan && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("GanChange", true);
            //        NeedChange = true;
            //        Right1 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Gan)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("GanChange", true);
            //        Right1 = obj;
            //    }
            //}
            //else if(Right2 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Gan && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("GanChange", true);
            //        NeedChange = true;
            //        Right2 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Gan)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("GanChange", true);
            //        Right2 = obj;
            //    }
            //    CheckNeed();
            //}



            //for (int k = 0; k < 2; k++)
            //{
            //    for (int l = 0; l < 2; l++)
            //    {
            //        m_AllSubModels[i + k][j + l].isChange = true;
            //        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
            //    }
            //}
        }

        m_CheckT_Gan.Clear();
        m_CheckT_Gan.Add(SubModelType.ShengJiang2);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao);
        m_CheckT_Gan.Add(SubModelType.JiuGanCao2);
    }

    private void CheckT_Ma(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Ma.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Ma.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Ma.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Ma.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Ma.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Ma.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Ma.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Ma.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }

        if (m_CheckT_Ma.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_MaAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Ma);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_MaAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Ma.Clear();
        m_CheckT_Ma.Add(SubModelType.MaHuang3);
        m_CheckT_Ma.Add(SubModelType.GuiZhi2);
        m_CheckT_Ma.Add(SubModelType.XingRen2);
        m_CheckT_Ma.Add(SubModelType.JiuGanCao);
    }

    private void CheckT_Shao(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Shao.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Shao.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Shao.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Shao.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Shao.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Shao.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Shao.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Shao.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }

        if (m_CheckT_Shao.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_ShaoAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Shao);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_ShaoAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;


            //if (Right1 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Shao && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("ShaoChange", true);
            //        NeedChange = true;
            //        Right1 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Shao)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("ShaoChange", true);
            //        Right1 = obj;
            //    }
            //}
            //else if (Right2 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Shao && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("ShaoChange", true);
            //        NeedChange = true;
            //        Right2 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Shao)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("ShaoChange", true);
            //        Right2 = obj;
            //    }
            //    CheckNeed();
            //}

            //for (int k = 0; k < 2; k++)
            //{
            //    for (int l = 0; l < 2; l++)
            //    {
            //        m_AllSubModels[i + k][j + l].isChange = true;
            //        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
            //    }
            //}
        }

        m_CheckT_Shao.Clear();
        m_CheckT_Shao.Add(SubModelType.BaiShao2);
        m_CheckT_Shao.Add(SubModelType.JiuGanCao);
        m_CheckT_Shao.Add(SubModelType.JiuGanCao2);
        m_CheckT_Shao.Add(SubModelType.BaiShao);
    }

    private void CheckT_Si(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Si.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Si.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Si.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Si.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Si.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Si.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Si.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Si.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }

        if (m_CheckT_Si.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_SiAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Si);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_SiAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;


            //if (Right1 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Si && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("SiChange", true);
            //        NeedChange = true;
            //        Right1 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Si)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("SiChange", true);
            //        Right1 = obj;
            //    }
            //}
            //else if (Right2 == null)
            //{
            //    if (NowNeed[0] == TangType.T_Si && !NeedChange)
            //    {
            //        NowNeed1.GetComponent<Animator>().SetBool("SiChange", true);
            //        NeedChange = true;
            //        Right2 = obj;
            //    }
            //    else if (NowNeed[1] == TangType.T_Si)
            //    {
            //        NowNeed2.GetComponent<Animator>().SetBool("SiChange", true);
            //        Right2 = obj;
            //    }
            //    CheckNeed();
            //}

            //for (int k = 0; k < 2; k++)
            //{
            //    for (int l = 0; l < 2; l++)
            //    {
            //        m_AllSubModels[i + k][j + l].isChange = true;
            //        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
            //    }
            //}
        }

        m_CheckT_Si.Clear();
        m_CheckT_Si.Add(SubModelType.JiuGanCao);
        m_CheckT_Si.Add(SubModelType.ShengJiang2);
        m_CheckT_Si.Add(SubModelType.FuZi2);
        m_CheckT_Si.Add(SubModelType.FuZi);
    }


    private void CheckT_Ling(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Ling.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Ling.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Ling.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Ling.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Ling.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Ling.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Ling.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Ling.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }

        if (m_CheckT_Ling.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_LingAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Ling);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_LingAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Ling.Clear();
        m_CheckT_Ling.Add(SubModelType.GuiZhi2);
        m_CheckT_Ling.Add(SubModelType.BaiZhu2);
        m_CheckT_Ling.Add(SubModelType.FuLing2);
        m_CheckT_Ling.Add(SubModelType.JiuGanCao);
    }
    private void CheckT_Gui(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j + 1].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 2][j + 1].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 2][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 2][j].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 2][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 2 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 2].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i][j + 2].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i][j + 2].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 2 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 2].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 1][j + 2].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 1][j + 2].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j + 2 < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j + 2].isChange && m_CheckT_Gui.Contains(m_AllSubModels[i + 2][j + 2].subModel))
        {
            m_CheckT_Gui.Remove(m_AllSubModels[i + 2][j + 2].subModel);
        }

        if (m_CheckT_Gui.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 3; k++)
            {
                for (int l = 0; l < 3; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval;

            GameObject obj = Instantiate(m_T_GuiAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 5 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 5 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Gui);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_GuiAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Gui.Clear();
        m_CheckT_Gui.Add(SubModelType.MaHuang);
        m_CheckT_Gui.Add(SubModelType.GuiZhi2);
        m_CheckT_Gui.Add(SubModelType.BaiZhu2);
        m_CheckT_Gui.Add(SubModelType.ZhenShengJiang2);
        m_CheckT_Gui.Add(SubModelType.FuZi);
        m_CheckT_Gui.Add(SubModelType.JiuGanCao2);
        m_CheckT_Gui.Add(SubModelType.ZhiMu2);
        m_CheckT_Gui.Add(SubModelType.BaiShao2);
        m_CheckT_Gui.Add(SubModelType.FangFeng2);
    }
    private void CheckT_BaiJ(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 2 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 2].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i][j + 2].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i][j + 2].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 2 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 2].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 1][j + 2].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 1][j + 2].subModel);
        }

        if (m_CheckT_Bai.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 3; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval;

            GameObject obj = Instantiate(m_T_BaiJAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 5 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Bai);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_BaiJAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Bai.Clear();
        m_CheckT_Bai.Add(SubModelType.FuZi2);
        m_CheckT_Bai.Add(SubModelType.DaZao2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu);
        m_CheckT_Bai.Add(SubModelType.ZhenShengJiang2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu2);
        m_CheckT_Bai.Add(SubModelType.JiuGanCao2);
    }
    private void CheckT_BaiI(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 2][j].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 2][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j + 1].isChange && m_CheckT_Bai.Contains(m_AllSubModels[i + 2][j + 1].subModel))
        {
            m_CheckT_Bai.Remove(m_AllSubModels[i + 2][j + 1].subModel);
        }

        if (m_CheckT_Bai.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 3; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_BaiIAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 5 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Bai);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_BaiIAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Bai.Clear();
        m_CheckT_Bai.Add(SubModelType.FuZi2);
        m_CheckT_Bai.Add(SubModelType.DaZao2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu);
        m_CheckT_Bai.Add(SubModelType.ZhenShengJiang2);
        m_CheckT_Bai.Add(SubModelType.BaiZhu2);
        m_CheckT_Bai.Add(SubModelType.JiuGanCao2);
    }

    private void CheckT_ZhuJ(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 2 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 2].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i][j + 2].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i][j + 2].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 2 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 2].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 1][j + 2].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 1][j + 2].subModel);
        }

        if (m_CheckT_Zhu.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 2; k++)
            {
                for (int l = 0; l < 3; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval / 2;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval;

            GameObject obj = Instantiate(m_T_ZhuJAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 3 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 5 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 2; k++)
                {
                    for (int l = 0; l < 3; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Zhu);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_ZhuJAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Zhu.Clear();
        m_CheckT_Zhu.Add(SubModelType.MaHuang2);
        m_CheckT_Zhu.Add(SubModelType.GuiZhi2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu);
        m_CheckT_Zhu.Add(SubModelType.XingRen2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu2);
        m_CheckT_Zhu.Add(SubModelType.JiuGanCao);
    }
    private void CheckT_ZhuI(int i, int j)
    {
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j < m_AllSubModels[i].Count && !m_AllSubModels[i][j].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i][j].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 1][j].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 1][j].subModel);
        }
        if (i >= 0 && j >= 0 && i < m_AllSubModels.Count && j + 1 < m_AllSubModels[i].Count && !m_AllSubModels[i][j + 1].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i][j + 1].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 1 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 1].Count && !m_AllSubModels[i + 1][j + 1].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 1][j + 1].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 1][j + 1].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 2][j].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 2][j].subModel);
        }
        if (i >= 0 && j >= 0 && i + 2 < m_AllSubModels.Count && j + 1 < m_AllSubModels[i + 2].Count && !m_AllSubModels[i + 2][j + 1].isChange && m_CheckT_Zhu.Contains(m_AllSubModels[i + 2][j + 1].subModel))
        {
            m_CheckT_Zhu.Remove(m_AllSubModels[i + 2][j + 1].subModel);
        }

        if (m_CheckT_Zhu.Count <= 0)
        {
            mainCamera.GetComponent<Physics2DRaycaster>().enabled = false;
            for (int k = 0; k < 3; k++)
            {
                for (int l = 0; l < 2; l++)
                {
                    m_AllSubModels[i + k][j + l].isChange = true;
                    //m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                }
            }
            float x = m_AllSubModels[i][j].transform.localPosition.x + interval;
            float y = m_AllSubModels[i][j].transform.localPosition.y + interval / 2;

            GameObject obj = Instantiate(m_T_ZhuIAsset, m_GameRoot);
            //obj.GetComponent<TangModel>().yaobao.AddComponent<Animation1>();
            Vector3 end = obj.GetComponent<TangModel>().yaobao.transform.localScale;
            obj.GetComponent<TangModel>().yaobao.transform.localScale = Vector3.zero;

            GameObject ef = Instantiate(trail, effectManager);
            float x1 = m_AllSubModels[i][j].transform.localPosition.x - interval / 2;
            float y1 = m_AllSubModels[i][j].transform.localPosition.y - interval / 2;
            float x2 = m_AllSubModels[i][j].transform.localPosition.x + 5 * interval / 2;
            float y2 = m_AllSubModels[i][j].transform.localPosition.y + 3 * interval / 2;
            ef.transform.position = new Vector3(x1, y1, 0) + m_GameRoot.transform.position;
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y2, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x2, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(ef.transform.DOMove(new Vector3(x1, y1, 0) + m_GameRoot.transform.position, 0.2f)/*.SetEase(Ease.OutBack)*/);
            sequence.Append(obj.GetComponent<TangModel>().yaobao.transform.DOScale(end, 0.5f).SetEase(Ease.OutBack));
            sequence.InsertCallback(0.8f, () =>
            {
                for (int k = 0; k < 3; k++)
                {
                    for (int l = 0; l < 2; l++)
                    {
                        //m_AllSubModels[i + k][j + l].isChange = true;
                        m_AllSubModels[i + k][j + l].gameObject.SetActive(false);
                    }
                }
                //Destroy(ef.gameObject);
                NowContain.Add(TangType.T_Zhu);
                JiFen.YaoBaoShu++;
                if (JiFen.YaoBaoShu % 2 == 0 && level != 11 && level != 12 && level != 13)
                {
                    chanZi.number++;
                }
                ContainObjects.Add(obj);
                GetRight();
                if (Right2 != null || Right0 != null)
                {
                    CheckNeed();
                }
                if (!isPeiSong)
                {
                    mainCamera.GetComponent<Physics2DRaycaster>().enabled = true;
                }
            });
            obj.transform.position = new Vector3(x, y, 0) + m_GameRoot.transform.position;
            obj.name = m_T_ZhuIAsset.name;
            obj.GetComponent<TangModel>().x = i;
            obj.GetComponent<TangModel>().y = j;

        }

        m_CheckT_Zhu.Clear();
        m_CheckT_Zhu.Add(SubModelType.MaHuang2);
        m_CheckT_Zhu.Add(SubModelType.GuiZhi2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu);
        m_CheckT_Zhu.Add(SubModelType.XingRen2);
        m_CheckT_Zhu.Add(SubModelType.BaiZhu2);
        m_CheckT_Zhu.Add(SubModelType.JiuGanCao);
    }

    public void Select(int x, int y)
    {
        foreach (var item in m_AllSubModels)
        {
            foreach (var item1 in item)
            {
                if (item1.abscissa == x && item1.ordinate == y)
                {
                    //item1.checkMark.SetActive(true);
                    curSelectSubModel = item1;
                }
                else
                {
                    //item1.checkMark.SetActive(false);
                }
            }
        }
        foreach (var item in m_AllSelectModels)
        {
            foreach (var item1 in item)
            {
                if (item1.abscissa == x && item1.ordinate == y)
                {
                    //item1.checkMark.SetActive(true);
                    item1.Selecting.SetActive(true);
                }
                else
                {
                    //item1.checkMark.SetActive(false);
                    item1.Selecting.SetActive(false);
                }
            }
        }

    }

    public void DontSelect(int x, int y)
    {
        foreach (var item in m_AllSelectModels)
        {
            foreach (var item1 in item)
            {
                if (item1.abscissa == x && item1.ordinate == y)
                {
                    //item1.checkMark.SetActive(true);
                    item1.Selecting.SetActive(false);
                }

            }
        }
    }

    public void SelectActive(int x, int y)
    {
        foreach (var item in m_AllSelectModels)
        {
            foreach (var item1 in item)
            {
                if (item1.abscissa == x && item1.ordinate == y)
                {
                    //item1.checkMark.SetActive(true);
                    item1.Selecting.SetActive(true);
                }

            }
        }
    }

    public void CreateGame()
    {
        for (int i = 0; i < abscissa; i++)
        {
            m_AllSubModels.Add(new List<SubModel>());
            m_AllSelectModels.Add(new List<SelectModel>());
            for (int j = 0; j < ordinate; j++)
            {
                SubModel game = GetRandomSubModel(i, j).GetComponent<SubModel>();
                game.transform.position = new Vector3(i * interval, j * interval, 0) + m_GameRoot.transform.position;
                game.OnInit(this, i, j);
                m_AllSubModels[i].Add(game);

                GameObject brd = Instantiate(NormalBoard, m_GameRoot);
                SelectModel board = brd.GetComponent<SelectModel>();
                board.transform.position = new Vector3(i * interval, j * interval, 0) + m_GameRoot.transform.position;
                board.OnInit(this, i, j);
                brd.name = NormalBoard.name;
                m_AllSelectModels[i].Add(board);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        JiFen.Time += Time.deltaTime;
        timeleft = 120 - JiFen.Time;
        TimeText.GetComponent<TextMeshPro>().text = timeleft.ToString(format: "0");
        CureText.GetComponent<TextMeshPro>().text = JiFen.Cure.ToString();
        if (JiFen.Time >= 120)
        {
            IsTingzhen.play = true;
            //if (TingZhen.JieShu)
            //{
            //    TingZhen.JieShu = false;
            //    if (JiFen.Cure >= Cure3)
            //    {
            //        SceneManager.LoadScene(Three);
            //        if (level == 11)
            //        {
            //            StarIs.star1 = 3;
            //        }
            //        if (level == 12)
            //        {
            //            StarIs.star2 = 3;
            //        }
            //        if (level == 13)
            //        {
            //            StarIs.star3 = 3;
            //        }
            //        if (level == 14)
            //        {
            //            StarIs.star4 = 3;
            //        }
            //    if (level == 21)
            //    {
            //        StarIIs.star1 = 3;
            //    }
            //    if (level == 22)
            //    {
            //        StarIIs.star2 = 3;
            //    }
            //    if (level == 23)
            //    {
            //        StarIIs.star3 = 3;
            //    }
            //    if (level == 24)
            //    {
            //        StarIIs.star4 = 3;
            //    }
            //}
            //    else if (JiFen.Cure >= Cure2)
            //    {
            //        SceneManager.LoadScene(Two);
            //        if (level == 11)
            //        {
            //            StarIs.star1 = 2;
            //        }
            //        if (level == 12)
            //        {
            //            StarIs.star2 = 2;
            //        }
            //        if (level == 13)
            //        {
            //            StarIs.star3 = 2;
            //        }
            //        if (level == 14)
            //        {
            //            StarIs.star4 = 2;
            //        }
            //    if (level == 21)
            //    {
            //        StarIIs.star1 = 2;
            //    }
            //    if (level == 22)
            //    {
            //        StarIIs.star2 = 2;
            //    }
            //    if (level == 23)
            //    {
            //        StarIIs.star3 = 2;
            //    }
            //    if (level == 24)
            //    {
            //        StarIIs.star4 = 2;
            //    }

            //}
            //    else if (JiFen.Cure >= Cure1)
            //    {
            //        SceneManager.LoadScene(One);
            //        if (level == 11)
            //        {
            //            StarIs.star1 = 1;
            //        }
            //        if (level == 12)
            //        {
            //            StarIs.star2 = 1;
            //        }
            //        if (level == 13)
            //        {
            //            StarIs.star3 = 1;
            //        }
            //        if (level == 14)
            //        {
            //            StarIs.star4 = 1;
            //        }
            //    if (level == 21)
            //    {
            //        StarIIs.star1 = 1;
            //    }
            //    if (level == 22)
            //    {
            //        StarIIs.star2 = 1;
            //    }
            //    if (level == 23)
            //    {
            //        StarIIs.star3 = 1;
            //    }
            //    if (level == 24)
            //    {
            //        StarIIs.star4 = 1;
            //    }
            //}
            //    else
            //    {
            //        SceneManager.LoadScene(None);
            //        if (level == 11)
            //        {
            //            StarIs.star1 = 0;
            //        }
            //        if (level == 12)
            //        {
            //            StarIs.star2 = 0;
            //        }
            //        if (level == 13)
            //        {
            //            StarIs.star3 = 0;
            //        }
            //        if (level == 14)
            //        {
            //            StarIs.star4 = 0;
            //        }
            //    if (level == 21)
            //    {
            //        StarIIs.star1 = 0;
            //    }
            //    if (level == 22)
            //    {
            //        StarIIs.star2 = 0;
            //    }
            //    if (level == 23)
            //    {
            //        StarIIs.star3 = 0;
            //    }
            //    if (level == 24)
            //    {
            //        StarIIs.star4 = 0;
            //    }
            //}
            //}

        }
    }

    public void LoadSceneJieSuan()
    {
        if (JiFen.Cure >= Cure3)
        {
            SceneManager.LoadScene(Three);
            if (level == 11)
            {
                StarIs.star1 = 3;
            }
            if (level == 12)
            {
                StarIs.star2 = 3;
            }
            if (level == 13)
            {
                StarIs.star3 = 3;
            }
            if (level == 14)
            {
                StarIs.star4 = 3;
            }
            if (level == 21)
            {
                StarIIs.star1 = 3;
            }
            if (level == 22)
            {
                StarIIs.star2 = 3;
            }
            if (level == 23)
            {
                StarIIs.star3 = 3;
            }
            if (level == 24)
            {
                StarIIs.star4 = 3;
            }
        }
        else if (JiFen.Cure >= Cure2)
        {
            SceneManager.LoadScene(Two);
            if (level == 11)
            {
                StarIs.star1 = 2;
            }
            if (level == 12)
            {
                StarIs.star2 = 2;
            }
            if (level == 13)
            {
                StarIs.star3 = 2;
            }
            if (level == 14)
            {
                StarIs.star4 = 2;
            }
            if (level == 21)
            {
                StarIIs.star1 = 2;
            }
            if (level == 22)
            {
                StarIIs.star2 = 2;
            }
            if (level == 23)
            {
                StarIIs.star3 = 2;
            }
            if (level == 24)
            {
                StarIIs.star4 = 2;
            }

        }
        else if (JiFen.Cure >= Cure1)
        {
            SceneManager.LoadScene(One);
            if (level == 11)
            {
                StarIs.star1 = 1;
            }
            if (level == 12)
            {
                StarIs.star2 = 1;
            }
            if (level == 13)
            {
                StarIs.star3 = 1;
            }
            if (level == 14)
            {
                StarIs.star4 = 1;
            }
            if (level == 21)
            {
                StarIIs.star1 = 1;
            }
            if (level == 22)
            {
                StarIIs.star2 = 1;
            }
            if (level == 23)
            {
                StarIIs.star3 = 1;
            }
            if (level == 24)
            {
                StarIIs.star4 = 1;
            }
        }
        else
        {
            SceneManager.LoadScene(None);
            if (level == 11)
            {
                StarIs.star1 = 0;
            }
            if (level == 12)
            {
                StarIs.star2 = 0;
            }
            if (level == 13)
            {
                StarIs.star3 = 0;
            }
            if (level == 14)
            {
                StarIs.star4 = 0;
            }
            if (level == 21)
            {
                StarIIs.star1 = 0;
            }
            if (level == 22)
            {
                StarIIs.star2 = 0;
            }
            if (level == 23)
            {
                StarIIs.star3 = 0;
            }
            if (level == 24)
            {
                StarIIs.star4 = 0;
            }
        }
    }

    public void ChangePos(SubModel cur, SubModel tar)
    {
        SubModel temp = m_AllSubModels[cur.abscissa][cur.ordinate];
        m_AllSubModels[cur.abscissa][cur.ordinate] = m_AllSubModels[tar.abscissa][tar.ordinate];
        m_AllSubModels[tar.abscissa][tar.ordinate] = temp;

        int x = cur.abscissa;
        int y = cur.ordinate;
        cur.abscissa = tar.abscissa;
        cur.ordinate = tar.ordinate;

        tar.abscissa = x;
        tar.ordinate = y;
    }

    public void ReplaceModel(int x, int y)
    {
        if (x >= abscissa || y >= ordinate)
        {
            return;
        }
        GameObject obj = GetRandomSubModel(x, y);
        SubModel subModel = m_AllSubModels[x][y];
        obj.transform.localPosition = subModel.transform.localPosition;
        m_AllSubModels[x][y] = obj.GetComponent<SubModel>();
        m_AllSubModels[x][y].OnInit(this, x, y);
        Destroy(subModel.gameObject);
    }

    public int IfModelChange(int x, int y)
    {
        if (x >= abscissa || y >= ordinate)
        {
            return 1;
        }
        else if (m_AllSubModels[x][y].isChange == true)
        {
            return 1;
        }
        else { return 0; }
    }
    public void Overlap(SubModel subModel)
    {

        if (subModel.subModel == SubModelType.BaiShao && curSelectSubModel.subModel == SubModelType.BaiShao)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_BaiShao2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_BaiShao2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;

        }
        else if ((subModel.subModel == SubModelType.BaiShao2 && curSelectSubModel.subModel == SubModelType.BaiShao)
            || (subModel.subModel == SubModelType.BaiShao && curSelectSubModel.subModel == SubModelType.BaiShao2)
            || (subModel.subModel == SubModelType.BaiShao2 && curSelectSubModel.subModel == SubModelType.BaiShao2)
            || (subModel.subModel == SubModelType.BaiShao3 && curSelectSubModel.subModel == SubModelType.BaiShao)
            || (subModel.subModel == SubModelType.BaiShao3 && curSelectSubModel.subModel == SubModelType.BaiShao2)
            || (subModel.subModel == SubModelType.BaiShao3 && curSelectSubModel.subModel == SubModelType.BaiShao3)
            || (subModel.subModel == SubModelType.BaiShao && curSelectSubModel.subModel == SubModelType.BaiShao3)
            || (subModel.subModel == SubModelType.BaiShao2 && curSelectSubModel.subModel == SubModelType.BaiShao3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_BaiShao3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_BaiShao3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.BaiZhu && curSelectSubModel.subModel == SubModelType.BaiZhu)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_BaiZhu2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_BaiZhu2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;

        }
        else if ((subModel.subModel == SubModelType.BaiZhu2 && curSelectSubModel.subModel == SubModelType.BaiZhu)
            || (subModel.subModel == SubModelType.BaiZhu && curSelectSubModel.subModel == SubModelType.BaiZhu2)
            || (subModel.subModel == SubModelType.BaiZhu2 && curSelectSubModel.subModel == SubModelType.BaiZhu2)
            || (subModel.subModel == SubModelType.BaiZhu3 && curSelectSubModel.subModel == SubModelType.BaiZhu)
            || (subModel.subModel == SubModelType.BaiZhu3 && curSelectSubModel.subModel == SubModelType.BaiZhu2)
            || (subModel.subModel == SubModelType.BaiZhu3 && curSelectSubModel.subModel == SubModelType.BaiZhu3)
            || (subModel.subModel == SubModelType.BaiZhu && curSelectSubModel.subModel == SubModelType.BaiZhu3)
            || (subModel.subModel == SubModelType.BaiZhu2 && curSelectSubModel.subModel == SubModelType.BaiZhu3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_BaiZhu3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_BaiShao3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.DaZao && curSelectSubModel.subModel == SubModelType.DaZao)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_DaZao2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_DaZao2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;

        }
        else if ((subModel.subModel == SubModelType.DaZao2 && curSelectSubModel.subModel == SubModelType.DaZao)
            || (subModel.subModel == SubModelType.DaZao && curSelectSubModel.subModel == SubModelType.DaZao2)
            || (subModel.subModel == SubModelType.DaZao2 && curSelectSubModel.subModel == SubModelType.DaZao2)
            || (subModel.subModel == SubModelType.DaZao3 && curSelectSubModel.subModel == SubModelType.DaZao)
            || (subModel.subModel == SubModelType.DaZao3 && curSelectSubModel.subModel == SubModelType.DaZao2)
            || (subModel.subModel == SubModelType.DaZao3 && curSelectSubModel.subModel == SubModelType.DaZao3)
            || (subModel.subModel == SubModelType.DaZao && curSelectSubModel.subModel == SubModelType.DaZao3)
            || (subModel.subModel == SubModelType.DaZao2 && curSelectSubModel.subModel == SubModelType.DaZao3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_DaZao3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_DaZao3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.FangFeng && curSelectSubModel.subModel == SubModelType.FangFeng)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FangFeng2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FangFeng2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;

        }
        else if ((subModel.subModel == SubModelType.FangFeng2 && curSelectSubModel.subModel == SubModelType.FangFeng)
            || (subModel.subModel == SubModelType.FangFeng && curSelectSubModel.subModel == SubModelType.FangFeng2)
            || (subModel.subModel == SubModelType.FangFeng2 && curSelectSubModel.subModel == SubModelType.FangFeng2)
            || (subModel.subModel == SubModelType.FangFeng3 && curSelectSubModel.subModel == SubModelType.FangFeng)
            || (subModel.subModel == SubModelType.FangFeng3 && curSelectSubModel.subModel == SubModelType.FangFeng2)
            || (subModel.subModel == SubModelType.FangFeng3 && curSelectSubModel.subModel == SubModelType.FangFeng3)
            || (subModel.subModel == SubModelType.FangFeng && curSelectSubModel.subModel == SubModelType.FangFeng3)
            || (subModel.subModel == SubModelType.FangFeng2 && curSelectSubModel.subModel == SubModelType.FangFeng3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FangFeng3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FangFeng3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.FuLing && curSelectSubModel.subModel == SubModelType.FuLing)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FuLing2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FuLing2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;

        }
        else if ((subModel.subModel == SubModelType.FuLing2 && curSelectSubModel.subModel == SubModelType.FuLing)
            || (subModel.subModel == SubModelType.FuLing && curSelectSubModel.subModel == SubModelType.FuLing2)
            || (subModel.subModel == SubModelType.FuLing2 && curSelectSubModel.subModel == SubModelType.FuLing2)
            || (subModel.subModel == SubModelType.FuLing3 && curSelectSubModel.subModel == SubModelType.FuLing)
            || (subModel.subModel == SubModelType.FuLing3 && curSelectSubModel.subModel == SubModelType.FuLing2)
            || (subModel.subModel == SubModelType.FuLing3 && curSelectSubModel.subModel == SubModelType.FuLing3)
            || (subModel.subModel == SubModelType.FuLing && curSelectSubModel.subModel == SubModelType.FuLing3)
            || (subModel.subModel == SubModelType.FuLing2 && curSelectSubModel.subModel == SubModelType.FuLing3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FuLing3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FuLing3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.JiuGanCao && curSelectSubModel.subModel == SubModelType.JiuGanCao)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_JiuGanCao2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_JiuGanCao2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.JiuGanCao2 && curSelectSubModel.subModel == SubModelType.JiuGanCao)
            || (subModel.subModel == SubModelType.JiuGanCao && curSelectSubModel.subModel == SubModelType.JiuGanCao2)
            || (subModel.subModel == SubModelType.JiuGanCao2 && curSelectSubModel.subModel == SubModelType.JiuGanCao2)
            || (subModel.subModel == SubModelType.JiuGanCao3 && curSelectSubModel.subModel == SubModelType.JiuGanCao)
            || (subModel.subModel == SubModelType.JiuGanCao3 && curSelectSubModel.subModel == SubModelType.JiuGanCao2)
            || (subModel.subModel == SubModelType.JiuGanCao3 && curSelectSubModel.subModel == SubModelType.JiuGanCao3)
            || (subModel.subModel == SubModelType.JiuGanCao && curSelectSubModel.subModel == SubModelType.JiuGanCao3)
            || (subModel.subModel == SubModelType.JiuGanCao2 && curSelectSubModel.subModel == SubModelType.JiuGanCao3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_JiuGanCao3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_JiuGanCao3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.GuiZhi && curSelectSubModel.subModel == SubModelType.GuiZhi)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_GuiZhi2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_GuiZhi2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.GuiZhi2 && curSelectSubModel.subModel == SubModelType.GuiZhi)
            || (subModel.subModel == SubModelType.GuiZhi && curSelectSubModel.subModel == SubModelType.GuiZhi2)
            || (subModel.subModel == SubModelType.GuiZhi2 && curSelectSubModel.subModel == SubModelType.GuiZhi2)
            || (subModel.subModel == SubModelType.GuiZhi3 && curSelectSubModel.subModel == SubModelType.GuiZhi)
            || (subModel.subModel == SubModelType.GuiZhi3 && curSelectSubModel.subModel == SubModelType.GuiZhi2)
            || (subModel.subModel == SubModelType.GuiZhi3 && curSelectSubModel.subModel == SubModelType.GuiZhi3)
            || (subModel.subModel == SubModelType.GuiZhi && curSelectSubModel.subModel == SubModelType.GuiZhi3)
            || (subModel.subModel == SubModelType.GuiZhi2 && curSelectSubModel.subModel == SubModelType.GuiZhi3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_GuiZhi3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_GuiZhi3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.FuZi && curSelectSubModel.subModel == SubModelType.FuZi)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FuZi2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FuZi2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.FuZi2 && curSelectSubModel.subModel == SubModelType.FuZi)
            || (subModel.subModel == SubModelType.FuZi && curSelectSubModel.subModel == SubModelType.FuZi2)
            || (subModel.subModel == SubModelType.FuZi2 && curSelectSubModel.subModel == SubModelType.FuZi2)
            || (subModel.subModel == SubModelType.FuZi3 && curSelectSubModel.subModel == SubModelType.FuZi)
            || (subModel.subModel == SubModelType.FuZi3 && curSelectSubModel.subModel == SubModelType.FuZi2)
            || (subModel.subModel == SubModelType.FuZi3 && curSelectSubModel.subModel == SubModelType.FuZi3)
            || (subModel.subModel == SubModelType.FuZi && curSelectSubModel.subModel == SubModelType.FuZi3)
            || (subModel.subModel == SubModelType.FuZi2 && curSelectSubModel.subModel == SubModelType.FuZi3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_FuZi3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_FuZi3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.ShengJiang && curSelectSubModel.subModel == SubModelType.ShengJiang)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ShengJiang2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ShengJiang2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.ShengJiang2 && curSelectSubModel.subModel == SubModelType.ShengJiang)
            || (subModel.subModel == SubModelType.ShengJiang && curSelectSubModel.subModel == SubModelType.ShengJiang2)
            || (subModel.subModel == SubModelType.ShengJiang2 && curSelectSubModel.subModel == SubModelType.ShengJiang2)
            || (subModel.subModel == SubModelType.ShengJiang3 && curSelectSubModel.subModel == SubModelType.ShengJiang)
            || (subModel.subModel == SubModelType.ShengJiang3 && curSelectSubModel.subModel == SubModelType.ShengJiang2)
            || (subModel.subModel == SubModelType.ShengJiang3 && curSelectSubModel.subModel == SubModelType.ShengJiang3)
            || (subModel.subModel == SubModelType.ShengJiang && curSelectSubModel.subModel == SubModelType.ShengJiang3)
            || (subModel.subModel == SubModelType.ShengJiang2 && curSelectSubModel.subModel == SubModelType.ShengJiang3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ShengJiang3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ShengJiang3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.ZhiMu && curSelectSubModel.subModel == SubModelType.ZhiMu)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ZhiMu2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ZhiMu2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.ZhiMu2 && curSelectSubModel.subModel == SubModelType.ZhiMu)
            || (subModel.subModel == SubModelType.ZhiMu && curSelectSubModel.subModel == SubModelType.ZhiMu2)
            || (subModel.subModel == SubModelType.ZhiMu2 && curSelectSubModel.subModel == SubModelType.ZhiMu2)
            || (subModel.subModel == SubModelType.ZhiMu3 && curSelectSubModel.subModel == SubModelType.ZhiMu)
            || (subModel.subModel == SubModelType.ZhiMu3 && curSelectSubModel.subModel == SubModelType.ZhiMu2)
            || (subModel.subModel == SubModelType.ZhiMu3 && curSelectSubModel.subModel == SubModelType.ZhiMu3)
            || (subModel.subModel == SubModelType.ZhiMu && curSelectSubModel.subModel == SubModelType.ZhiMu3)
            || (subModel.subModel == SubModelType.ZhiMu2 && curSelectSubModel.subModel == SubModelType.ZhiMu3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ZhiMu3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ZhiMu3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.ZhenShengJiang && curSelectSubModel.subModel == SubModelType.ZhenShengJiang)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ZhenShengJiang2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ZhenShengJiang2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.ZhenShengJiang2 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang)
            || (subModel.subModel == SubModelType.ZhenShengJiang && curSelectSubModel.subModel == SubModelType.ZhenShengJiang2)
            || (subModel.subModel == SubModelType.ZhenShengJiang2 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang2)
            || (subModel.subModel == SubModelType.ZhenShengJiang3 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang)
            || (subModel.subModel == SubModelType.ZhenShengJiang3 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang2)
            || (subModel.subModel == SubModelType.ZhenShengJiang3 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang3)
            || (subModel.subModel == SubModelType.ZhenShengJiang && curSelectSubModel.subModel == SubModelType.ZhenShengJiang3)
            || (subModel.subModel == SubModelType.ZhenShengJiang2 && curSelectSubModel.subModel == SubModelType.ZhenShengJiang3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_ZhenShengJiang3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_ZhenShengJiang3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.XingRen && curSelectSubModel.subModel == SubModelType.XingRen)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_XingRen2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_XingRen2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.XingRen2 && curSelectSubModel.subModel == SubModelType.XingRen)
            || (subModel.subModel == SubModelType.XingRen && curSelectSubModel.subModel == SubModelType.XingRen2)
            || (subModel.subModel == SubModelType.XingRen2 && curSelectSubModel.subModel == SubModelType.XingRen2)
            || (subModel.subModel == SubModelType.XingRen3 && curSelectSubModel.subModel == SubModelType.XingRen)
            || (subModel.subModel == SubModelType.XingRen3 && curSelectSubModel.subModel == SubModelType.XingRen2)
            || (subModel.subModel == SubModelType.XingRen3 && curSelectSubModel.subModel == SubModelType.XingRen3)
            || (subModel.subModel == SubModelType.XingRen && curSelectSubModel.subModel == SubModelType.XingRen3)
            || (subModel.subModel == SubModelType.XingRen2 && curSelectSubModel.subModel == SubModelType.XingRen3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_XingRen3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_XingRen3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if (subModel.subModel == SubModelType.MaHuang && curSelectSubModel.subModel == SubModelType.MaHuang)
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_MaHuang2Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_MaHuang2Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }
        else if ((subModel.subModel == SubModelType.MaHuang2 && curSelectSubModel.subModel == SubModelType.MaHuang)
            || (subModel.subModel == SubModelType.MaHuang && curSelectSubModel.subModel == SubModelType.MaHuang2)
            || (subModel.subModel == SubModelType.MaHuang2 && curSelectSubModel.subModel == SubModelType.MaHuang2)
            || (subModel.subModel == SubModelType.MaHuang3 && curSelectSubModel.subModel == SubModelType.MaHuang)
            || (subModel.subModel == SubModelType.MaHuang3 && curSelectSubModel.subModel == SubModelType.MaHuang2)
            || (subModel.subModel == SubModelType.MaHuang3 && curSelectSubModel.subModel == SubModelType.MaHuang3)
            || (subModel.subModel == SubModelType.MaHuang && curSelectSubModel.subModel == SubModelType.MaHuang3)
            || (subModel.subModel == SubModelType.MaHuang2 && curSelectSubModel.subModel == SubModelType.MaHuang3))
        {
            AudioManager.Overlap();
            GameObject obj = Instantiate(m_MaHuang3Asset, m_GameRoot);
            obj.AddComponent<Animation1>();
            obj.name = m_MaHuang3Asset.name;
            obj.transform.localPosition = subModel.transform.localPosition;
            m_AllSubModels[subModel.abscissa][subModel.ordinate] = obj.GetComponent<SubModel>();
            m_AllSubModels[subModel.abscissa][subModel.ordinate].OnInit(this, subModel.abscissa, subModel.ordinate);
            Destroy(subModel.gameObject);
            ReplaceModel(curSelectSubModel.abscissa, curSelectSubModel.ordinate);
            curSelectSubModel = null;
        }

    }

    private GameObject ConnectNeed(TangType type)
    {
        GameObject ojb = null;
        if (type == TangType.T_Gan)
        {
            ojb = Instantiate(pf_T_GanAsset, background);
            ojb.name = pf_T_GanAsset.name;
        }
        if (type == TangType.T_Ma)
        {
            ojb = Instantiate(pf_T_MaAsset, background);
            ojb.name = pf_T_MaAsset.name;
        }
        if (type == TangType.T_Shao)
        {
            ojb = Instantiate(pf_T_ShaoAsset, background);
            ojb.name = pf_T_ShaoAsset.name;
        }
        if (type == TangType.T_Si)
        {
            ojb = Instantiate(pf_T_SiAsset, background);
            ojb.name = pf_T_SiAsset.name;
        }
        if (type == TangType.T_Bai)
        {
            ojb = Instantiate(pf_T_BaiAsset, background);
            ojb.name = pf_T_BaiAsset.name;
        }
        if (type == TangType.T_Gui)
        {
            ojb = Instantiate(pf_T_GuiAsset, background);
            ojb.name = pf_T_GuiAsset.name;
        }
        if (type == TangType.T_Ling)
        {
            ojb = Instantiate(pf_T_LingAsset, background);
            ojb.name = pf_T_LingAsset.name;
        }
        if (type == TangType.T_Zhu)
        {
            ojb = Instantiate(pf_T_ZhuAsset, background);
            ojb.name = pf_T_ZhuAsset.name;
        }
        return ojb;
    }

    private string SearchName(TangType type)
    {
        string name = null;
        if (type == TangType.T_Gan)
        {
            name = "¸Ê²Ý¸É½ªÌÀ";
        }
        if (type == TangType.T_Ma)
        {
            name = "Âé»ÆÌÀ";
        }
        if (type == TangType.T_Shao)
        {
            name = "ÉÖÒ©¸Ê²ÝÌÀ";
        }
        if (type == TangType.T_Si)
        {
            name = "ËÄÄæÌÀ";
        }
        return name;
    }
}




