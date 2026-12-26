# Pharmacy Night Shift

A first-person retail horror simulation developed in Unity 6.

- Prescription checks and stock matching
- Customer encounters, store maintenance and narrative progression

[Play on itch.io](https://yassir001.itch.io/pharmacy-night-shift)

## 💊 Core Gameplay Systems

### 1. Prescription Verification & Medicine Dispensing (`PrescriptionSystem.cs`)
* **Prescription Inspection**: Interactive UI inspecting patient details, requested medication names, dosages, and doctor signatures.
* **Stock Matching**: Search medicine shelves and match appropriate drugs against customer slips.
* **Accuracy Evaluation**: Validates dispensed medications against customer orders with visual feedback and customer satisfaction scores.

### 2. Autonomous Customer AI & Spawning (`CustomerSpawner.cs`, `CustomerMovement.cs`)
* **State Machine**: Customers enter through sliding automatic doors, approach counter service points, wait patiently (or impatiently), and exit upon transaction completion.
* **Procedural Customer Variety**: Randomized customer character models, animation states (`HumanoidIdle`, walking), and varying late-night demands.

### 3. Store Maintenance & Cleaning (`StoreCleaningManager.cs`)
* **Graveyard Routine**: Mopping up floor spills, sanitizing counter surfaces, and restocking empty aisles between customer arrivals.
* **Narrative Milestones**: Completing store upkeep tasks unlocks chronological narrative beats across the night.

### 4. Objective & Story Progression (`ObjectiveManager.cs`, `StoryTellingManager.cs`)
* **Dynamic Checklist**: Real-time HUD tracking current shift duties (e.g., "Serve 3 customers", "Clean aisle 2", "Lock backroom door").
* **Psychological Tension Pacing**: Unsettling events intensify as the clock ticks closer to 4:00 AM (flickering fluorescent tubes, mysterious knocks, strange phone calls).

---

## 🏗️ Technical Architecture & Scripts

```
Assets/Scripts/
├── PrescriptionSystem.cs       # Core prescription verification & medicine match logic (7KB)
├── CustomerSpawner.cs          # Autonomous customer spawn intervals & queue management
├── CustomerMovement.cs         # Customer NavMesh navigation & counter arrival points
├── StoreCleaningManager.cs     # Floor spill cleanup tracking & maintenance states
├── ObjectiveManager.cs         # Shift checklist & objective completion events
├── StoryTellingManager.cs      # Scripted narrative events & tension triggers
├── DoorScript.cs               # Automatic sliding doors & security locks
├── RotatePreviewUI.cs          # 3D interactive medicine bottle inspection UI
└── UIButtonColorHover.cs       # Tactile UI feedback and sound triggers
```

---

## 🎮 Controls

| Action | Control |
| :--- | :--- |
| **Move** | `W`, `A`, `S`, `D` |
| **Look** | Mouse |
| **Interact / Pick Up** | `E` or `Left Click` |
| **Examine Prescription** | `Tab` or `Right Click` |
| **Pause / Menu** | `Escape` |

---

## 💻 Unity Setup

1. Clone repository:
   ```bash
   git clone https://github.com/Yassir-Essabbahy/Pharmacy_Night_Shift_Project.git
   ```
2. Open with **Unity 6 (6000.0+)** using Universal Render Pipeline (URP).
3. Load `Assets/Scenes/PharmacyMainScene.unity` and enter Play mode.

---

## 👨‍💻 Author

**Yassir ESSABAHY** - Solo Game Developer & Technical Artist  
* Portfolio: [yassir-essabbahy.cv](https://yassir-essabbahy.cv) | itch.io: [yassir001.itch.io](https://yassir001.itch.io/) | Instagram: [@thats_yessir](https://www.instagram.com/thats_yessir)
