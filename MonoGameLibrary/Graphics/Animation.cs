using System;
using System.Collections.Generic;

namespace MonoGameLibrary.Graphics;

public class Animation
{
    /// <summary>
    /// A textura de região que fará os frames desta animação. A ordem das regiões dentro da coleção serão a ordem que os frames serão apresentados.
    /// </summary>
    public List<TextureRegion> Frames { get; set; }
    
    /// <summary>
    /// A quantidade de tempo de delay entre o movimento de um frame e o próximo dentro da animação.
    /// </summary>
    public TimeSpan Delay { get; set; }

    /// <summary>
    /// Cria uma nova Animação
    /// </summary>
    public Animation()
    {
        Frames = new List<TextureRegion>();
        Delay = TimeSpan.FromMilliseconds(100);
    }

    /// <summary>
    /// Cria uma nova Animação com os frames e delay especificados.
    /// </summary>
    /// <param name="frames">A coleção ordenada dos frames para essa animação.</param>
    /// <param name="delay">A quantidade de tempo de delay entre cada frame dessa animação.</param>
    public Animation(List<TextureRegion> frames, TimeSpan delay)
    {
        Frames = frames;
        Delay = delay;
    } 
}