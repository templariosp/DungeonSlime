using Microsoft.Xna.Framework;
using System;

namespace MonoGameLibrary.Graphics
{
    public class AnimatedSprite : Sprite
    {
        private int _currentFrame;
        private TimeSpan _elapsed;
        private Animation _animation;

        /// <summary>
        /// Pega ou seta a animação para esse sprite animado.
        /// </summary>
        public Animation Animation
        {
            get => _animation;
            set
            {
                _animation = value;
                Region = _animation.Frames[0];
            }
        }

        /// <summary>
        /// Cria um novo sprite animado.
        /// </summary>
        public AnimatedSprite() { }

        /// <summary>
        /// Cria um novo sprite animado com a animação especificada.
        /// </summary>
        /// <param name="animation">A animação para esse sprite animado.</param>
        public AnimatedSprite(Animation animation)
        {
            Animation = animation;
        }

        /// <summary>
        /// Atualiza esse sprite animado.
        /// </summary>
        /// <param name="gameTime">Um momento do tempo do jogo provido pelo framework.</param>
        public void Update(GameTime gameTime)
        {
            _elapsed += gameTime.ElapsedGameTime;

            if (_elapsed >= _animation.Delay)
            {
                _elapsed -= _animation.Delay;
                _currentFrame++;

                if (_currentFrame >= _animation.Frames.Count)
                {
                    _currentFrame = 0;
                }

                Region = _animation.Frames[_currentFrame];
            }
        }
    }
}
