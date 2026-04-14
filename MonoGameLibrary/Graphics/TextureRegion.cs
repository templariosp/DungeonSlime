using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

/// <summary>
/// Representa uma região retangular com uma textura
/// </summary>
public class TextureRegion
{
    /// <summary>
    /// Pega ou seta a textura fonte que essa região de textura faz parte
    /// </summary>
    public Texture2D Texture { get; set; }

    /// <summary>
    /// Pega ou seta as bordas retangulares fontes dessa região de textura dentro da fonte de textura
    /// </summary>
    public Rectangle SourceRectangle {get; set; }

    /// <summary>
    /// Pega a largura, em pixels, dessa região de textura
    /// </summary>
    public int Width => SourceRectangle.Width;

    /// <summary>
    /// Pega a altura, em pixels, dessa região de textura
    /// </summary>
    public int Height => SourceRectangle.Height;

    /// <summary>
    /// Gets the top normalized texture coordinate of this region.
    /// </summary>
    public float TopTextureCoordinate => SourceRectangle.Top / (float)Texture.Height;

    /// <summary>
    /// Gets the bottom normalized texture coordinate of this region.
    /// </summary>
    public float BottomTextureCoordinate => SourceRectangle.Bottom / (float)Texture.Height;

    /// <summary>
    ///  Gets the left normalized texture coordinate of this region.
    /// </summary>
    public float LeftTextureCoordinate => SourceRectangle.Left / (float)Texture.Width;

    /// <summary>
    /// Gets the right normalized texture coordinate of this region.
    /// </summary>
    public float RightTextureCoordinate => SourceRectangle.Right / (float)Texture.Width;

    /// <summary>
    /// Cria uma nova Região de textura
    /// </summary>
    public TextureRegion() { }

    /// <summary>
    /// Cria uma nova região de textura com parâmetros específicos de fonte
    /// </summary>
    /// <param name="texture">A textura utilizada como fonte</param>
    /// <param name="x">A coordenada x com posição topo-esquerdo dessa fonte de textura</param>
    /// <param name="y">A coordenada y com posição topo-esquerdo dessa fonte de textura</param>
    /// <param name="width">A largura, em pixels, dessa região de textura</param>
    /// <param name="height">A altura, em pixels, dessa região de textura</param>
    public TextureRegion(Texture2D texture, int x, int y, int width, int height)
    {
        Texture = texture;
        SourceRectangle = new Rectangle(x, y, width, height);
    }

    /// <summary>
    /// Submete essa textura de região para desenho no batch atual.
    /// </summary>
    /// <param name="spriteBatch">A instância do spritebach utilizada para chamada de desenho.</param>
    /// <param name="position">A posição X e Y de localização para desenho dessa região de textura na tela.</param>
    /// <param name="color">A máscara de cor para ser aplicada quando desenha a textura de região na tela.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 position, Color color)
    {
        Draw(spriteBatch, position, color, 0.0f, Vector2.Zero, Vector2.One, SpriteEffects.None, 0.0f);
    }

    /// <summary>
    /// Submete essa textura de região para desenho no batch atual.
    /// </summary>
    /// <param name="spriteBatch">A instância do spritebach utilizada para chamada de desenho.</param>
    /// <param name="position">A posição X e Y de localização para desenho dessa região de textura na tela.</param>
    /// <param name="color">A máscara de cor para ser aplicada quando desenha a textura de região na tela.</param>
    /// <param name="rotation">A quantidade de rotação, em radianos, para ser aplicado quando desenha a textura de região na tela.</param>
    /// <param name="origin">O centro da rotação, escala e posição quando desenha a textura de região na tela.</param>
    /// <param name="scale">O fator de escala a ser aplicado quando desenha a textura de região na tela.</param>
    /// <param name="effects">Especifica se esta textura de região deve ser espelhada horizontalmente, verticalmente, ou ambos quando desenhada em tela.</param>
    /// <param name="layerDepth">A profundidade da camada utilizada quando desenha a textura de região na tela.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 position, Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float layerDepth)
    {
        Draw(spriteBatch, position, color, rotation, origin, new Vector2(scale, scale), effects, layerDepth);
    }

    /// <summary>
    /// Submete essa textura de região para desenho no batch atual.
    /// </summary>
    /// <param name="spriteBatch">A instância do spritebach utilizada para chamada de desenho.</param>
    /// <param name="position">A posição X e Y de localização para desenho dessa região de textura na tela.</param>
    /// <param name="color">A máscara de cor para ser aplicada quando desenha a textura de região na tela.</param>
    /// <param name="rotation">A quantidade de rotação, em radianos, para ser aplicado quando desenha a textura de região na tela.</param>
    /// <param name="origin">O centro da rotação, escala e posição quando desenha a textura de região na tela.</param>
    /// <param name="scale">O fator de escala a ser aplicado quando desenha a textura de região na tela.</param>
    /// <param name="effects">Especifica se esta textura de região deve ser espelhada horizontalmente, verticalmente, ou ambos quando desenhada em tela.</param>
    /// <param name="layerDepth">A profundidade da camada utilizada quando desenha a textura de região na tela.</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, float layerDepth)
    {
        spriteBatch.Draw(Texture, position, SourceRectangle, color, rotation, origin, scale, effects, layerDepth);
    }
}