using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class WorkoutUIController : MonoBehaviour
{
    private VisualElement loginPage;
    private VisualElement workoutPage;
    private VisualElement schedulePage;
    private VisualElement settingsPage;
    private VisualElement mainContainer;

    private TextField emailInput;
    private TextField passwordInput;

    private Label loginErrorLabel;
    private Label loginSuccessLabel;

    private SliderInt sleepSlider;
    private SliderInt energySlider;
    private SliderInt mealSlider;
    private SliderInt sorenessSlider;
    private Label sleepValueLabel;
    private Label energyValueLabel;
    private Label mealValueLabel;
    private Label sorenessValueLabel;
    private Label resultLabel;

    private Button loginButton;
    private Button signupButton;
    private Button logoutBtn;
    private Button calcButton;
    private Button goToScheduleButton;
    private Button goToSettingsButton;

    private VisualElement scheduleViewContainer;
    private VisualElement scheduleEditContainer;

    private DropdownField scheduleDayDropdown;
    private DropdownField scheduleTypeInput;
    private TextField scheduleDurationInput;
    private Button saveBtn;
    private Button backBtn;
    private Button editScheduleButton;
    private Button doneEditingButton;
    private Label todayScheduleLabel;
    private Label savedScheduleLabel;
    private VisualElement weekOverviewContainer;

    private Toggle darkModeToggle;
    private Button resetDataButton;
    private Button settingsBackBtn;
    private Label settingsMessageLabel;
    private Label userEmailLabel;

    private bool _resetPending;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        mainContainer = root.Q<VisualElement>("MainContainer");
        loginPage = root.Q<VisualElement>("LoginPage");
        workoutPage = root.Q<VisualElement>("WorkoutPage");
        schedulePage = root.Q<VisualElement>("SchedulePage");
        settingsPage = root.Q<VisualElement>("SettingsPage");

        emailInput = root.Q<TextField>("UsernameInput");
        passwordInput = root.Q<TextField>("PasswordInput");

        loginErrorLabel = root.Q<Label>("LoginErrorLabel");
        loginSuccessLabel = root.Q<Label>("LoginSuccessLabel");

        sleepSlider = root.Q<SliderInt>("sleepSlider");
        energySlider = root.Q<SliderInt>("energySlider");
        mealSlider = root.Q<SliderInt>("mealSlider");
        sorenessSlider = root.Q<SliderInt>("sorenessSlider");
        sleepValueLabel = root.Q<Label>("sleepValueLabel");
        energyValueLabel = root.Q<Label>("energyValueLabel");
        mealValueLabel = root.Q<Label>("mealValueLabel");
        sorenessValueLabel = root.Q<Label>("sorenessValueLabel");
        resultLabel = root.Q<Label>("resultLabel");

        loginButton = root.Q<Button>("LoginButton");
        signupButton = root.Q<Button>("SignupButton");
        logoutBtn = root.Q<Button>("WorkoutLogoutButton");
        calcButton = root.Q<Button>("calculateButton");
        goToScheduleButton = root.Q<Button>("GoToScheduleButton");
        goToSettingsButton = root.Q<Button>("GoToSettingsButton");

        scheduleViewContainer = root.Q<VisualElement>("ScheduleViewContainer");
        scheduleEditContainer = root.Q<VisualElement>("ScheduleEditContainer");

        scheduleDayDropdown = root.Q<DropdownField>("ScheduleDayDropdown");
        scheduleTypeInput = root.Q<DropdownField>("ScheduleTypeInput");
        scheduleDurationInput = root.Q<TextField>("ScheduleDurationInput");
        saveBtn = root.Q<Button>("SaveScheduleButton");
        backBtn = root.Q<Button>("BackToWorkoutButton");
        editScheduleButton = root.Q<Button>("EditScheduleButton");
        doneEditingButton = root.Q<Button>("DoneEditingButton");
        todayScheduleLabel = root.Q<Label>("TodayScheduleLabel");
        savedScheduleLabel = root.Q<Label>("SavedScheduleLabel");
        weekOverviewContainer = root.Q<VisualElement>("WeekOverviewContainer");

        darkModeToggle = root.Q<Toggle>("DarkModeToggle");
        resetDataButton = root.Q<Button>("ResetDataButton");
        settingsBackBtn = root.Q<Button>("SettingsBackButton");
        settingsMessageLabel = root.Q<Label>("SettingsMessageLabel");
        userEmailLabel = root.Q<Label>("UserEmailLabel");

        if (loginPage == null || workoutPage == null)
        {
            Debug.LogError("Pages not found in UI document.");
            return;
        }

        scheduleDayDropdown.choices = new List<string>
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };
        scheduleDayDropdown.value = "Monday";
        scheduleDayDropdown.RegisterValueChangedCallback(OnScheduleDayChanged);

        scheduleTypeInput.choices = new List<string>
        {
            "Push", "Pull", "Legs", "Cardio", "Rest"
        };

        sleepValueLabel.text = sleepSlider.value.ToString();
        energyValueLabel.text = energySlider.value.ToString();
        mealValueLabel.text = mealSlider.value.ToString();
        sorenessValueLabel.text = sorenessSlider.value.ToString();

        sleepSlider.RegisterValueChangedCallback(OnSleepChanged);
        energySlider.RegisterValueChangedCallback(OnEnergyChanged);
        mealSlider.RegisterValueChangedCallback(OnMealChanged);
        sorenessSlider.RegisterValueChangedCallback(OnSorenessChanged);

        bool darkMode = PlayerPrefs.GetInt("DarkMode", 1) == 1;
        darkModeToggle.value = darkMode;
        ApplyTheme(darkMode);
        darkModeToggle.RegisterValueChangedCallback(OnDarkModeToggled);

        loginButton.clicked += TryLogin;
        signupButton.clicked += CreateAccount;
        logoutBtn.clicked += Logout;
        calcButton.clicked += CalculateWorkout;
        goToScheduleButton.clicked += GoToSchedule;
        goToSettingsButton.clicked += GoToSettings;
        saveBtn.clicked += SaveSchedule;
        backBtn.clicked += BackToWorkout;
        editScheduleButton.clicked += ShowEditMode;
        doneEditingButton.clicked += ShowViewMode;
        resetDataButton.clicked += ResetAppData;
        settingsBackBtn.clicked += BackToWorkout;

        resultLabel.style.display = DisplayStyle.None;

        SwitchToPage(loginPage);
    }

    private void OnDisable()
    {
        loginButton.clicked -= TryLogin;
        signupButton.clicked -= CreateAccount;
        calcButton.clicked -= CalculateWorkout;
        goToScheduleButton.clicked -= GoToSchedule;
        goToSettingsButton.clicked -= GoToSettings;
        saveBtn.clicked -= SaveSchedule;
        backBtn.clicked -= BackToWorkout;
        editScheduleButton.clicked -= ShowEditMode;
        doneEditingButton.clicked -= ShowViewMode;
        resetDataButton.clicked -= ResetAppData;

        sleepSlider.UnregisterValueChangedCallback(OnSleepChanged);
        energySlider.UnregisterValueChangedCallback(OnEnergyChanged);
        mealSlider.UnregisterValueChangedCallback(OnMealChanged);
        sorenessSlider.UnregisterValueChangedCallback(OnSorenessChanged);

        scheduleDayDropdown.UnregisterValueChangedCallback(OnScheduleDayChanged);
        darkModeToggle.UnregisterValueChangedCallback(OnDarkModeToggled);
    }

    private void OnSleepChanged(ChangeEvent<int> evt)
    {
        sleepValueLabel.text = evt.newValue.ToString();
    }

    private void OnEnergyChanged(ChangeEvent<int> evt)
    {
        energyValueLabel.text = evt.newValue.ToString();
    }

    private void OnMealChanged(ChangeEvent<int> e)
    {
        mealValueLabel.text = e.newValue.ToString();
    }

    private void OnSorenessChanged(ChangeEvent<int> evt)
    {
        sorenessValueLabel.text = evt.newValue.ToString();
    }

    private void SwitchToPage(VisualElement page)
    {
        loginPage.style.display = DisplayStyle.None;
        workoutPage.style.display = DisplayStyle.None;
        if (schedulePage != null) schedulePage.style.display = DisplayStyle.None;
        if (settingsPage != null) settingsPage.style.display = DisplayStyle.None;
        page.style.display = DisplayStyle.Flex;
        _resetPending = false;
        HideLoginMessages();
    }

    private void GoToSchedule()
    {
        ShowViewMode();
        UpdateTodaySchedule();
        LoadWeekOverview();
        SwitchToPage(schedulePage);
    }

    private void ShowViewMode()
    {
        scheduleViewContainer.style.display = DisplayStyle.Flex;
        scheduleEditContainer.style.display = DisplayStyle.None;
        LoadWeekOverview();
    }

    private void ShowEditMode()
    {
        scheduleViewContainer.style.display = DisplayStyle.None;
        scheduleEditContainer.style.display = DisplayStyle.Flex;
        savedScheduleLabel.text = "";
        LoadSchedule();
    }

    private void LoadWeekOverview()
    {
        StartCoroutine(LoadWeekOverviewCoroutine());
    }

    private IEnumerator LoadWeekOverviewCoroutine()
    {
        yield return new WaitUntil(() => FirebaseManager.Instance != null && FirebaseManager.Instance.IsReady);

        if (FirebaseManager.Instance == null) yield break;

        bool done = false;
        FirebaseManager.Instance.LoadAllSchedules(schedules => {
            weekOverviewContainer.Clear();
            int count = 0;

            if (schedules != null && schedules.Count > 0)
            {
                string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

                foreach (string day in days)
                {
                    if (!schedules.ContainsKey(day)) continue;

                    string type = schedules[day][0];
                    string duration = schedules[day][1];

                    if (string.IsNullOrEmpty(type)) continue;

                    weekOverviewContainer.Add(BuildScheduleRow(day, type, duration));
                    count++;
                }
            }

            if (count == 0)
            {
                Label empty = new Label("No workouts scheduled yet.");
                empty.AddToClassList("card-body");
                weekOverviewContainer.Add(empty);
            }

            done = true;
        });

        yield return new WaitUntil(() => done);
    }

    private VisualElement BuildScheduleRow(string day, string type, string duration)
    {
        VisualElement row = new VisualElement();
        row.AddToClassList("week-row");

        Label dayLabel = new Label(day.Substring(0, 3));
        dayLabel.AddToClassList("week-day");

        Label typeLabel = new Label();
        typeLabel.AddToClassList("week-type");

        Label durationLabel = new Label();
        durationLabel.AddToClassList("week-duration");

        if (type.ToLower() == "rest" || string.IsNullOrEmpty(duration) || duration == "0")
        {
            typeLabel.text = "Rest";
            durationLabel.text = "—";
        }
        else
        {
            typeLabel.text = type;
            durationLabel.text = duration + " min";
        }

        row.Add(dayLabel);
        row.Add(typeLabel);
        row.Add(durationLabel);
        return row;
    }

    private void GoToSettings()
    {
        if (FirebaseManager.Instance != null)
            userEmailLabel.text = FirebaseManager.Instance.currentUser?.Email ?? "";

        SwitchToPage(settingsPage);
    }

    private void BackToWorkout()
    {
        SwitchToPage(workoutPage);
    }

    private void OnScheduleDayChanged(ChangeEvent<string> evt)
    {
        LoadSchedule();
        savedScheduleLabel.text = "";
    }

    private void LoadSchedule()
    {
        string day = scheduleDayDropdown.value;
        if (string.IsNullOrEmpty(day) || FirebaseManager.Instance == null) return;

        FirebaseManager.Instance.LoadSchedule(day, (type, duration) => {
            scheduleTypeInput.value = type;
            scheduleDurationInput.value = duration;
        });
    }

    private void SaveSchedule()
    {
        string day = scheduleDayDropdown.value;
        if (string.IsNullOrEmpty(day) || FirebaseManager.Instance == null) return;

        string type = scheduleTypeInput.value;
        string duration = scheduleDurationInput.value;

        if (!int.TryParse(duration, out int parsedDuration) || parsedDuration <= 0)
        {
            savedScheduleLabel.text = "Please enter a valid duration in minutes.";
            return;
        }

        FirebaseManager.Instance.SaveSchedule(day, type, duration);
        UpdateTodaySchedule();

        if (type.ToLower() == "rest" || string.IsNullOrEmpty(duration) || duration == "0")
            savedScheduleLabel.text = "Saved: " + day + " - Rest";
        else
            savedScheduleLabel.text = "Saved: " + day + " - " + type + " - " + duration + " minutes";

        ShowViewMode();
    }

    private void UpdateTodaySchedule()
    {
        if (FirebaseManager.Instance == null) return;

        string dayName = DateTime.Now.DayOfWeek.ToString();

        FirebaseManager.Instance.LoadSchedule(dayName, (type, duration) => {
        if (string.IsNullOrEmpty(type))
        {
            todayScheduleLabel.text = "No workout scheduled";
            return;
        }

        if (type.ToLower() == "rest" || string.IsNullOrEmpty(duration) || duration == "0")
            todayScheduleLabel.text = dayName + " — Rest";
        else
            todayScheduleLabel.text = dayName + " — " + type + " · " + duration + " min";
        });
    }

    private void OnDarkModeToggled(ChangeEvent<bool> evt)
    {
        ApplyTheme(evt.newValue);
        PlayerPrefs.SetInt("DarkMode", evt.newValue ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplyTheme(bool darkMode)
    {
        if (darkMode)
            mainContainer.RemoveFromClassList("light-mode");
        else
            mainContainer.AddToClassList("light-mode");
    }

    private void ResetAppData()
    {
        if (!_resetPending)
        {
            _resetPending = true;
            settingsMessageLabel.text = "Tap again to confirm reset";
            return;
        }

        _resetPending = false;

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        scheduleDayDropdown.value = "Monday";
        scheduleTypeInput.value = "";
        scheduleDurationInput.value = "";
        savedScheduleLabel.text = "";
        todayScheduleLabel.text = "Today: No workout scheduled";
        resultLabel.text = "";
        resultLabel.style.display = DisplayStyle.None;

        darkModeToggle.value = true;
        ApplyTheme(true);

        if (FirebaseManager.Instance != null)
            FirebaseManager.Instance.ClearAllSchedules(() => {
                UpdateTodaySchedule();
                LoadWeekOverview();
            });

        settingsMessageLabel.text = "All data has been reset.";
    }

    private void TryLogin()
    {
        if (string.IsNullOrEmpty(emailInput.value) || string.IsNullOrEmpty(passwordInput.value))
        {
            ShowLoginError("Please enter your email and password.");
            return;
        }

        FirebaseManager.Instance.Login(emailInput.value, passwordInput.value,
            msg => ShowLoginError(msg),
            () => SwitchToPage(workoutPage)
        );
    }

    private void CreateAccount()
    {
        if (string.IsNullOrEmpty(emailInput.value) || string.IsNullOrEmpty(passwordInput.value))
        {
            ShowLoginError("Please enter an email and password.");
            return;
        }

        FirebaseManager.Instance.SignUp(emailInput.value, passwordInput.value,
            msg => ShowLoginError(msg),
            () => ShowLoginSuccess("Account created. You can now login.")
        );
    }

    private void Logout()
    {
        FirebaseManager.Instance.Logout();
        emailInput.value = "";
        passwordInput.value = "";
        resultLabel.text = "";
        resultLabel.style.display = DisplayStyle.None;
        SwitchToPage(loginPage);
    }

    private void CalculateWorkout()
    {
        string result = WorkoutCalculator.CalculateWorkoutResult(
            sleepSlider.value,
            energySlider.value,
            mealSlider.value,
            sorenessSlider.value
        );
        resultLabel.text = result;
        resultLabel.style.display = DisplayStyle.Flex;
    }

    private void ShowLoginError(string message)
    {
        loginErrorLabel.text = message;
        loginErrorLabel.style.display = DisplayStyle.Flex;
        loginSuccessLabel.style.display = DisplayStyle.None;
    }

    private void ShowLoginSuccess(string message)
    {
        loginSuccessLabel.text = message;
        loginSuccessLabel.style.display = DisplayStyle.Flex;
        loginErrorLabel.style.display = DisplayStyle.None;
    }

    private void HideLoginMessages()
    {
        loginErrorLabel.style.display = DisplayStyle.None;
        loginSuccessLabel.style.display = DisplayStyle.None;
    }
}
