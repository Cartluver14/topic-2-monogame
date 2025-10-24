using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace topic_2_monogame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        Random generator;
        Rectangle window;
        Texture2D spacebackground;
        List<Texture2D> textures;
        List<Rectangle> planetrectangle;
        List<Texture2D> planettextures;









        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            generator = new Random();
            textures = new List<Texture2D>();
            planetrectangle = new List<Rectangle>();
            planettextures = new List<Texture2D>();
            for (int i = 0; i < 50; i++)
            {
                planetrectangle.Add(new Rectangle(
                    generator.Next(0, window.Width - 25),
                    generator.Next(0, window.Height - 25),
                    25,
                    25
                    ));


            }


                // TODO: Add your initialization logic here

                base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            spacebackground = Content.Load<Texture2D>("Images/space_background");
            for (int i = 1; i <= 13; i++)
            {
                textures.Add(Content.Load<Texture2D>("Images/16-bit-planet" + i));
            }
            for (int i = 0; i < planetrectangle.Count; i++)
            {
                planettextures.Add(textures[generator.Next(0, textures.Count)]);

            }   



            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            // TODO: Add your update logic here

            base.Update(gameTime);

        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _spriteBatch.Draw(spacebackground, window, Color.White);
            for (int i = 0; i < planetrectangle.Count; i++)
            {
                _spriteBatch.Draw(planettextures[i], planetrectangle[i], Color.White);

            }

            _spriteBatch.End();



            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
