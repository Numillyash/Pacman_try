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
    public class Ghost
    {
        public Image image;
        public int x = 0;
        public int y = 0;
        public bool isEateble = false;
        public Ghost()
        {
            image = Varya_Corsework.Properties.Resources.ghost_red;
        }
    }
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;
        static int IMAGE_SIZE = 20; // размер спрайта
        Ghost ghost_red = new Ghost();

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
            for(int x = 0; x < IMAGE_SIZE*20; x+=IMAGE_SIZE)
                for(int y = 0; y<IMAGE_SIZE*20; y+=IMAGE_SIZE)
                    _graphics.DrawImage(ghost_red.image, new Point(x, y));
            //_graphics.DrawImage(ghost_red.image, new Point(ghost_red.x*IMAGE_SIZE, (ghost_red.y)*IMAGE_SIZE));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }
}
