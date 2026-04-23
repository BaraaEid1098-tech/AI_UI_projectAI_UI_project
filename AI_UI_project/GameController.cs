using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project
{
    public enum GameMode { UserVsUser, UserVsAI, AIVsAI }

    public class GameState
    {
        public string Player1Name { get; set; } = "Player 1";
        public string Player2Name { get; set; } = "Player 2";
        public int Player1Hearts { get; set; } = 3;
        public int Player2Hearts { get; set; } = 3;
        public string LastWord { get; set; } = "";
        public HashSet<string> UsedWords { get; set; } = new HashSet<string>();
        public int CurrentPlayerIndex { get; set; } = 0;
        public bool GameOver { get; set; } = false;
        public string Winner { get; set; } = "";
    }

    public class GameController
    {
        public GameMode CurrentMode { get; private set; }
        private GameState state;
        private SimpleAI simpleAI;
        private Ai aiBFS;
        private Ai aiDFS;
        private bool isAITurn = false;
        private bool gameActive = false;

        public event Action OnGameStateChanged;
        public event Action<string> OnGameLog;
        public event Action<bool> OnAIThinkingChanged;

        public int BFSScore => aiBFS?.Score ?? 0;
        public int DFSScore => aiDFS?.Score ?? 0;

        public void StartNewGame(GameMode mode)
        {
            CurrentMode = mode;
            state = new GameState();
            simpleAI = new SimpleAI();
            var fullDict = Dictionary.dictionary.ToList();
            aiBFS = new Ai(fullDict);
            aiDFS = new Ai(fullDict);
            gameActive = true;
            isAITurn = false;
            simpleAI.Used.Clear();

            OnGameStateChanged?.Invoke();
            AddLog($"Game started! Mode: {mode}");

            if (mode == GameMode.AIVsAI)
                _ = Task.Run(RunAITurn);
            else if (mode == GameMode.UserVsAI && !IsHumanTurn())
                _ = Task.Run(RunAITurn);
        }

        public bool HumanTurn(string word)
        {
            if (!gameActive || state.GameOver) return false;
            if (CurrentMode == GameMode.AIVsAI) return false;
            if (CurrentMode == GameMode.UserVsAI && !IsHumanTurn()) return false;

            if (IsValidMove(word))
            {
                ExecuteMove(word, false);
                if (!state.GameOver)
                {
                    if (CurrentMode == GameMode.UserVsUser)
                    {
                        state.CurrentPlayerIndex = 1 - state.CurrentPlayerIndex;
                        AddLog($"Now it's {GetCurrentPlayerName()}'s turn.");
                        OnGameStateChanged?.Invoke();
                    }
                    else if (CurrentMode == GameMode.UserVsAI)
                    {
                        _ = Task.Run(RunAITurn);
                    }
                }
                OnGameStateChanged?.Invoke();
                return true;
            }
            else
            {
                LoseHeartForCurrentPlayer();
                OnGameStateChanged?.Invoke();
                return false;
            }
        }

        private bool IsValidMove(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            if (state.UsedWords.Contains(word)) return false;
            if (!Dictionary.dictionary.Contains(word)) return false;
            if (!string.IsNullOrEmpty(state.LastWord) && word[0] != state.LastWord.Last()) return false;
            return true;
        }

        private void ExecuteMove(string word, bool isAI)
        {
            state.UsedWords.Add(word);
            state.LastWord = word;
            string playerName = isAI ? (CurrentMode == GameMode.AIVsAI ? (state.CurrentPlayerIndex == 0 ? "BFS AI" : "DFS AI") : "AI") : GetCurrentPlayerName();
            AddLog($"{playerName} played: {word}");

            if (!HasAnyValidMove())
                EndGame(GetOpponentName());
        }

        private bool HasAnyValidMove()
        {
            foreach (var w in Dictionary.dictionary)
            {
                if (!state.UsedWords.Contains(w) && (string.IsNullOrEmpty(state.LastWord) || w[0] == state.LastWord.Last()))
                    return true;
            }
            return false;
        }

        private void LoseHeartForCurrentPlayer()
        {
            if (state.CurrentPlayerIndex == 0)
            {
                state.Player1Hearts--;
                AddLog($"{state.Player1Name} loses a heart! ❤️ {state.Player1Hearts}/3");
                if (state.Player1Hearts <= 0)
                    EndGame(state.Player2Name);
            }
            else
            {
                state.Player2Hearts--;
                AddLog($"{state.Player2Name} loses a heart! ❤️ {state.Player2Hearts}/3");
                if (state.Player2Hearts <= 0)
                    EndGame(state.Player1Name);
            }
        }

        private async Task RunAITurn()
        {
            if (!gameActive || state.GameOver) return;
            isAITurn = true;
            OnAIThinkingChanged?.Invoke(true);
            await Task.Delay(500);

            string chosenWord = null;
            if (CurrentMode == GameMode.UserVsAI)
            {
                foreach (var w in state.UsedWords) simpleAI.Used.Add(w);
                chosenWord = simpleAI.Play(state.LastWord, Dictionary.dictionary);
                if (chosenWord != null) simpleAI.Used.Add(chosenWord);
            }
            else if (CurrentMode == GameMode.AIVsAI)
            {
                if (state.CurrentPlayerIndex == 0)
                    chosenWord = await aiBFS.PlayBFSAsync(state.LastWord, state.UsedWords);
                else
                    chosenWord = await aiDFS.PlayDFSAsync(state.LastWord, state.UsedWords);
            }

            if (chosenWord == null)
            {
                string winner = (CurrentMode == GameMode.UserVsAI) ? GetCurrentPlayerName() : GetOpponentName();
                EndGame(winner);
                OnAIThinkingChanged?.Invoke(false);
                return;
            }

            ExecuteMove(chosenWord, true);
            if (CurrentMode == GameMode.UserVsAI)
                state.CurrentPlayerIndex = 0;
            else if (CurrentMode == GameMode.AIVsAI)
                state.CurrentPlayerIndex = 1 - state.CurrentPlayerIndex;

            OnGameStateChanged?.Invoke();
            isAITurn = false;
            OnAIThinkingChanged?.Invoke(false);

            if (CurrentMode == GameMode.AIVsAI && !state.GameOver)
                await Task.Run(RunAITurn);
        }

        private void EndGame(string winner)
        {
            state.GameOver = true;
            state.Winner = winner;
            AddLog($"🏆 GAME OVER! {winner} wins! 🏆");
            OnGameStateChanged?.Invoke();
        }

        public string GetCurrentPlayerName()
        {
            if (CurrentMode == GameMode.UserVsUser)
                return state.CurrentPlayerIndex == 0 ? state.Player1Name : state.Player2Name;
            else if (CurrentMode == GameMode.UserVsAI)
                return state.Player1Name;
            else
                return state.CurrentPlayerIndex == 0 ? "BFS AI" : "DFS AI";
        }

        private string GetOpponentName()
        {
            if (CurrentMode == GameMode.UserVsUser)
                return state.CurrentPlayerIndex == 0 ? state.Player2Name : state.Player1Name;
            else if (CurrentMode == GameMode.UserVsAI)
                return "AI";
            else
                return state.CurrentPlayerIndex == 0 ? "DFS AI" : "BFS AI";
        }

        public bool IsHumanTurn()
        {
            if (!gameActive || state.GameOver) return false;
            if (CurrentMode == GameMode.UserVsUser) return true;
            if (CurrentMode == GameMode.UserVsAI) return !isAITurn;
            return false;
        }

        public bool IsGameOver() => state.GameOver;
        public GameState GetCurrentState() => state;
        private void AddLog(string msg) => OnGameLog?.Invoke(msg);
    }
}