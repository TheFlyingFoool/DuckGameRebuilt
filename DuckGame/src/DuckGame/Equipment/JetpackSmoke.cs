using System;
using System.Collections.Generic;

namespace DuckGame
{
    public class JetpackSmoke : Thing
    {
        private float _orbitInc = Rando.Float(5f);
        private SpriteMap _sprite2;
        private SpriteMap _sprite;
        private SpriteMap _orbiter;
        private float _life = 1f;
        private float _rotSpeed = Rando.Float(0.05f, 0.15f);
        private float _distPulseSpeed = Rando.Float(0.05f, 0.15f);
        private float _distPulse = Rando.Float(5f);
        private float s1 = 1f;
        private float s2 = 1f;
        private float lifeTake = 0.05f;
        private static int colorindex;
        // Each puff allocates three SpriteMaps (~2.6 KB of GC per puff); pooling reuses them while
        // waiting at least PoolDelayFrames after Removed() so deferred layer/level removal finishes first.
        private const int PoolCapacity = 128;
        private const int PoolDelayFrames = 3;
        private static readonly Queue<JetpackSmoke> Pool = new Queue<JetpackSmoke>();
        private bool _fromPool;
        private bool _pooled;
        private long _removedFrame;

        public SpriteMap sprite => _sprite;

        public static JetpackSmoke New(float xpos, float ypos)
        {
            if (NetworkDebugger.enabled || Pool.Count == 0 || Graphics.frame - Pool.Peek()._removedFrame < PoolDelayFrames)
            {
                JetpackSmoke created = new JetpackSmoke(xpos, ypos);
                created._fromPool = true;
                return created;
            }
            JetpackSmoke smoke = Pool.Dequeue();
            smoke._pooled = false;
            Tex2D front = Content.Load<Tex2D>("tinySmokeTestFront");
            Tex2D back = Content.Load<Tex2D>("tinySmokeTestBack");
            if (!ReferenceEquals(smoke._sprite.texture, front))
            {
                smoke._sprite.texture = front;
                smoke._orbiter.texture = front;
            }
            if (!ReferenceEquals(smoke._sprite2.texture, back))
                smoke._sprite2.texture = back;
            smoke.Init(xpos, ypos);
            smoke.ResetProperties();
            smoke._sprite.globalIndex = GetGlobalIndex();
            smoke.globalIndex = GetGlobalIndex();
            return smoke;
        }

        public override void Removed()
        {
            base.Removed();
            if (!_fromPool || _pooled || GetType() != typeof(JetpackSmoke) || NetworkDebugger.enabled || Pool.Count >= PoolCapacity)
                return;
            _level = null;
            _removedFrame = Graphics.frame;
            _pooled = true;
            Pool.Enqueue(this);
        }

        public JetpackSmoke(float xpos, float ypos)
          : base()
        {
            _sprite = new SpriteMap("tinySmokeTestFront", 16, 16);
            int num1 = Rando.Int(3) * 4;
            _sprite.AddAnimation("idle", 0.1f, true, num1);
            _sprite.AddAnimation("puff", Rando.Float(0.15f, 0.25f), false, num1, 1 + num1, 2 + num1, 3 + num1);
            _orbiter = new SpriteMap("tinySmokeTestFront", 16, 16);
            int num2 = Rando.Int(3) * 4;
            _orbiter.AddAnimation("idle", 0.1f, true, num2);
            _orbiter.AddAnimation("puff", Rando.Float(0.15f, 0.25f), false, num2, 1 + num2, 2 + num2, 3 + num2);
            _sprite2 = new SpriteMap("tinySmokeTestBack", 16, 16);
            graphic = _sprite;
            center = new Vec2(8f, 8f);
            Init(xpos, ypos);
        }

        private void Init(float xpos, float ypos)
        {
            _orbitInc += 0.2f;
            _life = 1f;
            position.x = xpos;
            position.y = ypos;
            _sprite.SetAnimation("idle");
            _sprite.angle = Rando.Float(6.28319f);
            _orbiter.angle = Rando.Float(6.28319f);
            s1 = Rando.Float(0.8f, 1.1f);
            s2 = Rando.Float(0.8f, 1.1f);
            hSpeed = Rando.Float(0.8f) - 0.4f;
            vSpeed = 0.1f + Rando.Float(0.4f);
            _life += Rando.Float(0.2f);
            //float num1 = 0.6f - Rando.Float(0.2f);
            float lightness = 1f;
            _sprite.color = new Color(lightness, lightness, lightness);
            depth = -0.4f;
            alpha = 1f;
            active = true;
            visible = true;
            material = null;
            flipHorizontal = false;
            lifeTake = 0.05f;
            center = new Vec2(8f, 8f);
            graphic = _sprite;
            SkipIntratick = 0;
            shouldbegraphicculled = true;
            angle = 0f;
            owner = null;
            anchor = null;
            connection = null;
            _sprite.LerpState.Reset();
            _sprite2.LerpState.Reset();
            _orbiter.LerpState.Reset();
            layer = Layer.Game;
        }

        public override void Initialize()
        {
        }

        public override void Update()
        {
            xscale = 1f;
            yscale = xscale;
            _orbitInc += _rotSpeed;
            _distPulse += _distPulseSpeed;
            vSpeed -= 0.01f;
            hSpeed *= 0.95f;
            _life -= lifeTake;
            if (_life < 0 && _sprite.currentAnimation != "puff")
                _sprite.SetAnimation("puff");

            if (!currentlyDrawing) _sprite.UpdateFrame(true);
            if (_sprite.currentAnimation == "puff" && _sprite.finished)
                Level.Remove(this);
            x += hSpeed;
            y += vSpeed;
        }

        public override void Draw()
        {
            float num1 = (float)Math.Sin(_distPulse);
            float num2 = (float)-(Math.Sin(_orbitInc) * num1) * s1;
            float num3 = (float)Math.Cos(_orbitInc) * num1 * s1;
            _sprite.imageIndex = _sprite.imageIndex;
            _sprite.depth = depth;
            _sprite.scale = new Vec2(s1);
            _sprite.center = center;
            Graphics.Draw(ref _sprite, x + num2, y + num3);
            _sprite2.imageIndex = _sprite.imageIndex;
            _sprite2.angle = _sprite.angle;
            _sprite2.depth = -0.5f;
            _sprite2.scale = _sprite.scale;
            _sprite2.center = center;
            float num4 = 0.6f - Rando.Float(0.2f);
            float num5 = 0.4f;
            _sprite2.color = new Color(num5, num5, num5);
            Graphics.Draw(ref _sprite2, x + num2, y + num3);
            _orbiter.imageIndex = _sprite.imageIndex;
            _orbiter.color = _sprite.color;
            _orbiter.depth = depth;
            _orbiter.scale = new Vec2(s2);
            _orbiter.center = center;
            Graphics.Draw(ref _orbiter, x - num2, y - num3);
            _sprite2.imageIndex = _orbiter.imageIndex;
            _sprite2.angle = _orbiter.angle;
            _sprite2.depth = -0.5f;
            _sprite2.scale = _orbiter.scale;
            _sprite2.center = center;
            _sprite2.color = new Color(num5, num5, num5);
            Graphics.Draw(ref _sprite2, x - num2, y - num3);
        }
    }
}
