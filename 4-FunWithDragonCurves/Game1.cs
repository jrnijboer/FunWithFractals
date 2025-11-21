using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;

namespace FunWithDragonCurves
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D canvas;
        Rectangle tracedSize;
        uint[] pixels;

        const int width = 1200;
        const int height = 1200;
        Vector2[] directions;
        string dragonString;
        int dragonIndex = 0;

        int currentDirection = 1;
        int cur_x = width / 2;
        int cur_y = height / 6;
        int lineLength = 25;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            directions = new Vector2[4];
            directions[0] = new Vector2(0, -1); //UP
            directions[1] = new Vector2(-1, 0); //LEFT
            directions[2] = new Vector2(0, 1); //DOWN
            directions[3] = new Vector2(1, 0); //RIGHT
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = width;
            _graphics.PreferredBackBufferHeight = height;
            _graphics.ApplyChanges();

            dragonString = createDragonString(3);
            lineLength = 54;

            //dragonString = createDragonString(12);
            //lineLength = 9;


            Debug.WriteLine(dragonString);

            tracedSize = GraphicsDevice.PresentationParameters.Bounds;
            canvas = new Texture2D(GraphicsDevice, tracedSize.Width, tracedSize.Height, false, SurfaceFormat.Color);
            pixels = new uint[tracedSize.Width * tracedSize.Height];

            for (int i = 0; i < width * height; i++)
            {
                pixels[i] = 0xFFFFFFFF;
            }

            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);
            //drawLine();
            //dragonIndex = 0;

            base.Initialize();
        }
        void drawLine()
        {
            if (dragonIndex >= dragonString.Length)
            {
                return;
            }

            if (currentDirection % 2 == 0) 
            {
                //vertical line
                int yoffset = cur_y * tracedSize.Width;
                int dir = currentDirection == 2? 1 : -1;
                for (int y = 0; y < lineLength; y++)
                {
                    pixels[yoffset + y * dir * tracedSize.Width + cur_x] = 0xFF000000;
                    pixels[yoffset + y * dir * tracedSize.Width + cur_x + 1] = 0xFF000000;
                    pixels[yoffset + y * dir * tracedSize.Width + cur_x - 1] = 0xFF000000;
                }
                cur_y = directions[currentDirection].Y > 0 ? cur_y + lineLength : cur_y - lineLength;
            }
            else
            {
                //horizontal line
                int yoffset = cur_y * tracedSize.Width;
                int dir = currentDirection == 3 ? 1 : -1;
                for (int x = 0; x < lineLength; x++)
                {
                    pixels[yoffset  + cur_x + x * dir] = 0xFF000000;
                    pixels[yoffset - tracedSize.Width + cur_x + x * dir] = 0xFF000000;
                    pixels[yoffset + tracedSize.Width + cur_x + x * dir] = 0xFF000000;
                }
                cur_x = directions[currentDirection].X > 0 ? cur_x + lineLength : cur_x - lineLength;
            }
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);
            
            
            if (dragonString[dragonIndex] == 'L')
            {
                currentDirection = (4 + currentDirection + 1) % 4;
            }
            else if (dragonString[dragonIndex] == 'R')
            {
                currentDirection = (4 + currentDirection -1) % 4;
            }
            dragonIndex++;
        }
        private string createDragonString(int folds)
        {
            var dragonString = "";
            for (int i = 0; i < folds; i++)
            {
                string tmp = "";
                for (int j = 0; j < dragonString.Length; j++)
                {
                    if (dragonString[j] == 'L')
                    {
                        tmp += "R";
                    }
                    else if (dragonString[j] == 'R')
                    {
                        tmp += "L";
                    }                    
                }
                dragonString = Reverse(tmp) + "R" + dragonString;
            }
            return dragonString;
        }
        
        private string Reverse(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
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
            drawLine();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(canvas, new Rectangle(0, 0, tracedSize.Width, tracedSize.Height), Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
