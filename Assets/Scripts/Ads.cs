using System.Runtime.InteropServices;
using UnityEngine;

public class Ads : MonoBehaviour
{
#if UNITY_IOS
    [DllImport("__Internal")]
    private static extern void _requestIDFA();
    private void DelayIDFA()
    {
#if !UNITY_EDITOR
        _requestIDFA();
#endif
    }
#endif

    [SerializeField] AdManager _adManager;
    [SerializeField]
    private Title TitleManager;
    private bool _bannerDisplayed = false;
    private bool _interstitialDisplayed = false;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("DelayIDFA", 1);

        if (!_bannerDisplayed)
        {
            StartCoroutine(_adManager.ShowBannerAdsAsync());
            //コルーチンでバナー広告表示
            _bannerDisplayed = true; //バナー広告表示済にする
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (TitleManager.Ads_Mobvie)
        {
            //IsLoadedInterstitial で広告表示の準備が出来ているか確認
            if (!_interstitialDisplayed && _adManager.IsLoadedInterstitial)
            {
                Debug.Log("動画広告_if文");
                _adManager.ShowInterstitialAds(); //動画広告表示
                _interstitialDisplayed = true; //動画広告表示済にする
                TitleManager.Ads_MobvieEnd = true;
            }
        }
    }
}
