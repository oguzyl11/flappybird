using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBirdGame
{
    public partial class Form1 : Form
    {
        // Oyun değişkenleri
        int boruHizi = 8;
        int yerCekimi = 10;
        int skor = 0;
        bool oyunBitti = false;

        public Form1()
        {
            InitializeComponent();
            StartGame();
        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            // Kuş aşağı düşer
            pictureBird.Top += yerCekimi;

            // Borular sola hareket eder
            pictureBoxPipeTop.Left -= boruHizi;
            pictureBoxPipeBottom.Left -= boruHizi;

            // Ground sola hareket eder
            pictureBoxGround.Left -= boruHizi;

            // Skor güncelleme
            skorLabel.Text = "Skor: " + skor;

            // Borular ekranın solundan çıktıysa sağa geri al
            if (pictureBoxPipeTop.Left < -150)
            {
                pictureBoxPipeTop.Left = 800;
                skor++;
            }
            if (pictureBoxPipeBottom.Left < -150)
            {
                pictureBoxPipeBottom.Left = 800;
                skor++;
            }

            // Ground ekranın solundan çıktıysa sağa geri al
            if (pictureBoxGround.Left < -10)
            {
                pictureBoxGround.Left = 0;
            }

            // Çarpışma kontrolü
            if (pictureBird.Bounds.IntersectsWith(pictureBoxPipeTop.Bounds) ||
                pictureBird.Bounds.IntersectsWith(pictureBoxPipeBottom.Bounds) ||
                pictureBird.Bounds.IntersectsWith(pictureBoxGround.Bounds) ||
                pictureBird.Top < -25 ||
                pictureBird.Top > 650)
            {
                EndGame();
            }
        }

        private void GameKeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (oyunBitti)
                {
                    RestartGame();
                }
                else
                {
                    // Kuş yukarı zıplar
                    yerCekimi = -10;
                }
            }
        }

        private void GameKeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                // Yer çekimi tekrar normale döner
                yerCekimi = 10;
            }
        }

        private void StartGame()
        {
            skorLabel.Text = "Skor: 0";
            skor = 0;
            boruHizi = 8;
            yerCekimi = 10;
            oyunBitti = false;

            pictureBird.Location = new Point(50, 250);
            pictureBoxPipeTop.Location = new Point(500, -100);
            pictureBoxPipeBottom.Location = new Point(500, 400);
            pictureBoxGround.Location = new Point(0, 600);

            gameTimer.Start();
        }

        private void EndGame()
        {
            gameTimer.Stop();
            oyunBitti = true;
            skorLabel.Text = "Oyun Bitti! Skor: " + skor + " - Space ile tekrar başlat";
        }

        private void RestartGame()
        {
            StartGame();
        }
    }
}