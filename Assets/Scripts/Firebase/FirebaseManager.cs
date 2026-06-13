using System;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;

    private FirebaseAuth auth;
    private DatabaseReference db;

    public FirebaseUser currentUser;

    public bool IsReady;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            if (task.Result == DependencyStatus.Available)
            {
                auth = FirebaseAuth.DefaultInstance;
                db = FirebaseDatabase.DefaultInstance.RootReference;
                currentUser = auth.CurrentUser;
                IsReady = true;
            }
            else
            {
                Debug.LogError("Firebase setup failed: " + task.Result);
            }
        });
    }

    public void SignUp(string email, string password, Action<string> onError, Action onSuccess)
    {
        if (auth == null)
        {
            onError("Not connected yet.");
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task => {
            if (task.IsFaulted)
            {
                onError(task.Exception.InnerException.Message);
                return;
            }

            currentUser = task.Result.User;
            onSuccess();
        });
    }

    public void Login(string email, string password, Action<string> onError, Action onSuccess)
    {
        if (auth == null)
        {
            onError("Firebase is not ready yet. Please wait a moment.");
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task => {
            if (task.IsFaulted)
            {
                Debug.LogError("Login failed: " + task.Exception.InnerException.Message);
                onError("Invalid email or password.");
                return;
            }

            currentUser = task.Result.User;
            onSuccess();
        });
    }

    public void Logout()
    {
        auth.SignOut();
        currentUser = null;
    }

    public void SaveSchedule(string day, string type, string duration)
    {
        if (db == null || currentUser == null)
        {
            return;
        }

        string path = "users/" + currentUser.UserId + "/schedule/" + day;
        db.Child(path).Child("type").SetValueAsync(type).ContinueWithOnMainThread(t => {
            if (t.IsFaulted) Debug.LogError("Save type failed: " + t.Exception.Message);
        });
        db.Child(path).Child("duration").SetValueAsync(duration).ContinueWithOnMainThread(t => {
            if (t.IsFaulted) Debug.LogError("Save duration failed: " + t.Exception.Message);
        });
    }

    public void ClearAllSchedules(Action onComplete)
    {
        if (db == null || currentUser == null)
        {
            onComplete();
            return;
        }

        db.Child("users/" + currentUser.UserId + "/schedule").RemoveValueAsync().ContinueWithOnMainThread(t => {
            if (t.IsFaulted) Debug.LogError("Clear schedules failed: " + t.Exception.Message);
            onComplete();
        });
    }

    public void LoadAllSchedules(Action<Dictionary<string, string[]>> onLoaded)
    {
        if (db == null || currentUser == null)
        {
            onLoaded(null);
            return;
        }

        db.Child("users/" + currentUser.UserId + "/schedule").GetValueAsync().ContinueWithOnMainThread(task => {
            if (task.IsFaulted || !task.Result.Exists)
            {
                onLoaded(null);
                return;
            }

            var result = new Dictionary<string, string[]>();
            foreach (var day in task.Result.Children)
            {
                string type = day.Child("type").Value?.ToString() ?? "";
                string duration = day.Child("duration").Value?.ToString();
                result[day.Key] = new string[] { type, duration };
            }
            onLoaded(result);
        });
    }

    public void LoadSchedule(string day, Action<string, string> onLoaded)
    {
        if (db == null || currentUser == null)
        {
            onLoaded("", "");
            return;
        }

        string path = "users/" + currentUser.UserId + "/schedule/" + day;
        db.Child(path).GetValueAsync().ContinueWithOnMainThread(task => {
            if (task.IsFaulted || !task.Result.Exists)
            {
                onLoaded("", "");
                return;
            }

            string type = task.Result.Child("type").Value?.ToString() ?? "";
            string duration = task.Result.Child("duration").Value?.ToString() ?? "";
            onLoaded(type, duration);
        });
    }
}
