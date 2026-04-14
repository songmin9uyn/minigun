using UnityEngine;

public class Character : MonoBehaviour
{

    public float MaxHP = 3;
    public GameObject HPGauge;
    float HP;
    float HPMaxwidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HP = MaxHP;
        
        if(HPGauge != null)
        {
            HPMaxwidth = HPGauge.GetComponent<RectTransform>().sizeDelta.x;
        }
        
    }

    public void Initialize()
    {
        HP = MaxHP;
    }



    /*
     * 살아있으면 true를 리턴한다
     */

    public bool Hit(float damage)
    {
        HP -= damage;

        if(HP < 0)
        {
            HP = 0;
        }

        if(HPGauge != null)
        {
            HPGauge.GetComponent<RectTransform>().sizeDelta = new Vector2(HP / MaxHP * HPMaxwidth, HPGauge.GetComponent<RectTransform>().sizeDelta.y);
        }

        return HP > 0;
    }

}
