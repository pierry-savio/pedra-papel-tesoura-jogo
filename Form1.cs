using Pedra__Papel_e_Tesoura.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pedra__Papel_e_Tesoura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void pedra_picturebox_Click(object sender, EventArgs e)
        {
            int mcPlay = machinePlay();

            if (mcPlay == 1)
            {
                result_label.Text = "Você perdeu!";
            }
            else
            {
                result_label.Text = "Você venceu!";
            }
        }

        private void papel_picturebox_Click(object sender, EventArgs e)
        {
            int mcPlay = machinePlay();

            if (mcPlay == 2)
            {
                result_label.Text = "Você perdeu!";
            }
            else
            {
                result_label.Text = "Você venceu!";
            }
        }

        private void tesouro_picturebox_Click(object sender, EventArgs e)
        {
            int mcPlay = machinePlay();

            if (mcPlay == 0)
            {
                result_label.Text = "Você perdeu!";
            }
            else
            {
                result_label.Text = "Você venceu!";
            }
        }

        public int machinePlay()
        {
            Random rand = new Random();
            int play = rand.Next(3);

            switch (play)
            {
                //pedra
                case 0:
                    machine_play_picturebox.BackgroundImage = Resources.pedra;
                break;

                //papel
                case 1:
                    machine_play_picturebox.BackgroundImage = Resources.papel;
                    break;

                //tesoura
                case 2:
                    machine_play_picturebox.BackgroundImage = Resources.tesoura;
                break;
            }

            return play;
        }
    }
}
