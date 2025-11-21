using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace FunWithSierpinski
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D canvas;
        Rectangle tracedSize;
        uint[] pixels;
        bool isSpacePressed = false;
        bool autoRun = false;

        const int width = 1000;
        const int height = 1000;

        List<Point> triangle = new List<Point> { new Point(width / 2, 10), new Point(10, height - 10), new Point(width - 10, height - 10) };

        Random rand = new Random();
        Point currentPoint;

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
                pixels[i] = 0xFFA0A0A0;
            }

            drawSquare(width / 2 - 5, 10, 10, 0xFF0000FF);
            drawSquare(5, height - 15, 10, 0xFF0000FF);
            drawSquare(width - 15, height - 15, 10, 0xFF0000FF);
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);

            currentPoint = new Point(rand.Next(width + 1), rand.Next(height + 1));

            base.Initialize();
        }


        private void walk()
        {
            var dest = triangle[rand.Next(3)];

            const int dotsize = 2;
            int newx = (currentPoint.X + dest.X) / 2;
            int newy = (currentPoint.Y + dest.Y) / 2;

            drawSquare(newx, newy, dotsize);
        }

        private void drawSquare(int newx, int newy, int dotsize, uint color = 0xFFFF0000)
        {
            int yoffset = newy * width;

            for (int y = 0; y < dotsize; y++)
            {
                for (int x = 0; x < dotsize; x++)
                {
                    pixels[yoffset + (y * width) + newx + x] = color;
                }
            }

            currentPoint = new Point(newx, newy);
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);            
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

            // TODO: Add your update logic here
            if (Keyboard.GetState().IsKeyDown(Keys.Space) && !isSpacePressed)
            {
                isSpacePressed = true;
                walk();
            }
            else if (!Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                isSpacePressed = false;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Enter))
            {
                autoRun = true;
            }
            if (autoRun)
            {
                for (int i = 0; i < 25; i++)
                {
                    walk();
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {

            _spriteBatch.Begin();
            _spriteBatch.Draw(canvas, new Rectangle(0, 0, tracedSize.Width, tracedSize.Height), Color.White);
            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
