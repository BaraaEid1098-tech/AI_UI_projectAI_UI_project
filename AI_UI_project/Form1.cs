using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public partial class Form1 : Form
    {
        private GameController gameController;
        private RadioButton rbUserUser;
        private RadioButton rbUserAI;
        private RadioButton rbAIAI;
        private Button btnStart;
        private Label lblLastWord;
        private TextBox txtWordInput;
        private Button btnSubmit;
        private ListBox lstUsedWords;
        private ListBox lstGameLog;
        private Label lblPlayer1Hearts;
        private Label lblPlayer2Hearts;
        private Label lblPlayer1Name;
        private Label lblPlayer2Name;
        private ProgressBar pbAIThinking;
        private Label lblBFSScore;
        private Label lblDFSScore;
        private Label lblBFSStatus;
        private Label lblDFSStatus;
        private Label lblTurn; // لعرض اسم اللاعب الحالي

        public Form1()
        {
            SetupUI();
            gameController = new GameController();
            gameController.OnGameStateChanged += UpdateUI;
            gameController.OnGameLog += AddLogMessage;
            gameController.OnAIThinkingChanged += SetAIThinking;
        }

        private void SetupUI()
        {
            this.Text = "Word Chain Game";
            this.Size = new Size(850, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);

            // Mode panel
            var modePanel = new Panel { Location = new Point(10, 10), Size = new Size(810, 45), BorderStyle = BorderStyle.FixedSingle };
            rbUserUser = new RadioButton { Text = "👥 User vs User", Location = new Point(10, 12), AutoSize = true };
            rbUserAI = new RadioButton { Text = "🤖 User vs AI", Location = new Point(130, 12), AutoSize = true, Checked = true };
            rbAIAI = new RadioButton { Text = "⚔️ AI vs AI", Location = new Point(250, 12), AutoSize = true };
            btnStart = new Button { Text = "▶ Start Game", Location = new Point(380, 8), Size = new Size(100, 28), BackColor = Color.LightGreen };
            btnStart.Click += BtnStart_Click;
            modePanel.Controls.AddRange(new Control[] { rbUserUser, rbUserAI, rbAIAI, btnStart });

            // Player 1 panel
            var p1Panel = new Panel { Location = new Point(10, 65), Size = new Size(180, 90), BorderStyle = BorderStyle.FixedSingle };
            lblPlayer1Name = new Label { Text = "Player 1", Location = new Point(10, 10), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true };
            lblPlayer1Hearts = new Label { Text = "❤️ ❤️ ❤️", Location = new Point(10, 40), AutoSize = true, ForeColor = Color.Red };
            p1Panel.Controls.AddRange(new Control[] { lblPlayer1Name, lblPlayer1Hearts });

            // Player 2 panel
            var p2Panel = new Panel { Location = new Point(640, 65), Size = new Size(180, 90), BorderStyle = BorderStyle.FixedSingle };
            lblPlayer2Name = new Label { Text = "Player 2", Location = new Point(10, 10), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true };
            lblPlayer2Hearts = new Label { Text = "❤️ ❤️ ❤️", Location = new Point(10, 40), AutoSize = true, ForeColor = Color.Red };
            p2Panel.Controls.AddRange(new Control[] { lblPlayer2Name, lblPlayer2Hearts });

            // BFS AI box
            var bfsPanel = new Panel { Location = new Point(10, 165), Size = new Size(180, 80), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.LightCyan };
            Label lblBFSName = new Label { Text = "🧠 BFS AI", Location = new Point(5, 5), Font = new Font("Arial", 9, FontStyle.Bold), AutoSize = true };
            lblBFSScore = new Label { Text = "Score: 0", Location = new Point(5, 30), AutoSize = true };
            lblBFSStatus = new Label { Text = "Status: ⚪ Waiting", Location = new Point(5, 55), AutoSize = true };
            bfsPanel.Controls.AddRange(new Control[] { lblBFSName, lblBFSScore, lblBFSStatus });

            // DFS AI box
            var dfsPanel = new Panel { Location = new Point(640, 165), Size = new Size(180, 80), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.LightYellow };
            Label lblDFSName = new Label { Text = "🧠 DFS AI", Location = new Point(5, 5), Font = new Font("Arial", 9, FontStyle.Bold), AutoSize = true };
            lblDFSScore = new Label { Text = "Score: 0", Location = new Point(5, 30), AutoSize = true };
            lblDFSStatus = new Label { Text = "Status: ⚪ Waiting", Location = new Point(5, 55), AutoSize = true };
            dfsPanel.Controls.AddRange(new Control[] { lblDFSName, lblDFSScore, lblDFSStatus });

            // Game panel (center)
            var gamePanel = new Panel { Location = new Point(210, 65), Size = new Size(410, 180), BorderStyle = BorderStyle.FixedSingle };
            lblLastWord = new Label { Text = "📌 Last word: (none)", Location = new Point(10, 10), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            Label lblYourWord = new Label { Text = "Enter word:", Location = new Point(10, 45), AutoSize = true };
            txtWordInput = new TextBox { Location = new Point(10, 65), Size = new Size(200, 22), Enabled = false };
            btnSubmit = new Button { Text = "Submit", Location = new Point(220, 63), Size = new Size(80, 28), Enabled = false, BackColor = Color.LightBlue };
            btnSubmit.Click += BtnSubmit_Click;
            pbAIThinking = new ProgressBar { Location = new Point(10, 110), Size = new Size(290, 20), Style = ProgressBarStyle.Marquee, Visible = false };
            lblTurn = new Label { Text = "", Location = new Point(10, 145), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.Blue };
            gamePanel.Controls.AddRange(new Control[] { lblLastWord, lblYourWord, txtWordInput, btnSubmit, pbAIThinking, lblTurn });

            // Used words list
            Label lblUsed = new Label { Text = "📝 Used words:", Location = new Point(10, 260), AutoSize = true };
            lstUsedWords = new ListBox { Location = new Point(10, 280), Size = new Size(400, 350) };

            // Game log
            Label lblLog = new Label { Text = "📜 Game log:", Location = new Point(420, 260), AutoSize = true };
            lstGameLog = new ListBox { Location = new Point(420, 280), Size = new Size(400, 350) };

            this.Controls.AddRange(new Control[] { modePanel, p1Panel, p2Panel, bfsPanel, dfsPanel, gamePanel, lblUsed, lstUsedWords, lblLog, lstGameLog });
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            GameMode mode;
            if (rbUserUser.Checked) mode = GameMode.UserVsUser;
            else if (rbUserAI.Checked) mode = GameMode.UserVsAI;
            else mode = GameMode.AIVsAI;

            gameController.StartNewGame(mode);
            txtWordInput.Enabled = (mode != GameMode.AIVsAI);
            btnSubmit.Enabled = (mode != GameMode.AIVsAI);
            txtWordInput.Clear();
            lstUsedWords.Items.Clear();
            lstGameLog.Items.Clear();
            lblLastWord.Text = "📌 Last word: (none)";
            if (mode == GameMode.UserVsAI || mode == GameMode.UserVsUser)
                txtWordInput.Focus();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            string word = txtWordInput.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(word)) return;

            bool success = gameController.HumanTurn(word);
            if (success)
            {
                txtWordInput.Clear();
                txtWordInput.Focus();
            }
            else
            {
                MessageBox.Show("❌ Invalid word!\n- Must be in dictionary\n- Not used before\n- Must start with the last letter of previous word", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateUI()
        {
            if (InvokeRequired) { Invoke(new Action(UpdateUI)); return; }

            var state = gameController.GetCurrentState();
            lblPlayer1Name.Text = state.Player1Name;
            lblPlayer2Name.Text = state.Player2Name;
            lblPlayer1Hearts.Text = new string('❤', state.Player1Hearts);
            lblPlayer2Hearts.Text = new string('❤', state.Player2Hearts);
            lblLastWord.Text = string.IsNullOrEmpty(state.LastWord) ? "📌 Last word: (none)" : $"📌 Last word: {state.LastWord}";

            lstUsedWords.Items.Clear();
            foreach (var w in state.UsedWords) lstUsedWords.Items.Add(w);

            // عرض اسم اللاعب الحالي
            if (!state.GameOver)
            {
                if (gameController.CurrentMode == GameMode.UserVsUser)
                    lblTurn.Text = $"Turn: {gameController.GetCurrentPlayerName()}";
                else if (gameController.CurrentMode == GameMode.UserVsAI)
                    lblTurn.Text = gameController.IsHumanTurn() ? "Turn: You" : "Turn: AI thinking...";
                else if (gameController.CurrentMode == GameMode.AIVsAI)
                    lblTurn.Text = $"Turn: {gameController.GetCurrentPlayerName()}";
            }
            else
                lblTurn.Text = "";

            // تفعيل مربع الإدخال فقط إذا كان دور إنسان واللعبة لم تنته
            bool isHumanTurn = (gameController.CurrentMode == GameMode.UserVsUser && !state.GameOver) ||
                               (gameController.CurrentMode == GameMode.UserVsAI && !state.GameOver && gameController.IsHumanTurn());
            txtWordInput.Enabled = isHumanTurn;
            btnSubmit.Enabled = isHumanTurn;

            // تحديث صناديق BFS و DFS
            lblBFSScore.Text = $"Score: {gameController.BFSScore}";
            lblDFSScore.Text = $"Score: {gameController.DFSScore}";
            lblBFSStatus.Text = (gameController.CurrentMode == GameMode.AIVsAI && !state.GameOver && state.CurrentPlayerIndex == 0) ? "Status: 🔵 Thinking..." : "Status: ⚪ Waiting";
            lblDFSStatus.Text = (gameController.CurrentMode == GameMode.AIVsAI && !state.GameOver && state.CurrentPlayerIndex == 1) ? "Status: 🟡 Thinking..." : "Status: ⚪ Waiting";

            if (state.GameOver)
            {
                MessageBox.Show($"🏆 {state.Winner} wins! 🏆\n\nGame over.", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddLogMessage(string msg)
        {
            if (InvokeRequired) { Invoke(new Action<string>(AddLogMessage), msg); return; }
            lstGameLog.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
        }

        private void SetAIThinking(bool isThinking)
        {
            if (InvokeRequired) { Invoke(new Action<bool>(SetAIThinking), isThinking); return; }
            pbAIThinking.Visible = isThinking;
            if (!isThinking && gameController.CurrentMode == GameMode.UserVsAI && !gameController.IsGameOver())
            {
                btnSubmit.Enabled = true;
                txtWordInput.Enabled = true;
                txtWordInput.Focus();
            }
        }
    }
}