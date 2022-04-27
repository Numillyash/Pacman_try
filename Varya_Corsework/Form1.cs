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

// canvas 560*640

namespace Varya_Corsework
{
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;
        Field field = new Field();
        GeneratePath grapher = new GeneratePath();
        bool isMenu = true;
        bool arrow_right = false;
        bool arrow_left = false;
        bool arrow_down = false;
        bool arrow_up = false;

        private void AI()
        {
            field.ghost_red.SetTarget(field.pacman);
            var path = grapher.find_shrt_path(field.ghost_red.x_target, field.ghost_red.y_target, field.ghost_red.x, field.ghost_red.y);
            field.field[field.ghost_red.y, field.ghost_red.x] = Field.cl.empt;
            field.field[path[1].y, path[1].x] = Field.cl.gsrd;
            //_graphics.DrawImage(field.ghost_red.image, path[1].x * field.IMAGE_SIZE, path[1].y * field.IMAGE_SIZE);

            field.ghost_pink.SetTarget(field.pacman, field);
            path = grapher.find_shrt_path(field.ghost_pink.x_target, field.ghost_pink.y_target, field.ghost_pink.x, field.ghost_pink.y);

        }
        private async Task delayedWork()
        {
            while (true)
            {
                await Task.Delay(100);
                if (arrow_right)
                    Console.WriteLine(field.pacman.TryGo(Pacman.Rotation.right, field));
                else if (arrow_left)
                    Console.WriteLine(field.pacman.TryGo(Pacman.Rotation.left, field));
                else if (arrow_down)
                    Console.WriteLine(field.pacman.TryGo(Pacman.Rotation.down, field));
                else if (arrow_up)
                    Console.WriteLine(field.pacman.TryGo(Pacman.Rotation.up, field));
                Console.WriteLine(field.pacman.x);
                AI();
                paintka();
                //
                //AI();
                Refresh();
            }
        }

        //This could be a button click event handler or the like */
        private void StartAsyncTimedWork()
        {
            Task ignoredAwaitableResult = this.delayedWork();
        }

        public Form1()
        {
            InitializeComponent();
            _bitmap = new Bitmap(1920, 1080);
            _graphics = Graphics.FromImage(_bitmap);
            pictureBox1.Image = _bitmap;

            init_field();
            StartAsyncTimedWork();
        }

        private void show_menu()
        {
            _graphics.Clear(Color.Black);
            _graphics.DrawImage(Varya_Corsework.Properties.Resources.Menu_type_1_inactive, 0, 0);
        }

        private void init_field()
        {
            _graphics.Clear(Color.Black);
            for (int y = 0; y < field.field_size_y; y++)
                for (int x = 0; x < field.field_size_x; x++)
                {
                    if (field.field[y, x] == Field.cl.pcmn)
                    {
                        field.pacman.x = x;
                        field.pacman.y = y;
                    }
                    if (field.field[y, x] == Field.cl.gsrd)
                    {
                        field.ghost_red.x = x;
                        field.ghost_red.y = y;
                    }
                    if (field.field[y, x] == Field.cl.gspk)
                    {
                        field.ghost_pink.x = x;
                        field.ghost_pink.y = y;
                    }

                    switch (field.field[y, x])
                    {
                        case Field.cl.wll_:
                            break;

                        default:
                            grapher.g.AddVertex(x, y);
                            break;
                    }
                }
            for (int y = 0; y < field.field_size_y; y++)
                for (int x = 0; x < field.field_size_x; x++)
                {
                    if (x != field.field_size_x - 1)
                        switch (field.field[y, x + 1])
                        {
                            case Field.cl.wll_:
                                break;

                            default:
                                grapher.g.AddEdge(x, y, x + 1, y, 1);
                                break;
                        }
                    if (x != 0)
                        switch (field.field[y, x - 1])
                        {
                            case Field.cl.wll_:
                                break;

                            default:
                                grapher.g.AddEdge(x, y, x - 1, y, 1);
                                break;
                        }
                    if (y != field.field_size_y - 1)
                        switch (field.field[y + 1, x])
                        {
                            case Field.cl.wll_:
                                break;

                            default:
                                grapher.g.AddEdge(x, y, x, y + 1, 1);
                                break;
                        }
                    if (y != 0)
                        switch (field.field[y - 1, x])
                        {
                            case Field.cl.wll_:
                                break;

                            default:
                                grapher.g.AddEdge(x, y, x, y - 1, 1);
                                break;
                        }
                }
            grapher.g.AddEdge(0, 14, 27, 14, 1);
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
                        case Field.cl.gspk:
                            _graphics.DrawImage(field.ghost_pink.image, x * field.IMAGE_SIZE, y * field.IMAGE_SIZE);
                            field.ghost_pink.x = x;
                            field.ghost_pink.y = y;
                            break;
                        default:
                            break;
                    }
                }
            
            for (int i = 0; i < field.pacman.health; i++)
            {
                _graphics.DrawImage(Varya_Corsework.Properties.Resources.pacman, i * field.IMAGE_SIZE, 620);
            }
            Refresh();
            //_graphics.DrawImage(ghost_red.image, new Point(ghost_red.x*IMAGE_SIZE, (ghost_red.y)*IMAGE_SIZE));
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            arrow_down = false;
            arrow_left = false;
            arrow_right = false;
            arrow_up = false;

            if (e.KeyCode == Keys.Right && arrow_right == false)
                arrow_right = true;
            else if (e.KeyCode == Keys.Left && arrow_left == false)
                arrow_left = true;
            else if (e.KeyCode == Keys.Down && arrow_down == false)
                arrow_down = true;
            else if (e.KeyCode == Keys.Up && arrow_up == false)
                arrow_up = true;
            Console.WriteLine(e.KeyCode);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {/*
            if (e.KeyCode == Keys.Right && arrow_right == true)
                arrow_right = false;
            if (e.KeyCode == Keys.Left && arrow_left == true)
                arrow_left = false;
            if (e.KeyCode == Keys.Down && arrow_down == true)
                arrow_down = false;
            if (e.KeyCode == Keys.Up && arrow_up == true)
                arrow_up = false;*/
        }
    }

    public class Field
    {
        public Image wall_image = Varya_Corsework.Properties.Resources.Wall_basic;
        public Image dot_image = Varya_Corsework.Properties.Resources.dot_im;
        public Image door_image = Varya_Corsework.Properties.Resources.door_im;
        public Image boost_image = Varya_Corsework.Properties.Resources.boost_im;
        public int field_size_x = 28;
        public int field_size_y = 31;
        public int IMAGE_SIZE = 20; // размер спрайта
        public Ghost_RED ghost_red = new Ghost_RED();
        public Ghost_PINK ghost_pink = new Ghost_PINK();

        public Pacman pacman = new Pacman();
        //Graph graph = new Graph();

        public enum cl : int
        {
            empt, // empty cell
            dot_, // dot in cell
            bst_, // boost
            wll_, // wall
            dr__, // door
            pcmn, // hero
            gsrd, // red ghost
            gspk, // blue ghost
            gsor, // yellow ghost
            gsbl  // green ghost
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
            { cl.empt, cl.pcmn, cl.empt, cl.empt, cl.empt, cl.empt, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.empt, cl.gspk, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.gsrd, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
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
        public int health = 3;
        public Rotation rotation = Rotation.right;
        public enum Rotation
        {
            right,
            down,
            left,
            up
        }
        public Pacman()
        {
        }
        public void changeRotation(Rotation rot)
        {
            rotation = rot;
            switch (rotation)
            {
                case Rotation.right:
                    image = Varya_Corsework.Properties.Resources.pacman;
                    break;
                case Rotation.left:
                    image = Varya_Corsework.Properties.Resources.pacman;
                    image.RotateFlip(RotateFlipType.RotateNoneFlipX);
                    break;
                case Rotation.down:
                    image = Varya_Corsework.Properties.Resources.pacman;
                    image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    break;
                case Rotation.up:
                    image = Varya_Corsework.Properties.Resources.pacman;
                    image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    image.RotateFlip(RotateFlipType.RotateNoneFlipXY);
                    break;
            }
        }
        public int TryGo(Rotation rot, Field field)
        {
            changeRotation(rot);

            field.field[y, x] = Field.cl.empt;
            switch (rotation)
            {
                case Rotation.right:
                    if (x + 1 < field.field_size_x && field.field[y, x + 1] != Field.cl.wll_ && field.field[y, x + 1] != Field.cl.dr__)
                    {
                        if (field.field[y, x + 1] == Field.cl.gsbl && field.field[y, x + 1] == Field.cl.gspk && field.field[y, x + 1] == Field.cl.gsor && field.field[y, x + 1] == Field.cl.gsrd)
                            return -1;
                        x++;
                    }
                    else if (x == field.field_size_x - 1 && y == 14)
                    {
                        x = 0;
                    }
                    break;
                case Rotation.left:
                    if (x - 1 >= 0 && field.field[y, x - 1] != Field.cl.wll_ && field.field[y, x - 1] != Field.cl.dr__)
                    {
                        if (field.field[y, x - 1] == Field.cl.gsbl && field.field[y, x - 1] == Field.cl.gspk && field.field[y, x - 1] == Field.cl.gsor && field.field[y, x - 1] == Field.cl.gsrd)
                            return -1;
                        x--;
                    }
                    else if (x == 0 && y == 14)
                    {
                        x = field.field_size_x - 1;
                    }
                    break;
                case Rotation.up:
                    if (y - 1 > 0 && field.field[y - 1, x] != Field.cl.wll_ && field.field[y - 1, x] != Field.cl.dr__)
                    {
                        if (field.field[y - 1, x] == Field.cl.gsbl && field.field[y - 1, x] == Field.cl.gspk && field.field[y - 1, x] == Field.cl.gsor && field.field[y - 1, x] == Field.cl.gsrd)
                            return -1;
                        y--;
                    }
                    break;
                case Rotation.down:
                    if (y + 1 < field.field_size_y && field.field[y + 1, x] != Field.cl.wll_ && field.field[y + 1, x] != Field.cl.dr__)
                    {
                        if (field.field[y + 1, x] == Field.cl.gsbl && field.field[y + 1, x] == Field.cl.gspk && field.field[y + 1, x] == Field.cl.gsor && field.field[y + 1, x] == Field.cl.gsrd)
                            return -1;
                        y++;
                    }
                    break;
            }

            field.field[y, x] = Field.cl.pcmn;
            return 0;
        }
    }

    public class Ghost
    {
        public int x = 0;
        public int y = 0;
        public bool isEateble = false;
        public Ghost()
        {
        }
    }

    public class Ghost_RED : Ghost
    {
        public Image image = Varya_Corsework.Properties.Resources.ghost_red;
        public int x_target = 0;
        public int y_target = 0;

        public void SetTarget(Pacman pacman)
        {
            x_target = pacman.x;
            y_target = pacman.y;
        }
    }

    public class Ghost_PINK : Ghost
    {
        public Image image = Varya_Corsework.Properties.Resources.ghost_pink;
        public int x_target = 0;
        public int y_target = 0;

        public void SetTarget(Pacman pacman, Field field)
        {
            switch (pacman.rotation)
            {
                case Pacman.Rotation.right:
                    if (pacman.x + 1 < field.field_size_x && field.field[pacman.y, pacman.x + 1] != Field.cl.wll_)
                    {
                        if (pacman.x + 2 < field.field_size_x && field.field[pacman.y, pacman.x + 2] != Field.cl.wll_)
                        {
                            if (pacman.x + 3 < field.field_size_x && field.field[pacman.y, pacman.x + 3] != Field.cl.wll_)
                            {
                                if (pacman.x + 4 < field.field_size_x && field.field[pacman.y, pacman.x + 4] != Field.cl.wll_)
                                {
                                    x_target = pacman.x + 4;
                                    y_target = pacman.y;
                                }
                                else
                                {
                                    x_target = pacman.x + 3;
                                    y_target = pacman.y;
                                }
                            }
                            else
                            {
                                x_target = pacman.x + 2;
                                y_target = pacman.y;
                            }
                        }
                        else
                        {
                            x_target = pacman.x + 1;
                            y_target = pacman.y;
                        }
                    }
                    else
                    {
                        x_target = pacman.x;
                        y_target = pacman.y;
                    }
                    if (pacman.x + 4 >= field.field_size_x && pacman.y == 14)
                    {
                        x_target = pacman.x + 4 - field.field_size_x;
                        y_target = pacman.y;
                    }
                    break;
                case Pacman.Rotation.left:
                    if (pacman.x - 1 >= 0 && field.field[pacman.y, pacman.x - 1] != Field.cl.wll_)
                    {
                        if (pacman.x - 2 >= 0 && field.field[pacman.y, pacman.x - 2] != Field.cl.wll_)
                        {
                            if (pacman.x - 3 >= 0 && field.field[pacman.y, pacman.x - 3] != Field.cl.wll_)
                            {
                                if (pacman.x - 4 >= 0 && field.field[pacman.y, pacman.x - 4] != Field.cl.wll_)
                                {
                                    x_target = pacman.x - 4;
                                    y_target = pacman.y;
                                }
                                else
                                {
                                    x_target = pacman.x - 3;
                                    y_target = pacman.y;
                                }
                            }
                            else
                            {
                                x_target = pacman.x - 2;
                                y_target = pacman.y;
                            }
                        }
                        else
                        {
                            x_target = pacman.x - 1;
                            y_target = pacman.y;
                        }
                    }
                    else
                    {
                        x_target = pacman.x;
                        y_target = pacman.y;
                    }
                    if (pacman.x - 4 < 0 && pacman.y == 14)
                    {
                        x_target = (pacman.x - 4) + field.field_size_x;
                        y_target = pacman.y;
                    }
                    break;
                default:
                    x_target = pacman.x;
                    y_target = pacman.y;
                    break;
            }
        }
    }
}
