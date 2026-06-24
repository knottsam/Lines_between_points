using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lines_between_points
{
    static class Resolution
    {
        static private GraphicsDeviceManager myDevice = null;

        //Set both sets of width and height
        static private int _width = 1920;
        static private int _height = 1080;
        static private int virtualWidth = 1024;
        static private int virtualHeight = 567;

        //Scale Matrix - used for scaling in the Game class
        static private Matrix scaleMatrix;

        static private bool fullScreen = false;
        static private bool dirtyMatrix = true;

        static public void Init(ref GraphicsDeviceManager device)
        {
            _width = device.PreferredBackBufferWidth;
            _height = device.PreferredBackBufferHeight;
            myDevice = device;
            dirtyMatrix = true;
            ApplyResolutionSettings();
        }

        static public Matrix GetTransformationMatrix()
        {
            if (dirtyMatrix) RecreateScaleMatrix();

            return scaleMatrix;
        }

        public static int GetWidth()
        {
            return virtualWidth;
        }

        public static int GetHeight()
        {
            return virtualHeight;
        }

        static public void SetResolution(int inWidth, int inHeight, bool inFullScreen)
        {
            _width = inWidth;
            _height = inHeight;
            fullScreen = inFullScreen;

            ApplyResolutionSettings();
        }

        static public void SetVirtualResolution(int inWidth, int inHeight)
        {
            virtualWidth = inWidth;
            virtualHeight = inHeight;

            dirtyMatrix = true;
        }

        static private void ApplyResolutionSettings()
        {
            #if XBOX360
            fullscreen = true;
            #endif
            // If we aren't using a full screen mode, the height and width of the window can
            // be set to anything equal to or smaller than the actual screen size.
            if (fullScreen == false)
            {
                if ((_width <= GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width) &&
                    (_height <= GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height))
                {
                    myDevice.PreferredBackBufferWidth = _width;
                    myDevice.PreferredBackBufferHeight = _height;
                    myDevice.IsFullScreen = fullScreen;
                    myDevice.ApplyChanges();
                }
            }
            else
            {
                // If we are using full screen mode, we should check to make sure that the display
                // adapter can handle the video mode we are trying to set.  To do this, we will
                // iterate through the display modes supported by the adapter and check them against
                // the mode we want to set.

                foreach (DisplayMode dMode in GraphicsAdapter.DefaultAdapter.SupportedDisplayModes)
                {
                    //Check width and height against the passed values
                    if ((dMode.Width == _width) && (dMode.Height == _height))
                    {
                        //The mode is supported, so we can set and apply changes
                        myDevice.PreferredBackBufferWidth = _width;
                        myDevice.PreferredBackBufferHeight = _height;
                        myDevice.IsFullScreen = fullScreen;
                        myDevice.ApplyChanges();
                    }
                }
            }

            dirtyMatrix = true;

            _width = myDevice.PreferredBackBufferWidth;
            _height = myDevice.PreferredBackBufferHeight;
        }

        static public void BeginDraw()
        {
            //Reset viewport to 0, 0, 1, 1
            FullViewport();
            //Clear screen to black
            myDevice.GraphicsDevice.Clear(Color.Black);
            //Use aspect ratio to calculate actual resolution
            ResetViewport();
        }

        static private void RecreateScaleMatrix()
        {
            dirtyMatrix = false;
            scaleMatrix = Matrix.CreateScale(
                (float)myDevice.GraphicsDevice.Viewport.Width / virtualWidth,
                (float)myDevice.GraphicsDevice.Viewport.Height / virtualHeight,
                1f);
        }

        static public void FullViewport()
        {
            Viewport vPort = new Viewport();
            vPort.X = vPort.Y = 0;
            vPort.Width = _width;
            vPort.Height = _height;
            myDevice.GraphicsDevice.Viewport = vPort;
        }

        static public float GetVirtualAspectRatio()
        {
            return (float)virtualWidth / (float)virtualHeight;
        }

        static public void ResetViewport()
        {
            float targetAspectRatio = GetVirtualAspectRatio();
            //Determine the largest area that fits the resolution at the desired aspect ratio
            int width = myDevice.PreferredBackBufferWidth;
            int height = (int)(width / targetAspectRatio + .5f);
            bool changed = false;

            if (height > myDevice.PreferredBackBufferHeight)
            {
                height = myDevice.PreferredBackBufferHeight;
                width = (int)(height * targetAspectRatio + .5f);
                changed = true;
            }

            //Set up new viewport in the centre
            Viewport vPort = new Viewport();

            vPort.X = (myDevice.PreferredBackBufferWidth / 2) - (width / 2);
            vPort.Y = (myDevice.PreferredBackBufferHeight / 2) - (height / 2);
            vPort.Width = width;
            vPort.Height = height;
            vPort.MinDepth = 0;
            vPort.MaxDepth = 1;

            if (changed)
            {
                dirtyMatrix = true;
            }

            myDevice.GraphicsDevice.Viewport = vPort;
        }
    }
}
