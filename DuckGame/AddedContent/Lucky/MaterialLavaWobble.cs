using Microsoft.Xna.Framework.Graphics;
using System;

namespace DuckGame
{
    public class MaterialLavaWobble : FullscreenMaterial
    {
        public MaterialLavaWobble(FluidPuddle thing)
        {
            theOne = thing;
            _effect = Content.Load<MTEffect>("Shaders/lavaWobble");
        }
        public float time;
        public Vec2 topLeft;
        public Vec2 bottomRight;
        public FluidPuddle theOne;
        public float mult;
        public override void Apply()
        {
            if (MonoMain.UpdateLerpState) time += 0.07f;

            float halfX = Maths.Clamp(theOne.collisionSize.x * 0.5f, 0f, 16f);
            topLeft = theOne.topLeft - new Vec2(halfX, Maths.Clamp(theOne.collisionSize.y, 16f, 48f));
            bottomRight = theOne.bottomRight + new Vec2(halfX, 0f);

            //transform from game to screen to uv
            SetValue("time", time);
            SetValue("mult", mult * DGRSettings.HeatWaveMultiplier);
            SetValue("gL", topLeft.x);
            SetValue("gR", bottomRight.x);
            SetValue("gT", topLeft.y);
            SetValue("gB", bottomRight.y);

            int width = (int)Resolution._device.PreferredBackBufferWidth;
            int height = (int)Resolution._device.PreferredBackBufferHeight;
            Camera cam = Level.current.camera;

            if (Math.Abs(((float)width / (float)height) - cam.aspect) > 0.01f)
            {
                height = (int)(width / cam.aspect) + 1;
            }

            Matrix camMat = cam.getMatrix();
            Vec3 vec3 = Vec3.Transform(new Vec3(topLeft.x, topLeft.y, 0f), camMat);
            SetValue("uvL", vec3.x / width);
            SetValue("uvB", vec3.y / height);
            vec3 = Vec3.Transform(new Vec3(bottomRight.x, bottomRight.y, 0f), camMat);
            SetValue("uvT", vec3.y / height);
            SetValue("uvR", vec3.x / width);

            /*SetValue("uvL", Level.current.camera.transformWorldVector(topLeft).x / Resolution.current.x);
            SetValue("uvR", Level.current.camera.transformWorldVector(bottomRight).x / Resolution.current.x);
            SetValue("uvB", Level.current.camera.transformWorldVector(topLeft).y / Resolution.current.y);
            SetValue("uvT", Level.current.camera.transformWorldVector(bottomRight).y / Resolution.current.y);*/

            //Graphics.device.Textures[0] = thing.graphic.texture;
            //Graphics.device.Textures[1] = thing.graphic.texture;
            Graphics.device.SamplerStates[1] = SamplerState.PointClamp;
            base.Apply();
        }
    }
}
