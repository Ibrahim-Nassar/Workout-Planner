# Gym Workout Planner
A simple Unity app that recommends a daily workout based on how you're feeling and lets you plan your training week, with accounts and cloud sync via Firebase.
## Features
- **Accounts** — Email/password sign-up and login (Firebase Auth).
- **Readiness calculator** — Rate your sleep, energy, meals, and soreness; get a recommended set/rep scheme.
- **Weekly schedule** — Plan each day (Push, Pull, Legs, Cardio, Rest) with a duration and view your week at a glance.
- **Cloud sync** — Schedules saved per-user in Firebase Realtime Database.
- **Settings** — Dark/light mode toggle and data reset.
## Tech Stack
Unity (UI Toolkit) · C# · Firebase Authentication + Realtime Database
## Getting Started
1. Clone the repo and open it in Unity Hub.
2. Add your Firebase config (`google-services.json`) to the project.
3. Open `Assets/Scenes/MainScene.unity` and press **Play**.
> Requires a Firebase project with Email/Password auth and Realtime Database enabled.
