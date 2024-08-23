using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioSource ads;
    public static AudioClip trans;
    public static AudioClip overlap;
    public static AudioClip meet;

    private void Awake()
    {
        ads = GetComponent<AudioSource>();
        trans = Resources.Load<AudioClip>("AudioAssets/trans");
        overlap = Resources.Load<AudioClip>("AudioAssets/overlap");
        meet = Resources.Load<AudioClip>("AudioAssets/Meet");

    }
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void Trans()
    {
        ads.PlayOneShot(trans);
    }
    public static void Overlap()
    {
        ads.PlayOneShot(overlap);
    }
    public static void Meet()
    {
        ads.PlayOneShot(meet);
    }
}
