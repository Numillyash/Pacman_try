using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// ПОСЛЕ СМЕРТИ ОБНОВЛЯТЬ ПОЛЕ

namespace Varya_Corsework
{
    public partial class Form1 : Form
    {
        private readonly Graphics _graphics;
        private Bitmap _bitmap;
        Field field = new Field();
        bool isFright = false;
        long Fright_time = 0;
        bool isMenu = true;
        bool arrow_right = false;
        bool arrow_left = false;
        bool arrow_down = false;
        bool arrow_up = false;
        bool enter = false;
        bool escape = false;
        long time = 0;
        bool GameStop = false;
        bool gameover = false;
        int menu_type = 0;
        int menu_option = 0;
        PrivateFontCollection pfc = new PrivateFontCollection();

        private void AI()
        {
            field.setTargets();
        }

        private async Task delayedWork()
        {
            if (!isMenu)
            {
                int end_ = 0;
                while (!gameover)
                {
                    if (!GameStop)
                    {
                        await Task.Delay(40);
                        if (!isFright)
                            time += 40;
                        else
                            Fright_time += 40;

                        if (Fright_time == 40 * 25 * 10)
                        {
                            Fright_time = 0;
                            isFright = false;
                            foreach (var ghost in field.ghosts)
                            {
                                if (ghost.condition == Ghost.Condition.frightened)
                                {
                                    ghost.condition = Ghost.Condition.scatter;
                                }
                            }
                        }

                        for (int i = 0; i < 4; i++)
                        {
                            if (field.ghosts[i].condition != Ghost.Condition.frightened)
                                switch (i)
                                {
                                    case 0:
                                        field.ghosts[i].image = Varya_Corsework.Properties.Resources.ghost_red;
                                        break;
                                    case 1:
                                        field.ghosts[i].image = Varya_Corsework.Properties.Resources.ghost_pink;
                                        break;
                                    case 2:
                                        field.ghosts[i].image = Varya_Corsework.Properties.Resources.ghost_orange;
                                        break;
                                    case 3:
                                        field.ghosts[i].image = Varya_Corsework.Properties.Resources.ghost_blue;
                                        break;
                                }
                        }

                        if (arrow_right)
                            end_ = field.pacman.TryGo(Pacman.Rotation.right, field);
                        else if (arrow_left)
                            end_ = field.pacman.TryGo(Pacman.Rotation.left, field);
                        else if (arrow_down)
                            end_ = field.pacman.TryGo(Pacman.Rotation.down, field);
                        else if (arrow_up)
                            end_ = field.pacman.TryGo(Pacman.Rotation.up, field);

                        if (end_ == -1)
                        {
                            Gameover();
                            continue;
                        }

                        if (arrow_right)
                            end_ = field.pacman.TryGo(Pacman.Rotation.right, field);
                        else if (arrow_left)
                            end_ = field.pacman.TryGo(Pacman.Rotation.left, field);
                        else if (arrow_down)
                            end_ = field.pacman.TryGo(Pacman.Rotation.down, field);
                        else if (arrow_up)
                            end_ = field.pacman.TryGo(Pacman.Rotation.up, field);

                        if (end_ == -1)
                        {
                            Gameover();
                            continue;
                        }

                        field.pacman.ChangePict();
                        field.setScore();

                        foreach (var ghost in field.ghosts)
                        {
                            if (ghost.condition == Ghost.Condition.frightened)
                            {
                                ghost.image = Properties.Resources.ghost_fright;
                                ghost.rot_vec = (Size[])Ghost.rot_vec_sc;
                                isFright = true;
                            }
                        }
                        if (!isFright)
                        {
                            if (time % 27000 >= 5000)
                                foreach (var ghost in field.ghosts)
                                {
                                    if (ghost.location.X % 4 != 0)
                                        ghost.location.X -= ghost.location.X % 4;
                                    if (ghost.location.Y % 4 != 0)
                                        ghost.location.Y -= ghost.location.Y % 4;
                                    if (ghost.condition != Ghost.Condition.chase)
                                        switch (ghost.rotation)
                                        {
                                            case Ghost.Rotation.right:
                                                ghost.rotation = Ghost.Rotation.left;
                                                break;
                                            case Ghost.Rotation.left:
                                                ghost.rotation = Ghost.Rotation.right;
                                                break;
                                            case Ghost.Rotation.up:
                                                ghost.rotation = Ghost.Rotation.down;
                                                break;
                                            case Ghost.Rotation.down:
                                                ghost.rotation = Ghost.Rotation.up;
                                                break;
                                        }
                                    ghost.condition = Ghost.Condition.chase;
                                    ghost.rot_vec = (Size[])Ghost.rot_vec_cs;

                                }
                            else
                                foreach (var ghost in field.ghosts)
                                {
                                    if (ghost.condition != Ghost.Condition.scatter)
                                        switch (ghost.rotation)
                                        {
                                            case Ghost.Rotation.right:
                                                ghost.rotation = Ghost.Rotation.left;
                                                break;
                                            case Ghost.Rotation.left:
                                                ghost.rotation = Ghost.Rotation.right;
                                                break;
                                            case Ghost.Rotation.up:
                                                ghost.rotation = Ghost.Rotation.down;
                                                break;
                                            case Ghost.Rotation.down:
                                                ghost.rotation = Ghost.Rotation.up;
                                                break;
                                        }
                                    ghost.condition = Ghost.Condition.scatter;
                                    ghost.rot_vec = (Size[])Ghost.rot_vec_sc;
                                }
                        }

                        int dot_real = 0;
                        int boost_real = 0;
                        foreach (var i in field.field)
                        {
                            if (i == Field.cl.dot_)
                                dot_real++;
                            if (i == Field.cl.bst_)
                                boost_real++;
                        }
                        if (dot_real == 0 && boost_real == 0)
                        {
                            menu_type = 2;
                            gameover = true;

                            isMenu = true;
                            menu_type = 3;
                        }

                        if (end_ == -1)
                        {
                            Gameover();
                            continue;
                        }
                        AI();

                        paintka();
                    }
                    else
                    {
                        await Task.Delay(40);
                        time += 40;
                        if (time > 1000)
                        {
                            init_field();
                            GameStop = false;
                        }
                    }
                }
                delayedWork();
            }
            else
            {
                if (menu_type == 0)
                {
                    while (true)
                    {
                        await Task.Delay(80);
                        if (escape)
                        {
                            if (menu_type == 0)
                                Application.Exit();
                            else
                                menu_type = 0;
                        }
                        else if (enter && menu_type == 0)
                            switch (menu_option)
                            {
                                case 0: isMenu = false; break;
                                case 1: Application.Exit(); break;
                                case 2: menu_type = 1; break;
                                case 3: menu_type = 5; break;
                            }
                        else if (arrow_down && menu_type == 0)
                            menu_option = (menu_option + 1) % 4;
                        else if (arrow_up && menu_type == 0)
                            menu_option = (menu_option - 1) < 0 ? 3 : (menu_option - 1);
                        Console.WriteLine(menu_option);
                        paint_menu();
                        if (!isMenu)
                            break;
                        //paintka();
                    }
                }
                else
                {
                    while (true)
                    {
                        await Task.Delay(80);
                        if (escape)
                        {
                            Application.Exit();
                        }
                        paint_menu();
                    }
                }
                if (!isMenu)
                    delayedWork();
            }
        }

        private void Gameover()
        {
            Console.WriteLine("Gameover!");
            field.pacman.health--;
            if (field.pacman.health == 0)
            {
                menu_type = 2;
                gameover = true;
                isMenu = true;
            }
            else
            {
                GameStop = true;
                time = 0;
            }
        }

        //This could be a button click event handler or the like */
        private void StartAsyncTimedWork()
        {
            Task ignoredAwaitableResult = this.delayedWork();
        }

        private void LoadFont()
        {

            using (MemoryStream fontStream = new MemoryStream(Properties.Resources.ConsolaMono_Bold))
            {
                // create an unsafe memory block for the font data
                System.IntPtr data = Marshal.AllocCoTaskMem((int)fontStream.Length);
                // create a buffer to read in to
                byte[] fontdata = new byte[fontStream.Length];
                // read the font data from the resource
                fontStream.Read(fontdata, 0, (int)fontStream.Length);
                // copy the bytes to the unsafe memory block
                Marshal.Copy(fontdata, 0, data, (int)fontStream.Length);
                // pass the font to the font collection
                pfc.AddMemoryFont(data, (int)fontStream.Length);
                // close the resource stream
                fontStream.Close();
                // free the unsafe memory
                Marshal.FreeCoTaskMem(data);

            }

        }

        public Form1()
        {
            InitializeComponent();
            _bitmap = new Bitmap(1920, 1080);
            _graphics = Graphics.FromImage(_bitmap);
            pictureBox1.Image = _bitmap;
            LoadFont();
            init_field();
            //while(!gameover)
            StartAsyncTimedWork();
        }

        private void init_field()
        {
            //

            for (int y = 0; y < Field.field_size_y; y++)
                for (int x = 0; x < Field.field_size_x; x++)
                {
                    field.field[y, x] = field.field_pred[y, x];
                }

            field.score = 0;
            field.score_st = "0";
            field.dots = 279;
            field.boosts = 4;
            field.eaten = 0;
            field.bst_counter = 4;

            //public Image image = Varya_Corsework.Properties.Resources.ghost_pink;
            _graphics.Clear(Color.Black);
            //
            field.pacman.location = new Point(0, 14 * field.IMAGE_SIZE);
            field.pacman.location_int = new Point(0, 14);
            //
            field.ghosts[(int)Field.ghost_num.Red].location = new Point(13 * field.IMAGE_SIZE, 11 * field.IMAGE_SIZE);
            field.ghosts[(int)Field.ghost_num.Red].location_int = new Point(13, 11);
            field.ghosts[(int)Field.ghost_num.Red].scatter_point = new Point(Field.field_size_x - 3, -2);
            field.ghosts[(int)Field.ghost_num.Red].image = Varya_Corsework.Properties.Resources.ghost_red;
            field.ghosts[(int)Field.ghost_num.Red].condition = Ghost.Condition.scatter;
            //
            field.ghosts[(int)Field.ghost_num.Pink].location = new Point(13 * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
            field.ghosts[(int)Field.ghost_num.Pink].location_int = new Point(13, 14);
            field.ghosts[(int)Field.ghost_num.Pink].can_reach_door = true;
            field.ghosts[(int)Field.ghost_num.Pink].scatter_point = new Point(2, -2);
            field.ghosts[(int)Field.ghost_num.Pink].image = Varya_Corsework.Properties.Resources.ghost_pink;
            field.ghosts[(int)Field.ghost_num.Pink].condition = Ghost.Condition.scatter;
            //
            field.ghosts[(int)Field.ghost_num.Orange].location = new Point(14 * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
            field.ghosts[(int)Field.ghost_num.Orange].location_int = new Point(14, 14);
            field.ghosts[(int)Field.ghost_num.Orange].can_reach_door = false;
            field.ghosts[(int)Field.ghost_num.Orange].scatter_point = new Point(-2, Field.field_size_y + 2);
            field.ghosts[(int)Field.ghost_num.Orange].image = Varya_Corsework.Properties.Resources.ghost_orange;
            field.ghosts[(int)Field.ghost_num.Orange].condition = Ghost.Condition.scatter;
            //
            field.ghosts[(int)Field.ghost_num.Blue].location = new Point(12 * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
            field.ghosts[(int)Field.ghost_num.Blue].location_int = new Point(12, 14);
            field.ghosts[(int)Field.ghost_num.Blue].can_reach_door = false;
            field.ghosts[(int)Field.ghost_num.Blue].scatter_point = new Point(Field.field_size_x + 1, Field.field_size_y + 2);
            field.ghosts[(int)Field.ghost_num.Blue].image = Varya_Corsework.Properties.Resources.ghost_blue;
            field.ghosts[(int)Field.ghost_num.Blue].condition = Ghost.Condition.scatter;
            paintka();
        }

        private void paint_menu()
        {
            _graphics.Clear(Color.Black);
            _graphics.DrawImage(Varya_Corsework.Properties.Resources.Menu_type_1_inactive, 0, 0);

            if (menu_type == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    _graphics.DrawImage(field.pacman.images[i], i * field.IMAGE_SIZE + 230, 150);
                }
                _graphics.DrawString("PACMAN GAME", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(185, 170));

                _graphics.DrawString("НАЧАТЬ", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(223, 300));
                _graphics.DrawString("ВЫХОД", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(230, 350));
                _graphics.DrawString("ИНФО", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(237, 400));
                _graphics.DrawString("МАНУАЛ", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(223, 450));

                _graphics.DrawRectangle(new Pen(Color.FromArgb(151, 0, 255), 10), new Rectangle(205, 298 + menu_option * 50, 130, 40));
            }
            else if (menu_type == 1)
            {
                _graphics.DrawString("Игра создана: \n\nБарановой Варварой Романовной\nГруппа: 4851001/10001\nГод: 2022\n\nСанкт-Петербургский\nПолитехнический Институт\nимени Петра Великого\n\nИнститут кибербезопасности и\nзащиты информации\n\nКафедра информационной\nбезопасности компьютерных\nсистем", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(50, 50));
            }
            else if (menu_type == 2)
            {
                _graphics.DrawString("Вы проиграли!\nНажмите Esc чтобы выйти", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(100, 100));
            }
            else if (menu_type == 3)
            {
                _graphics.DrawString("Вы выиграли!\nНажмите Esc чтобы выйти", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(100, 100));

            }
            else if (menu_type == 5)
            {
                _graphics.DrawString("Управление меню происходит\nпосредством стрелок для \nвыбора пункта меню и\nкнопок Enter и Esc для\nвзаимодействия с меню и \nвыходом из приложения\nили пункта меню\n\nУправление Пакменом происходит\nпосредством стрелок для\nповорота в нужное\nнаправление", new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(50, 50));

            }
            Refresh();
            //_graphics.DrawImage(ghost_red.image, new Point(ghost_red.x*IMAGE_SIZE, (ghost_red.y)*IMAGE_SIZE));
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
            foreach (var ghost in field.ghosts)
                _graphics.DrawImage(ghost.image, ghost.location);

            for (int i = 0; i < field.pacman.health; i++)
            {
                _graphics.DrawImage(Varya_Corsework.Properties.Resources.pacman, i * field.IMAGE_SIZE, 620);
            }
            //for (int i = 0; i < 4; i++)
            //{
            //    _graphics.DrawImage(field.pacman.images[i], i * field.IMAGE_SIZE + 200, 620);
            //}
            _graphics.DrawString(field.score_st, new System.Drawing.Font(pfc.Families[0], 18), new System.Drawing.SolidBrush(System.Drawing.Color.Yellow), new Point(533 - 14 * field.score_st.Length, 612));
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
            enter = false;
            escape = false;

            if (e.KeyCode == Keys.Enter)
                enter = true;
            else if (e.KeyCode == Keys.Escape)
                escape = true;
            else if (e.KeyCode == Keys.Right)
                arrow_right = true;
            else if (e.KeyCode == Keys.Left)
                arrow_left = true;
            else if (e.KeyCode == Keys.Down)
                arrow_down = true;
            else if (e.KeyCode == Keys.Up)
                arrow_up = true;
            //Console.WriteLine(e.KeyCode);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (isMenu)
            {
                arrow_down = false;
                arrow_left = false;
                arrow_right = false;
                arrow_up = false;
                enter = false;
                escape = false;
            }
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
        public static int field_size_x = 27;
        public static int field_size_y = 31;
        public int IMAGE_SIZE = 20; // размер спрайта
        public int score = 0;
        public string score_st = "0";
        public int dots = 279;
        public int boosts = 4;
        public int eaten = 0;
        public int bst_counter = 4;

        public Pacman pacman = new Pacman();

        public enum ghost_num : int
        {
            Red,
            Pink,
            Orange,
            Blue
        };

        public Ghost[] ghosts = { new Ghost(), new Ghost(), new Ghost(), new Ghost() };

        public bool is_intersection()
        {
            foreach (var i in ghosts)
            {
                if (i.location.Equals(pacman.location) && i.condition != Ghost.Condition.frightened)
                    return true;
                else if (i.location.Equals(pacman.location) && i.condition == Ghost.Condition.frightened)
                {
                    i.location_int = new Point(13, 11);
                    i.location = new Point(13 * IMAGE_SIZE, 11 * IMAGE_SIZE);
                    i.condition = Ghost.Condition.chase;
                    eaten++;
                }
            }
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
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.dr__, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.empt, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ }
        };

        public cl[,] field_pred =
        {
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.dr__, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.empt, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.empt, cl.empt, cl.empt, cl.empt, cl.empt, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.empt, cl.empt, cl.empt, cl.empt, cl.empt },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.bst_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.bst_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_, cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_, cl.dot_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.dot_, cl.wll_ },
            { cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_, cl.wll_ }
        };

        public void setTargets()
        {
            for (int i = 0; i < ghosts.Length; i++)
            {
                ghosts[i].SetCells(i, this);
                switch (ghosts[i].condition)
                {
                    case Ghost.Condition.scatter:
                        ghosts[i].ChangeWay(this, ghosts[i].scatter_point);
                        break;
                    case Ghost.Condition.frightened:
                        ghosts[i].ChangeWay(this, ghosts[i].frigtened_point);
                        break;
                    case Ghost.Condition.chase:
                        ghosts[i].ChangeWay(this, ghosts[i].target_point);
                        break;
                }
                ghosts[i].TryGo(this);
            }
        }
        public void setScore()
        {
            int dot_real = 0;
            int boost_real = 0;
            foreach (var i in field)
            {
                if (i == cl.dot_)
                    dot_real++;
                if (i == cl.bst_)
                    boost_real++;
            }
            if (bst_counter != boost_real)
            {
                bst_counter--;
                for (int i = 0; i < ghosts.Length; i++)
                {
                    ghosts[i].condition = Ghost.Condition.frightened;
                }
                Console.WriteLine("BOOST");
            }
            score = (dots - dot_real) * 10 + (boosts - boost_real) * 50 + eaten * 200;
            score_st = String.Format("{0}", score);
            if ((dots - dot_real) <= 279 - 30)
                ghosts[(int)Field.ghost_num.Blue].can_reach_door = true;
            if ((dots - dot_real) <= 279 - 93)
                ghosts[(int)Field.ghost_num.Orange].can_reach_door = true;
        }
    }

    public class Pacman
    {
        public Image image = Varya_Corsework.Properties.Resources.pacman1;
        public Image[] images = { Varya_Corsework.Properties.Resources.pacman1, Varya_Corsework.Properties.Resources.pacman2, Varya_Corsework.Properties.Resources.pacman3, Varya_Corsework.Properties.Resources.pacman2 };
        public Image[] images_stock = { Varya_Corsework.Properties.Resources.pacman1, Varya_Corsework.Properties.Resources.pacman2, Varya_Corsework.Properties.Resources.pacman3, Varya_Corsework.Properties.Resources.pacman2 };

        public int pict_num = 0;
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
        static int velocity = 2;
        public Size[] rot_vec = { new Size(new Point(velocity, 0)), new Size(new Point(0, velocity)), new Size(new Point(-velocity, 0)), new Size(new Point(0, -velocity)) };
        public Pacman()
        {
        }
        public void changeRotation(Rotation rot, Field field)
        {
            if (location.X % field.IMAGE_SIZE == 0 && location.Y % field.IMAGE_SIZE == 0)
            {
                rotation = rot;
                switch (rotation)
                {
                    case Rotation.right:
                        for (int i = 0; i < 4; i++)
                        {
                            images[i] = (Image)images_stock[i].Clone();
                        }
                        break;
                    case Rotation.left:
                        for (int i = 0; i < 4; i++)
                        {
                            images[i] = (Image)images_stock[i].Clone();
                            images[i].RotateFlip(RotateFlipType.RotateNoneFlipX);
                        }
                        break;
                    case Rotation.down:
                        for (int i = 0; i < 4; i++)
                        {
                            images[i] = (Image)images_stock[i].Clone();
                            images[i].RotateFlip(RotateFlipType.Rotate90FlipNone);
                        }
                        break;
                    case Rotation.up:
                        for (int i = 0; i < 4; i++)
                        {
                            images[i] = (Image)images_stock[i].Clone();
                            images[i].RotateFlip(RotateFlipType.Rotate90FlipNone);
                            images[i].RotateFlip(RotateFlipType.RotateNoneFlipXY);
                        }
                        break;
                }
            }
        }
        public int TryGo(Rotation rot, Field field)
        {
            changeRotation(rot, field);
            Point point_new = location + rot_vec[(int)rotation];
            //Console.WriteLine();
            //Console.WriteLine(point_new + " " + location_int);
            //Console.WriteLine(pict_num);
            field.field[location_int.Y, location_int.X] = Field.cl.empt;

            if (location.X % field.IMAGE_SIZE == 0 || location.Y % field.IMAGE_SIZE == 0)
            {

                location_int.X = location.X / field.IMAGE_SIZE + ((location.X % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
                location_int.Y = location.Y / field.IMAGE_SIZE + ((location.Y % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
                if (location.Y % field.IMAGE_SIZE == 0)
                    switch (rotation)
                    {
                        case Rotation.right:
                            if (location.X > (Field.field_size_x - 1) * field.IMAGE_SIZE)
                                location_int.X = Field.field_size_x - 1;
                            if (location.X < 0)
                                location_int.X = 0;

                            if (location_int.X < Field.field_size_x - 1 && field.field[location_int.Y, location_int.X + 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X + 1] != Field.cl.dr__))
                            {
                                location = point_new;
                            }
                            else if (location_int.X == Field.field_size_x - 1 && location_int.Y == 14)
                            {
                                if (location.X < Field.field_size_x * field.IMAGE_SIZE)
                                {
                                    //Console.WriteLine("Done");
                                    location = point_new;
                                    location_int.X = Field.field_size_x - 1;
                                }
                                else
                                {
                                    location = new Point(-field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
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
                                if (location.X > -field.IMAGE_SIZE / 2)
                                {
                                    location = point_new;
                                    location_int.X = 0;
                                }
                                else
                                {
                                    location = new Point((Field.field_size_x) * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
                                    location_int.X = Field.field_size_x - 1;
                                }
                            }
                            else if (location.X != location_int.X * field.IMAGE_SIZE)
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
        public void ChangePict()
        {
            image = images[pict_num];
            pict_num = (pict_num + 1 == 4 ? 0 : pict_num + 1);
        }
    }

    public class Ghost
    {
        public Image image;
        public Point location;
        public Point location_int;
        public Point target_point;
        public Point scatter_point;
        public Point frigtened_point;
        public Random rnd = new Random();

        public enum Rotation
        {
            right,
            down,
            left,
            up
        }
        public Rotation rotation = Rotation.right;
        static int velocity_sc = 2;
        static int velocity_cs = 4;
        public static Size[] rot_vec_sc = { new Size(new Point(velocity_sc, 0)), new Size(new Point(0, velocity_sc)), new Size(new Point(-velocity_sc, 0)), new Size(new Point(0, -velocity_sc)) };
        public static Size[] rot_vec_cs = { new Size(new Point(velocity_cs, 0)), new Size(new Point(0, velocity_cs)), new Size(new Point(-velocity_cs, 0)), new Size(new Point(0, -velocity_cs)) };
        public Size[] rot_vec = (Size[])rot_vec_cs.Clone();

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
            location_int.X = location.X / field.IMAGE_SIZE + ((location.X % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
            location_int.Y = location.Y / field.IMAGE_SIZE + ((location.Y % field.IMAGE_SIZE) > field.IMAGE_SIZE / 2 ? 1 : 0);
            if (location.X % field.IMAGE_SIZE == 0 || location.Y % field.IMAGE_SIZE == 0)
            {
                switch (rotation)
                {
                    case Rotation.right:
                        if (location.X > (Field.field_size_x - 1) * field.IMAGE_SIZE)
                            location_int.X = Field.field_size_x - 1;
                        if (location.X < 0)
                            location_int.X = 0;

                        if (location_int.X < Field.field_size_x - 1 && field.field[location_int.Y, location_int.X + 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X + 1] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        else if (location_int.X == Field.field_size_x - 1 && location_int.Y == 14)
                        {
                            if (location.X < Field.field_size_x * field.IMAGE_SIZE)
                            {
                                //Console.WriteLine("Done");
                                location = point_new;
                                location_int.X = Field.field_size_x - 1;
                            }
                            else
                            {
                                location = new Point(-field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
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

                        if (location_int.X > 0 && field.field[location_int.Y, location_int.X - 1] != Field.cl.wll_ && (field.field[location_int.Y, location_int.X - 1] != Field.cl.dr__ || can_reach_door))
                        {
                            location = point_new;
                        }
                        else if (location_int.X == 0 && location_int.Y == 14)
                        {
                            if (location.X > -field.IMAGE_SIZE / 2)
                            {
                                location = point_new;
                                location_int.X = 0;
                            }
                            else
                            {
                                location = new Point((Field.field_size_x) * field.IMAGE_SIZE, 14 * field.IMAGE_SIZE);
                                location_int.X = Field.field_size_x - 1;
                            }
                        }
                        else if (location.X != location_int.X * field.IMAGE_SIZE)
                            location = point_new;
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
                if (location.X % field.IMAGE_SIZE == 0)
                    switch (rotation)
                    {
                        case Rotation.up:
                            if (location_int.Y - 1 > 0 && field.field[location_int.Y - 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y - 1, location_int.X] != Field.cl.dr__ || can_reach_door))
                            {
                                location = point_new;
                            }
                            else if (location.Y != location_int.Y * field.IMAGE_SIZE)
                                location = point_new;
                            break;
                        case Rotation.down:
                            if (location_int.Y + 1 < Field.field_size_y && field.field[location_int.Y + 1, location_int.X] != Field.cl.wll_ && (field.field[location_int.Y + 1, location_int.X] != Field.cl.dr__ || can_reach_door))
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
            //Console.WriteLine("Location_after_move: " + location_int + " Location_after_move: " + location);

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

                if (field.field[location_int.Y + 1, location_int.X] == Field.cl.wll_ || field.field[location_int.Y + 1, location_int.X] == Field.cl.dr__)
                {
                    rast_down = int.MaxValue;
                }
                if (location_int.X != 0 && field.field[location_int.Y, location_int.X - 1] == Field.cl.wll_)
                {
                    rast_left = int.MaxValue;
                }
                if (location_int.X != Field.field_size_x && field.field[location_int.Y, location_int.X + 1] == Field.cl.wll_)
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

                //Console.WriteLine("Left: " + rast_left + " Right: " + rast_right + " Up: " + rast_up + " Down: " + rast_down);
                //Console.WriteLine("Location: " + location_int + " Target: " + target + " Rotation: " + rotation);
            }
        }
        public void SetCells(int ghost_num, Field fld)
        {
            frigtened_point = new Point(rnd.Next(-1000, 1000), rnd.Next(-1000, 1000));
            if (ghost_num == (int)Field.ghost_num.Red)
            {
                target_point = fld.pacman.location_int;
            }
            if (ghost_num == (int)Field.ghost_num.Pink)
            {
                Size sz = new Size(fld.pacman.rot_vec[(int)fld.pacman.rotation].Width, fld.pacman.rot_vec[(int)fld.pacman.rotation].Height);
                target_point = fld.pacman.location_int + sz;
            }
            if (ghost_num == (int)Field.ghost_num.Orange)
            {
                if (distance_to_target(location, fld.pacman.location) > 8)
                    target_point = fld.pacman.location_int;
                else
                    target_point = scatter_point;
            }
            if (ghost_num == (int)Field.ghost_num.Blue)
            {
                Size sz = new Size(fld.pacman.rot_vec[(int)fld.pacman.rotation].Width / 2, fld.pacman.rot_vec[(int)fld.pacman.rotation].Height / 2);
                target_point = ((fld.pacman.location_int + sz) - new Size(fld.ghosts[(int)Field.ghost_num.Red].location_int.X, fld.ghosts[(int)Field.ghost_num.Red].location_int.Y));
                target_point.X += fld.pacman.location_int.X;
                target_point.Y += fld.pacman.location_int.Y;
            }
        }
    }
}
