using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Lines_between_points
{
    class Sprite
    {
        protected Texture2D texture;
        protected Rectangle boundingBox;
        protected Vector2 position;
        protected Color spriteColor;

        public Sprite()
        { }

        public Sprite(Texture2D inTexture, Rectangle inBoundingBox, Vector2 inPosition)
        {
            texture = inTexture;
            boundingBox = inBoundingBox;
            position = inPosition;
            spriteColor = Color.White;
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, spriteColor);
        }

        public Vector2 GetPosition()
        {
            return position;
        }

        public void SetColor(Color inColor)
        {
            spriteColor = inColor;
        }
    }
}
