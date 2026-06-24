using Microsoft.Xna.Framework.Graphics;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Lines_between_points
{
    static class HelperClass
    {
        public static void DrawLines(this SpriteBatch spriteBatch, Texture2D texture, Vector2 start, Vector2 end)
        {
            spriteBatch.Draw(texture, start, null, Color.White,
                         (float)Math.Atan2(end.Y - start.Y, end.X - start.X),
                         new Vector2(0f, texture.Height / 2),
                         new Vector2(Vector2.Distance(start, end), .25f),
                         SpriteEffects.None, 0f);
        }

    }
}
