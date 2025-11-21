using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

// https://mathworld.wolfram.com/ElementaryCellularAutomaton.html

namespace FunWithAutomata
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        const int width = 1200;
        const int height = 1200;
        const int squaresize = 4;
        const int statewidth = width / squaresize;

        List<Texture2D> rows;
        List<bool> state = new List<bool>();
        uint[] pixels;
        bool isSpacePressed = false;
        int ruleId;
        Random random = new Random();

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            rows = new List<Texture2D>();
            ruleId = 0;
            //ruleId = 255;

            //ruleId = 17; //"diagnonal"
            //ruleId = 30; // "random"            
            //ruleId = 90;
            //ruleId = 218; // same as 90
            //ruleId = 150; // "imposter"
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = width;
            _graphics.PreferredBackBufferHeight = height;
            _graphics.ApplyChanges();

            for (int i = 0; i < statewidth; i++)
            {
                state.Add(false);
            }
            state[statewidth / 2] = true;

            rows.Add(createTextureFromRow(squaresize, state));
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (((Keyboard.GetState().IsKeyDown(Keys.Space) && !isSpacePressed) || Keyboard.GetState().IsKeyDown(Keys.Enter)) /*|| !state[1] */ )
            {
                isSpacePressed = true;
                state = generateNewState();
                rows.Add(createTextureFromRow(squaresize, state));
            }
            else if (!Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                isSpacePressed = false;
            }
            base.Update(gameTime);
        }

        List<bool> generateNewState()
        {
             var newState = new List<bool>();
            newState.Add(false);
            for (int i = 1; i < state.Count - 1; i++)
            {
                bool left = state[i - 1];
                bool current = state[i];
                bool right = state[i + 1];
                //newState.Add(getNewRandomStateForCell(left, current, right));
                newState.Add(getNewStateForCell(left, current, right));
                
            }
            newState.Add(false);
            return newState;
        }

        bool getNewStateForCell(bool left, bool current, bool right)
        {
            /*        0  1  2    255
             * 000 -> F, F, F, ..,T
             * 001 -> F, F, F, ..,T
             * 010 -> F, F, F, ..,T
             * 011 -> F, F, F, ..,T
             * 100 -> F, F, F, ..,T
             * 101 -> F, F, F, ..,T
             * 110 -> F, F, T, ..,T
             * 111 -> F, T, T, ..,T
             */

            int selectedRule = ruleId;
            bool[] ruleBits = new bool[8];
            int testval = 1;
            for (int i = 0; i < 8; i++)
            {
                ruleBits[i] = (selectedRule & testval) >= 1;
                testval *= 2;
            }
            // rulebits => [bool, bool, bool, bool, bool, bool, bool, bool]
            int index = ((left ? 4 : 0) + (current ? 2 : 0) + (right ? 1 : 0));
            return ruleBits[index];
        }

        bool getNewRandomStateForCell(bool left, bool current, bool right)
        {
            return random.Next(2) == 0;
        }

        Texture2D createTextureFromRow(int squareSize, List<bool> state)
        {
            var canvas = new Texture2D(GraphicsDevice, squareSize * state.Count, squareSize, false, SurfaceFormat.Color);
            pixels = new uint[squaresize * squaresize * state.Count];

            for (int i = 0; i < state.Count; i++)
            {
                for (int y = 0; y < squareSize; y++)
                {
                    for (int x = 0; x < squareSize; x++)
                    {
                        int pos = y * width + i * squareSize + x;
                        pixels[pos] = state[i] ? 0xFF000000 : 0xFFFFFFFF;
                    }
                }
            }
            canvas.SetData<uint>(pixels, 0, squaresize * squaresize * state.Count);
            return canvas;
        }

        protected override void Draw(GameTime gameTime)
        {
            _graphics.GraphicsDevice.Clear(Color.AntiqueWhite);
            _spriteBatch.Begin();
            int row = 0;
            foreach (var canvas in rows)
            {
                _spriteBatch.Draw(canvas, new Rectangle(0, row * squaresize, squaresize * statewidth, squaresize), Color.White);
                row++;
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
