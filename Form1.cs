using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TicTacToe.Properties;

namespace TicTacToe
{
    public partial class Form1 : Form
    {

        enum enPlayer { Player1, Player2, Draw };

        enPlayer CurrentPlayer = enPlayer.Player1;
        private bool GameOver = false;
        private short MovesCount = 0;
        public Form1()
        {
            InitializeComponent(); 
        }

        void WhoPlayingNow()
        {
            if (CurrentPlayer == enPlayer.Player1)
            {
                lblTurn.Text = "Player 1";
            }

            if (CurrentPlayer == enPlayer.Player2)
            {
                lblTurn.Text = "Player 2";
            }
        }

        void ResetPictureBox(PictureBox pictureBox)
        {
            pictureBox.Image = Resources.question_mark_96;
            pictureBox.Tag = "Empty";
            pictureBox.BackColor = Color.FromArgb(19, 35, 78);
           
        }

        void ResetGame()
        {
            ResetPictureBox(pb1);
            ResetPictureBox(pb2);
            ResetPictureBox(pb3);
            ResetPictureBox(pb4);
            ResetPictureBox(pb5);
            ResetPictureBox(pb6);
            ResetPictureBox(pb7);
            ResetPictureBox(pb8);
            ResetPictureBox(pb9);

            GameOver = false;
            MovesCount = 0;
            CurrentPlayer = enPlayer.Player1;
            lblTurn.Text = enPlayer.Player1.ToString();
            lblWinner.Text = "In Progress";

            WhoPlayingNow();
        }
        private bool CheckDraw()
        {
            return MovesCount == 9;
        }

        void ItsDraw()
        {
            GameOver = true;

            lblWinner.Text = enPlayer.Draw.ToString();

            MessageBox.Show(enPlayer.Draw.ToString(),
                "Game Over",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool CheckValues(PictureBox pb1, PictureBox pb2, PictureBox pb3)
        {
            if (pb1.Tag.ToString() != "Empty" && 
                pb2.Tag.ToString() == pb1.Tag.ToString() &&
                pb3.Tag.ToString() == pb1.Tag.ToString())
            {
                pb1.BackColor = Color.Green;
                pb2.BackColor = Color.Green; 
                pb3.BackColor = Color.Green;

                return true;
            }

            return false;
        }

        private bool CheckWinner()
        {
            return

                // Horizontal
                CheckValues(pb1, pb2, pb3) ||
                CheckValues(pb4, pb5, pb6) ||
                CheckValues(pb7, pb8, pb9) ||

                // vertical
                CheckValues(pb1, pb4, pb7) ||
                CheckValues(pb2, pb5, pb8) ||
                CheckValues(pb3, pb6, pb9) ||

                //diagonal
                CheckValues(pb1, pb5, pb9) ||
                CheckValues(pb3, pb5, pb7);


        } 

        private void MakeMove(PictureBox pictureBox)
        {
            if (CurrentPlayer == enPlayer.Player1)
            {
                pictureBox.Image = Resources.X;
                pictureBox.Tag = "X";           
            }
            else
            {
                pictureBox.Image = Resources.O;
                pictureBox.Tag = "O";           
            }

            MovesCount++;
        }

        private void ChangePlayer()
        {
            if (CurrentPlayer == enPlayer.Player1)
            {
                CurrentPlayer = enPlayer.Player2;
            }
            else
            {
                CurrentPlayer = enPlayer.Player1;
            }

            WhoPlayingNow();
        }

        private void AnnounceWinner()
        {
            GameOver = true;

            lblWinner.Text = CurrentPlayer.ToString();

            MessageBox.Show(CurrentPlayer.ToString() + " Wins!",
                "Game Over",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool CheckGameStatus()
        {
            if (CheckWinner())
            {
                AnnounceWinner();

                return true;
            }

            if (CheckDraw())
            {
                ItsDraw();
                return true;
            }

            return false;
        }

        private void PictureClick(object sender, EventArgs e)
        {
            if (GameOver)
                return; 

            PictureBox pictureBox = (PictureBox)sender;

            if (pictureBox.Tag.ToString() != "Empty")
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MakeMove(pictureBox);

            if (CheckGameStatus())
            {
                return;
            }

            ChangePlayer();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

       
    }
}
    


