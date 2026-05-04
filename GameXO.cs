using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game_X_O
{
    public partial class GameXO : Form
    {
        public GameXO()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void GameXO_Paint(object sender, PaintEventArgs e)
        {

             Color color = Color.CadetBlue;
                Pen pen = new Pen(color);

            
                pen.Width = 10;
                pen.EndCap= System.Drawing.Drawing2D.LineCap.Round;
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                e.Graphics.DrawLine(pen, 400, 300, 1050, 300);
                e.Graphics.DrawLine(pen, 400, 460, 1050, 460);
                e.Graphics.DrawLine(pen, 610, 140, 610, 620);
                e.Graphics.DrawLine(pen,840,140,840,620);
          
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
