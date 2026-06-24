using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lines_between_points
{
    class Bird : Sprite
    {
        public Bird() : base()
        {
        }

        public Bird(Texture2D inTexture, Rectangle inBoundingBox, Vector2 inPosition)
            : base(inTexture, inBoundingBox, inPosition)
        {

        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        }
    }
}
