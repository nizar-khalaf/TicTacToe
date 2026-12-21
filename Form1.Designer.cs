namespace TicTacToe
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pb1;
        private System.Windows.Forms.PictureBox pb2;
        private System.Windows.Forms.PictureBox pb3;
        private System.Windows.Forms.PictureBox pb4;
        private System.Windows.Forms.PictureBox pb5;
        private System.Windows.Forms.PictureBox pb6;
        private System.Windows.Forms.PictureBox pb7;
        private System.Windows.Forms.PictureBox pb8;
        private System.Windows.Forms.PictureBox pb9;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTurnTitle;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label lblWinnerTitle;
        private System.Windows.Forms.Label lblWinner;

        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Panel gbPanelInfo;
        private System.Windows.Forms.TableLayoutPanel gbGameBoard;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pb1 = new System.Windows.Forms.PictureBox();
            this.pb2 = new System.Windows.Forms.PictureBox();
            this.pb3 = new System.Windows.Forms.PictureBox();
            this.pb4 = new System.Windows.Forms.PictureBox();
            this.pb5 = new System.Windows.Forms.PictureBox();
            this.pb6 = new System.Windows.Forms.PictureBox();
            this.pb7 = new System.Windows.Forms.PictureBox();
            this.pb8 = new System.Windows.Forms.PictureBox();
            this.pb9 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTurnTitle = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.lblWinnerTitle = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.gbPanelInfo = new System.Windows.Forms.Panel();
            this.gbGameBoard = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb9)).BeginInit();
            this.gbPanelInfo.SuspendLayout();
            this.gbGameBoard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb1
            // 
            this.pb1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb1.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb1.Location = new System.Drawing.Point(3, 3);
            this.pb1.Name = "pb1";
            this.pb1.Size = new System.Drawing.Size(163, 163);
            this.pb1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb1.TabIndex = 0;
            this.pb1.TabStop = false;
            this.pb1.Tag = "Empty";
            this.pb1.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb2
            // 
            this.pb2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb2.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb2.Location = new System.Drawing.Point(172, 3);
            this.pb2.Name = "pb2";
            this.pb2.Size = new System.Drawing.Size(163, 163);
            this.pb2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb2.TabIndex = 1;
            this.pb2.TabStop = false;
            this.pb2.Tag = "Empty";
            this.pb2.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb3
            // 
            this.pb3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb3.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb3.Location = new System.Drawing.Point(341, 3);
            this.pb3.Name = "pb3";
            this.pb3.Size = new System.Drawing.Size(166, 163);
            this.pb3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb3.TabIndex = 2;
            this.pb3.TabStop = false;
            this.pb3.Tag = "Empty";
            this.pb3.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb4
            // 
            this.pb4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb4.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb4.Location = new System.Drawing.Point(3, 172);
            this.pb4.Name = "pb4";
            this.pb4.Size = new System.Drawing.Size(163, 163);
            this.pb4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb4.TabIndex = 3;
            this.pb4.TabStop = false;
            this.pb4.Tag = "Empty";
            this.pb4.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb5
            // 
            this.pb5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb5.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb5.Location = new System.Drawing.Point(172, 172);
            this.pb5.Name = "pb5";
            this.pb5.Size = new System.Drawing.Size(163, 163);
            this.pb5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb5.TabIndex = 4;
            this.pb5.TabStop = false;
            this.pb5.Tag = "Empty";
            this.pb5.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb6
            // 
            this.pb6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb6.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb6.Location = new System.Drawing.Point(341, 172);
            this.pb6.Name = "pb6";
            this.pb6.Size = new System.Drawing.Size(166, 163);
            this.pb6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb6.TabIndex = 5;
            this.pb6.TabStop = false;
            this.pb6.Tag = "Empty";
            this.pb6.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb7
            // 
            this.pb7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb7.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb7.Location = new System.Drawing.Point(3, 341);
            this.pb7.Name = "pb7";
            this.pb7.Size = new System.Drawing.Size(163, 166);
            this.pb7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb7.TabIndex = 6;
            this.pb7.TabStop = false;
            this.pb7.Tag = "Empty";
            this.pb7.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb8
            // 
            this.pb8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb8.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb8.Location = new System.Drawing.Point(172, 341);
            this.pb8.Name = "pb8";
            this.pb8.Size = new System.Drawing.Size(163, 166);
            this.pb8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb8.TabIndex = 7;
            this.pb8.TabStop = false;
            this.pb8.Tag = "Empty";
            this.pb8.Click += new System.EventHandler(this.PictureClick);
            // 
            // pb9
            // 
            this.pb9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.pb9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pb9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pb9.Image = global::TicTacToe.Properties.Resources.question_mark_96;
            this.pb9.Location = new System.Drawing.Point(341, 341);
            this.pb9.Name = "pb9";
            this.pb9.Size = new System.Drawing.Size(166, 166);
            this.pb9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb9.TabIndex = 8;
            this.pb9.TabStop = false;
            this.pb9.Tag = "Empty";
            this.pb9.Click += new System.EventHandler(this.PictureClick);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblTitle.Location = new System.Drawing.Point(0, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 80);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "TIC-TAC-TOE";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTurnTitle
            // 
            this.lblTurnTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTurnTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblTurnTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTurnTitle.Name = "lblTurnTitle";
            this.lblTurnTitle.Size = new System.Drawing.Size(300, 55);
            this.lblTurnTitle.TabIndex = 0;
            this.lblTurnTitle.Text = "TURN";
            this.lblTurnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTurn
            // 
            this.lblTurn.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTurn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTurn.Location = new System.Drawing.Point(20, 75);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(300, 55);
            this.lblTurn.TabIndex = 1;
            this.lblTurn.Text = "Player 1";
            this.lblTurn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWinnerTitle
            // 
            this.lblWinnerTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWinnerTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblWinnerTitle.Location = new System.Drawing.Point(20, 150);
            this.lblWinnerTitle.Name = "lblWinnerTitle";
            this.lblWinnerTitle.Size = new System.Drawing.Size(300, 55);
            this.lblWinnerTitle.TabIndex = 2;
            this.lblWinnerTitle.Text = "WINNER";
            this.lblWinnerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWinner
            // 
            this.lblWinner.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWinner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblWinner.Location = new System.Drawing.Point(20, 205);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(300, 55);
            this.lblWinner.TabIndex = 3;
            this.lblWinner.Text = "In Progress";
            this.lblWinner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(55)))), ((int)(((byte)(201)))));
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatAppearance.BorderSize = 0;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(30, 305);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(280, 55);
            this.btnRestart.TabIndex = 4;
            this.btnRestart.Text = "Restart Game";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // gbPanelInfo
            // 
            this.gbPanelInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(35)))), ((int)(((byte)(78)))));
            this.gbPanelInfo.Controls.Add(this.lblTurnTitle);
            this.gbPanelInfo.Controls.Add(this.lblTurn);
            this.gbPanelInfo.Controls.Add(this.lblWinnerTitle);
            this.gbPanelInfo.Controls.Add(this.lblWinner);
            this.gbPanelInfo.Controls.Add(this.btnRestart);
            this.gbPanelInfo.Location = new System.Drawing.Point(40, 170);
            this.gbPanelInfo.Name = "gbPanelInfo";
            this.gbPanelInfo.Size = new System.Drawing.Size(340, 390);
            this.gbPanelInfo.TabIndex = 1;
            // 
            // gbGameBoard
            // 
            this.gbGameBoard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(132)))), ((int)(((byte)(250)))));
            this.gbGameBoard.ColumnCount = 3;
            this.gbGameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.gbGameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.gbGameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.gbGameBoard.Controls.Add(this.pb1, 0, 0);
            this.gbGameBoard.Controls.Add(this.pb2, 1, 0);
            this.gbGameBoard.Controls.Add(this.pb3, 2, 0);
            this.gbGameBoard.Controls.Add(this.pb4, 0, 1);
            this.gbGameBoard.Controls.Add(this.pb5, 1, 1);
            this.gbGameBoard.Controls.Add(this.pb6, 2, 1);
            this.gbGameBoard.Controls.Add(this.pb7, 0, 2);
            this.gbGameBoard.Controls.Add(this.pb8, 1, 2);
            this.gbGameBoard.Controls.Add(this.pb9, 2, 2);
            this.gbGameBoard.Location = new System.Drawing.Point(430, 110);
            this.gbGameBoard.Name = "gbGameBoard";
            this.gbGameBoard.RowCount = 3;
            this.gbGameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.gbGameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.gbGameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.gbGameBoard.Size = new System.Drawing.Size(510, 510);
            this.gbGameBoard.TabIndex = 2;
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(14)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gbPanelInfo);
            this.Controls.Add(this.gbGameBoard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Tic-Tac-Toe";
            ((System.ComponentModel.ISupportInitialize)(this.pb1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb9)).EndInit();
            this.gbPanelInfo.ResumeLayout(false);
            this.gbGameBoard.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

