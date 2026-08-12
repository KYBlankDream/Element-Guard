using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OreAddMoneyTip : MonoBehaviour
{
    TextMeshProUGUI moneyNum;
    void Start()
    {
        StartCoroutine(AddMoneyTipYieldDisable());

        moneyNum = this.transform.FindSon("MoneyNum").GetComponent<TextMeshProUGUI>();
    }


    private void Update()
    {
        this.transform.position = this.transform.position + Vector3.up * Time.deltaTime;
    }


    IEnumerator AddMoneyTipYieldDisable()
    {
        float ran = Random.Range(1, 2.5f);
        yield return new WaitForSeconds(ran);
        Destroy(this.gameObject);
    }


    public void ChangeMoneyNum(int num)
    {
        moneyNum.text = num.ToString();
    }
}
