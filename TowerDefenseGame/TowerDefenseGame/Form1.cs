using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TowerDefenseGame
{
    public partial class Form1 : Form
    {
        private Timer gameTimer;
        private List<Enemy> enemies = new List<Enemy>();
        private List<Tower> towers = new List<Tower>();
        private int wave = 1;
        private int gold = 100;

        public Form1()
        {
            this.Text = "Tower Defense";
            this.ClientSize = new Size(600, 400);
            this.DoubleBuffered = true;

            gameTimer = new Timer { Interval = 50 };
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            this.Paint += DrawGame;
            this.MouseClick += PlaceTower;
        }

        private void GameLoop(object sender, EventArgs e)
        {
            foreach (var enemy in enemies)
            {
                enemy.Move();
            }
            foreach (var tower in towers)
            {
                tower.Attack(enemies);
            }
            Invalidate();
        }

        private void DrawGame(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillRectangle(Brushes.Green, 0, 0, Width, Height);
            foreach (var enemy in enemies)
            {
                g.FillEllipse(Brushes.Red, enemy.Position.X, enemy.Position.Y, 20, 20);
            }
            foreach (var tower in towers)
            {
                g.FillRectangle(Brushes.Blue, tower.Position.X, tower.Position.Y, 20, 20);
            }
        }

        private void PlaceTower(object sender, MouseEventArgs e)
        {
            if (gold >= 50)
            {
                towers.Add(new Tower(new Point(e.X, e.Y)));
                gold -= 50;
            }
        }

        public static void Main()
        {
            Application.Run(new Form1());
        }
    }

    public class Enemy
    {
        public Point Position;
        private int speed = 2;

        public Enemy(Point start)
        {
            Position = start;
        }

        public void Move()
        {
            Position = new Point(Position.X + speed, Position.Y);
        }
    }

    public class Tower
    {
        public Point Position;
        private int range = 50;

        public Tower(Point position)
        {
            Position = position;
        }

        public void Attack(List<Enemy> enemies)
        {
            foreach (var enemy in enemies)
            {
                if (Math.Abs(enemy.Position.X - Position.X) < range && Math.Abs(enemy.Position.Y - Position.Y) < range)
                {
                    enemies.Remove(enemy);
                    break;
                }
            }
        }
    }
}
