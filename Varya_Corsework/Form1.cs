using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Varya_Corsework
{
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;

        public Form1()
        {
            InitializeComponent();
            _bitmap = new Bitmap(1920, 1080);
            _graphics = Graphics.FromImage(_bitmap);
            pictureBox1.Image = _bitmap;
            _graphics.Clear(Color.Black);
            paintka();

        }

        private void paintka()
        {
            _graphics.Clear(Color.Black);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}
