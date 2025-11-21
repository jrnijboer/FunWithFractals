using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
//using System.Drawing;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace FunWithMonogame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D canvas;
        Rectangle tracedSize;
        uint[] pixels;

        uint[] randomPalette;

        int width = 1024;
        int height = 1024;
        MouseState ms;
        int prevMouseScroll;
        int currMouseScroll;
        double zoom = 1.0;

        double xmin = -2.5d;
        double xmax = 1.5d;
        double ymin = -2d;
        double ymax = 2d;
        Random rand = new Random();

        const int maxIters = 129;
        private MouseState currentMouseState;
        private MouseState previousMouseState;
        private double lastLeftClickTime;
        private double lastRightClickTime;
        private const double doubleClickThreshold = 0.25; // 250 milliseconds

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            prevMouseScroll = ms.ScrollWheelValue;
            currMouseScroll = ms.ScrollWheelValue;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = width;
            _graphics.PreferredBackBufferHeight = height;
            _graphics.ApplyChanges();
            ms = Mouse.GetState();

            tracedSize = GraphicsDevice.PresentationParameters.Bounds;
            canvas = new Texture2D(GraphicsDevice, tracedSize.Width, tracedSize.Height, false, SurfaceFormat.Color);
            pixels = new uint[tracedSize.Width * tracedSize.Height];
            randomPalette = new uint[16];
            for (int i = 0; i < 16; i++)
            {
                uint r = (uint)rand.Next(255);
                uint g = (uint)rand.Next(255);
                uint b = (uint)rand.Next(255);
                randomPalette[i] = 0xFF + 256 * 256 * b + 256 * b + r;
            }


            createMandelbrotTexture();
            base.Initialize();
        }

        private void createMandelbrotTexture()
        {
            var dx = (xmax - xmin) / width;
            var dy = (ymax - ymin) / height;

            Parallel.For(0, width, x =>
            {
                Parallel.For(0, width, y =>
                {
                    var n = 0;
                    var a = xmin + x * dx;
                    var b = ymin + y * dy;

                    var ca = a;
                    var cb = b;

                    while (n < maxIters)
                    {
                        var aa = a * a - b * b;
                        var bb = 2 * a * b;

                        a = aa + ca;
                        b = bb + cb;

                        if (a * a + b * b > 16)
                        {
                            break;
                        }
                        n++;
                    }
                    if (n == maxIters)
                    {
                        pixels[y * width + x] = 0xFF000000;
                    }
                    else
                    {

                        uint g = colorize(n);
                        pixels[y * width + x] = 0xFF000000 | g;
                    }
                });
            });
            canvas.SetData<uint>(pixels, 0, tracedSize.Width * tracedSize.Height);

        }

        private uint colorize(int iters)
        {
            // black or white
            return 0xFFFFFFFF;

            //to grayscale
            //uint g = Convert.ToUInt32(16 + iters * 2);
            //return 256 * 256 * g + 256 * g + g;

            //map the range from 0 - 128 ^ 2 to 0 - 15 and map to some 16 color gradient: https://colordesigner.io/gradient-generator
            //iters = iters * iters;
            //int g = Convert.ToInt32(iters / (maxIters * maxIters / 16));
            //switch (g)
            //{
            //    case 0:
            //        return 0xFF562f29;
            //    case 1:
            //        return 0xFF623540;
            //    case 2:
            //        return 0xFF6B3A59;
            //    case 3:
            //        return 0xFF713F72;
            //    case 4:
            //        return 0xFF74448A;
            //    case 5:
            //        return 0xFF74448A;
            //    case 6:
            //        return 0xFF734AA1;
            //    case 7:
            //        return 0xFF6E52B6;
            //    case 8:
            //        return 0xFF685DC8;
            //    case 9:
            //        return 0xFF606BD5;
            //    case 10:
            //        return 0xFF57C5DF;
            //    case 11:
            //        return 0xFF4E8FE3;
            //    case 12:
            //        return 0xFF47A4E3;
            //    case 13:
            //        return 0xFF44B9DD;
            //    case 14:
            //        return 0xFF49CFD3;
            //    case 15:
            //        return 0xFF58E5C2;
            //    default:
            //        throw new NotImplementedException();
            //}














            // to 16 bluescales
            //UInt32 g = Convert.ToUInt32((16 + (iters / 16 * (256 / 8))));
            //return 256 * 256 * g;

            // return from random palette
            //iters = iters * iters;
            //int g = Convert.ToInt32(iters / (maxIters * maxIters / 16));
            //return randomPalette[g];

            // do a modulo 16 color scheme
            //iters = iters * iters;
            //int g = Convert.ToInt32(iters / (maxIters * maxIters / 16));
            //switch (iters % 16)
            //{
            //    case 0:
            //        return 0xFF0f1e42;
            //    case 1:
            //        return 0xFF1a0719;
            //    case 2:
            //        return 0xFF2f0109;
            //    case 3:
            //        return 0xFF490404;
            //    case 4:
            //        return 0xFF640700;
            //    case 5:
            //        return 0xFF8a2c0c;
            //    case 6:
            //        return 0xFFb15218;
            //    case 7:
            //        return 0xFFd17d39;
            //    case 8:
            //        return 0xFFe5b586;
            //    case 9:
            //        return 0xFFf8ecd3;
            //    case 10:
            //        return 0xFFbfe9f1;
            //    case 11:
            //        return 0xFF5fc9f8;
            //    case 12:
            //        return 0xFF00aaff;
            //    case 13:
            //        return 0xFF0080cc;
            //    case 14:
            //        return 0xFF005799;
            //    case 15:
            //        return 0xFF03346a;
            //    default:
            //        throw new NotImplementedException();
            //}

            //reversed R and B values
            //iters = iters * iters;
            //int g = Convert.ToInt32(iters / (maxIters * maxIters / 16));
            //switch (iters % 16)
            //{
            //    case 0:
            //        return 0xFF421e0f;
            //    case 1:
            //        return 0xFF19071a;
            //    case 2:
            //        return 0xFF09012f;
            //    case 3:
            //        return 0xFF040449;
            //    case 4:
            //        return 0xFF000764;
            //    case 5:
            //        return 0xFF0c2c8a;
            //    case 6:
            //        return 0xFF1852b1;
            //    case 7:
            //        return 0xFF397dd1;
            //    case 8:
            //        return 0xFF86b5e5;
            //    case 9:
            //        return 0xFFd3ecf8;
            //    case 10:
            //        return 0xFFf1e9bf;
            //    case 11:
            //        return 0xFFf8c95f;
            //    case 12:
            //        return 0xFFffaa00;
            //    case 13:
            //        return 0xFFcc8000;
            //    case 14:
            //        return 0xFF995700;
            //    case 15:
            //        return 0xFF6a3403;
            //    default:
            //        throw new NotImplementedException();
            //}

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            // Get current mouse state
            currentMouseState = Mouse.GetState();

            // Get the time elapsed since the last update
            double elapsedTime = gameTime.ElapsedGameTime.TotalSeconds;

            // Check if the left mouse button was clicked
            if (currentMouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                // Check if the time since the last click is less than the threshold
                if (elapsedTime - lastLeftClickTime < doubleClickThreshold)
                {
                    // A double-click is detected
                    zoomIn();
                }

                // Update the time of the last click
                lastLeftClickTime = elapsedTime;
            }

            if (currentMouseState.RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Released)
            {
                if (elapsedTime - lastRightClickTime < doubleClickThreshold)
                {
                    // Right button double-click detected
                    zoomOut();
                }

                // Update the time of the last right click
                lastRightClickTime = elapsedTime;
            }


            // Update the previous mouse state for the next frame
            previousMouseState = currentMouseState;


            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            ms = Mouse.GetState();
            currMouseScroll = ms.ScrollWheelValue;

            if (ms.MiddleButton == ButtonState.Pressed)
            {
                zoom = 1.0;
                xmin = -2.5d;
                xmax = 1.5d;
                ymin = -2d;
                ymax = 2d;
                createMandelbrotTexture();
            }

            // Zoom in
            if (currMouseScroll > prevMouseScroll)
            {
                zoomIn();
            }
            // Zoom out
            else if (currMouseScroll < prevMouseScroll && zoom < 1.0)
            {
                zoomOut();
            }
            prevMouseScroll = currMouseScroll;

            base.Update(gameTime);
        }

        private void zoomIn()
        {
            zoom /= 1.1;
            var dxy = ((xmax - xmin) * 0.1) / 2.0; // 4 -> 3.6 diff .4 -> move.2 per side

            var mouse_x = ms.X;
            var mouse_y = ms.Y;

            var distance = (xmax - xmin) / width;

            var xCenter = xmin + mouse_x * distance;
            var yCenter = ymin + mouse_y * distance;

            var curWidth = (xmax - xmin);
            var curHeight = (ymax - ymin);

            xmin = xCenter - curWidth / 2.0;
            xmax = xCenter + curWidth / 2.0;

            ymin = yCenter - curHeight / 2.0;
            ymax = yCenter + curHeight / 2.0;


            xmin += dxy;
            xmax -= dxy;
            ymin += dxy;
            ymax -= dxy;
            createMandelbrotTexture();
        }

        private void zoomOut()
        {
            zoom *= 1.1;

            if (zoom > 1.0)
            {
                zoom = 1.0;
                xmin = -2.5d;
                xmax = 1.5d;
                ymin = -2d;
                ymax = 2d;
            }
            else
            {
                var dxy = ((xmax - xmin) * 0.1) / 2.0; //  3.6 -> 4                     

                var mouse_x = ms.X;
                var mouse_y = ms.Y;

                var distance = (xmax - xmin) / width;

                var xCenter = xmin + mouse_x * distance;
                var yCenter = ymin + mouse_y * distance;

                var curWidth = (xmax - xmin);
                var curHeight = (ymax - ymin);

                xmin = xCenter - curWidth / 2.0;
                xmax = xCenter + curWidth / 2.0;

                ymin = yCenter - curHeight / 2.0;
                ymax = yCenter + curHeight / 2.0;
                xmin -= dxy;
                xmax += dxy;
                ymin -= dxy;
                ymax += dxy;
            }
            createMandelbrotTexture();
        }

        protected override void Draw(GameTime gameTime)
        {
            _spriteBatch.Begin();
            _spriteBatch.Draw(canvas, new Rectangle(0, 0, tracedSize.Width, tracedSize.Height), Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
