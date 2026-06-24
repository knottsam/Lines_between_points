using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Lines_between_points
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        RasterizerState rasterState;
        private float scaleFactor;
        Texture2D birdLine, theBird, mousePointer, background;
        Color birdColor;
        Rectangle birdRectangle, mouseRectangle;
        List<Bird> birdList;
        int randomX, randomY;
        Random rand = new Random();
        MouseState myMouse;
        int mouseX, mouseY;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            Resolution.Init(ref _graphics);
            IsMouseVisible = true;
            _graphics.IsFullScreen = true;
            rasterState = new RasterizerState { MultiSampleAntiAlias = true };

            //Change virtual resolution
            Resolution.SetVirtualResolution(1920, 1080);
            Resolution.SetResolution(Window.ClientBounds.Width, Window.ClientBounds.Height, false);
            scaleFactor = Resolution.GetWidth() / Resolution.GetHeight();
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            birdLine = Content.Load<Texture2D>("line");
            theBird = Content.Load<Texture2D>("bird");
            mousePointer = Content.Load<Texture2D>("mousePointer");
            background = Content.Load<Texture2D>("wallpaper");

            birdList = new List<Bird>();
            birdColor = Color.White;

            for (int i = 0; i < 10; i++)
            {
                randomX = rand.Next(10, Resolution.GetWidth() - (theBird.Width));
                randomY = rand.Next(10, Resolution.GetHeight() - (theBird.Height));
                birdList.Add(new Bird(theBird, new Rectangle(randomX, randomY, (int)(theBird.Width * scaleFactor), (int)(theBird.Height * scaleFactor)), new Vector2(randomX, randomY)));
            }
        }
        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            myMouse = Mouse.GetState();
            mouseX = (int)(myMouse.X * scaleFactor);
            mouseY = (int)(myMouse.Y * scaleFactor);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, null, null, null, null, Resolution.GetTransformationMatrix());
            //_spriteBatch.Draw(background, Vector2.Zero, Color.White);

            foreach (Bird b in birdList)
            {
                b.Draw(_spriteBatch);
            }

            for (int i = 0; i <= birdList.Count; i++)
            {
                if (i < birdList.Count - 1)
                {
                    HelperClass.DrawLines(_spriteBatch, birdLine, birdList[i].GetPosition(), birdList[i + 1].GetPosition());
                }
            }

            //_spriteBatch.Draw(mousePointer, new Rectangle(mouseX, mouseY, (int)(5 * scaleFactor), (int)(5 * scaleFactor)), Color.Fuchsia);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}