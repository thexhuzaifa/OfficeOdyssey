
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirebaseLeaderboard : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_Text statusText;
    public TMP_Text leaderboardText;

    private FirebaseAuth auth;
    private FirebaseFirestore db;
    private FirebaseUser user;

    public bool IsReady { get; private set; }
    public string PlayerUID => user != null ? user.UserId : "";


    private static FirebaseLeaderboard instance;
    public static FirebaseLeaderboard Instance => instance;

    public GameObject scoreboardUI;
    public GameObject profileUI;     // the panel that opens
    public TMP_Text profileText;     // text inside that panel

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private async void Start()
    {
        IsReady = false;
        SetStatus("Connecting to Firebase...");

        try
        {
            var dependencyStatus =
                await FirebaseApp.CheckAndFixDependenciesAsync();

            if (dependencyStatus != DependencyStatus.Available)
            {
                SetStatus("Firebase dependencies unavailable.");
                Debug.LogError(dependencyStatus);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;

            // Reuse the cached anonymous account if available.
            if (auth.CurrentUser != null)
            {
                user = auth.CurrentUser;
            }
            else
            {
                var result = await auth.SignInAnonymouslyAsync();
                user = result.User;
            }

            IsReady = true;
            SetStatus("Connected! Player ID: " + user.UserId);

            await CreatePlayerIfNeeded();
        }
        catch (Exception e)
        {
            SetStatus("Firebase connection failed.");
            Debug.LogException(e);
        }
    }

    private async Task CreatePlayerIfNeeded()
    {
        DocumentReference doc =
            db.Collection("players").Document(user.UserId);

        DocumentSnapshot snapshot = await doc.GetSnapshotAsync();

        string savedName;

        if (snapshot.Exists)
        {
            // Load the existing username.
            if (snapshot.ContainsField("username"))
            {
                savedName = snapshot.GetValue<string>("username");
            }
            else
            {
                savedName = "Player" + user.UserId.Substring(0, 6);
                await doc.UpdateAsync("username", savedName);
            }
        }
        else
        {
            // Create a new player for the first time.
            savedName = "Player" + user.UserId.Substring(0, 6);

            var data = new Dictionary<string, object>
        {
            { "uid", user.UserId },
            { "username", savedName },
            { "highScore", 0L }
        };

            await doc.SetAsync(data);
        }

        // Display the saved username in the input field.
        if (usernameInput != null)
        {
            usernameInput.SetTextWithoutNotify(savedName);
        }
    }

    public async void SaveUsername()
    {
        if (!IsReady) return;

        string newName = usernameInput.text.Trim();

        if (newName.Length < 3 || newName.Length > 16)
        {
            SetStatus("Username must be 3-16 characters.");
            return;
        }

        try
        {
            var data = new Dictionary<string, object>
            {
                { "username", newName }
            };

            await db.Collection("players")
                .Document(user.UserId)
                .UpdateAsync(data);

            SetStatus("Username saved!");
            //await LoadLeaderboard();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            SetStatus("Could not save username.");
        }
    }


    public async void SubmitScore(int score)
    {
        if (!IsReady || user == null || db == null)
        {
            Debug.LogError("Firebase is not ready. Score not submitted.");
            return;
        }

        if (score < 0)
        {
            Debug.LogError("Score cannot be negative.");
            return;
        }

        try
        {
            DocumentReference doc = db.Collection("players")
                .Document(user.UserId);

            // Read the player's existing document.
            DocumentSnapshot snapshot = await doc.GetSnapshotAsync();

            if (!snapshot.Exists)
            {
                Debug.LogError("Player document does not exist!");
                return;
            }

            long oldScore = snapshot.ContainsField("highScore")
                ? snapshot.GetValue<long>("highScore")
                : 0L;

            // Update only if the new score is higher.
            if (score > oldScore)
            {
                await doc.UpdateAsync("highScore", (long)score);
                Debug.Log("New high score saved: " + score);
            }
            else
            {
                Debug.Log("Existing high score is higher. No update needed.");
            }

            //await LoadLeaderboard();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Score submission failed: " + e);
        }
    }


    public async void LoadLeaderboard()
    {
        if (!IsReady) return;

        try
        {
            scoreboardUI.SetActive(true);
            Query query = db.Collection("players")
                .OrderByDescending("highScore")
                .Limit(50);

            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            StringBuilder output = new StringBuilder();
            //output.AppendLine("TOP 50 PLAYERS");
            //output.AppendLine("--------------------");

            int rank = 1;

            foreach (DocumentSnapshot doc in snapshot.Documents)
            {
                string name = doc.ContainsField("username")
                    ? doc.GetValue<string>("username")
                    : "Player";

                long score = doc.ContainsField("highScore")
                    ? doc.GetValue<long>("highScore")
                    : 0L;

                output.AppendLine(
                    rank + ". " + name + " - " + score);

                rank++;
            }

            leaderboardText.text = output.ToString();
            SetStatus("Leaderboard updated.");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            SetStatus("Could not load leaderboard.");
        }
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }


    public async void PlayGame()
    {
        if (!IsReady || user == null)
        {
            SetStatus("Please wait for Firebase to connect.");
            return;
        }

        string playerName = usernameInput.text.Trim();

        if (playerName.Length < 3 || playerName.Length > 16)
        {
            SetStatus("Username must be 3-16 characters.");
            return;
        }

        try
        {
            DocumentReference doc = db.Collection("players")
                .Document(user.UserId);

            await doc.UpdateAsync(
                "username", playerName
            );

            SetStatus("Username saved! Starting game...");

            // Change 1 to your actual gameplay scene index.
            //SceneManager.LoadScene(1);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            SetStatus("Could not save username. Please try again.");
        }
    }



    public void BindHomeUI(
        TMP_InputField input,
        TMP_Text status,
        TMP_Text leaderboard)
    {
        usernameInput = input;
        statusText = status;
        leaderboardText = leaderboard;

        // Restore the saved username if Firebase is ready.
        if (IsReady && usernameInput != null && user != null)
        {
            RestoreUsername();
        }

        if (IsReady)
        {
            SetStatus("Connected! Player ID: " + PlayerUID);
        }
    }

    private async void RestoreUsername()
    {
        if (!IsReady || user == null || usernameInput == null)
            return;

        try
        {
            DocumentSnapshot snapshot = await db
                .Collection("players")
                .Document(user.UserId)
                .GetSnapshotAsync();

            if (usernameInput == null || !snapshot.Exists)
                return;

            if (snapshot.ContainsField("username"))
            {
                usernameInput.SetTextWithoutNotify(
                    snapshot.GetValue<string>("username"));
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Could not restore username: " + e.Message);
            SetStatus("Could not load username.");
        }
    }


    public void closeScoreboard()
    {
        
        scoreboardUI.SetActive(false);
        
    }

    public async void ShowProfile()
    {
        if (!IsReady || user == null || db == null)
        {
            SetStatus("Please wait for Firebase to connect.");
            return;
        }

        if (profileUI.activeSelf)
        {
            if (profileUI != null) profileUI.SetActive(false);
        }
        else
        {
            if (profileUI != null) profileUI.SetActive(true);
        }
        
        if (profileText != null) profileText.text = "Loading...";

        try
        {
            DocumentSnapshot snapshot = await db
                .Collection("players")
                .Document(user.UserId)
                .GetSnapshotAsync();

            string name = "Player";
            long score = 0L;

            if (snapshot.Exists)
            {
                if (snapshot.ContainsField("username"))
                    name = snapshot.GetValue<string>("username");

                if (snapshot.ContainsField("highScore"))
                    score = snapshot.GetValue<long>("highScore");
            }

            if (profileText != null)
            {
                profileText.text =
                    "Name: " + name + "\n" +
                    "Score: " + score + "\n" +
                    "UID: " + user.UserId;
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            if (profileText != null) profileText.text = "Could not load profile.";
        }
    }

 /*   public void CloseProfile()
    {
        if (profileUI != null) profileUI.SetActive(false);
    }

    // Call this from your home screen script if the UI lives in a scene
    // that reloads (same idea as BindHomeUI).
    public void BindProfileUI(GameObject panel, TMP_Text text)
    {
        profileUI = panel;
        profileText = text;
    }*/

}
