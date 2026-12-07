using Microsoft.Xna.Framework.Graphics;

namespace WPR.XnaCompability.Graphics
{
    public class GraphicsDevice2 : GraphicsDevice
    {
        public GraphicsDevice2(GraphicsAdapter adapter, GraphicsProfile graphicsProfile, PresentationParameters presentationParameters) 
            : base(adapter, graphicsProfile, presentationParameters)
        {
            SamplerStates[0] = SamplerState.LinearClamp;
        }

        public new DisplayMode DisplayMode => new DisplayMode(720, 1200, base.DisplayMode.Format);
    }
}
