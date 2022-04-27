using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GraphLib;

namespace Varya_Corsework
{
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;
        Field field = new Field();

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

            for (int y = 0; y < field.field_size_y; y++)
                for (int x = 0; x < field.field_size_x; x++)
                {
                    switch (field.field[y, x]) 
                    {
                        case Field.cl.empt:
                            break;
                        case Field.cl.wll_:
                            _graphics.DrawImage(field.wall_image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            break;
                        case Field.cl.dot_:
                            _graphics.DrawImage(field.dot_image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            break;
                        case Field.cl.bst_:
                            _graphics.DrawImage(field.boost_image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            break;
                        case Field.cl.dr__:
                            _graphics.DrawImage(field.door_image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            break;
                        case Field.cl.pcmn:
                            _graphics.DrawImage(field.pacman.image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            field.pacman.x = x;
                            field.pacman.y = y;
                            break;
                        case Field.cl.gsrd:
                            _graphics.DrawImage(field.ghost_red.image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            field.ghost_red.x = x;
                            field.ghost_red.y = y;
                            break;
                        default:
                            break;
                    }
                }
            //_graphics.DrawImage(ghost_red.image, new Point(ghost_red.x*IMAGE_SIZE, (ghost_red.y)*IMAGE_SIZE));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        
    }

    public class Field
    {
        public Image wall_image = Varya_Corsework.Properties.Resources.Wall_basic;
        public Image dot_image = Varya_Corsework.Properties.Resources.dot_im;
        public Image door_image= Varya_Corsework.Properties.Resources.door_im;
        public Image boost_image = Varya_Corsework.Properties.Resources.boost_im;
        public int field_size_x = 28;
        public int field_size_y = 31;
        public int IMAGE_SIZE = 20; // размер спрайта
        public Ghost ghost_red = new Ghost();
        public Pacman pacman = new Pacman();
        Graph graph = new Graph();

        public enum cl : int
        {
            empt, // empty cell
            dot_, // dot in cell
            bst_, // boost
            wll_, // wall
            dr__, // door
            pcmn, // hero
            gsrd, // red ghost
            gsbl, // blue ghost
            gsyl, // yellow ghost
            gsgr  // green ghost
        };
        public cl[,] field =
        {
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.dr__, cl.dr__, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ }
        };
    }
    public class Pacman
    {
        public Image image = Varya_Corsework.Properties.Resources.pacman;
        public int x = 0;
        public int y = 0;
        public bool isEateble = false;
        public Pacman()
        {
        }
    }
    public class Ghost
    {
        public Image image = Varya_Corsework.Properties.Resources.ghost_red;
        public int x = 0;
        public int y = 0;
        public bool isEateble = false;
        public Ghost()
        {
        }
    }
}
