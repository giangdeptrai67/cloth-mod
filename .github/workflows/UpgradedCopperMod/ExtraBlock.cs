
using Engine;
using Engine.Graphics;

namespace Game {
   public class SoulTableBlock : CubeBlock {
      public Texture2D m_texture;

        public SoulTableBlock() { }

        public override void Initialize() {
            base.Initialize();
            m_texture = ContentManager.Get<Texture2D>("Textures/Block/modedoretexture");
        }

   }
}
