using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum E_Weather_Type
{
    Sunny,
    Rainy,
    Snowy,
}

public class WeatherMgr : MonoBehaviour
{
    #region 单例
    private static WeatherMgr instance;

    public static WeatherMgr Instance;

    private WeatherMgr() { }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    #endregion

    public Dictionary<E_Weather_Type, int> WeatherDic = new Dictionary<E_Weather_Type, int>() 
    {
    { E_Weather_Type.Sunny, 20},
    { E_Weather_Type.Rainy, 20},
    { E_Weather_Type.Snowy, 20}
    };

    public float chengeWeatherTime_Max = 120f;
    public float chengeWeatherTime_Min = 30f;
    [SerializeField]
    float nextChangeTime;
    public float weatherchengeTime;

    public GameObject nowWeatherEffObj;
    public GameObject ForgObj;
    SpriteRenderer ForgSpriteRenderer;
    public float ForgAlphaChangeSpeed;
    float ForgAlpha;

    bool isForg;
    // Start is called before the first frame update
    void Start()
    {
        nextChangeTime = Random.Range(chengeWeatherTime_Min, chengeWeatherTime_Max);
        ForgSpriteRenderer= ForgObj.GetComponent<SpriteRenderer>();
        isForg = false;
    }

    // Update is called once per frame
    void Update()
    {
        nextChangeTime -= Time.deltaTime;
        if (nextChangeTime <= 0)
        {
            E_Weather_Type newWeather = GetRandomWeather();
            ChengeWeather(newWeather);
            Debug.Log("天气变更为：" + newWeather);
            nextChangeTime = Random.Range(chengeWeatherTime_Min, chengeWeatherTime_Max);
        }

        if(isForg)
        {
            if(ForgAlpha < 0.1f)
            {
                ForgAlpha += ForgAlphaChangeSpeed * Time.deltaTime;
                ForgAlpha = Mathf.Clamp(ForgAlpha, 0, 0.1f);
                ForgSpriteRenderer.color = new Color(ForgSpriteRenderer.color.r, ForgSpriteRenderer.color.g, ForgSpriteRenderer.color.b, ForgAlpha);
            }
        }
        else
        {
            if(ForgAlpha > 0f)
            {
                ForgAlpha -= ForgAlphaChangeSpeed * Time.deltaTime;
                ForgAlpha = Mathf.Clamp(ForgAlpha, 0, 0.1f);
                ForgSpriteRenderer.color = new Color(ForgSpriteRenderer.color.r, ForgSpriteRenderer.color.g, ForgSpriteRenderer.color.b, ForgAlpha);
            }
        }
    }

    public E_Weather_Type GetRandomWeather()
    {
        int totalWeight = 0;
        foreach (var weight in WeatherDic.Values)
        {
            totalWeight += weight;
        }
        int randomValue = Random.Range(0, totalWeight);
        int cumulativeWeight = 0;
        foreach (var kvp in WeatherDic)
        {
            cumulativeWeight += kvp.Value;
            if (randomValue < cumulativeWeight)
            {
                return kvp.Key;
            }
        }
        return E_Weather_Type.Sunny;
    }

    public void ChengeWeather(E_Weather_Type weatherType)
    {
        if (nowWeatherEffObj != null)
        {
            ParticleSystem ps = nowWeatherEffObj.GetComponent<ParticleSystem>();//得脚本对象上的粒子系统组件
            StartCoroutine(ChengeWeatherWorkCoroutine(ps, weatherchengeTime, weatherType));//开启协程淡出并销毁当前天气特效对象
        }
        else
        {
            StartCoroutine(ChengeWeatherWorkCoroutine(null, weatherchengeTime, weatherType));//直接切换天气
        }
    }

    private IEnumerator ChengeWeatherWorkCoroutine(ParticleSystem ps, float duration, E_Weather_Type newWeather)
    {
        if(ps != null)
        {
            //粒子系统
            var main = ps.main;
            float startAlpha = main.startColor.color.a;
            float timer = 0f;
            while (timer < duration)
            {
                timer += Time.deltaTime;
                float newAlpha = Mathf.Lerp(startAlpha, 0f, timer / duration);
                main.startColor = new Color(main.startColor.color.r, main.startColor.color.g, main.startColor.color.b, newAlpha);
                yield return null;
            }
            Destroy(ps.gameObject);//销毁当前天气特效对象
        }
        if (isForg == true) SwichForg();
        nowWeatherEffObj = null;
        SetWeather(newWeather);
    }

    public void SetWeather(E_Weather_Type weatherType)
    {
        switch (weatherType)
        {
            case E_Weather_Type.Sunny:
                break;
            case E_Weather_Type.Rainy:
                if(isForg == false) SwichForg();
                nowWeatherEffObj = GameObject.Instantiate(Resources.Load<GameObject>("Particle System/毛毛细雨"));
                break;
            case E_Weather_Type.Snowy:
                if(isForg == false) SwichForg();
                nowWeatherEffObj = GameObject.Instantiate(Resources.Load<GameObject>("Particle System/飘雪"));
                break;
            default:
                break;
        }
    }

    public void SwichForg()
    {
        if (isForg)
        {
            isForg = false;
        }
        else
        {
            isForg = true;
        }
    }
}
