using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndOfDaySummaryScript : MonoBehaviour
{
    [SerializeField] GameObject FishFlakesCollected;
    [SerializeField] GameObject TimeReward;
    [SerializeField] GameObject Packages;
    [SerializeField] GameObject PackagesLost;
    [SerializeField] GameObject Earned;
    [SerializeField] GameObject Total;

    public void CalculateSummary(int collectedFlakes, int timeReward, int packageRewards, int totalPackageFlakes)
    {
        int timeRewardValue = GameManager.instance.timeRemaining * 15; //15 fishflakes for each second
        int packagesLostValue = packageRewards - totalPackageFlakes;
        int earnedValue = collectedFlakes + timeRewardValue + packageRewards + packagesLostValue;
        int total = GameManager.instance.TotalFishFlakes + earnedValue;
        if (total < 0)
        {
            total = 0;
        }
        GameManager.instance.TotalFishFlakes = total;

        FishFlakesCollected.GetComponent<TextMeshProUGUI>().text = $"{collectedFlakes}";
        TimeReward.GetComponent<TextMeshProUGUI>().text = $"{timeRewardValue}";
        Packages.GetComponent<TextMeshProUGUI>().text = $"{packageRewards}";
        PackagesLost.GetComponent<TextMeshProUGUI>().text = $"{packagesLostValue}";
        /*Earned.GetComponent<TextMeshProUGUI>().text = $"{earnedValue}";
        Total.GetComponent<TextMeshProUGUI>().text = $"{total}";*/ //Unused statistics
    }

    public void StartDay()
    {
        GameManager.instance.switchState(GameManager.GameState.game);
    }
}
