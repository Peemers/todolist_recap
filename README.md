# ToDoList Recap (C# Console)

## 📌 Description

**ToDoList Recap** est une application **console en C#** permettant de gérer une liste de tâches.
Ce projet a été réalisé comme exercice de récapitulatif afin de consolider les bases du langage C#,
la structuration d’un programme, la manipulation de collections et la gestion d’un menu interactif.

L’application fonctionne entièrement dans la console et propose plusieurs fonctionnalités classiques
d’un gestionnaire de tâches.

---

## ⚙️ Fonctionnalités

- 📋 Afficher toutes les tâches
- ➕ Ajouter une nouvelle tâche
- ✏️ Modifier le statut d’une tâche
- ❌ Supprimer une tâche
- 🔍 Rechercher une tâche par mot‑clé
- 📊 Afficher des statistiques sur l’état des tâches
- 🚪 Quitter proprement l’application

---

## 🧱 Structure du projet

```
ToDoList_recap_struct
│
├── Program.cs
├── enums
│   └── Taches_Statut.cs
├── Taches.cs
├── Method
│   └── Method.cs
└── ToDoList_recap_struct.csproj
```

---

## 🧠 Concepts C# utilisés

- Application **Console**
- `struct`
- `enum`
- `List<T>`
- Méthodes statiques
- Boucles (`while`, `for`, `foreach`)
- Conditions (`if`, `switch`)
- Entrées utilisateur (`Console.ReadLine()`)
- Affichage console (`Console.WriteLine()`)

---

## 🗂️ Gestion des tâches

Une tâche est définie par :
- Un **titre**
- Une **description**
- Un **statut** (`EnAttente`, `EnCours`, `Terminee`)
- Une **date de création**

Le statut des tâches est géré via une énumération dédiée (`Taches_Statut`).

---

## ▶️ Lancer le projet

### Prérequis
- .NET SDK installé (version compatible avec le projet)

### Exécution
```bash
dotnet run
```

Ou via Visual Studio / Rider en lançant le projet console.

---

## 🎯 Objectif pédagogique

Ce projet n’a pas vocation à être une application finale,
mais sert de **support d’apprentissage** pour :

- Structurer un programme C#
- Manipuler des données simples
- Gérer un menu utilisateur
- Travailler avec des collections et des types personnalisés

---

## 📌 Améliorations possibles

- Sauvegarde des tâches dans un fichier (JSON / XML)
- Séparation logique plus poussée (services, repositories)
- Passage des `struct` en `class`
- Gestion de priorités
- Interface graphique (WinForms / WPF / MAUI)

---

## 🧑‍💻 Auteur

Projet réalisé dans le cadre d’un **exercice de formation C#**.
