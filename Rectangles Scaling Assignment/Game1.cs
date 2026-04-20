using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Rectangles_Scaling_Assignment
{
    public class Game1 : Game
    {
        //Curtis Apfelbeck
        //Pizza Monogame Design
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D pizzaCrust, pizzaCheese, pizzaPepperoni;
        SpriteFont pizzaText;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500;
            _graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            pizzaCrust = Content.Load<Texture2D>("circle");
            pizzaCheese = Content.Load<Texture2D>("circle");
            pizzaPepperoni = Content.Load<Texture2D>("circle");
            pizzaText = Content.Load<SpriteFont>("pizzaText");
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

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            
            //Crust
            _spriteBatch.Draw(pizzaCrust, new Rectangle(200, 50, 400, 400), Color.Peru);
            
            //Cheese
            _spriteBatch.Draw(pizzaCheese, new Rectangle(225, 75, 350, 350), Color.Gold);
            
            //Pepperonis
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(300, 150, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(400, 200, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(350, 300, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(500, 250, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(250, 220, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(320, 240, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(450, 150, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(430, 280, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(380, 120, 50, 50), Color.Red);
            _spriteBatch.Draw(pizzaPepperoni, new Rectangle(280, 320, 50, 50), Color.Red);
            
            //Pizza Text
            _spriteBatch.DrawString(pizzaText, "Pizza", new Vector2(340, 445), Color.Black);
            
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
