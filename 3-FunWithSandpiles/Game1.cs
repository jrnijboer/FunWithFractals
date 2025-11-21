using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;

namespace Sandpiles
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D canvas;
        Rectangle tracedSize;
        uint[] pixels;
        Dictionary<Point, int> sandpiles = new Dictionary<Point, int>();
        bool isSpacePressed = false;
        const int width = 1200;
        const int height = 1200;

        //const int multiplier = 1;
        //const int squaresize = 32;
        //const int initialPile = 64 * multiplier;

        const int multiplier = 4;
        const int squaresize = 8;
        const int initialPile = 4096 * multiplier;


        int speed = (int)(Math.Sqrt(multiplier));
        const int gridWidth = width/squaresize;
        const int gridHeight = height/squaresize;

        uint[] colors = new uint[14];

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = width;
            _graphics.PreferredBackBufferHeight = height;
            _graphics.ApplyChanges();

            tracedSize = GraphicsDevice.PresentationParameters.Bounds;
            canvas = new Texture2D(GraphicsDevice, tracedSize.Width, tracedSize.Height, false, SurfaceFormat.Color);
            pixels = new uint[tracedSize.Width * tracedSize.Height];

            for (int i = 0; i < width * height; i++)
            {
                pixels[i] = 0xFF000000;
            }

            colors[0] = 0xFF000000; //black
            colors[1] = 0xFF00FF00; //green
            colors[2] = 0xFFFF0000; //blue
            colors[3] = 0xFF80004B; //purple
            // 10 color temp scale https://colordesigner.io/gradient-generator/?mode=lch#FFF760-FF0000
            colors[4] = 0xFF60F7FF; // #fff760;
            colors[5] = 0xFF47E5FF; // #ffe547
            colors[6] = 0xFF2ED2FF; // #ffd22e
            colors[7] = 0xFF0FBFFF; // #ffbf0f
            colors[8] = 0xFF00ABFF; // #ffab00
            colors[9] = 0xFF0096FF; // #ff9600
            colors[10] = 0xFF007FFF; // #ff7f00
            colors[11] = 0xFF0065FF; // #ff6500
            colors[12] = 0xFF0045FF; // #ff4500
            colors[13] = 0xFF0000FF; // #ff0000           

            sandpiles[new Point(0, 0)] = initialPile;
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);

            drawPiles();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (squaresize < 32)
            {
                for (int i = 0; i < speed; i++)
                    sandpiles = doTopples(4);
                drawPiles();
            }
            else
            {
                if (Keyboard.GetState().IsKeyDown(Keys.Space) && !isSpacePressed)
                {
                    isSpacePressed = true;
                    sandpiles = doTopples(4);
                    drawPiles();
                }
                else if (!Keyboard.GetState().IsKeyDown(Keys.Space))
                {
                    isSpacePressed = false;
                }
            }

            base.Update(gameTime);


            var ms = Mouse.GetState();
            var windowX = ms.X;
            var windowY = ms.Y;
            

            if (ms.LeftButton == ButtonState.Pressed && windowX >= 0 && windowX < width && windowY >= 0 && windowY < height)
            {
                var x = windowX / squaresize - gridWidth / 2;
                var y = windowY / squaresize - gridHeight / 2;
                var point = new Point(x, y);
                if (sandpiles.ContainsKey(point))
                {
                    sandpiles[new Point(x, y)] += 256;
                }
                else
                {
                    sandpiles[new Point(x, y)] = 256;
                }
            }
        }

        private void drawPiles()
        {
            var sw = new Stopwatch();
            sw.Start();
            for (int i = 0; i < width * height; i++)
            {
                pixels[i] = 0xFFFFFFFF;
            }

            foreach (var pile in sandpiles)
            {
                var x = pile.Key.X;
                var y = pile.Key.Y;
                var val = pile.Value;
                if (val >= colors.Length)
                {
                    val = colors.Length - 1;
                }
                var xoffset = (x + gridWidth / 2) * squaresize;
                var yoffset = (y + gridHeight / 2) * squaresize;
                for (int yy = 0; yy < squaresize; yy++)
                {
                    for (int xx = 0; xx < squaresize; xx++)
                    {
                        var position = (yoffset + yy) * height + xoffset + xx;
                        //Debug.WriteLine(position);
                        if (position >= 0 && position < width * height)
                        {
                            pixels[position] = colors[val];
                        }
                    }

                }
            }
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);
            sw.Stop();
            //Debug.WriteLine($"There are {sandpiles.Count} sandpiles, {sandpiles.Count/sw.ElapsedMilliseconds} piles/ms processed ");
        }

        private void UpsertDict(Point key, int value, Dictionary<Point, int> dict)
        {            
            if (dict.TryGetValue(key, out _))
            {
                dict[key] += value;
            }
            else
            {
                dict[key] = value;
            }
        }

        private Dictionary<Point, int> doTopples(int count)
        {
            if (count == 4)
            {
                return doTopples4();
            }
            else if (count == 8)
            {
                return doTopples8();
            }
            throw new Exception("Invalid count, valid couns are 4 or 8");            
        }

        private Dictionary<Point, int> doTopples4()
        {
            Dictionary<Point, int> nextSandpiles = new Dictionary<Point, int>();
            foreach (var pile in sandpiles)
            {
                if (pile.Value >= 4)
                {
                    if (nextSandpiles.ContainsKey(pile.Key))
                    {
                        nextSandpiles[pile.Key] += pile.Value % 4;
                    }
                    else if (pile.Value % 4 != 0)
                    {
                        nextSandpiles[pile.Key] = pile.Value % 4;
                    }

                    var grains = pile.Value / 4;
                    var x = pile.Key.X;
                    var y = pile.Key.Y;
                    Point neighbour;

                    // up
                    neighbour = new Point(x, y - 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // right
                    neighbour = new Point(x + 1, y);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // down
                    neighbour = new Point(x, y + 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // left
                    neighbour = new Point(x - 1, y);
                    UpsertDict(neighbour, grains, nextSandpiles);
                }
                else
                {
                    UpsertDict(pile.Key, pile.Value, nextSandpiles);
                }
            }
            return nextSandpiles;
        }

        private Dictionary<Point, int> doTopples8()
        {
            Dictionary<Point, int> nextSandpiles = new Dictionary<Point, int>();
            foreach (var pile in sandpiles)
            {
                if (pile.Value >= 8)
                {
                    if (nextSandpiles.ContainsKey(pile.Key))
                    {
                        nextSandpiles[pile.Key] += pile.Value % 8;
                    }
                    else if (pile.Value % 8 != 0)
                    {
                        nextSandpiles[pile.Key] = pile.Value % 8;
                    }

                    var grains = pile.Value / 8;
                    var x = pile.Key.X;
                    var y = pile.Key.Y;
                    Point neighbour;

                    // up
                    neighbour = new Point(x, y - 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // right
                    neighbour = new Point(x + 1, y);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // down
                    neighbour = new Point(x, y + 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // left
                    neighbour = new Point(x - 1, y);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // upleft
                    neighbour = new Point(x - 1, y - 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // upright
                    neighbour = new Point(x + 1, y - 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // downleft
                    neighbour = new Point(x - 1, y + 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                    // downright
                    neighbour = new Point(x + 1, y + 1);
                    UpsertDict(neighbour, grains, nextSandpiles);
                }
                else
                {
                    UpsertDict(pile.Key, pile.Value, nextSandpiles);
                }
            }
            return nextSandpiles;
        }

        protected override void Draw(GameTime gameTime)
        {


            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(canvas, new Rectangle(0, 0, tracedSize.Width, tracedSize.Height), Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
