# 🎰 Unity Slot Machine Game

## 📌 Overview

This project is a basic slot machine game developed in Unity as part of an assignment.
The game demonstrates core gameplay systems such as RNG-based outcomes, smooth reel animations, and win detection logic.

The focus of this project was to maintain **clean architecture**, **modular code**, and **polished user experience**.

---

## 🎮 Features

* 🎲 Randomized outcomes using RNG (fair and unpredictable)
* 🎰 Smooth reel spinning animations with staggered stopping
* ✅ Win detection (all symbols match)
* 💰 Basic payout system
* 🧠 Clean and modular code structure (OOP principles)
* 🖥️ WebGL build included for easy play in browser

---

## 🕹️ How to Play

1. Open the WebGL build:

   ```
   Build/WebGL/index.html
   ```
2. Click the **Spin** button
3. Wait for reels to stop
4. If all symbols match → 🎉 You win!

---

## 🧠 Project Architecture

The project is divided into modular systems:

* **GameManager**

  * Controls game flow (spin → result → win check)

* **RNGManager**

  * Generates random outcomes before spin starts

* **ReelController**

  * Handles spinning animation and stopping logic

* **UIManager**

  * Manages UI updates (buttons, win text, balance)

---

## 📁 Folder Structure

```
Assets/
│
├── Scripts/
├── Prefabs/
├── Animations/
├── UI/
├── Sounds/
└── Art/
```

---

## 🚀 Gameplay
<img width="1908" height="826" alt="compressed-1777535068729" src="https://github.com/user-attachments/assets/c1339e50-b7fa-4629-8c98-7189172f605c" />









---

## 💡 Approach & Thought Process

Instead of randomizing symbols during animation,
the result is generated **before the spin** using RNG.

The reels then animate toward the predetermined result, ensuring:

* Better control over outcomes
* Easier debugging
* More realistic slot behavior

Focus was placed on:

* Clean code structure
* Separation of concerns
* Smooth and responsive animations

---

## 🛠️ Tech Stack

* Unity (2D)
* C#
* WebGL Build

---

## 📦 How to Run the Project (Unity)

1. Clone the repository
2. Open in Unity Hub
3. Load the project
4. Press Play in the editor

---

## 🔗 Submission

GitHub Repository:
👉 https://github.com/adnanmohd9321/Slot-machine

---

## 🙌 Author

Adnan Mohd
(Unity Game Developer)
