using System;
using UnityEngine;
using YG;

public class RewardedJetpack : MonoBehaviour
{
    [SerializeField] JetPackController jetpackController;
    private void OnEnable()
    {
        YG2.onRewardAdv += OnRewarded;
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= OnRewarded;
    }

    private void OnRewarded(string obj)
    {
        if(obj == "Jetpack")
        {
            jetpackController.gameObject.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
