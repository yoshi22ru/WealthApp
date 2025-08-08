using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

public class Button : MonoBehaviour
{
    public void InvestScene()
    {
        SceneManager.LoadScene("Invest");
    }
    public void HomeScene()
    {
        SceneManager.LoadScene("Home");
    }

    public void BalanceScene()
    {
        SceneManager.LoadScene("Balance");
    }
}
