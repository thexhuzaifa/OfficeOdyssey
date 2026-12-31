
using TMPro;
using UnityEngine;

public class HomeLeaderboardUI : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_Text statusText;
    public TMP_Text leaderboardText;
    public GameObject scoreboardUI;
    public GameObject profileUI;     // the panel that opens
    public TMP_Text profileText;     // text inside that panel

    private void Start()
    {
        if (FirebaseLeaderboard.Instance != null)
        {
            FirebaseLeaderboard.Instance.BindHomeUI(
                usernameInput,
                statusText,
                leaderboardText
            );

            FirebaseLeaderboard.Instance.scoreboardUI = scoreboardUI;
            FirebaseLeaderboard.Instance.profileUI = profileUI;
            FirebaseLeaderboard.Instance.profileText = profileText;
            // Refresh leaderboard when Home Screen opens.
            //FirebaseLeaderboard.Instance.LoadLeaderboard();
        }
    }

    public void showLeaderboard()
    {
        FirebaseLeaderboard.Instance.LoadLeaderboard();
    }

    public void closeLeaderboard()
    {
        FirebaseLeaderboard.Instance.closeScoreboard();
    }

    public void playGame()
    {
        FirebaseLeaderboard.Instance.PlayGame();
    }

    public void openAchievement()
    {
        FirebaseLeaderboard.Instance.ShowProfile();
    }
}
