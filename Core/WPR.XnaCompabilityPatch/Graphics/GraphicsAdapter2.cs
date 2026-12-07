using Microsoft.Xna.Framework.Graphics;

namespace WPR.XnaCompability.Graphics
{
    public class GraphicsAdapter2 : GraphicsAdapter
    {
        public GraphicsAdapter2(
            DisplayModeCollection modes,
            string name,
            string description
        )
            : base(modes, name, description)
        {
        }

        public DisplayMode get_CurrentDisplayMode()
        {
            return new DisplayMode(720, 1200, CurrentDisplayMode.Format);
        }
    }
}
