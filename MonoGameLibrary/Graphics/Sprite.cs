using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class Sprite
{
    /// <summary>
    /// Pega ou seta a fonte da textura de região representada para esse sprite.
    /// </summary>
    public TextureRegion Region { get; set; }

    /// <summary>
    /// Pega ou seta a máscara de cor para aplicar quando renderiza este sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é Color.White
    /// </remarks>
    public Color Color { get; set; } = Color.White;

    /// <summary>
    /// Pega ou seta a quantidade de rotação, em radianos, para ser aplicado quando renderiza esse sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é 0.0f
    /// </remarks>
    public float Rotation { get; set; } = 0.0f;

    /// <summary>
    /// Pega ou seta o fator de escala paa ser aplicado nos eixos X e Y quando renderiza esse sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é Vector2.One
    /// </remarks>
    public Vector2 Scale { get; set; } = Vector2.One;

    /// <summary>
    /// Pega ou seta a coordenada X-Y do ponto de origem, relativo ao canto superior-esquerdo deste sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é Vector2.Zero
    /// </remarks>
    public Vector2 Origin { get; set; }  = Vector2.Zero;

    /// <summary>
    /// Pega ou seta os efeitos de sprite para serem aplicados neste sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é SpriteEffects.None
    /// </remarks>
    public SpriteEffects Effects { get; set; } = SpriteEffects.None;

    /// <summary>
    /// Pega ou seta a profundidade do layer para ser aplicado quando renderiza esse sprite.
    /// </summary>
    /// <remarks>
    /// O valor padrão é 0.0f
    /// </remarks>
    public float LayerDepth { get; set; } = 0.0f;

    /// <summary>
    /// Pega a largura, em pixels, deste sprite.
    /// </summary>
    /// <remarks>
    /// A largura é calculada multiplicando a largura da fonte da textura de região pelo fator do eixo X da escala.
    /// </remarks>
    public float Width => Region.Width * Scale.X;

    /// <summary>
    /// Pega a altura, em pixels, deste sprite.
    /// </summary>
    /// <remarks>
    /// A altura é calculada multiplicando a altura da fonte da textura de região pelo fator do eixo Y da escala.
    /// </remarks>
    public float Height => Region.Height * Scale.Y;

    /// <summary>
    /// Cria um novo sprite
    /// </summary>
    public Sprite() { }

    /// <summary>
    /// Cria um novo sprite usando uma textura de região especificada.
    /// </summary>
    /// <param name="region">A textura de região usada como fonte para este sprite.</param>
    public Sprite(TextureRegion region)
    {
        Region = region;
    }

    /// <summary>
    /// Seta a origem desse sprite para o centro.
    /// </summary>
    public void CenterOrigin()
    {
        Origin = new Vector2(Region.Width, Region.Height) * 0.5f;
    }

    /// <summary>
    /// Submita este sprite para desenhar na execução atual.
    /// </summary>
    /// <param name="spriteBatch">A instância de SpriteBatch usada para executar a chamada de desenho.</param>
    /// <param name="position">A coordenada X-Y para renderizar esse sprite na posição.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 position)
    {
        Region.Draw(spriteBatch, position, Color, Rotation, Origin, Scale, Effects, LayerDepth);
    }
}