using System;
using GuardiansOfTheWetland.Gameplay;
using UnityEngine;

namespace GuardiansOfTheWetland.Core
{
    /// <summary>
    /// Possible states of a game. The game starts in Playing and ends
    /// exactly once, either in Won (level completed) or in Lost (no drops left).
    /// </summary>
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    /// <summary>
    /// Keeps the progress of the current game: collected trash and seeds,
    /// whether the wetland has already been restored, the play time
    /// and the end-game state (victory or defeat).
    /// Other systems (HUD, restoration, end screen) listen to its events instead of polling.
    /// </summary>
    public class GameSession : MonoBehaviour
    {
        /// <summary>Single active session, so collectibles and the finish point can reach it.</summary>
        public static GameSession Instance { get; private set; }

        public int TrashCollected { get; private set; }
        public int TrashTotal { get; private set; }
        public int SeedsCollected { get; private set; }
        public int SeedsTotal { get; private set; }
        public bool IsRestored { get; private set; }

        /// <summary>Current state of the game (playing, won or lost).</summary>
        public GameState State { get; private set; } = GameState.Playing;

        /// <summary>Seconds played since the level started (stops when the game ends).</summary>
        public float ElapsedSeconds { get; private set; }

        /// <summary>True while the game has not ended yet.</summary>
        public bool IsPlaying => State == GameState.Playing;

        /// <summary>True once every piece of trash in the level has been picked up.</summary>
        public bool AllTrashCollected => TrashCollected >= TrashTotal;

        /// <summary>Raised whenever a counter or total changes.</summary>
        public event Action CountsChanged;

        /// <summary>Raised once, when the player restores the wetland.</summary>
        public event Action Restored;

        /// <summary>Raised once, when the game ends. The argument is Won or Lost.</summary>
        public event Action<GameState> GameEnded;

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            // Clear the static reference so a destroyed session is never used.
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            // The clock only runs while the game is being played.
            if (IsPlaying)
            {
                ElapsedSeconds += Time.deltaTime;
            }
        }

        /// <summary>
        /// Stores how many trash pieces and seeds the level contains.
        /// </summary>
        public void SetTotals(int trashTotal, int seedsTotal)
        {
            TrashTotal = trashTotal;
            SeedsTotal = seedsTotal;
            CountsChanged?.Invoke();
        }

        /// <summary>
        /// Adds one item of the given type to its counter.
        /// </summary>
        public void RegisterCollected(CollectibleType type)
        {
            // Items picked up after the game ended do not count.
            if (!IsPlaying)
            {
                return;
            }

            // Each collectible type has its own counter.
            if (type == CollectibleType.Trash)
            {
                TrashCollected++;
            }
            else
            {
                SeedsCollected++;
            }

            CountsChanged?.Invoke();
        }

        /// <summary>
        /// Restores the wetland if every piece of trash was collected.
        /// </summary>
        /// <returns>True if the restoration started now.</returns>
        public bool TryRestore()
        {
            // Restoration happens only once, only while playing and only with a clean wetland.
            if (IsRestored || !IsPlaying || !AllTrashCollected)
            {
                return false;
            }

            IsRestored = true;
            Restored?.Invoke();
            return true;
        }

        /// <summary>
        /// Victory: called when the restoration sequence has finished.
        /// </summary>
        /// <returns>True if the game ended now with a victory.</returns>
        public bool CompleteLevel()
        {
            // The level can only be completed after restoring the wetland.
            if (!IsRestored)
            {
                return false;
            }

            return EndGame(GameState.Won);
        }

        /// <summary>
        /// Defeat: called when the player runs out of water drops.
        /// </summary>
        /// <returns>True if the game ended now with a defeat.</returns>
        public bool LoseGame()
        {
            // A restored wetland is already a victory, so it can no longer be lost.
            if (IsRestored)
            {
                return false;
            }

            return EndGame(GameState.Lost);
        }

        /// <summary>
        /// Changes the state from Playing to the final state and notifies the listeners.
        /// </summary>
        private bool EndGame(GameState finalState)
        {
            // The game ends only once; later calls are ignored.
            if (!IsPlaying)
            {
                return false;
            }

            State = finalState;
            GameEnded?.Invoke(finalState);
            return true;
        }
    }
}
