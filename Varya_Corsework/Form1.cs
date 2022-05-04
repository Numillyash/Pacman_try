using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// canvas 560*640

namespace Varya_Corsework
{
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;
        Field field = new Field();
        bool isMenu = true;
        bool arrow_right = false;
        bool arrow_left = false;
        bool arrow_down = false;
        bool arrow_up = false;

        private void AI()
        {
            field.setTargets();
        }
        private async Task delayedWork()
        {
            long nanosecPerTick = (1000L * 1000L * 1000L) / Stopwatch.Frequency;
            long nanoSec = 0;
            long milliSec = 0;
            long ms_AI_middle = 0;
            long ms_AI_middle_count = 0;

            long ms_PC_middle = 0;
            long ms_PC_middle_count = 0;

            long ms_PT_middle = 0;
            long ms_PT_middle_count = 0;


            int end_ = 0;
            while (true)
            {
                await Task.Delay(20);

                Stopwatch time10kOperations = Stopwatch.StartNew();
                //Console.WriteLine();
                //Console.WriteLine(field.ghost_red.location_int);
                //Console.WriteLine(field.ghost_red.location);


                if (arrow_right)
                    end_ = field.pacman.TryGo(Pacman.Rotation.right, field);
                else if (arrow_left)
                    end_ = field.pacman.TryGo(Pacman.Rotation.left, field);
                else if (arrow_down)
                    end_ = field.pacman.TryGo(Pacman.Rotation.down, field);
                else if (arrow_up)
                    end_ = field.pacman.TryGo(Pacman.Rotation.up, field);

                if (end_ == -1)
                    Gameover();

                time10kOperations.Stop();
                nanoSec = time10kOperations.ElapsedTicks * nanosecPerTick;
                ms_PC_middle *= ms_PC_middle_count;
                ms_PC_middle += nanoSec;
                ms_PC_middle_count++;
                ms_PC_middle /= ms_PC_middle_count;
                milliSec = time10kOperations.ElapsedMilliseconds;
                Console.WriteLine();
                Console.WriteLine("  Total time looping through pacman operations: {0} nanoseconds", nanoSec);
                Console.WriteLine("  Total time looping through pacman operations: {0} milliseconds", milliSec);
                Console.WriteLine("  Middle time pacman: {0} nanoseconds", ms_PC_middle);

                time10kOperations = Stopwatch.StartNew();
                AI(); 
                time10kOperations.Stop();
                nanoSec = time10kOperations.ElapsedTicks * nanosecPerTick;
                ms_AI_middle *= ms_AI_middle_count;
                ms_AI_middle += nanoSec;
                ms_AI_middle_count++;
                ms_AI_middle /= ms_AI_middle_count;
                milliSec = time10kOperations.ElapsedMilliseconds;
                Console.WriteLine();
                Console.WriteLine("  Total time looping through AI operations: {0} nanoseconds", nanoSec);
                Console.WriteLine("  Total time looping through AI operations: {0} milliseconds", milliSec);
                Console.WriteLine("  Middle time AI: {0} nanoseconds", ms_AI_middle);

                time10kOperations = Stopwatch.StartNew();
                paintka();
                time10kOperations.Stop();
                nanoSec = time10kOperations.ElapsedTicks * nanosecPerTick;
                ms_PT_middle *= ms_PT_middle_count;
                ms_PT_middle += nanoSec;
                ms_PT_middle_count++;
                ms_PT_middle /= ms_PT_middle_count;
                milliSec = time10kOperations.ElapsedMilliseconds;
                Console.WriteLine();
                Console.WriteLine("  Total time looping through PT operations: {0} nanoseconds", nanoSec);
                Console.WriteLine("  Total time looping through PT operations: {0} milliseconds", milliSec);
                Console.WriteLine("  Middle time PT: {0} nanoseconds", ms_PT_middle);
                //time10kOperations.Stop();
            }
        }

        private void Gameover()
        {
            Console.WriteLine("Gameover!");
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
            field.pacman.location = new Point(0, 14 * field.IMAGE_SIZE);
            field.pacman.location_int = new Point(0, 14);
            field.ghost_red.location = new Point(13 * field.IMAGE_SIZE, 12 * field.IMAGE_SIZE);
            field.ghost_red.location_int = new Point(13, 14);
            field.ghost_pink.location = new Point(14 * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
            field.ghost_pink.location_int = new Point(14, 14);
            field.ghost_pink.can_reach_door = true;

            paintka();
        }

        private void paintka()
        {
            _graphics.Clear(Color.Black);

            for (int y = 0; y < Field.field_size_y; y++)
                for (int x = 0; x < Field.field_size_x; x++)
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
                        default:
                            break;
                    }
                }

            _graphics.DrawImage(field.pacman.image, field.pacman.location);
            _graphics.DrawImage(field.ghost_pink.image, field.ghost_pink.location);
            _graphics.DrawImage(field.ghost_red.image, field.ghost_red.location);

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

    public class Field
    {
        public Image wall_image = Varya_Corsework.Properties.Resources.Wall_basic;
        public Image dot_image = Varya_Corsework.Properties.Resources.dot_im;
        public Image door_image = Varya_Corsework.Properties.Resources.door_im;
        public Image boost_image = Varya_Corsework.Properties.Resources.boost_im;
        public static int field_size_x = 28;
        public static int field_size_y = 31;
        public int IMAGE_SIZE = 20; // размер спрайта
        public Ghost_RED ghost_red = new Ghost_RED();
        public Ghost_PINK ghost_pink = new Ghost_PINK();

        public Pacman pacman = new Pacman();
        //Graph graph = new Graph();

        Point orange_scatter = new Point(0, field_size_y);
        Point pink_scatter = new Point(2, -2);
        Point red_scatter = new Point(field_size_x - 3, -2);
        Point blue_scatter = new Point(field_size_x - 1, field_size_y);


        public bool is_intersection()
        {
            if (pacman.location.Equals(ghost_red.location))
                return true;
            if (pacman.location.Equals(ghost_pink.location))
                return true;
            /*if (pacman.x == ghost_blue.x && pacman.y == ghost_blue.y)
                return true;
            if (pacman.x == ghost_orange.x && pacman.y == ghost_orange.y)
                return true;*/
            return false;
        }

        public enum cl : int
        {
            empt, // empty cell
            dot_, // dot in cell
            bst_, // boost
            wll_, // wall
            dr__ // door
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

        public void setTargets()
        {
            ghost_pink.ChangeWay(this, pink_scatter);
            ghost_pink.TryGo(this);
            ghost_red.ChangeWay(this, red_scatter);
            ghost_red.TryGo(this);
        }
    }

    public class Pacman
    {
        public Image image = Varya_Corsework.Properties.Resources.pacman;
        public Point location;
        public Point location_int;
        public int health = 3;
        public Rotation rotation = Rotation.right;
        public enum Rotation
        {
            right,
            down,
            left,
            up
        }
        static int velocity = 4;
        public Size[] rot_vec = { new Size(new Point(velocity, 0)), new Size(new Point(0, velocity)), new Size(new Point(-velocity, 0)), new Size(new Point(0, -velocity)) };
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
            Point point_new = location + rot_vec[(int)rotation];
            //Console.WriteLine();
            //Console.WriteLine(point_new + " " + location_int);
            field.field[location_int.Y, location_int.X] = Field.cl.empt;

            if (location.X % field.IMAGE_SIZE == 0 || location.Y % field.IMAGE_SIZE == 0)
            {

                location_int.X = location.X / field.IMAGE_SIZE + ((location.X % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
                location_int.Y = location.Y / field.IMAGE_SIZE + ((location.Y % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
                if (location.Y % field.IMAGE_SIZE == 0)
                    switch (rotation)
                    {
                        case Rotation.right:
                            if (location.X > (Field.field_size_x-1) * field.IMAGE_SIZE)
                                location_int.X = Field.field_size_x - 1;
                            if (location.X < 0)
                                location_int.X = 0;

                            if (location_int.X < Field.field_size_x-1 && field.field[location_int.Y, location_int.X + 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X + 1] != Field.cl.dr__))
                            {
                                location = point_new;
                            }
                            else if (location_int.X == Field.field_size_x-1 && location_int.Y == 14)
                            {
                                if (location.X < Field.field_size_x * field.IMAGE_SIZE + field.IMAGE_SIZE / 2)
                                {
                                    //Console.WriteLine("Done");
                                    location = point_new;
                                    location_int.X = Field.field_size_x - 1;
                                }
                                else
                                {
                                    location = new Point(-field.IMAGE_SIZE + 1, 14 * field.IMAGE_SIZE);
                                    location_int.X = 0;
                                }
                            }
                            else if (location.X != location_int.X * field.IMAGE_SIZE)
                                location = point_new;
                            break;
                        case Rotation.left:
                            if (location.X < 0)
                                location_int.X = 0;
                            if (location.X > (Field.field_size_x - 1) * field.IMAGE_SIZE)
                                location_int.X = Field.field_size_x - 1;

                            if (location_int.X > 0 && field.field[location_int.Y, location_int.X - 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X - 1] != Field.cl.dr__))
                            {
                                location = point_new;
                            }
                            else if (location_int.X == 0 && location_int.Y == 14)
                            {
                                if (location.X > -field.IMAGE_SIZE/2)
                                {
                                    location = point_new;
                                    location_int.X = 0;
                                }
                                else 
                                {
                                    location = new Point((Field.field_size_x + 1) * field.IMAGE_SIZE - 1, 14 * field.IMAGE_SIZE);
                                    location_int.X = Field.field_size_x-1;
                                }
                            }
                            else if(location.X != location_int.X * field.IMAGE_SIZE)
                                location = point_new;
                            break;
                    }
                if (location.X % field.IMAGE_SIZE == 0)
                    switch (rotation)
                    {
                        case Rotation.up:
                            if (location_int.Y - 1 > 0 && field.field[location_int.Y - 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y - 1, location_int.X] != Field.cl.dr__))
                            {
                                location = point_new;
                            }
                            else if (location.Y != location_int.Y * field.IMAGE_SIZE)
                                location = point_new;
                            break;
                        case Rotation.down:
                            if (location_int.Y + 1 < Field.field_size_y && field.field[location_int.Y + 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y + 1, location_int.X] != Field.cl.dr__))
                            {
                                location = point_new;
                            }
                            else if (location.Y != location_int.Y * field.IMAGE_SIZE)
                                location = point_new;
                            break;
                    }
            }
            else
            {
                location.X = point_new.X % (Field.field_size_x * field.IMAGE_SIZE);
                location.Y = point_new.Y;
            }
            if (field.is_intersection())
                return -1;

            return 0;
        }
    }

    public class Ghost
    {
        public int speed = 4;
        public Point location;
        public Point location_int;
        public Point target;
        public enum Rotation
        {
            right,
            down,
            left,
            up
        }
        public Rotation rotation = Rotation.right; 
        static int velocity = 4;
        public Size[] rot_vec = { new Size(new Point(velocity, 0)), new Size(new Point(0, velocity)), new Size(new Point(-velocity, 0)), new Size(new Point(0, -velocity)) };


        public bool can_reach_door = false;
        public Condition condition = Condition.scatter;
        public enum Condition
        {
            frightened, // страх
            chase, // преследование
            scatter // рассеивание
        }
        public Ghost()
        {
        }
        public int TryGo(Field field)
        {
            Point point_new = location + rot_vec[(int)rotation];
            if (location.X % field.IMAGE_SIZE == 0 && location.Y % field.IMAGE_SIZE == 0)
            {
                location_int.X = location.X / field.IMAGE_SIZE;
                location_int.Y = location.Y / field.IMAGE_SIZE;
                switch (rotation)
                {
                    case Rotation.right:
                        if (location_int.X < Field.field_size_x && field.field[location_int.Y, location_int.X + 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X + 1] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        else if (location_int.X == Field.field_size_x && location_int.Y == 14)
                        {
                            location = new Point(-field.IMAGE_SIZE + 1, 14 * field.IMAGE_SIZE);
                        }
                        break;
                    case Rotation.left:
                        if (location_int.X - 1 >= 0 && field.field[location_int.Y, location_int.X - 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X - 1] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        else if (location_int.X == -1 && location_int.Y == 14)
                        {
                            location = new Point((Field.field_size_x + 1) * field.IMAGE_SIZE - 1, 14 * field.IMAGE_SIZE);
                        }
                        break;
                    case Rotation.up:
                        if (location_int.Y - 1 > 0 && field.field[location_int.Y - 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y - 1, location_int.X] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        break;
                    case Rotation.down:
                        if (location_int.Y + 1 < Field.field_size_y && field.field[location_int.Y + 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y + 1, location_int.X] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        break;
                }
            }
            else
            {
                location.X = point_new.X % (Field.field_size_x * field.IMAGE_SIZE);
                location.Y = point_new.Y;
            }

            return 0;
        }
        public double distance_to_target(Point from, Point to)
        {
            return Math.Sqrt(Math.Pow(from.X - to.X, 2) + Math.Pow(from.Y - to.Y, 2));
        }
        public void ChangeWay(Field field, Point target)
        {
            if (location.X % field.IMAGE_SIZE == 0 && location.Y % field.IMAGE_SIZE == 0)
            {
                location_int.X = location.X / field.IMAGE_SIZE;
                location_int.Y = location.Y / field.IMAGE_SIZE;
                double rast_up;
                double rast_left;
                double rast_down;
                double rast_right;

                Point new_ = new Point(location_int.X, location_int.Y);
                new_.Y++;
                rast_down = distance_to_target(new_, target);

                new_ = new Point(location_int.X, location_int.Y);
                new_.Y--;
                rast_up = distance_to_target(new_, target);

                new_ = new Point(location_int.X, location_int.Y);
                new_.X++;
                rast_right = distance_to_target(new_, target);

                new_ = new Point(location_int.X, location_int.Y);
                new_.X--;
                if (new_.X < 0)
                    new_.X += Field.field_size_x;
                rast_left = distance_to_target(new_, target);

                switch (rotation)
                {
                    case Rotation.right:
                        rast_left = int.MaxValue;
                        break;
                    case Rotation.left:
                        rast_right = int.MaxValue;
                        break;
                    case Rotation.down:
                        rast_up = int.MaxValue;
                        break;
                    case Rotation.up:
                        rast_down = int.MaxValue;
                        break;
                    default:
                        break;
                }


                if (field.field[location_int.Y - 1, location_int.X] == Field.cl.wll_)
                {
                    rast_up = int.MaxValue;
                }

                if (field.field[location_int.Y + 1, location_int.X] == Field.cl.wll_)
                {
                    rast_down = int.MaxValue;
                }
                if (field.field[location_int.Y, location_int.X - 1] == Field.cl.wll_)
                {
                    rast_left = int.MaxValue;
                }
                if (field.field[location_int.Y, location_int.X + 1] == Field.cl.wll_)
                {
                    rast_right = int.MaxValue;
                }


                double min = rast_up > rast_left ? rast_left : rast_up;
                min = min > rast_down ? rast_down : min;
                min = min > rast_right ? rast_right : min;

                if (min == rast_up)
                    rotation = Rotation.up;
                else if (min == rast_left)
                    rotation = Rotation.left;
                else if (min == rast_down)
                    rotation = Rotation.down;
                else
                    rotation = Rotation.right;
            }
        }
    }

    public class Ghost_RED : Ghost
    {
        public Image image = Varya_Corsework.Properties.Resources.ghost_red;

    }

    public class Ghost_PINK : Ghost
    {
        public Image image = Varya_Corsework.Properties.Resources.ghost_pink;
    }
}
